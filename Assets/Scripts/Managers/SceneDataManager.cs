using UnityEngine;
using System.Collections.Generic;
using System.Reflection;
using System.Linq;
using System.IO;
using System;

public class SceneDataManager : MonoBehaviour
{
    // 对象数据结构
    [System.Serializable]
    public class ObjectData
    {
        public string name;         // 对象名称
        public string path;         // 完整路径
        public string tag;          // 对象标签
        public string layer;        // 对象图层
        public bool active;         // 激活状态
        public Vector3 position;    // 位置
        public Vector3 rotation;    // 旋转（欧拉角）
        public Vector3 scale;       // 缩放
        public List<ComponentData> components; // 组件列表
    }

    // 组件数据结构
    [System.Serializable]
    public class ComponentData
    {
        public string type;         // 组件类型名称
        public List<PropertyItem> properties; // 属性列表
    }

    // 属性项结构
    [System.Serializable]
    public class PropertyItem
    {
        public string key;    // 属性名
        public string value;  // 属性值字符串
    }

    // 待保存的游戏对象列表
    public List<GameObject> SaveObjects = new List<GameObject>();

    // 排除的组件类型（Transform已默认排除）
    [SerializeField]
    private List<string> excludedComponentTypes = new List<string> {
        "Animator",
        "CharacterController",
        "Rigidbody"
    };

    // 保存场景数据
    public void SaveData(string dataName = "SceneData")
    {
        List<ObjectData> allObjectData = new List<ObjectData>();

        foreach (var obj in SaveObjects.Where(o => o != null))
        {
            allObjectData.Add(CreateObjectData(obj));
        }

        string json = JsonHelper.ToJson(allObjectData.ToArray(), true);
        File.WriteAllText(Application.dataPath + "/"+ dataName + ".json", json);
        Debug.Log($"场景数据已保存: {Application.dataPath}/" + dataName + ".json");
    }

    // 加载场景数据
    public void LoadData(string dataName = "SceneData")
    {
        string filePath = Application.dataPath + "/" + dataName + ".json";

        if (File.Exists(filePath))
        {
            RestoreFromJson(File.ReadAllText(filePath));
        }
        else
        {
            Debug.LogError($"文件不存在: {filePath}");
        }
    }

    // 从JSON恢复场景（直接修改现有对象）
    public void RestoreFromJson(string json)
    {
        ObjectData[] objectDataArray = JsonHelper.FromJson<ObjectData>(json);

        if (objectDataArray == null || objectDataArray.Length == 0)
        {
            Debug.LogError("无效的JSON数据");
            return;
        }

        // 按路径深度排序（从根到叶）
        var sortedData = objectDataArray
            .OrderBy(data => data.path.Count(c => c == '/'))
            .ToArray();

        // 路径到对象的映射
        Dictionary<string, GameObject> pathMap = new Dictionary<string, GameObject>();

        // 首先尝试映射所有现有对象
        MapExistingObjects(pathMap);

        // 处理每个对象数据
        foreach (var objData in sortedData)
        {
            GameObject targetObj = FindOrCreateTargetObject(objData.path, pathMap);
            if (targetObj != null)
            {
                ApplyObjectData(targetObj, objData);
            }
            else
            {
                Debug.LogError($"无法找到或创建对象: {objData.path}");
            }
        }

        Debug.Log($"成功修改 {objectDataArray.Length} 个对象");
    }

    // 创建对象数据
    private ObjectData CreateObjectData(GameObject obj)
    {
        return new ObjectData
        {
            name = obj.name,
            path = GetFullPath(obj.transform),
            tag = obj.tag,
            layer = LayerMask.LayerToName(obj.layer),
            active = obj.activeSelf,
            position = obj.transform.position,
            rotation = obj.transform.rotation.eulerAngles,
            scale = obj.transform.localScale,
            components = obj.GetComponents<Component>()
                .Where(c => c != null && c.GetType() != typeof(Transform) &&
                            !excludedComponentTypes.Contains(c.GetType().Name))
                .Select(c => new ComponentData
                {
                    type = c.GetType().Name,
                    properties = GetComponentProperties(c)
                })
                .ToList()
        };
    }

