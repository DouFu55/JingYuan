using UnityEngine;
using System.Collections;

public class ControlledBasketballBounce : MonoBehaviour
{
    [Header("Bounce Settings")]
    public AudioClip bounceSound; // 落地声音
    public float bounceHeight = 3f; // 弹跳高度
    public float bounceDuration = 0.5f; // 弹跳持续时间

    // 弹跳序列：3次 → 暂停 → 1次 → 暂停 → 4次
    private readonly int[] bounceSequence = { 3, 1, 4, 6 };

    private AudioSource audioSource;
    private bool isActive = false;
    private int bounceCount = 0;
    private int phase = 0;
    private Vector3 startPosition;
    private float groundLevel; // 地面高度

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        startPosition = transform.position;

        // 设置地面高度为初始位置
        groundLevel = startPosition.y;

        // 确保组件存在
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
    }

    // 公共方法：启动弹跳序列
    public void StartBouncingSequence()
    {
        if (isActive) return;

        Debug.Log("弹跳序列启动");
        isActive = true;
        bounceCount = 0;
        phase = 0;

        // 重置位置到起始高度
        transform.position = startPosition;

        // 开始第一次弹跳
        StartCoroutine(ExecuteBounceSequence());
    }

    // 执行完整的弹跳序列
    IEnumerator ExecuteBounceSequence()
    {
        while (phase < bounceSequence.Length)
        {
            // 当前阶段需要弹跳的次数
            int bouncesInPhase = bounceSequence[phase];

            for (int i = 0; i < bouncesInPhase; i++)
            {
                // 执行单次弹跳
                yield return StartCoroutine(PerformSingleBounce());

                // 如果不是最后一次弹跳，等待短暂间隔
                if (i < bouncesInPhase - 1)
                    yield return new WaitForSeconds(0.1f);
            }

            // 阶段完成后暂停2秒
            Debug.Log($"阶段 {phase + 1} 完成，暂停2秒...");
            yield return new WaitForSeconds(2f);

            phase++;
        }

        // 序列完成，显示密码
        RevealPassword();
    }

    // 执行单次弹跳：下落 → 弹起 → 停止
    IEnumerator PerformSingleBounce()
    {
        // 1. 下落阶段（从当前位置到地面）
        Vector3 groundPos = new Vector3(transform.position.x, groundLevel, transform.position.z);
        yield return StartCoroutine(MoveToPosition(groundPos, bounceDuration * 0.6f));

        // 落地时播放声音
        PlayBounceSound();

        // 2. 弹起阶段（从地面到弹跳高度）
        Vector3 peakPos = new Vector3(transform.position.x, groundLevel + bounceHeight, transform.position.z);
        yield return StartCoroutine(MoveToPosition(peakPos, bounceDuration * 0.4f));

        // 3. 回到地面位置（停止）
        yield return StartCoroutine(MoveToPosition(groundPos, bounceDuration * 0.4f));

        bounceCount++;
        Debug.Log($"弹跳计数: {bounceCount} (阶段 {phase + 1})");
    }

    // 平滑移动到目标位置
    IEnumerator MoveToPosition(Vector3 target, float duration)
    {
        Vector3 startPos = transform.position;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            // 使用缓动函数使运动更自然
            float t = elapsed / duration;
            float easeT = 1f - Mathf.Pow(1f - t, 3); // 缓出效果

            transform.position = Vector3.Lerp(startPos, target, easeT);
            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.position = target;
    }

    // 播放弹跳声音
    void PlayBounceSound()
    {
        if (bounceSound != null && audioSource != null)
        {
            // 确保音频源设置正确
            audioSource.PlayOneShot(bounceSound);
            Debug.Log("播放弹跳声音");
        }
        else
        {
            Debug.LogWarning("音频源或音频剪辑未设置");
        }
    }

    void RevealPassword()
    {
        Debug.Log("密码已解锁: 312");
        isActive = false;
    }

    // 在Unity编辑器中添加测试按钮
    [ContextMenu("测试弹跳序列")]
    public void TestBounceSequence()
    {
        StartBouncingSequence();
    }

    // 方法a - 执行弹跳序列
    [ContextMenu("执行方法A")]
    public void ExecuteMethodA()
    {
        StartBouncingSequence();
    }
}