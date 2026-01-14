using UnityEngine;
using System.IO;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine.SceneManagement;

public class SceneObjectSaver : MonoBehaviour
{
    [SerializeField] private string savePath = "SceneData/scene_objects.json";
    [SerializeField] private bool saveOnlySelectedObjects = false;
    [SerializeField] private List<GameObject> selectedObjects = new List<GameObject>();
    [SerializeField] private List<string> excludedComponents = new List<string> { "Transform", "RectTransform" };

    [System.Serializable]
    public class SceneData
    {
        public string sceneName;
        public List<GameObjectData> gameObjects = new List<GameObjectData>();
    }

    [System.Serializable]
    public class GameObjectData
    {
        public int instanceID;
        public string name;
        public string tag;
        public Vector3Data position;
        public Vector3Data rotation;
        public Vector3Data scale;
        public bool active;
        public int parentID;
        public List<ComponentData> components = new List<ComponentData>();
    }

    [System.Serializable]
    public class ComponentData
    {
        public string typeName;
        public string jsonData;
    }

    [System.Serializable]
    public class Vector3Data
    {
        public float x, y, z;
        public Vector3Data(Vector3 v) { x = v.x; y = v.y; z = v.z; }
        public Vector3 ToVector3() => new Vector3(x, y, z);
    }

    // 保存场景
    public void SaveScene()
    {
        if (string.IsNullOrWhiteSpace(savePath))
        {
            Debug.LogError("保存路径为空！请在Inspector中设置路径");
            return;
        }

        if (!savePath.StartsWith("Assets/"))
            savePath = Path.Combine("Assets", savePath);

        SceneData sceneData = new SceneData
        {
            sceneName = SceneManager.GetActiveScene().name
        };

        GameObject[] allObjects = saveOnlySelectedObjects && selectedObjects.Count > 0
            ? selectedObjects.ToArray()
            : FindObjectsByType<GameObject>(FindObjectsSortMode.None);

        foreach (GameObject go in allObjects)
        {
            GameObjectData goData = new GameObjectData
            {
                instanceID = go.GetInstanceID(),
                name = go.name,
                tag = go.tag,
                position = new Vector3Data(go.transform.position),
                rotation = new Vector3Data(go.transform.eulerAngles),
                scale = new Vector3Data(go.transform.localScale),
                active = go.activeSelf,
                parentID = go.transform.parent != null ? go.transform.parent.gameObject.GetInstanceID() : -1
            };

            CollectComponentData(go, goData);
            sceneData.gameObjects.Add(goData);
        }

        Debug.Log($"成功保存 {sceneData.gameObjects.Count} 个对象到: {savePath}");

        string json = JsonUtility.ToJson(sceneData, true);
        string dir = Path.GetDirectoryName(savePath);

        try
        {
            if (!Directory.Exists(dir))
                Directory.CreateDirectory(dir);

            File.WriteAllText(savePath, json);

#if UNITY_EDITOR
            UnityEditor.AssetDatabase.Refresh();
#endif
        }
        catch (System.Exception e)
        {
            Debug.LogError($"保存失败: {e.Message}");
        }
    }

    // 加载场景
    public void LoadScene()
    {
        if (string.IsNullOrWhiteSpace(savePath))
        {
            Debug.LogError("加载路径为空！请在Inspector中设置路径");
            return;
        }

        if (!File.Exists(savePath))
        {
            Debug.LogError($"文件不存在: {savePath}");
            return;
        }

        try
        {
            string json = File.ReadAllText(savePath);
            SceneData sceneData = JsonUtility.FromJson<SceneData>(json);

            if (sceneData == null || sceneData.gameObjects == null)
            {
                Debug.LogError("场景数据为空或格式错误");
                return;
            }

            Debug.Log($"从 {savePath} 加载场景: {sceneData.sceneName}");
            LoadSceneData(sceneData);
        }
        catch (System.Exception e)
        {
            Debug.LogError($"加载失败: {e.Message}");
        }
    }

    // 解析场景数据并实例化对象
    private void LoadSceneData(SceneData sceneData)
    {
        // 存储实例ID到GameObject的映射
        Dictionary<int, GameObject> instanceIdMap = new Dictionary<int, GameObject>();

        // 第一遍：创建所有GameObject
        foreach (GameObjectData goData in sceneData.gameObjects)
        {
            GameObject go = new GameObject(goData.name);
            go.tag = goData.tag;
            go.SetActive(goData.active);

            Transform t = go.transform;
            t.position = goData.position.ToVector3();
            t.eulerAngles = goData.rotation.ToVector3();
            t.localScale = goData.scale.ToVector3();

            instanceIdMap[goData.instanceID] = go;
        }

        // 第二遍：设置父子关系
        foreach (GameObjectData goData in sceneData.gameObjects)
        {
            if (goData.parentID != -1 && instanceIdMap.TryGetValue(goData.parentID, out GameObject parent))
            {
                instanceIdMap[goData.instanceID].transform.SetParent(parent.transform, false);
            }
        }

        // 第三遍：添加并配置组件
        foreach (GameObjectData goData in sceneData.gameObjects)
        {
            GameObject go = instanceIdMap[goData.instanceID];

            foreach (ComponentData componentData in goData.components)
            {
                try
                {
                    System.Type componentType = System.Type.GetType(componentData.typeName);
                    if (componentType == null)
                    {
                        Debug.LogWarning($"无法找到组件类型: {componentData.typeName}");
                        continue;
                    }

                    Component component = go.AddComponent(componentType);
                    JsonUtility.FromJsonOverwrite(componentData.jsonData, component);
                }
                catch (System.Exception e)
                {
                    Debug.LogWarning($"添加组件失败: {componentData.typeName} - {e.Message}");
                }
            }
        }

        Debug.Log($"成功加载 {sceneData.gameObjects.Count} 个对象");
    }

    // 收集组件数据
    private void CollectComponentData(GameObject go, GameObjectData goData)
    {
        Component[] components = go.GetComponents<Component>();
        foreach (Component component in components)
        {
            if (component == null || excludedComponents.Contains(component.GetType().Name))
                continue;

            try
            {
                string componentJson = JsonUtility.ToJson(component);

                if (string.IsNullOrEmpty(componentJson) || componentJson == "{}")
                {
                    componentJson = ReflectComponentData(component);
                }

                goData.components.Add(new ComponentData
                {
                    typeName = component.GetType().FullName,
                    jsonData = componentJson
                });
            }
            catch (System.Exception e)
            {
                Debug.LogWarning($"序列化组件 {component.GetType().Name} 失败: {e.Message}");
            }
        }
    }

    // 反射获取组件数据
    private string ReflectComponentData(Component component)
    {
        var data = new Dictionary<string, object>();
        System.Type type = component.GetType();

        FieldInfo[] fields = type.GetFields(BindingFlags.Public | BindingFlags.Instance);
        foreach (FieldInfo field in fields)
        {
            try
            {
                object value = field.GetValue(component);
                data[field.Name] = value;
            }
            catch { }
        }

        PropertyInfo[] properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance);
        foreach (PropertyInfo property in properties)
        {
            if (property.CanRead && property.GetIndexParameters().Length == 0)
            {
                try
                {
                    object value = property.GetValue(component);
                    data[property.Name] = value;
                }
                catch { }
            }
        }

        return JsonUtility.ToJson(data);
    }

    [ContextMenu("Save Scene to Assets")]
    private void SaveFromEditor() => SaveScene();

    [ContextMenu("Load Scene from Assets")]
    private void LoadFromEditor() => LoadScene();
}