using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public static class DontDestroyHelper
{
    // 缓存已找到的对象提高性能
    private static readonly Dictionary<string, GameObject> pathCache = new Dictionary<string, GameObject>();
    private static Scene? _dontDestroyScene;

    /// <summary>
    /// 获取DontDestroyOnLoad场景中指定路径的游戏对象
    /// </summary>
    /// <param name="path">对象路径（例如："Canvas/Preview"）</param>
    /// <param name="useCache">是否使用缓存优化性能（默认true）</param>
    /// <returns>找到的游戏对象，未找到则返回null</returns>
    public static GameObject FindInDontDestroy(string path, bool useCache = true)
    {
        // 1. 检查缓存
        if (useCache && pathCache.TryGetValue(path, out GameObject cachedObj))
        {
            if (cachedObj != null)
                return cachedObj;

            pathCache.Remove(path); // 移除无效缓存
        }

        // 2. 获取DontDestroy场景
        Scene dontDestroyScene = GetDontDestroyScene();

        // 3. 获取场景中所有根对象
        List<GameObject> rootObjects = new List<GameObject>();
        dontDestroyScene.GetRootGameObjects(rootObjects);

        // 4. 标准化路径
        string searchPath = path.TrimStart('/');
        string[] pathParts = searchPath.Split('/');

        // 5. 在所有根对象中递归查找
        foreach (GameObject root in rootObjects)
        {
            GameObject result = FindRecursive(root.transform, pathParts, 0);
            if (result != null)
            {
                if (useCache)
                    pathCache[path] = result;

                return result;
            }
        }

        // 6. 未找到对象
        Debug.LogWarning($"在DontDestroy场景中未找到对象: {path}");
        if (useCache)
            pathCache[path] = null;

        return null;
    }

    /// <summary>
    /// 递归查找对象（支持查找隐藏对象）
    /// </summary>
    private static GameObject FindRecursive(Transform current, string[] pathParts, int currentIndex)
    {
        // 检查是否匹配当前路径部分
        if (current.name != pathParts[currentIndex])
            return null;

        // 如果是路径的最后一部分，返回当前对象
        if (currentIndex == pathParts.Length - 1)
            return current.gameObject;

        // 在子对象中继续查找
        for (int i = 0; i < current.childCount; i++)
        {
            Transform child = current.GetChild(i);
            GameObject result = FindRecursive(child, pathParts, currentIndex + 1);
            if (result != null)
                return result;
        }

        return null;
    }

    /// <summary>
    /// 获取DontDestroyOnLoad场景
    /// </summary>
    private static Scene GetDontDestroyScene()
    {
        if (_dontDestroyScene.HasValue && _dontDestroyScene.Value.IsValid())
            return _dontDestroyScene.Value;

        // 创建临时对象获取场景
        GameObject temp = new GameObject("DontDestroyHelper_Temp");
        Object.DontDestroyOnLoad(temp);
        Scene scene = temp.scene;
        Object.Destroy(temp);

        _dontDestroyScene = scene;
        return scene;
    }

    /// <summary>
    /// 清除指定路径的缓存
    /// </summary>
    public static void ClearCacheForPath(string path)
    {
        if (pathCache.ContainsKey(path))
            pathCache.Remove(path);
    }

    /// <summary>
    /// 清除所有缓存
    /// </summary>
    public static void ClearAllCache()
    {
        pathCache.Clear();
    }
}