/*************************************************************************************
 * 文 件 名:   AudioManager.cs
 * 描    述:   环境音管理器 - 全2D环境音支持 + 修复无声问题
 * 版    本：  V5.0
 * 创 建 者：  16676
 * 创建时间：  2025/6/22
 * 修改时间：  2025/6/24 更新日志：
 *             - 强制所有环境音为2D播放
 *             - 添加音源健康检查
 *             - 强化调试日志
 *             - 添加音频安全播放机制
 *             - 优化初始化流程
*************************************************************************************/

using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class AudioManager : MonoBehaviour
{
    #region Singleton Implementation
    private static AudioManager _instance;

    public static AudioManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindAnyObjectByType<AudioManager>();

                if (_instance == null)
                {
                    GameObject singleton = new GameObject("AudioManager");
                    _instance = singleton.AddComponent<AudioManager>();
                    DontDestroyOnLoad(singleton);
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

        InitializeAudioSystem();
    }
    #endregion

    #region Inspector Fields
    [Header("环境音设置")]
    [Tooltip("室外环境音源组件")]
    [SerializeField] private AudioSource _ambientOutside;

    [Tooltip("室内环境音源组件")]
    [SerializeField] private AudioSource _ambientInside;

    [Tooltip("环境音淡入淡出时间（秒）")]
    [SerializeField] private float _ambientFadeDuration = 1.5f;

    [Header("音量设置")]
    [Tooltip("环境音基础音量")]
    [Range(0f, 1f)]
    [SerializeField] private float _ambientBaseVolume = 0.7f;

    [Header("调试选项")]
    [Tooltip("启用详细调试日志")]
    [SerializeField] private bool _enableDebugLogs = true;
    #endregion

    #region Private Fields
    private Coroutine _activeAmbientFade;    // 当前活跃的环境音协程
    private bool _isInitialized;             // 初始化标志
    private bool _isSwitching;               // 切换状态标志
    private float _currentVolume = 1.0f;     // 当前音量值
    private Dictionary<string, AudioSource> _audioSources; // 音源字典
    #endregion

    #region Initialization & Optimization
    /// <summary>
    /// 初始化音频系统
    /// </summary>
    private void InitializeAudioSystem()
    {
        // 创建音源字典
        _audioSources = new Dictionary<string, AudioSource>();

        // 确保所有音源存在
        CreateOrGetAudioSource(ref _ambientOutside, "Ambient_Outside");
        CreateOrGetAudioSource(ref _ambientInside, "Ambient_Inside");

        // 配置环境音源
        ConfigureAmbientSource(_ambientOutside);
        ConfigureAmbientSource(_ambientInside);

        // 设置初始音量
        _currentVolume = _ambientBaseVolume;
        ApplyVolumeToSources();

        // 预热音频资源
        PreloadAudioResources();

        // 初始状态：室外环境音
        SafePlay(_ambientOutside);
        _ambientOutside.volume = _currentVolume;
        _ambientInside.volume = 0f;

        Log("音频系统初始化完成");
        _isInitialized = true;
    }

    /// <summary>
    /// 创建或获取音频源
    /// </summary>
    private void CreateOrGetAudioSource(ref AudioSource source, string name)
    {
        if (source != null)
        {
            _audioSources[name] = source;
            return;
        }

        // 尝试在场景中查找
        GameObject existingSource = GameObject.Find(name);
        if (existingSource != null)
        {
            source = existingSource.GetComponent<AudioSource>();
            if (source != null)
            {
                _audioSources[name] = source;
                return;
            }
        }

        // 创建新音源
        GameObject audioObj = new GameObject(name);
        audioObj.transform.SetParent(transform);
        source = audioObj.AddComponent<AudioSource>();
        _audioSources[name] = source;

        Log($"创建新音源: {name}");
    }

    /// <summary>
    /// 配置环境音源参数（强制2D）
    /// </summary>
    private void ConfigureAmbientSource(AudioSource source)
    {
        if (source == null)
        {
            LogError("尝试配置空音源!");
            return;
        }

        // 强制2D设置
        source.spatialBlend = 0f; // 确保2D播放
        source.dopplerLevel = 0f; // 禁用多普勒效应
        source.spread = 0f;       // 全向传播

        // 基础配置
        source.playOnAwake = false;
        source.loop = true;
        source.volume = 0f;

        // 性能优化设置
        source.bypassEffects = true;
        source.bypassListenerEffects = true;
        source.bypassReverbZones = true;
        source.ignoreListenerPause = true;
        source.ignoreListenerVolume = true;

        Log($"配置音源: {source.gameObject.name} (2D)");
    }

    /// <summary>
    /// 预加载音频资源
    /// </summary>
    private void PreloadAudioResources()
    {
        PreloadClip(_ambientOutside.clip, "室外环境音");
        PreloadClip(_ambientInside.clip, "室内环境音");
    }

    /// <summary>
    /// 预加载单个音频片段
    /// </summary>
    private void PreloadClip(AudioClip clip, string name = "未知音频")
    {
        if (clip == null)
        {
            LogError($"未分配音频片段: {name}");
            return;
        }

        if (clip.loadState == AudioDataLoadState.Unloaded)
        {
            clip.LoadAudioData();
            Log($"预加载音频: {name}");
        }
    }

    /// <summary>
    /// 应用当前音量到所有音源
    /// </summary>
    private void ApplyVolumeToSources()
    {
        foreach (var source in _audioSources.Values)
        {
            if (source.isPlaying)
            {
                source.volume = source.volume > 0 ? _currentVolume : 0;
            }
        }
    }

    /// <summary>
    /// 安全播放音频（带错误处理）
    /// </summary>
    private void SafePlay(AudioSource source)
    {
        if (source == null)
        {
            LogError("尝试播放空音源!");
            return;
        }

        if (source.clip == null)
        {
            LogError($"音源 {source.gameObject.name} 没有分配音频片段!");
            return;
        }

        if (!source.isPlaying)
        {
            source.Play();
            Log($"播放音源: {source.gameObject.name}");
        }
    }
    #endregion

    #region Public Methods - Environment Control
    /// <summary>
    /// 获取当前活跃的环境音类型
    /// </summary>
    public string GetActiveAmbience()
    {
        if (_ambientOutside.volume > 0.1f) return "Outside";
        if (_ambientInside.volume > 0.1f) return "Inside";
        return "None";
    }

    /// <summary>
    /// 设置环境音基础音量（立即生效）
    /// </summary>
    public void SetAmbientVolume(float volume)
    {
        // 更新当前音量值
        _currentVolume = Mathf.Clamp01(volume);

        // 立即应用到所有活跃音源
        ApplyVolumeToSources();

        Log($"[音量设置] 当前音量: {_currentVolume}");
    }

    /// <summary>
    /// 获取当前环境音量
    /// </summary>
    public float GetAmbientVolume()
    {
        return _currentVolume;
    }

    /// <summary>
    /// 暂停所有环境音
    /// </summary>
    public void PauseAllAmbience()
    {
        foreach (var source in _audioSources.Values)
        {
            if (source != null && source.isPlaying)
            {
                source.Pause();
            }
        }
    }

    /// <summary>
    /// 恢复所有环境音
    /// </summary>
    public void ResumeAllAmbience()
    {
        foreach (var source in _audioSources.Values)
        {
            if (source != null && !source.isPlaying)
            {
                source.UnPause();
            }
        }
    }

    /// <summary>
    /// 停止所有环境音
    /// </summary>
    public void StopAllAmbience()
    {
        foreach (var source in _audioSources.Values)
        {
            if (source != null)
            {
                source.Stop();
                source.volume = 0f;
            }
        }
    }

    /// <summary>
    /// 检查音源健康状况
    /// </summary>
    public void CheckAudioHealth()
    {
        Log("===== 音源健康检查开始 =====");

        // 检查AudioListener
        AudioListener listener = FindAnyObjectByType<AudioListener>();
        if (listener == null)
        {
            LogError("场景中没有AudioListener!");
        }
        else
        {
            Log($"找到AudioListener: {listener.gameObject.name}");
        }

        // 检查所有音源
        foreach (var kvp in _audioSources)
        {
            string name = kvp.Key;
            AudioSource source = kvp.Value;

            if (source == null)
            {
                LogError($"音源 {name} 为空!");
                continue;
            }

            string status = $"音源: {name}, 状态: ";
            status += source.isPlaying ? "播放中" : "未播放";
            status += $", 音量: {source.volume}";
            status += $", 片段: {(source.clip != null ? source.clip.name : "无")}";
            status += $", 2D模式: {source.spatialBlend == 0}";

            Log(status);
        }

        Log("===== 音源健康检查结束 =====");
    }
    #endregion

    #region Optimized Ambience Switching
    /// <summary>
    /// 切换到室外环境音
    /// </summary>
    public void SwitchToOutsideAmbience()
    {
        if (!_isInitialized)
        {
            LogError("音频系统未初始化!");
            return;
        }

        if (_isSwitching)
        {
            LogWarning("正在切换环境音，请稍候...");
            return;
        }

        Log("切换到室外环境音...");
        StartCoroutine(OptimizedAmbienceSwitch(
            _ambientInside,
            _ambientOutside,
            _ambientFadeDuration
        ));
    }

    /// <summary>
    /// 切换到室内环境音
    /// </summary>
    public void SwitchToInsideAmbience()
    {
        if (!_isInitialized)
        {
            LogError("音频系统未初始化!");
            return;
        }

        if (_isSwitching)
        {
            LogWarning("正在切换环境音，请稍候...");
            return;
        }

        Log("切换到室内环境音...");
        StartCoroutine(OptimizedAmbienceSwitch(
            _ambientOutside,
            _ambientInside,
            _ambientFadeDuration
        ));
    }

    /// <summary>
    /// 优化版环境音切换协程
    /// </summary>
    private IEnumerator OptimizedAmbienceSwitch(AudioSource fadeOut, AudioSource fadeIn, float duration)
    {
        _isSwitching = true;

        Log($"开始切换: {fadeOut.gameObject.name} -> {fadeIn.gameObject.name}");

        // 确保音源准备好
        if (fadeIn.clip != null)
        {
            if (fadeIn.clip.loadState != AudioDataLoadState.Loaded)
            {
                Log($"等待音频加载: {fadeIn.clip.name}");
                yield return WaitForAudioReady(fadeIn.clip);
            }

            // 安全启动音源
            SafePlay(fadeIn);
        }
        else
        {
            LogError($"音源 {fadeIn.gameObject.name} 没有音频片段!");
        }

        float timer = 0f;
        float startVolumeOut = fadeOut.volume;
        float startVolumeIn = fadeIn.volume;

        // 初始化淡入音源
        fadeIn.volume = 0f;

        // 使用固定时间步长更新
        while (timer < duration)
        {
            timer += Time.deltaTime;
            float progress = Mathf.Clamp01(timer / duration);

            // 更新音量
            fadeOut.volume = Mathf.Lerp(startVolumeOut, 0f, progress);
            fadeIn.volume = Mathf.Lerp(0f, _currentVolume, progress);

            Log($"切换进度: {progress * 100}%, 室外: {fadeOut.volume}, 室内: {fadeIn.volume}");

            yield return null;
        }

        // 清理
        if (fadeOut.isPlaying)
        {
            fadeOut.Stop();
            Log($"停止音源: {fadeOut.gameObject.name}");
        }

        fadeIn.volume = _currentVolume;

        Log($"切换完成! 当前环境音: {fadeIn.gameObject.name}");
        _isSwitching = false;
    }

    /// <summary>
    /// 等待音频资源准备好
    /// </summary>
    private IEnumerator WaitForAudioReady(AudioClip clip)
    {
        if (clip == null) yield break;

        Log($"开始加载音频: {clip.name}");

        // 检查加载状态
        if (clip.loadState != AudioDataLoadState.Loaded &&
            clip.loadState != AudioDataLoadState.Loading)
        {
            clip.LoadAudioData();
        }

        // 异步等待加载完成
        while (clip.loadState != AudioDataLoadState.Loaded &&
               clip.loadState != AudioDataLoadState.Failed)
        {
            yield return null;
        }

        if (clip.loadState == AudioDataLoadState.Loaded)
        {
            Log($"音频加载完成: {clip.name}");
        }
        else
        {
            LogError($"音频加载失败: {clip.name}");
        }
    }
    #endregion

    #region Debug Utilities
    /// <summary>
    /// 调试日志
    /// </summary>
    private void Log(string message)
    {
        if (_enableDebugLogs) Debug.Log($"[AudioManager] {message}");
    }

    /// <summary>
    /// 调试错误
    /// </summary>
    private void LogError(string message)
    {
        Debug.LogError($"[AudioManager] {message}");
    }

    /// <summary>
    /// 调试警告
    /// </summary>
    private void LogWarning(string message)
    {
        Debug.LogWarning($"[AudioManager] {message}");
    }

    /// <summary>
    /// 强制播放室内环境音（调试用）
    /// </summary>
    public void DebugPlayInsideAmbience()
    {
        if (_ambientInside == null)
        {
            LogError("室内环境音源未分配!");
            return;
        }

        Log("强制播放室内环境音...");

        // 重置状态
        StopAllAmbience();

        // 播放室内音
        SafePlay(_ambientInside);
        _ambientInside.volume = _currentVolume;

        // 健康检查
        CheckAudioHealth();
    }

    /// <summary>
    /// 强制播放室外环境音（调试用）
    /// </summary>
    public void DebugPlayOutsideAmbience()
    {
        if (_ambientOutside == null)
        {
            LogError("室外环境音源未分配!");
            return;
        }

        Log("强制播放室外环境音...");

        // 重置状态
        StopAllAmbience();

        // 播放室外音
        SafePlay(_ambientOutside);
        _ambientOutside.volume = _currentVolume;

        // 健康检查
        CheckAudioHealth();
    }
    #endregion
}