    // 映射场景中所有现有对象
    private void MapExistingObjects(Dictionary<string, GameObject> pathMap)
    {
        // 获取场景中所有对象
        GameObject[] allObjects = UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects();

        // 递归处理每个对象及其子对象
        foreach (GameObject obj in allObjects)
        {
            MapObjectRecursive(obj.transform, pathMap);
        }
    }

    // 递归映射对象及其子对象
    private void MapObjectRecursive(Transform objTransform, Dictionary<string, GameObject> pathMap)
    {
        string path = GetFullPath(objTransform);
        if (!pathMap.ContainsKey(path))
        {
            pathMap[path] = objTransform.gameObject;
        }

        // 递归处理所有子对象
        foreach (Transform child in objTransform)
        {
            MapObjectRecursive(child, pathMap);
        }
    }

    // 查找或创建目标对象
    private GameObject FindOrCreateTargetObject(string path, Dictionary<string, GameObject> pathMap)
    {
        // 1. 检查是否已经在映射中
        if (pathMap.TryGetValue(path, out GameObject obj))
        {
            return obj;
        }

        // 2. 尝试在场景中查找
        GameObject sceneObj = FindGameObjectByPath(path);
        if (sceneObj != null)
        {
            pathMap[path] = sceneObj;
            return sceneObj;
        }

        // 3. 创建缺失的对象
        return CreateMissingObject(path, pathMap);
    }

    // 根据路径创建缺失的对象
    private GameObject CreateMissingObject(string path, Dictionary<string, GameObject> pathMap)
    {
        string normalizedPath = path.TrimStart('/');
        string[] segments = normalizedPath.Split('/');

        Transform currentParent = null;
        string currentPath = "";
        GameObject result = null;

        foreach (string segment in segments)
        {
            currentPath = string.IsNullOrEmpty(currentPath) ? segment : $"{currentPath}/{segment}";

            // 检查是否已经存在该路径的对象
            if (pathMap.TryGetValue(currentPath, out GameObject existing))
            {
                currentParent = existing.transform;
                result = existing;
                continue;
            }

            // 尝试在父对象中查找
            Transform child = null;
            if (currentParent != null)
            {
                child = currentParent.Find(segment);
            }
            else
            {
                // 在场景根对象中查找
                child = FindRootObject(segment);
            }

            if (child == null)
            {
                // 创建新对象
                GameObject newObj = new GameObject(segment);
                if (currentParent != null)
                {
                    newObj.transform.SetParent(currentParent);
                }

                pathMap[currentPath] = newObj;
                result = newObj;
                currentParent = newObj.transform;
            }
            else
            {
                pathMap[currentPath] = child.gameObject;
                result = child.gameObject;
                currentParent = child;
            }
        }

        return result;
    }

    // 应用对象数据
    private void ApplyObjectData(GameObject go, ObjectData objData)
    {
        // 1. 更新基本属性
        go.name = objData.name;
        go.tag = objData.tag;
        go.layer = LayerMask.NameToLayer(objData.layer);
        go.SetActive(objData.active);

        // 2. 更新Transform属性
        go.transform.position = objData.position;
        go.transform.rotation = Quaternion.Euler(objData.rotation);
        go.transform.localScale = objData.scale;

        // 3. 处理组件
        ProcessObjectComponents(go, objData.components);
    }

    // 处理对象组件
    private void ProcessObjectComponents(GameObject go, List<ComponentData> components)
    {
        // 收集现有组件（排除Transform）
        var existingComponents = go.GetComponents<Component>()
            .Where(c => !(c is Transform))
            .ToDictionary(c => c.GetType().Name, c => c);

        // 处理每个组件数据
        foreach (var compData in components)
        {
            if (string.IsNullOrEmpty(compData.type) ||
                excludedComponentTypes.Contains(compData.type))
            {
                continue;
            }

            // 尝试获取现有组件
            Component comp = null;
            if (existingComponents.TryGetValue(compData.type, out comp))
            {
                // 更新现有组件
                SetComponentProperties(comp, compData.properties);
            }
            else
            {
                // 添加新组件
                Type compType = Type.GetType(compData.type) ??
                               Type.GetType($"UnityEngine.{compData.type}, UnityEngine");

                if (compType != null)
                {
                    comp = go.AddComponent(compType);
                    if (comp != null)
                    {
                        SetComponentProperties(comp, compData.properties);
                    }
                }
            }
        }
    }

