using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

public class InvisibleSceneLoader : MonoBehaviour
{
    #region Singleton Implementation

    private static InvisibleSceneLoader _instance;
    public static InvisibleSceneLoader Instance
    {
        get
        {
            if (_instance == null)
            {
#if UNITY_2022_3_OR_NEWER
                // 使用新的查找方法（Unity 2022.3+）
                _instance = FindAnyObjectByType<InvisibleSceneLoader>();
#else
                // 旧版本Unity的兼容方法
                _instance = FindObjectOfType<InvisibleSceneLoader>();
#endif

                if (_instance == null)
                {
                    GameObject obj = new GameObject("InvisibleSceneLoader");
                    _instance = obj.AddComponent<InvisibleSceneLoader>();
                    DontDestroyOnLoad(obj);
                }
            }
            return _instance;
        }
    }

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);

        // 初始化数据结构
        _preloadedScenes = new Dictionary<string, Scene>();
        _sceneHistory = new Stack<string>();
        _sceneStates = new Dictionary<string, List<GameObjectState>>();

        // 记录初始场景
        Scene initialScene = SceneManager.GetActiveScene();
        _sceneHistory.Push(initialScene.name);
        _currentActiveScene = initialScene.name;
        Debug.Log($"初始场景记录: {initialScene.name}");

        // 保留Player和Canvas对象
        PreservePlayerAndCanvas();

        // 初始化场景切换计数器
        _sceneTransitionCount = 0;

        // 初始化条件回调列表
        _conditionalCallbacks = new List<ConditionalTransitionCallback>();
    }

    #endregion

    #region Scene Transition Events

    // 定义场景切换委托和事件
    public delegate void SceneTransitionHandler(string fromScene, string toScene);
    public static event SceneTransitionHandler OnSceneTransition;

    // 定义场景切换次数更新事件
    public delegate void TransitionCountUpdatedHandler(int count);
    public static event TransitionCountUpdatedHandler OnTransitionCountUpdated;

    // 触发场景切换事件的方法
    private void TriggerTransitionEvent(string fromScene, string toScene)
    {
        // 增加切换计数
        _sceneTransitionCount++;
        Debug.Log($"场景切换事件: {fromScene} -> {toScene} (总切换次数: {_sceneTransitionCount})");

        // 触发切换事件
        OnSceneTransition?.Invoke(fromScene, toScene);

        // 触发切换次数更新事件
        OnTransitionCountUpdated?.Invoke(_sceneTransitionCount);

        // 检查并执行条件回调
        CheckConditionalCallbacks(fromScene, toScene);
    }

    #endregion

    #region Conditional Callback System

    // 条件回调定义
    public class ConditionalTransitionCallback
    {
        public int RequiredCount { get; set; }
        public string FromScene { get; set; }
        public string ToScene { get; set; }
        public Action Callback { get; set; }
        public bool OnlyOnce { get; set; } = true;
        public bool HasTriggered { get; set; } = false;
    }

    // 条件回调列表
    private List<ConditionalTransitionCallback> _conditionalCallbacks;

    /// <summary>
    /// 添加条件回调 - 当满足特定切换次数和场景切换时触发
    /// </summary>
    /// <param name="count">要求的切换次数</param>
    /// <param name="fromScene">切换前的场景</param>
    /// <param name="toScene">切换后的场景</param>
    /// <param name="callback">回调方法</param>
    /// <param name="onlyOnce">是否只触发一次</param>
    public void AddConditionalCallback(int count, string fromScene, string toScene, Action callback, bool onlyOnce = true)
    {
        _conditionalCallbacks.Add(new ConditionalTransitionCallback
        {
            RequiredCount = count,
            FromScene = fromScene,
            ToScene = toScene,
            Callback = callback,
            OnlyOnce = onlyOnce
        });

        Debug.Log($"添加条件回调: 次数={count}, {fromScene}->{toScene}, 单次={onlyOnce}");
    }

    /// <summary>
    /// 移除所有条件回调
    /// </summary>
    public void ClearAllConditionalCallbacks()
    {
        _conditionalCallbacks.Clear();
        Debug.Log("已清除所有条件回调");
    }

    /// <summary>
    /// 移除特定条件的回调
    /// </summary>
    public void RemoveConditionalCallback(int count, string fromScene, string toScene)
    {
        _conditionalCallbacks.RemoveAll(cb =>
            cb.RequiredCount == count &&
            cb.FromScene == fromScene &&
            cb.ToScene == toScene);

        Debug.Log($"移除条件回调: 次数={count}, {fromScene}->{toScene}");
    }

    // 检查并执行符合条件的回调
    private void CheckConditionalCallbacks(string fromScene, string toScene)
    {
        foreach (var callback in _conditionalCallbacks.ToList())
        {
            // 检查是否满足条件
            bool countMatch = _sceneTransitionCount == callback.RequiredCount;
            bool sceneMatch = (callback.FromScene == fromScene && callback.ToScene == toScene) ||
                              (callback.FromScene == "*" && callback.ToScene == toScene) ||
                              (callback.FromScene == fromScene && callback.ToScene == "*") ||
                              (callback.FromScene == "*" && callback.ToScene == "*");

            if (countMatch && sceneMatch && (!callback.OnlyOnce || !callback.HasTriggered))
            {
                Debug.Log($"触发条件回调: 次数={_sceneTransitionCount}, {fromScene}->{toScene}");
                callback.Callback?.Invoke();
                callback.HasTriggered = true;

                // 如果是单次回调，执行后移除
                if (callback.OnlyOnce)
                {
                    _conditionalCallbacks.Remove(callback);
                }
            }
        }
    }

    #endregion

    #region Private Variables

    // 预加载的场景字典
    private Dictionary<string, Scene> _preloadedScenes;

    // 场景历史栈
    private Stack<string> _sceneHistory;

    // 场景状态缓存
    private Dictionary<string, List<GameObjectState>> _sceneStates;

    // 当前活动场景
    private string _currentActiveScene;

    // 正在加载的场景名称
    private string _loadingSceneName;

    // 全局保留的对象列表
    private List<GameObject> _globalObjects = new List<GameObject>();

    // 场景切换计数器
    private int _sceneTransitionCount = 0;

    #endregion

    #region Public Properties and Methods

    /// <summary>
    /// 获取场景切换总次数
    /// </summary>
    public int SceneTransitionCount => _sceneTransitionCount;

    /// <summary>
    /// 重置场景切换计数器
    /// </summary>
    public void ResetTransitionCount()
    {
        _sceneTransitionCount = 0;
        Debug.Log("已重置场景切换计数器");
        OnTransitionCountUpdated?.Invoke(0);
    }

    public string GetActiveScene()
    {
        return _currentActiveScene;
    }

    /// <summary>
    /// 预加载场景（不可见）
    /// </summary>
    /// <param name="sceneName">场景名称</param>
    /// <param name="onComplete">加载完成回调</param>
    public void PreloadSceneInvisibly(string sceneName, Action onComplete)
    {
        if (_preloadedScenes.ContainsKey(sceneName))
        {
            Debug.LogWarning($"场景 '{sceneName}' 已经预加载过");
            onComplete?.Invoke();
            return;
        }

        // 检查是否正在加载该场景
        if (!string.IsNullOrEmpty(_loadingSceneName) && _loadingSceneName == sceneName)
        {
            Debug.LogWarning($"场景 '{sceneName}' 正在加载中，请勿重复加载");
            return;
        }

        _loadingSceneName = sceneName;
        StartCoroutine(LoadSceneCoroutine(sceneName, onComplete));
    }

    /// <summary>
    /// 检查场景是否已预加载
    /// </summary>
    /// <param name="sceneName">场景名称</param>
    /// <returns>是否已预加载</returns>
    public bool IsScenePreloaded(string sceneName)
    {
        return _preloadedScenes.ContainsKey(sceneName);
    }

    /// <summary>
    /// 切换到预加载的场景
    /// </summary>
    /// <param name="sceneName">场景名称</param>
    public void SwitchToPreloadedScene(string sceneName)
    {
        if (!_preloadedScenes.ContainsKey(sceneName))
        {
            Debug.LogError($"无法切换到 '{sceneName}'，场景未预加载");
            return;
        }

        // 如果尝试切换到当前场景，直接返回
        if (_currentActiveScene == sceneName)
        {
            Debug.LogWarning($"场景 '{sceneName}' 已经是当前活动场景");
            return;
        }

        // 保存当前场景状态
        SaveCurrentSceneState();

        // 记录场景切换历史
        _sceneHistory.Push(_currentActiveScene);
        Debug.Log($"记录历史: {_currentActiveScene} -> {sceneName}");

        // 获取当前场景和目标场景
        Scene currentScene = SceneManager.GetSceneByName(_currentActiveScene);
        Scene targetScene = _preloadedScenes[sceneName];

        // 隐藏当前场景（跳过全局对象）
        SetSceneObjectsActive(currentScene, false);

        // 显示目标场景（跳过全局对象）
        SetSceneObjectsActive(targetScene, true);

        // 恢复目标场景的状态（关键修复：在显示后恢复状态）
        RestoreSceneState(sceneName);

        // 激活目标场景
        SceneManager.SetActiveScene(targetScene);

        // 记录切换前的场景名
        string previousScene = _currentActiveScene;
        _currentActiveScene = sceneName;

        // 触发场景切换事件
        TriggerTransitionEvent(previousScene, sceneName);

        Debug.Log($"切换到场景: {sceneName}");
    }

    /// <summary>
    /// 直接切换到指定场景（无需预加载检查）
    /// </summary>
    /// <param name="sceneName">要切换到的场景名称</param>
    public void SwitchToSceneDirectly(string sceneName)
    {
        // 如果尝试切换到当前场景，直接返回
        if (_currentActiveScene == sceneName)
        {
            Debug.LogWarning($"场景 '{sceneName}' 已经是当前活动场景");
            return;
        }

        // 检查场景是否已加载
        Scene targetScene = SceneManager.GetSceneByName(sceneName);
        if (!targetScene.IsValid() || !targetScene.isLoaded)
        {
            Debug.LogError($"无法切换到 '{sceneName}'，场景未加载");
            return;
        }

        // 保存当前场景状态
        SaveCurrentSceneState();

        // 记录场景切换历史
        _sceneHistory.Push(_currentActiveScene);
        Debug.Log($"记录历史: {_currentActiveScene} -> {sceneName}");

        // 获取当前场景
        Scene currentScene = SceneManager.GetSceneByName(_currentActiveScene);

        // 隐藏当前场景（跳过全局对象）
        SetSceneObjectsActive(currentScene, false);

        // 显示目标场景（跳过全局对象）
        SetSceneObjectsActive(targetScene, true);

        // 恢复目标场景的状态（关键修复：在显示后恢复状态）
        RestoreSceneState(sceneName);

        // 激活目标场景
        SceneManager.SetActiveScene(targetScene);

        // 记录切换前的场景名
        string previousScene = _currentActiveScene;
        _currentActiveScene = sceneName;

        // 触发场景切换事件
        TriggerTransitionEvent(previousScene, sceneName);

        Debug.Log($"直接切换到场景: {sceneName}");
    }

    /// <summary>
    /// 返回到上一个场景
    /// </summary>
    public void ReturnToPreviousScene()
    {
        if (_sceneHistory.Count <= 1)
        {
            Debug.LogWarning("没有可返回的上一个场景");
            return;
        }

        // 保存当前场景状态
        SaveCurrentSceneState();

        // 获取上一个场景名称
        string previousScene = _sceneHistory.Pop();
        Debug.Log($"从 {_currentActiveScene} 返回至 {previousScene}");

        // 获取当前场景和上一个场景
        Scene currentScene = SceneManager.GetSceneByName(_currentActiveScene);
        Scene previousSceneObj = SceneManager.GetSceneByName(previousScene);

        // 如果上一个场景没有被加载，尝试从预加载中获取
        if (!previousSceneObj.IsValid() && _preloadedScenes.ContainsKey(previousScene))
        {
            previousSceneObj = _preloadedScenes[previousScene];
        }

        // 如果上一个场景仍然无效，重新加载它
        if (!previousSceneObj.IsValid())
        {
            Debug.LogWarning($"场景 '{previousScene}' 未被预加载，重新加载");
            SceneManager.LoadScene(previousScene, LoadSceneMode.Single);
            _currentActiveScene = previousScene;
            return;
        }

        // 隐藏当前场景（跳过全局对象）
        SetSceneObjectsActive(currentScene, false);

        // 显示上一个场景（跳过全局对象）
        SetSceneObjectsActive(previousSceneObj, true);

        // 恢复上一个场景的状态（关键修复：在显示后恢复状态）
        RestoreSceneState(previousScene);

        // 激活上一个场景
        SceneManager.SetActiveScene(previousSceneObj);

        // 记录切换前的场景名
        string currentBeforeReturn = _currentActiveScene;
        _currentActiveScene = previousScene;

        // 触发场景切换事件（返回操作视为反向切换）
        TriggerTransitionEvent(currentBeforeReturn, previousScene);

        Debug.Log($"已返回至场景: {previousScene}");
    }

    /// <summary>
    /// 隐藏所有场景（除当前场景外）
    /// </summary>
    public void HideAllScenesExceptCurrent()
    {
        foreach (var kvp in _preloadedScenes)
        {
            string sceneName = kvp.Key;
            Scene scene = kvp.Value;

            // 跳过当前场景
            if (sceneName == _currentActiveScene) continue;

            // 隐藏场景（跳过全局对象）
            SetSceneObjectsActive(scene, false);
            Debug.Log($"隐藏场景: {sceneName}");
        }
    }

    /// <summary>
    /// 隐藏指定场景
    /// </summary>
    /// <param name="sceneName">要隐藏的场景名称</param>
    public void HideScene(string sceneName)
    {
        if (_preloadedScenes.ContainsKey(sceneName))
        {
            Scene scene = _preloadedScenes[sceneName];
            SetSceneObjectsActive(scene, false);
            Debug.Log($"隐藏场景: {sceneName}");
        }
        else
        {
            Debug.LogWarning($"无法隐藏场景 '{sceneName}'，场景未预加载");
        }
    }

    /// <summary>
    /// 显示指定场景（但不激活）
    /// </summary>
    /// <param name="sceneName">要显示的场景名称</param>
    public void ShowScene(string sceneName)
    {
        if (_preloadedScenes.ContainsKey(sceneName))
        {
            Scene scene = _preloadedScenes[sceneName];
            SetSceneObjectsActive(scene, true);
            Debug.Log($"显示场景: {sceneName}");
        }
        else
        {
            Debug.LogWarning($"无法显示场景 '{sceneName}'，场景未预加载");
        }
    }

    #endregion

    #region Private Methods

    // 保留Player和Canvas对象
    private void PreservePlayerAndCanvas()
    {
        PreserveGlobalObject("/Player");
        PreserveGlobalObject("/Canvas");
        PreserveGlobalObject("/Audio");
        PreserveGlobalObject("/CloneCamera");
        PreserveGlobalObject("/HideCabinet");
        PreserveGlobalObject("/PreviewProp");
        PreserveGlobalObject("/PreviewCamera");
        PreserveGlobalObject("/Effect");
        PreserveGlobalObject("/RedLight");
        PreserveGlobalObject("/DropPropList");

    }

    // 保留全局对象
    private void PreserveGlobalObject(string path)
    {
        GameObject obj = GameObject.Find(path);
        if (obj != null)
        {
            DontDestroyOnLoad(obj);
            _globalObjects.Add(obj);
            Debug.Log($"已保留全局对象: {path}");
        }
        else
        {
            Debug.LogWarning($"未找到全局对象: {path}");
        }
    }

    // 协程：加载场景
    private IEnumerator LoadSceneCoroutine(string sceneName, Action onComplete)
    {
        // 检查场景是否已经加载
        if (SceneManager.GetSceneByName(sceneName).isLoaded)
        {
            Debug.LogWarning($"场景 '{sceneName}' 已经加载过");
            _loadingSceneName = null;
            onComplete?.Invoke();
            yield break;
        }

        // 异步加载场景
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
        asyncLoad.allowSceneActivation = false;

        // 等待加载完成
        while (!asyncLoad.isDone)
        {
            // 当加载进度接近完成时（Unity会在90%暂停）
            if (asyncLoad.progress >= 0.9f)
            {
                asyncLoad.allowSceneActivation = true;
            }
            yield return null;
        }

        // 获取加载的场景
        Scene loadedScene = SceneManager.GetSceneByName(sceneName);

        if (!loadedScene.IsValid())
        {
            Debug.LogError($"场景 '{sceneName}' 加载失败");
            _loadingSceneName = null;
            yield break;
        }

        // 删除新场景中的冗余全局对象
        RemoveRedundantGlobalObjects(loadedScene);

        // 添加到预加载字典
        _preloadedScenes.Add(sceneName, loadedScene);

        // 保存初始状态（关键修复：在禁用之前保存状态）
        SaveSceneState(loadedScene);

        // 初始禁用所有游戏对象（跳过全局对象）
        SetSceneObjectsActive(loadedScene, false);

        Debug.Log($"场景 '{sceneName}' 预加载完成，已禁用非全局对象");

        _loadingSceneName = null;
        onComplete?.Invoke();
    }

    // 设置场景中所有对象的激活状态（跳过全局对象）
    private void SetSceneObjectsActive(Scene scene, bool active)
    {
        if (!scene.IsValid()) return;

        GameObject[] rootObjects = scene.GetRootGameObjects();
        foreach (GameObject obj in rootObjects)
        {
            // 跳过全局对象
            if (IsGlobalObject(obj))
            {
                // 全局对象始终保持激活状态
                if (active) obj.SetActive(true);
                continue;
            }

            obj.SetActive(active);
        }

        Debug.Log($"场景 '{scene.name}' 非全局对象已{(active ? "启用" : "禁用")}");
    }

    // 检查对象是否为全局对象
    private bool IsGlobalObject(GameObject obj)
    {
        return _globalObjects.Contains(obj);
    }

    // 删除冗余的全局对象
    private void RemoveRedundantGlobalObjects(Scene scene)
    {
        if (!scene.IsValid()) return;

        GameObject[] rootObjects = scene.GetRootGameObjects();
        List<GameObject> toDestroy = new List<GameObject>();

        foreach (GameObject obj in rootObjects)
        {
            // 检查是否与保留的全局对象同名且同类型
            foreach (var globalObj in _globalObjects)
            {
                if (obj.name == globalObj.name && obj.GetType() == globalObj.GetType())
                {
                    toDestroy.Add(obj);
                    break;
                }
            }
        }

        // 删除对象
        foreach (GameObject obj in toDestroy)
        {
            Debug.Log($"销毁场景 '{scene.name}' 中的冗余对象: {obj.name}");
            Destroy(obj);
        }
    }

    // 保存场景状态
    private void SaveSceneState(Scene scene)
    {
        if (!scene.IsValid()) return;

        List<GameObjectState> states = new List<GameObjectState>();
        GameObject[] rootObjects = scene.GetRootGameObjects();

        foreach (GameObject obj in rootObjects)
        {
            // 跳过全局对象
            if (IsGlobalObject(obj)) continue;

            states.Add(new GameObjectState(obj));
        }

        _sceneStates[scene.name] = states;
        Debug.Log($"已保存场景 '{scene.name}' 的状态（排除全局对象）");
    }

    // 保存当前场景状态
    private void SaveCurrentSceneState()
    {
        if (string.IsNullOrEmpty(_currentActiveScene)) return;

        Scene scene = SceneManager.GetSceneByName(_currentActiveScene);
        if (!scene.IsValid()) return;

        SaveSceneState(scene);
    }

    // 还原场景状态（关键修复：恢复激活状态）
    private void RestoreSceneState(string sceneName)
    {
        if (!_sceneStates.ContainsKey(sceneName)) return;

        Scene scene = SceneManager.GetSceneByName(sceneName);
        if (!scene.IsValid()) return;

        List<GameObjectState> states = _sceneStates[sceneName];
        GameObject[] rootObjects = scene.GetRootGameObjects();

        for (int i = 0; i < rootObjects.Length; i++)
        {
            // 跳过全局对象
            if (IsGlobalObject(rootObjects[i])) continue;

            if (i < states.Count)
            {
                // 关键修复：只恢复位置、旋转和缩放，不恢复激活状态
                states[i].ApplyTransform(rootObjects[i]);
            }
        }

        Debug.Log($"已恢复场景 '{sceneName}' 的位置、旋转和缩放（排除全局对象）");
    }

    #endregion

    #region Helper Class

    // 游戏对象状态辅助类（关键修复：分离变换和激活状态）
    [System.Serializable]
    private class GameObjectState
    {
        public Vector3 Position;
        public Quaternion Rotation;
        public Vector3 Scale;
        public bool ActiveSelf;

        public GameObjectState(GameObject obj)
        {
            Position = obj.transform.position;
            Rotation = obj.transform.rotation;
            Scale = obj.transform.localScale;
            ActiveSelf = obj.activeSelf;
        }

        // 应用变换（位置、旋转、缩放）
        public void ApplyTransform(GameObject obj)
        {
            obj.transform.position = Position;
            obj.transform.rotation = Rotation;
            obj.transform.localScale = Scale;
        }

        // 应用完整状态（包括激活状态）
        public void ApplyFullState(GameObject obj)
        {
            ApplyTransform(obj);
            obj.SetActive(ActiveSelf);
        }
    }

    #endregion
}