using UnityEngine;
using System.Collections;

[RequireComponent(typeof(ParticleSystem))] // 确保挂载在粒子系统上
public class SmokeController : MonoBehaviour
{
    [Header("烟雾控制参数")]
    [Tooltip("烟雾持续时间（秒）")]
    public float smokeDuration = 5f; // 烟雾播放总时长

    [Tooltip("烟雾最大浓度（粒子数量）")]
    public float maxEmissionRate = 50f; // 最大发射速率

    [Tooltip("烟雾淡入时间（秒）")]
    public float fadeInTime = 1f; // 淡入时间

    [Tooltip("烟雾淡出时间（秒）")]
    public float fadeOutTime = 2f; // 淡出时间

    private ParticleSystem smokeParticles; // 烟雾粒子系统
    private ParticleSystem.EmissionModule emissionModule; // 发射模块
    private Coroutine fadeCoroutine; // 淡入淡出协程
    private float initialEmissionRate; // 初始发射速率

    void Start()
    {
        // 获取粒子系统组件
        smokeParticles = GetComponent<ParticleSystem>();

        // 获取发射模块
        emissionModule = smokeParticles.emission;

        // 保存初始发射速率
        initialEmissionRate = emissionModule.rateOverTime.constant;

        // 默认不播放
        StopSmokeImmediately();
    }

    // 开始播放烟雾（带持续时间）
    public void PlaySmoke()
    {
        // 如果已有淡入淡出协程，先停止
        if (fadeCoroutine != null)
        {
            StopCoroutine(fadeCoroutine);
        }

        // 启动新的烟雾播放协程
        fadeCoroutine = StartCoroutine(SmokeSequence());
    }

    // 立即停止烟雾
    public void StopSmokeImmediately()
    {
        // 停止所有粒子
        smokeParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        // 重置发射速率
        SetEmissionRate(0f);
    }

    // 平滑停止烟雾
    public void StopSmokeSmoothly()
    {
        if (fadeCoroutine != null)
        {
            StopCoroutine(fadeCoroutine);
        }

        fadeCoroutine = StartCoroutine(FadeOut());
    }

    // 设置烟雾持续时间
    public void SetDuration(float newDuration)
    {
        smokeDuration = Mathf.Max(0.1f, newDuration); // 确保最小0.1秒
    }

    // 设置烟雾浓度
    public void SetIntensity(float intensity)
    {
        maxEmissionRate = Mathf.Max(1f, intensity); // 确保最小为1
    }

    // 烟雾播放序列（淡入->持续->淡出）
    private IEnumerator SmokeSequence()
    {
        // 重置粒子系统
        smokeParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        smokeParticles.Play();

        // 淡入阶段
        yield return StartCoroutine(FadeIn());

        // 持续阶段
        float timer = 0f;
        while (timer < smokeDuration)
        {
            timer += Time.deltaTime;
            yield return null;
        }

        // 淡出阶段
        yield return StartCoroutine(FadeOut());
    }

    // 烟雾淡入效果
    private IEnumerator FadeIn()
    {
        float timer = 0f;
        while (timer < fadeInTime)
        {
            timer += Time.deltaTime;
            float progress = timer / fadeInTime;

            // 计算当前发射速率（从0到最大速率）
            float currentRate = Mathf.Lerp(0f, maxEmissionRate, progress);
            SetEmissionRate(currentRate);

            yield return null;
        }

        // 确保达到最大速率
        SetEmissionRate(maxEmissionRate);
    }

    // 烟雾淡出效果
    private IEnumerator FadeOut()
    {
        float currentRate = emissionModule.rateOverTime.constant;
        float timer = 0f;

        while (timer < fadeOutTime)
        {
            timer += Time.deltaTime;
            float progress = timer / fadeOutTime;

            // 计算当前发射速率（从当前速率到0）
            float newRate = Mathf.Lerp(currentRate, 0f, progress);
            SetEmissionRate(newRate);

            yield return null;
        }

        // 确保完全停止
        SetEmissionRate(0f);
        smokeParticles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
    }

    // 设置粒子发射速率
    private void SetEmissionRate(float rate)
    {
        var emissionRate = emissionModule.rateOverTime;
        emissionRate.constant = rate;
        emissionModule.rateOverTime = emissionRate;
    }

    // 在Inspector中显示调试按钮
    [ContextMenu("测试播放烟雾")]
    private void TestPlay()
    {
        PlaySmoke();
    }

    [ContextMenu("测试平滑停止")]
    private void TestSmoothStop()
    {
        StopSmokeSmoothly();
    }
}