    // 查找根对象
    private Transform FindRootObject(string name)
    {
        foreach (GameObject rootObj in UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects())
        {
            if (rootObj.name == name)
            {
                return rootObj.transform;
            }
        }
        return null;
    }

    // 根据路径查找对象
    private GameObject FindGameObjectByPath(string path)
    {
        string normalizedPath = path.TrimStart('/');
        string[] segments = normalizedPath.Split('/');

        Transform current = null;

        foreach (string segment in segments)
        {
            if (current == null)
            {
                // 在根对象中查找
                current = FindRootObject(segment);
            }
            else
            {
                current = current.Find(segment);
            }

            if (current == null) break;
        }

        return current?.gameObject;
    }

    // 获取完整路径
    private static string GetFullPath(Transform transform)
    {
        if (transform == null) return "";
        string path = transform.name;
        Transform parent = transform.parent;

        while (parent != null)
        {
            path = parent.name + "/" + path;
            parent = parent.parent;
        }

        return "/" + path;
    }

    // 获取组件属性
    private static List<PropertyItem> GetComponentProperties(Component component)
    {
        List<PropertyItem> properties = new List<PropertyItem>();
        if (component == null) return properties;

        Type type = component.GetType();

        // 处理属性
        foreach (PropertyInfo prop in type.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
        {
            if (!prop.CanRead) continue;

            // 跳过拖拽引用类型
            if (IsUnityReferenceType(prop.PropertyType))
            {
                properties.Add(new PropertyItem { key = prop.Name, value = "SKIPPED (Reference)" });
                continue;
            }

            try
            {
                object value = prop.GetValue(component);

                // 额外检查实际值是否为Unity对象
                if (value != null && value is UnityEngine.Object)
                {
                    properties.Add(new PropertyItem { key = prop.Name, value = "SKIPPED (Reference)" });
                    continue;
                }

                properties.Add(new PropertyItem
                {
                    key = prop.Name,
                    value = value?.ToString() ?? "null"
                });
            }
            catch
            {
                properties.Add(new PropertyItem { key = prop.Name, value = "ERROR" });
            }
        }

        // 处理字段
        foreach (FieldInfo field in type.GetFields(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
        {
            // 跳过拖拽引用类型
            if (IsUnityReferenceType(field.FieldType))
            {
                properties.Add(new PropertyItem { key = field.Name, value = "SKIPPED (Reference)" });
                continue;
            }

            try
            {
                object value = field.GetValue(component);

                // 额外检查实际值是否为Unity对象
                if (value != null && value is UnityEngine.Object)
                {
                    properties.Add(new PropertyItem { key = field.Name, value = "SKIPPED (Reference)" });
                    continue;
                }

                properties.Add(new PropertyItem
                {
                    key = field.Name,
                    value = value?.ToString() ?? "null"
                });
            }
            catch
            {
                properties.Add(new PropertyItem { key = field.Name, value = "ERROR" });
            }
        }

        return properties;
    }

    // 动态判断是否为Unity引用类型
    private static bool IsUnityReferenceType(Type type)
    {
        // 1. 跳过所有UnityEngine.Object派生类型（GameObject、Component等）
        if (typeof(UnityEngine.Object).IsAssignableFrom(type))
        {
            return true;
        }

        // 2. 跳过所有值类型（如Vector3）但排除基本类型
        return !type.IsPrimitive &&
               !type.IsEnum &&
               type != typeof(string) &&
               type != typeof(decimal);
    }

    // 设置组件属性
    private static void SetComponentProperties(Component component, List<PropertyItem> properties)
    {
        if (component == null) return;

        Type type = component.GetType();

        foreach (var propItem in properties)
        {
            // 跳过引用类型和错误属性
            if (propItem.value.StartsWith("SKIPPED") || propItem.value.StartsWith("ERROR"))
            {
                continue;
            }

            // 尝试设置属性
            PropertyInfo prop = type.GetProperty(propItem.key, BindingFlags.Public | BindingFlags.Instance);
            if (prop != null && prop.CanWrite)
            {
                try
                {
                    object value = ParseString(propItem.value, prop.PropertyType);
                    if (value != null) prop.SetValue(component, value);
                }
                catch { /* 忽略错误 */ }
                continue;
            }

            // 尝试设置字段
            FieldInfo field = type.GetField(propItem.key, BindingFlags.Public | BindingFlags.Instance);
            if (field != null)
            {
                try
                {
                    object value = ParseString(propItem.value, field.FieldType);
                    if (value != null) field.SetValue(component, value);
                }
                catch { /* 忽略错误 */ }
            }
        }
    }

    // 字符串解析为实际类型
    private static object ParseString(string valueStr, Type targetType)
    {
        try
        {
            if (valueStr == "null") return null;
            if (targetType == typeof(string)) return valueStr;
            if (targetType == typeof(int)) return int.Parse(valueStr);
            if (targetType == typeof(float)) return float.Parse(valueStr);
            if (targetType == typeof(bool)) return bool.Parse(valueStr);
            if (targetType == typeof(Vector3)) return ParseVector3(valueStr);
            if (targetType == typeof(Vector2)) return ParseVector2(valueStr);
            if (targetType == typeof(Color)) return ParseColor(valueStr);
            if (targetType == typeof(Quaternion)) return ParseQuaternion(valueStr);
            if (targetType.IsEnum) return Enum.Parse(targetType, valueStr);

            return null;
        }
        catch
        {
            return null;
        }
    }

    // 解析Vector3
    private static Vector3 ParseVector3(string valueStr)
    {
        valueStr = valueStr.Replace("(", "").Replace(")", "");
        string[] parts = valueStr.Split(',');
        return new Vector3(
            float.Parse(parts[0].Trim()),
            float.Parse(parts[1].Trim()),
            float.Parse(parts[2].Trim()));
    }

    // 解析Vector2
    private static Vector2 ParseVector2(string valueStr)
    {
        valueStr = valueStr.Replace("(", "").Replace(")", "");
        string[] parts = valueStr.Split(',');
        return new Vector2(
            float.Parse(parts[0].Trim()),
            float.Parse(parts[1].Trim()));
    }

    // 解析Color
    private static Color ParseColor(string valueStr)
    {
        if (valueStr.StartsWith("RGBA"))
            valueStr = valueStr.Replace("RGBA(", "").Replace(")", "");

        string[] parts = valueStr.Split(',');
        return new Color(
            float.Parse(parts[0].Trim()),
            float.Parse(parts[1].Trim()),
            float.Parse(parts[2].Trim()),
            float.Parse(parts[3].Trim()));
    }

    // 解析Quaternion
    private static Quaternion ParseQuaternion(string valueStr)
    {
        valueStr = valueStr.Replace("(", "").Replace(")", "");
        string[] parts = valueStr.Split(',');
        return new Quaternion(
            float.Parse(parts[0].Trim()),
            float.Parse(parts[1].Trim()),
            float.Parse(parts[2].Trim()),
            float.Parse(parts[3].Trim()));
    }
}

// JSON序列化辅助类
public static class JsonHelper
{
    public static string ToJson<T>(T[] array, bool pretty = false)
    {
        Wrapper<T> wrapper = new Wrapper<T> { Items = array };
        return JsonUtility.ToJson(wrapper, pretty);
    }

    public static T[] FromJson<T>(string json)
    {
        return JsonUtility.FromJson<Wrapper<T>>(json)?.Items;
    }

    [System.Serializable]
    private class Wrapper<T>
    {
        public T[] Items;
    }
}