using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SceneTransitionTracker : MonoBehaviour
{
    // 玩家摄像头睁眼效果
    public AwakeScreenEffect PlayerCameraAwake;
    // 木门敲门营销
    public AudioSource KnockAudio;
    // 美术室
    public ArtClassroomLevel ArtClassroomLevel;

    // 通知
    private Notice notice;

    void Start()
    {
        if (notice == null)
        {
            notice = GameObject.Find("Canvas")?.GetComponent<Notice>();
            if (notice == null)
            {
                Debug.LogError("未找到Canvas上的Notice组件！");
            }
        }

        InvisibleSceneLoader.Instance.AddConditionalCallback(
            2, "*", "*",
            () =>
            {
                // 设置为闭眼
                PlayerCameraAwake.progress = 0;
                // 延迟2秒后睁眼
                DOVirtual.DelayedCall(2f, () =>
                {
                    // 取消暂停游戏
                    GameManager.Instance.gamePause = false;
                    // 睁眼动画
                    DOTween.To(() => PlayerCameraAwake.progress, x => PlayerCameraAwake.progress = x, 1, 1)
                                .OnComplete(() =>
                                {
                                    // 播放敲门声
                                    KnockAudio.Play();
                                    StartCoroutine(stopKnock(KnockAudio));
                                    // 延迟1s关闭灯光
                                    DOVirtual.DelayedCall(1f, () =>
                                    {
                                        ArtClassroomLevel.TurnOffAllLights();
                                    });
                                    // 延迟2秒显示任务
                                    DOVirtual.DelayedCall(1f, () =>
                                    {
                                        // 设置任务
                                        QuestManager.Instance.SetCurrentQuest(6);
                                        // 获取任务
                                        var currentQuest = QuestManager.Instance.CurrentQuest;
                                        // 显示当前任务
                                        notice.ShowNotice(currentQuest.Value.Title, currentQuest.Value.Content, true, 0.5f, 5f);
                                    });
                                });
                });
            });

        InvisibleSceneLoader.Instance.AddConditionalCallback(
            3, "*", "*",
            () =>
            {
                // 任务完成，设置任务
                QuestManager.Instance.SetCurrentQuest(7);
                // 获取任务
                var currentQuest = QuestManager.Instance.CurrentQuest;
                // 显示当前任务
                notice.ShowNotice(currentQuest.Value.Title, currentQuest.Value.Content, true, 0.5f, 5f);

            });
        InvisibleSceneLoader.Instance.AddConditionalCallback(
            4, "*", "*",
            () =>
            {
                // 任务完成，设置任务
                QuestManager.Instance.SetCurrentQuest(9);
                // 获取任务
                var currentQuest = QuestManager.Instance.CurrentQuest;
                // 显示当前任务
                notice.ShowNotice(currentQuest.Value.Title, currentQuest.Value.Content, true, 0.5f, 5f);
                // 打开二楼教师办公室门
                GameObject door = GameObject.Find("/SchoolScene/Interior/Doors/TeacherOfficeDoor");
                // 执行旋转动画
                door.transform.DORotate(new Vector3(0f, 45f, 0f),0.5f).SetEase(Ease.OutBack);
            });
        InvisibleSceneLoader.Instance.AddConditionalCallback(
            6, "*", "*",
            () =>
            {
                QuestManager.Instance.SetAndShowNexQuest(12);
                DOVirtual.DelayedCall(3f, () =>
                {
                    // 篮球开始跳
                    GameObject.Find("/ScenesProp/BasketBall").GetComponent<ControlledBasketballBounce>().StartBouncingSequence();
                });
            });
    }
    IEnumerator stopKnock(AudioSource audioSource)
    {
        yield return new WaitForSeconds(3f);
        audioSource.Pause();
    }

}