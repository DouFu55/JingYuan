/*************************************************************************************
 *
 * 文 件 名:   PlayerController.cs
 * 描    述:   玩家控制器（改进的下蹲功能）
 * 版    本：  V1.2
 * 创 建 者：  16676
 * 创建时间：  2025/5/23 0:20
 * 修改时间：  2025/6/10        
*************************************************************************************/
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    CharacterController playerController; // 角色控制器组件
    Vector3 direction; // 移动方向向量

    [Tooltip("移速")]
    public float speed = 3f; // 玩家移动速度
    [Tooltip("跑步速度")]
    public float sprintSpeed = 6f; // 玩家跑步速度
    [Tooltip("重力")]
    public float gravity = 18f; // 重力大小
    [Tooltip("鼠标灵敏度")]
    public float mousespeed = 3f; // 鼠标控制灵敏度

    [Tooltip("Y轴最最小俯视角度")]
    public float minmouseY = -45f; // 摄像机垂直最小角度限制
    [Tooltip("Y轴最最大仰望角度")]
    public float maxmouseY = 45f; // 摄像机垂直最大角度限制

    float RotationY = 0f; // 摄像机垂直旋转角度
    float RotationX = 0f; // 玩家水平旋转角度

    public Transform agretctCamera; // 绑定的摄像机Transform

    // 脚步声相关变量
    [Header("脚步声设置")]
    [Tooltip("正常脚步声音频源")]
    public AudioSource footstepAudioSource;
    [Tooltip("跑步声音频源")]
    public AudioSource sprintAudioSource;
    [Tooltip("蹲行声音频源")]
    public AudioSource crouchAudioSource;
    [Tooltip("脚步声音频剪辑")]
    public AudioClip[] footstepClips;
    [Tooltip("跑步声音频剪辑")]
    public AudioClip[] sprintClips;
    [Tooltip("蹲行声音频剪辑")]
    public AudioClip[] crouchClips;
    [Tooltip("脚步声播放间隔")]
    public float footstepInterval = 0.5f;
    [Tooltip("跑步声播放间隔")]
    public float sprintInterval = 0.3f;
    [Tooltip("蹲行声播放间隔")]
    public float crouchInterval = 0.7f;
    [Tooltip("是否在移动时播放脚步声")]
    private bool isPlayingFootsteps = false;
    [Tooltip("上次播放脚步声的时间")]
    private float lastFootstepTime = 0f;
    [Tooltip("当前使用的步音频源")]
    private AudioSource currentAudioSource;
    [Tooltip("当前脚步声间隔")]
    private float currentInterval;

    // 跑步相关变量
    [Header("跑步设置")]
    [Tooltip("体力值")]
    public float stamina = 100f;
    [Tooltip("最大体力值")]
    public float maxStamina = 100f;
    [Tooltip("跑步时体力消耗速率")]
    public float staminaDrainRate = 15f;
    [Tooltip("体力恢复速率")]
    public float staminaRecoveryRate = 10f;
    [Tooltip("是否正在跑步")]
    private bool isSprinting = false;
    [Tooltip("是否可以跑步")]
    private bool canSprint = true;
    [Tooltip("体力恢复阈值")]
    public float staminaRecoveryThreshold = 20f;

    // 体力UI相关变量
    [Header("体力UI设置")]
    [Tooltip("体力值Slider组件")]
    public Slider staminaSlider;
    [Tooltip("体力值文本显示")]
    public Text staminaText;
    [Tooltip("体力变化动画速度")]
    public float staminaChangeSpeed = 2f;
    [Tooltip("体力条平滑更新")]
    private float targetStaminaValue;
    [Tooltip("体力条显示延迟")]
    public float staminaDisplayDelay = 0.5f; // 基础显示延迟
    [Tooltip("体力满后延迟隐藏时间")]
    public float staminaFullHideDelay = 5.0f; // 体力满后延迟5秒隐藏
    [Tooltip("上次显示体力条的时间")]
    private float lastStaminaDisplayTime = 0f;
    [Tooltip("体力条是否应该显示")]
    private bool shouldShowStamina = false;
    [Tooltip("体力是否刚刚满")]
    private bool wasStaminaFullLastFrame = false;
    [Tooltip("体力满的时间")]
    private float staminaFullTime = 0f;
    [Tooltip("是否处于体力满的延迟期")]
    private bool isInFullStaminaDelay = false;

    // 人物动画
    [Header("动画设置")]
    [Tooltip("动画组件")]
    public Animator animator;
    [Tooltip("行走动画参数名")]
    public string walkAnimParam = "IsWalking";
    [Tooltip("跑步动画参数名")]
    public string sprintAnimParam = "IsSprinting";
    [Tooltip("下蹲动画参数名")]
    public string crouchAnimParam = "IsCrouching";

    // 下蹲相关变量
    [Header("下蹲设置")]
    [Tooltip("是否可以下蹲")]
    public bool canCrouch = true;
    [Tooltip("是否正在下蹲")]
    private bool isCrouching = false;
    [Tooltip("下蹲时的移动速度")]
    public float crouchSpeed = 1.5f;
    [Tooltip("下蹲按键")]
    public KeyCode crouchKey = KeyCode.C;
    [Tooltip("下蹲时是否隐藏角色")]
    public bool hideWhenCrouching = true;
    [Tooltip("角色渲染器组件")]
    public Renderer[] playerRenderers;
    [Tooltip("下蹲时的体力消耗速率(比跑步慢)")]
    public float crouchStaminaDrainRate = 5f;
    [Tooltip("下蹲时移动是否消耗体力")]
    public bool crouchConsumesStamina = true;

    // 摄像机高度调整（下蹲时）
    [Header("摄像机设置")]
    [Tooltip("下蹲时摄像机降低的高度")]
    public float crouchCameraHeight = 0.5f;
    private Vector3 originalCameraPosition;

    // 初始化方法
    void Start()
    {
        // 获取CharacterController组件用于控制玩家移动
        playerController = this.GetComponent<CharacterController>();

        // 确保脚步声音频源已赋值
        if (footstepAudioSource == null)
        {
            footstepAudioSource = gameObject.AddComponent<AudioSource>();
            footstepAudioSource.playOnAwake = false;
        }

        // 确保跑步声音频源已赋值
        if (sprintAudioSource == null)
        {
            sprintAudioSource = gameObject.AddComponent<AudioSource>();
            sprintAudioSource.playOnAwake = false;
        }

        // 确保蹲行声音频源已赋值
        if (crouchAudioSource == null)
        {
            crouchAudioSource = gameObject.AddComponent<AudioSource>();
            crouchAudioSource.playOnAwake = false;
        }

        // 默认使用正常脚步声配置
        currentAudioSource = footstepAudioSource;
        currentInterval = footstepInterval;

        // 初始化体力UI - 默认隐藏
        if (staminaSlider != null)
        {
            staminaSlider.maxValue = maxStamina;
            staminaSlider.value = stamina;
            targetStaminaValue = stamina;
            HideStaminaUI();
        }

        UpdateStaminaText();

        // 初始化体力状态跟踪
        wasStaminaFullLastFrame = stamina >= maxStamina;
        isInFullStaminaDelay = false;

        // 初始化动画状态
        animator.SetBool(walkAnimParam, false);
        animator.SetBool(sprintAnimParam, false);
        //animator.SetBool(crouchAnimParam, false);

        // 初始化角色渲染器（如果未赋值则自动获取）
        if (playerRenderers == null || playerRenderers.Length == 0)
        {
            playerRenderers = GetComponentsInChildren<Renderer>();
        }

        // 记录摄像机原始位置
        if (agretctCamera != null)
        {
            originalCameraPosition = agretctCamera.localPosition;
        }

        // 确保角色初始状态为站立
        SetCrouchState(false);
    }

    // 每帧更新方法
    void Update()
    {
        if (GameManager.Instance.GetGamePause())
            return;
        if (GameManager.Instance.PlayerPush)
            return;

        // 记录体力变化前的值
        float previousStamina = stamina;

        // 处理下蹲逻辑
        HandleCrouch();

        // 处理跑步逻辑
        HandleSprint();

        // 人物移动处理
        float _horizontal = Input.GetAxis("Horizontal"); // 获取水平输入
        float _vertical = Input.GetAxis("Vertical"); // 获取垂直输入

        // 当玩家在地面上时
        if (playerController.isGrounded)
        {
            // 根据输入设置水平移动方向
            direction = new Vector3(_horizontal, 0, _vertical);

            // 检测是否有移动输入并处理脚步声
            HandleFootsteps(_horizontal, _vertical);
        }
        else
        {
            // 在空中时停止播放脚步声
            if (isPlayingFootsteps)
            {
                isPlayingFootsteps = false;
                currentAudioSource.Stop();
            }
        }

        // 应用重力
        direction.y -= gravity * Time.deltaTime;

        // 使用当前速度（跑步、步行或蹲行）移动玩家角色
        float currentSpeed = GetCurrentSpeed();
        playerController.Move(playerController.transform.TransformDirection(direction * Time.deltaTime * currentSpeed));

        // 鼠标视角控制
        // 计算水平旋转角度（玩家转向）
        RotationX += agretctCamera.transform.localEulerAngles.y + Input.GetAxis("Mouse X") * mousespeed;

        // 计算垂直旋转角度（摄像机俯仰）
        RotationY -= Input.GetAxis("Mouse Y") * mousespeed;
        // 限制垂直旋转角度范围
        RotationY = Mathf.Clamp(RotationY, minmouseY, maxmouseY);

        // 设置玩家水平旋转
        this.transform.eulerAngles = new Vector3(0, RotationX, 0);

        // 设置摄像机垂直和水平旋转
        if (agretctCamera != null)
        {
            // 保持摄像机高度根据下蹲状态调整
            Vector3 targetLocalPosition = originalCameraPosition;
            if (isCrouching)
            {
                targetLocalPosition.y = originalCameraPosition.y - crouchCameraHeight;
            }

            // 平滑过渡摄像机高度
            agretctCamera.localPosition = Vector3.Lerp(
                agretctCamera.localPosition,
                targetLocalPosition,
                Time.deltaTime * 10f
            );

            // 设置摄像机旋转
            agretctCamera.localEulerAngles = new Vector3(RotationY, 0, 0);
        }

        // 更新体力UI显示状态
        UpdateStaminaVisibility(previousStamina);

        // 更新体力UI
        UpdateStaminaUI();

        // 更新体力满状态
        wasStaminaFullLastFrame = stamina >= maxStamina;
    }

    // 获取当前移动速度（考虑下蹲和跑步状态）
    private float GetCurrentSpeed()
    {
        if (isCrouching)
        {
            // 下蹲时的速度
            return crouchSpeed;
        }
        else if (isSprinting)
        {
            // 跑步速度
            return sprintSpeed;
        }
        else
        {
            // 步行速度
            return speed;
        }
    }

    // 处理跑步逻辑
    private void HandleSprint()
    {
        // 只有在站立时才能跑步
        if (isCrouching)
        {
            if (isSprinting)
            {
                isSprinting = false;
                animator.SetBool(sprintAnimParam, false);

                // 切换回蹲行脚步声配置
                SwitchFootstepConfigBasedOnCrouch();
            }
            return;
        }

        // 检测是否按下Shift键并且有足够的移动输入
        bool sprintKeyDown = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
        bool hasMovementInput = Mathf.Abs(Input.GetAxis("Horizontal")) > 0.1f || Mathf.Abs(Input.GetAxis("Vertical")) > 0.1f;

        // 记录之前的跑步状态
        bool wasSprinting = isSprinting;

        // 体力恢复逻辑
        if (!sprintKeyDown || !hasMovementInput || !canSprint)
        {
            // 恢复体力
            float newStamina = stamina + staminaRecoveryRate * Time.deltaTime;
            stamina = Mathf.Min(newStamina, maxStamina);

            // 当体力恢复到阈值以上时允许再次跑步
            if (stamina >= staminaRecoveryThreshold)
            {
                canSprint = true;
            }

            // 如果之前在跑步，停止跑步状态
            if (isSprinting)
            {
                isSprinting = false;
                animator.SetBool(sprintAnimParam, false);

                // 切换回正常脚步声配置
                if (wasSprinting && !isSprinting) // 仅在状态改变时切换
                {
                    SwitchFootstepConfigBasedOnCrouch();
                }
            }
        }
        else if (sprintKeyDown && hasMovementInput && canSprint)
        {
            // 消耗体力
            float newStamina = stamina - staminaDrainRate * Time.deltaTime;
            stamina = Mathf.Max(newStamina, 0f);

            // 如果体力耗尽，停止跑步并设置恢复阈值
            if (stamina <= 0f)
            {
                stamina = 0f;
                canSprint = false;
                isSprinting = false;
                animator.SetBool(sprintAnimParam, false);

                // 切换回正常脚步声配置
                if (wasSprinting && !isSprinting) // 仅在状态改变时切换
                {
                    SwitchFootstepConfigBasedOnCrouch();
                }
            }
            else
            {
                // 否则保持跑步状态
                if (!isSprinting) // 仅在状态改变时切换
                {
                    isSprinting = true;
                    animator.SetBool(sprintAnimParam, true);

                    // 使用跑步脚步声配置
                    currentAudioSource = sprintAudioSource;
                    currentInterval = sprintInterval;

                    // 如果正在播放脚步声，立即停止当前音频并重置计时器
                    if (isPlayingFootsteps)
                    {
                        currentAudioSource.Stop();
                        lastFootstepTime = 0f;
                    }
                }
            }
        }

        // 更新目标体力值（考虑下蹲时的体力消耗）
        if (isCrouching && crouchConsumesStamina && hasMovementInput)
        {
            targetStaminaValue = Mathf.Max(stamina - crouchStaminaDrainRate * Time.deltaTime, 0f);
        }
        else
        {
            targetStaminaValue = stamina;
        }
    }

    // 根据当前下蹲状态切换脚步声配置
    private void SwitchFootstepConfigBasedOnCrouch()
    {
        if (isCrouching)
        {
            // 使用蹲行脚步声配置
            currentAudioSource = crouchAudioSource;
            currentInterval = crouchInterval;
        }
        else
        {
            // 使用正常脚步声配置
            currentAudioSource = footstepAudioSource;
            currentInterval = footstepInterval;
        }

        // 如果正在播放脚步声，立即停止当前音频并重置计时器
        if (isPlayingFootsteps)
        {
            currentAudioSource.Stop();
            lastFootstepTime = 0f;
        }
    }

    // 处理下蹲逻辑
    private void HandleCrouch()
    {
        // 检测是否按下下蹲键并且可以下蹲
        bool crouchKeyDown = Input.GetKey(crouchKey);

        // 只有在站立时才能开始下蹲，在下蹲时才能站立
        if (crouchKeyDown && canCrouch && !isCrouching)
        {
            // 切换到下蹲状态
            SetCrouchState(true);
        }
        else if (!crouchKeyDown && isCrouching)
        {
            // 切换到站立状态
            SetCrouchState(false);
        }
    }

    // 设置下蹲状态
    private void SetCrouchState(bool isCrouching)
    {
        this.isCrouching = isCrouching;

        // 更新动画状态
        if (animator != null)
        {
            //animator.SetBool(crouchAnimParam, isCrouching);
        }

        // 如果需要，隐藏或显示角色
        if (hideWhenCrouching)
        {
            TogglePlayerVisibility(!isCrouching);
        }

        // 切换脚步声配置
        if (isCrouching)
        {
            currentAudioSource = crouchAudioSource;
            currentInterval = crouchInterval;
        }
        else if (!isSprinting)
        {
            currentAudioSource = footstepAudioSource;
            currentInterval = footstepInterval;
        }

        // 如果正在播放脚步声，立即停止当前音频并重置计时器
        if (isPlayingFootsteps)
        {
            currentAudioSource.Stop();
            lastFootstepTime = 0f;
        }
    }

    // 切换角色可见性
    private void TogglePlayerVisibility(bool visible)
    {
        foreach (Renderer renderer in playerRenderers)
        {
            if (renderer != null)
            {
                renderer.enabled = visible;
            }
        }
    }

    // 处理脚步声播放逻辑
    private void HandleFootsteps(float horizontalInput, float verticalInput)
    {
        // 检测是否有足够的移动输入
        bool hasMovementInput = Mathf.Abs(horizontalInput) > 0.1f || Mathf.Abs(verticalInput) > 0.1f;

        if (hasMovementInput)
        {
            animator.SetBool(walkAnimParam, true);

            // 如果有移动输入且未播放脚步声，则开始播放
            if (!isPlayingFootsteps)
            {
                isPlayingFootsteps = true;
                PlayRandomFootstep();
                lastFootstepTime = Time.time;
            }
            // 如果已在播放，则检查是否到了播放下一个脚步声的时间
            else if (Time.time - lastFootstepTime > currentInterval)
            {
                PlayRandomFootstep();
                lastFootstepTime = Time.time;
            }
        }
        else if (isPlayingFootsteps)
        {
            animator.SetBool(walkAnimParam, false);

            // 没有移动输入但脚步声正在播放，停止播放
            isPlayingFootsteps = false;
            currentAudioSource.Stop();
        }
    }

    // 播放随机脚步声
    private void PlayRandomFootstep()
    {
        AudioClip[] clipsToUse = null;

        if (isSprinting)
        {
            clipsToUse = sprintClips;
        }
        else if (isCrouching)
        {
            clipsToUse = crouchClips;
        }
        else
        {
            clipsToUse = footstepClips;
        }

        if (clipsToUse.Length > 0 && currentAudioSource != null)
        {
            // 从脚步声数组中随机选择一个音频剪辑
            int randomIndex = Random.Range(0, clipsToUse.Length);
            currentAudioSource.clip = clipsToUse[randomIndex];
            currentAudioSource.Play();
        }
    }

    // 更新体力UI显示状态
    private void UpdateStaminaVisibility(float previousStamina)
    {
        if (staminaSlider == null) return;

        // 检查是否需要显示体力条的条件
        bool shouldShowNow =
            isSprinting ||                  // 正在跑步
            (isCrouching && crouchConsumesStamina) || // 正在下蹲且消耗体力
            stamina < maxStamina;          // 体力未完全恢复

        // 记录体力刚刚满的情况
        bool staminaJustReachedFull = !wasStaminaFullLastFrame && stamina >= maxStamina;
        if (staminaJustReachedFull)
        {
            staminaFullTime = Time.time;  // 记录体力满的时间
            isInFullStaminaDelay = true;  // 进入体力满的延迟期
        }

        // 如果需要显示体力条，立即显示
        if (shouldShowNow)
        {
            ShowStaminaUI();
            isInFullStaminaDelay = false; // 重置延迟状态
        }
        else
        {
            // 如果处于体力满的延迟期，使用专门的延迟时间
            if (isInFullStaminaDelay)
            {
                // 检查是否达到体力满后的延迟时间
                if (Time.time - staminaFullTime > staminaFullHideDelay)
                {
                    HideStaminaUI();
                    isInFullStaminaDelay = false;
                }
            }
            // 普通情况使用基础延迟
            else if (Time.time - lastStaminaDisplayTime > staminaDisplayDelay)
            {
                HideStaminaUI();
            }
        }
    }

    // 更新体力UI
    private void UpdateStaminaUI()
    {
        if (staminaSlider == null || !shouldShowStamina) return;

        // 平滑更新体力条
        staminaSlider.value = Mathf.Lerp(staminaSlider.value, targetStaminaValue, Time.deltaTime * staminaChangeSpeed);

        // 更新体力文本
        UpdateStaminaText();
    }

    // 更新体力文本显示
    private void UpdateStaminaText()
    {
        if (staminaText != null && shouldShowStamina)
        {
            staminaText.text = Mathf.CeilToInt(stamina).ToString() + " / " + maxStamina.ToString();
        }
    }

    // 显示体力UI
    private void ShowStaminaUI()
    {
        if (staminaSlider == null) return;

        if (!shouldShowStamina)
        {
            shouldShowStamina = true;
            lastStaminaDisplayTime = Time.time;

            // 显示体力条和文本
            if (staminaSlider.gameObject != null)
                staminaSlider.gameObject.SetActive(true);

            if (staminaText != null && staminaText.gameObject != null)
                staminaText.gameObject.SetActive(true);
        }
    }

    // 隐藏体力UI
    private void HideStaminaUI()
    {
        if (staminaSlider == null) return;

        if (shouldShowStamina)
        {
            shouldShowStamina = false;

            // 隐藏体力条和文本
            if (staminaSlider.gameObject != null)
                staminaSlider.gameObject.SetActive(false);

            if (staminaText != null && staminaText.gameObject != null)
                staminaText.gameObject.SetActive(false);
        }
    }
}