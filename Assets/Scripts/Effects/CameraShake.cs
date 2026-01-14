using UnityEngine;

public class CameraShake : MonoBehaviour
{
    [Header("震动参数")]
    [Tooltip("地震强度")]
    public float shakeIntensity = 0.1f;

    [Tooltip("地震频率")]
    public float shakeFrequency = 25f;

    [Tooltip("地震衰减速度")]
    public float shakeDecay = 0.5f;

    [Tooltip("是否启用旋转震动")]
    public bool enableRotationShake = true;

    [Tooltip("旋转震动强度")]
    public float rotationIntensity = 1f;

    // 私有变量
    private Camera _targetCamera;
    private Vector3 _originalPosition;
    private Quaternion _originalRotation;
    private float _currentShakeIntensity;
    private float _shakeTimer;
    private bool _isShaking = false;

    // 新增：偏移量追踪
    private Vector3 _currentOffset = Vector3.zero;
    private Vector3 _currentRotationOffset = Vector3.zero;

    void Update()
    {
        if (!_isShaking || _targetCamera == null) return;

        // 更新地震计时器
        _shakeTimer += Time.deltaTime * shakeFrequency;

        // 计算当前地震强度
        _currentShakeIntensity = Mathf.Lerp(_currentShakeIntensity, 0f, shakeDecay * Time.deltaTime);

        // 如果地震强度很小，停止地震
        if (_currentShakeIntensity < 0.01f)
        {
            StopShake();
            return;
        }

        // 应用位置震动
        Vector3 newRandomOffset = Random.insideUnitSphere * _currentShakeIntensity;

        // 计算偏移量的变化
        Vector3 offsetDelta = newRandomOffset - _currentOffset;

        // 应用偏移变化到相机位置
        _targetCamera.transform.position += offsetDelta;
        _currentOffset = newRandomOffset;

        // 应用旋转震动
        if (enableRotationShake)
        {
            Vector3 newRandomRotation = new Vector3(
                Mathf.PerlinNoise(_shakeTimer, 0) * 2 - 1,
                Mathf.PerlinNoise(0, _shakeTimer) * 2 - 1,
                Mathf.PerlinNoise(_shakeTimer, _shakeTimer) * 2 - 1
            ) * rotationIntensity * _currentShakeIntensity;

            // 计算旋转偏移的变化
            Vector3 rotationDelta = newRandomRotation - _currentRotationOffset;

            // 应用旋转变化
            _targetCamera.transform.rotation *= Quaternion.Euler(rotationDelta);
            _currentRotationOffset = newRandomRotation;
        }
    }

    /// <summary>
    /// 开始地震效果
    /// </summary>
    /// <param name="camera">目标摄像机</param>
    /// <param name="intensity">地震强度（可选）</param>
    public void StartShake(Camera camera, float intensity = -1f)
    {
        if (camera == null)
        {
            Debug.LogWarning("无法开始地震：摄像机参数为空");
            return;
        }

        _targetCamera = camera;
        _originalPosition = camera.transform.position;
        _originalRotation = camera.transform.rotation;

        // 重置偏移量
        _currentOffset = Vector3.zero;
        _currentRotationOffset = Vector3.zero;

        // 设置地震强度
        _currentShakeIntensity = intensity > 0 ? intensity : shakeIntensity;

        _isShaking = true;
        _shakeTimer = Random.Range(0f, 100f); // 随机起始点使每次地震不同
    }

    /// <summary>
    /// 停止地震效果
    /// </summary>
    /// <param name="immediate">是否立即停止（无衰减）</param>
    public void StopShake(bool immediate = false)
    {
        if (!_isShaking) return;

        if (immediate && _targetCamera != null)
        {
            // 立即重置位置和旋转
            _targetCamera.transform.position = _originalPosition;
            _targetCamera.transform.rotation = _originalRotation;
        }

        _isShaking = false;
        _currentShakeIntensity = 0f;

        // 重置偏移量
        _currentOffset = Vector3.zero;
        _currentRotationOffset = Vector3.zero;
    }

    /// <summary>
    /// 触发测试地震（编辑器中使用）
    /// </summary>
    [ContextMenu("测试地震")]
    private void TestShake()
    {
        if (Camera.main != null)
        {
            StartShake(Camera.main);
        }
    }
}