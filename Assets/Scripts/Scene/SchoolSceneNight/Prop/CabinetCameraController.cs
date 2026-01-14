using UnityEngine;
using DG.Tweening;

public class CabinetCameraController : MonoBehaviour
{
    [Header("Camera Settings")]
    public Camera playerCamera;
    public Transform lockerViewPoint;
    public Transform CloneCamera;

    [Header("Animation Settings")]
    [Tooltip("进入柜子的动画时长")]
    public float enterDuration = 1.5f;
    [Tooltip("退出柜子的动画时长")]
    public float exitDuration = 1.0f;
    [Tooltip("移动缓动类型")]
    public Ease moveEase = Ease.OutCubic;
    [Tooltip("进入柜子后视野变化值")]
    public float fovChange = -10f;

    // 内部状态
    private GameObject cameraClone;
    private Camera clonedCamera;
    private Sequence animationSequence;
    private bool isInCabinet = false;

    // 原始状态（用于退出时恢复）
    private Vector3 originalPosition;
    private Quaternion originalRotation;
    private float originalFOV;

    /// <summary>
    /// 进入柜子动画
    /// </summary>
    public void EnterCabinet()
    {
        if (playerCamera == null || lockerViewPoint == null)
        {
            Debug.LogError("CabinetCameraController: 缺少必要的引用！请在Inspector中分配playerCamera和lockerViewPoint。");
            return;
        }

        if (isInCabinet)
        {
            Debug.LogWarning("玩家已在柜子中");
            return;
        }

        // 保存原始状态
        originalPosition = playerCamera.transform.position;
        originalRotation = playerCamera.transform.rotation;
        originalFOV = playerCamera.fieldOfView;

        // 创建相机克隆
        CreateCameraClone();

        // 计算目标旋转（背对柜门）
        Quaternion targetRotation = CalculateBackRotation();

        // 创建动画序列
        animationSequence = DOTween.Sequence();

        // 1. 位置移动
        animationSequence.Append(
            clonedCamera.transform.DOMove(lockerViewPoint.position, enterDuration)
                .SetEase(moveEase)
        );

        // 2. 旋转动画
        animationSequence.Join(
            clonedCamera.transform.DORotateQuaternion(targetRotation, enterDuration)
        );

        // 3. 视野变化（可选）
        if (Mathf.Abs(fovChange) > 0.1f)
        {
            animationSequence.Join(
                clonedCamera.DOFieldOfView(originalFOV + fovChange, enterDuration)
            );
        }

        // 动画完成回调
        animationSequence.OnComplete(() => {
            isInCabinet = true;
            Debug.Log("进入柜子完成");
        });

        animationSequence.Play();
    }

    /// <summary>
    /// 计算背对柜门的旋转
    /// </summary>
    private Quaternion CalculateBackRotation()
    {
        // 方法1：直接使用柜门方向的反方向
        Vector3 backDirection = -lockerViewPoint.forward;

        // 方法2：基于位置计算方向（更精确）
        // Vector3 toDoor = (lockerViewPoint.position - originalPosition).normalized;
        // Vector3 backDirection = -toDoor;

        return Quaternion.LookRotation(backDirection, Vector3.up);
    }

    /// <summary>
    /// 退出柜子动画
    /// </summary>
    public void ExitCabinet()
    {
        if (!isInCabinet || cameraClone == null)
        {
            Debug.LogWarning("退出柜子失败：玩家不在柜子中或克隆相机已销毁");
            return;
        }

        // 停止所有动画
        if (animationSequence != null && animationSequence.IsActive())
        {
            animationSequence.Kill();
        }

        // 创建退出动画序列
        Sequence exitSequence = DOTween.Sequence();

        // 1. 位置移动（回到原始位置）
        exitSequence.Append(
            clonedCamera.transform.DOMove(originalPosition, exitDuration)
                .SetEase(Ease.InOutSine)
        );

        // 2. 旋转回原始方向
        exitSequence.Join(
            clonedCamera.transform.DORotateQuaternion(originalRotation, exitDuration)
        );

        // 3. 恢复原始视野
        if (Mathf.Abs(fovChange) > 0.1f)
        {
            exitSequence.Join(
                clonedCamera.DOFieldOfView(originalFOV, exitDuration)
            );
        }

        // 动画完成回调 - 确保正确切换和销毁
        exitSequence.OnComplete(() => {
            // 确保切换回主相机
            playerCamera.enabled = true;

            // 销毁临时摄像机
            DestroyCameraClone();

            isInCabinet = false;
            Debug.Log("退出柜子完成");
        });

        exitSequence.Play();
    }

    /// <summary>
    /// 创建相机克隆并切换
    /// </summary>
    private void CreateCameraClone()
    {
        // 创建克隆对象
        cameraClone = new GameObject(playerCamera.name + "_CabinetClone");
        cameraClone.transform.SetParent(CloneCamera);
        // 复制位置和旋转
        cameraClone.transform.SetPositionAndRotation(
            playerCamera.transform.position,
            playerCamera.transform.rotation
        );

        // 添加相机组件
        clonedCamera = cameraClone.AddComponent<Camera>();

        // 复制相机属性
        CopyCameraProperties(playerCamera, clonedCamera);

        // 设置相机渲染
        clonedCamera.cullingMask = ~(1 << 7);

        // 切换相机
        playerCamera.enabled = false;
        clonedCamera.enabled = true;
    }

    /// <summary>
    /// 销毁临时摄像机
    /// </summary>
    private void DestroyCameraClone()
    {
        if (cameraClone != null)
        {
            // 确保先禁用再销毁
            if (clonedCamera != null)
            {
                clonedCamera.enabled = false;
            }

            Destroy(cameraClone);
            cameraClone = null;
            clonedCamera = null;
        }
    }

    /// <summary>
    /// 复制摄像机属性
    /// </summary>
    private void CopyCameraProperties(Camera source, Camera target)
    {
        if (source == null || target == null) return;

        target.fieldOfView = source.fieldOfView;
        target.nearClipPlane = source.nearClipPlane;
        target.farClipPlane = source.farClipPlane;
        target.clearFlags = source.clearFlags;
        target.backgroundColor = source.backgroundColor;
        target.cullingMask = source.cullingMask;
        target.depth = source.depth - 1; // 确保克隆相机在原始相机之上
    }

    /// <summary>
    /// 强制退出柜子（用于特殊情况）
    /// </summary>
    public void ForceExit()
    {
        if (isInCabinet)
        {
            ExitCabinet();
        }
        else if (cameraClone != null)
        {
            // 直接切换回主相机并销毁克隆
            playerCamera.enabled = true;
            DestroyCameraClone();
        }
    }

    /// <summary>
    /// 清理资源
    /// </summary>
    private void OnDestroy()
    {
        ForceExit();

        if (animationSequence != null)
        {
            animationSequence.Kill();
        }
    }
}