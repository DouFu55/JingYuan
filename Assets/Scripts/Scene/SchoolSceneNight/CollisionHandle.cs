using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class CollisionHandle : MonoBehaviour
{
    // 通知
    private Notice notice;

    // 需要关闭门的列表
    public List<GameObject> GroundFloorDoorListR;
    public List<GameObject> GroundFloorDoorListL;
    public List<GameObject> SecondFloorDoorListR;
    public List<GameObject> SecondFloorDoorListL;
    public List<GameObject> ArtClassRoomDoor;
    // 关门音效预制体
    public AudioSource DoorAudioPrefab;
    // 关门动画时长
    public float doorCloseDuration = 0.01f;
    // 门之间的动作间隔
    public float delayBetweenDoors = 0.01f;
    // 眨眼效果
    public AwakeScreenEffect AwakeEffect;
    // a
    private bool flag = true;
    // 关门声音
    private bool closeCoorAudio = true;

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
        // 确保单例已存在
        if (InvisibleSceneLoader.Instance == null)
        {
            GameObject loaderObj = new GameObject("InvisibleSceneLoader");
            loaderObj.AddComponent<InvisibleSceneLoader>();
        }
    }

    // 学校大门
    public void SchoolGates()
    {
        //// 加载破损场景
        //InvisibleSceneLoader.Instance.PreloadSceneInvisibly("SchoolSceneAbandoned", () =>
        //{
        //    // 场景预加载完成后，立即切换场景
        //    if (InvisibleSceneLoader.Instance.IsScenePreloaded("SchoolSceneAbandoned"))
        //    {
        //        InvisibleSceneLoader.Instance.SwitchToPreloadedScene("SchoolSceneAbandoned");
        //    }
        //});


        // 设置任务
        QuestManager.Instance.SetCurrentQuest(1);
        // 获取任务
        var currentQuest = QuestManager.Instance.CurrentQuest;
        // 显示当前任务
        notice.ShowNotice(currentQuest.Value.Title, currentQuest.Value.Content, true, 0.5f, 5f);
        DOVirtual.DelayedCall(2.5f, () =>
        {
            // 显示通知
            notice.ShowNotice("提示", "按[TAB]键可以显示当前任务和背包", true, 0.5f, 5f);
        });
    }

    // 教学楼大门
    public void SchoolBuildingGates()
    {
        // 播放室内环境音
        AudioManager.Instance.SwitchToInsideAmbience();
        StartCoroutine(setVol());
    }
    IEnumerator setVol()
    {
        yield return new WaitForSeconds(1f);
        AudioManager.Instance.SetAmbientVolume(1f);
    }

    // 教学楼大门进门右转楼梯口触发器，关闭所有课室的门，进门左侧
    public void CloseGroundFloorAllDoorL()
    {
        // 销毁另一侧触发器
        Destroy(GameObject.Find("CollisionDetection/CloseGroundFloorAllDoorR"));
        StartCoroutine(CloseDoorsSequentially(GroundFloorDoorListL));
    }
    // 教学楼大门进门右转楼梯口触发器，关闭所有课室的门，进门右侧
    public void CloseGroundFloorAllDoorR()
    {
        // 销毁另一侧触发器
        Destroy(GameObject.Find("CollisionDetection/CloseGroundFloorAllDoorL"));
        StartCoroutine(CloseDoorsSequentially(GroundFloorDoorListR));
    }

    // 关闭二楼的门
    public void CloseSecondFloorAllDoorR()
    {
        // 销毁另一侧触发器
        Destroy(GameObject.Find("CollisionDetection/CloseSecondFloorAllDoorL"));
        StartCoroutine(CloseDoorsSequentially(SecondFloorDoorListR));
    }
    public void CloseSecondFloorAllDoorL()
    {
        // 销毁另一侧触发器
        Destroy(GameObject.Find("CollisionDetection/CloseSecondFloorAllDoorR"));
        StartCoroutine(CloseDoorsSequentially(SecondFloorDoorListL));
    }

    public void PrincipalsOfficeRoom()
    {
        Light l01 = GameObject.Find("/Lights/PrincipalsOfficeLight01/PointLight1").GetComponent<Light>();
        Light l02 = GameObject.Find("/Lights/PrincipalsOfficeLight02/PointLight1").GetComponent<Light>();
        l01.range = Mathf.Clamp(4f, 0.1f, 20f);
        DOVirtual.DelayedCall(1f, () =>
        {
            l02.range = Mathf.Clamp(4f, 0.1f, 20f);
        });
    }

    public void ArtClassroom(GameObject obj)
    {
        // 设置任务
        QuestManager.Instance.SetCurrentQuest(2);
        // 获取任务
        var currentQuest = QuestManager.Instance.CurrentQuest;
        // 显示当前任务
        notice.ShowNotice(currentQuest.Value.Title, currentQuest.Value.Content, true, 0.5f, 5f);
        // 关闭美术教室的门
        StartCoroutine(CloseDoorsSequentially(ArtClassRoomDoor));
        // 触发楼上楼下关门触发器
        closeCoorAudio = false;
        CloseGroundFloorAllDoorR();
        Destroy(GameObject.Find("CollisionDetection/CloseGroundFloorAllDoorR"));
        CloseSecondFloorAllDoorR();
        Destroy(GameObject.Find("CollisionDetection/CloseSecondFloorAllDoorR"));
        // 开启美术教室灯
        obj.GetComponent<ArtClassroomLevel>().TurnOnAllLights();

    }

    public void EaselMArea(GameObject obj)
    {
        if (obj.name == "EaselM")
        {
            GameManager.Instance.EaselMStatus = true;
        }
        if (GameManager.Instance.EaselMStatus && GameManager.Instance.EaselLStatus && GameManager.Instance.EaselRStatus)
        {
            DOVirtual.DelayedCall(1f, () => { BlinkHandoffScene(); });
            // 任务完成，设置任务
            //QuestManager.Instance.SetCurrentQuest(5);
            // 获取任务
            //var currentQuest = QuestManager.Instance.CurrentQuest;
            // 显示当前任务
            //notice.ShowNotice(currentQuest.Value.Title, currentQuest.Value.Content, true, 0.5f, 5f);

        }
    }
    public void EaselLArea(GameObject obj)
    {
        if (obj.name == "EaselL") GameManager.Instance.EaselLStatus = true;
        if (GameManager.Instance.EaselMStatus && GameManager.Instance.EaselLStatus && GameManager.Instance.EaselRStatus)
        {
            DOVirtual.DelayedCall(1f, () => { BlinkHandoffScene(); });
            // 任务完成，设置任务
            //QuestManager.Instance.SetCurrentQuest(5);
            // 获取任务
            //var currentQuest = QuestManager.Instance.CurrentQuest;
            // 显示当前任务
            //notice.ShowNotice(currentQuest.Value.Title, currentQuest.Value.Content, true, 0.5f, 5f);
        }
    }
    public void EaselRArea(GameObject obj)
    {

        if (obj.name == "EaselR") GameManager.Instance.EaselRStatus = true;
        if (GameManager.Instance.EaselMStatus && GameManager.Instance.EaselLStatus && GameManager.Instance.EaselRStatus)
        {
            DOVirtual.DelayedCall(1f, () => { BlinkHandoffScene(); });

            // 任务完成，设置任务
            //QuestManager.Instance.SetCurrentQuest(5);
            // 获取任务
            //var currentQuest = QuestManager.Instance.CurrentQuest;
            // 显示当前任务
            //notice.ShowNotice(currentQuest.Value.Title, currentQuest.Value.Content, true, 0.5f, 5f);

        }
    }


    // 按顺序关闭所有门
    IEnumerator CloseDoorsSequentially(List<GameObject> doorList)
    {
        foreach (GameObject door in doorList)
        {
            if (door != null)
            {
                // 立即启动当前门的关闭动画和音效
                CloseSingleDoor(door);

                // 等待0.1秒再处理下一个门
                yield return new WaitForSeconds(0.1f);
            }
        }
    }

    // 关闭单个门（动画+音效）
    private void CloseSingleDoor(GameObject door)
    {
        // 播放音效
        StartCoroutine(PlayDoorSound(door));

        // 计算目标角度
        float targetAngle = CalculateDoorAngle(door.transform.eulerAngles.y);

        if (door.name == "DoorDouble-Parent")
        {
            targetAngle = 123f;
        }

        // 执行旋转动画
        door.transform.DORotate(
            new Vector3(0f, targetAngle, 0f),
            doorCloseDuration
        ).SetEase(Ease.OutBack);
    }

    // 计算门的关闭角度
    private float CalculateDoorAngle(float currentYAngle)
    {
        if (Mathf.Approximately(currentYAngle, 270f)) return 40f;
        if (Mathf.Approximately(currentYAngle, 328f)) return 90f;
        if (Mathf.Approximately(currentYAngle, 244f)) return 360f;
        if (Mathf.Approximately(currentYAngle, 350f)) return 90f;
        return 180f;
    }

    // 关门音效（保持不变）
    IEnumerator PlayDoorSound(GameObject door)
    {
        if (!closeCoorAudio) yield break;
        GameObject audioObj = Instantiate(DoorAudioPrefab.gameObject, door.transform);
        audioObj.transform.localPosition = Vector3.zero;

        if (audioObj.TryGetComponent(out AudioSource audioSource))
        {
            audioSource.Play();
            yield return new WaitForSeconds(audioSource.clip.length);
            Destroy(audioObj);
        }
    }

    // 眨眼切换场景
    private void BlinkHandoffScene()
    {
        if (!flag) return;
        flag = false;
        if (GameManager.Instance.SceneBackTimes != 0) return;
        if (InvisibleSceneLoader.Instance == null)
        {
            Debug.LogError("InvisibleSceneLoader 实例为空，无法加载场景");
            return;
        }
        GameManager.Instance.EaselLStatus = false;
        GameManager.Instance.EaselMStatus = false;
        GameManager.Instance.EaselRStatus = false;
        // 任务完成，设置任务
        QuestManager.Instance.SetCurrentQuest(5);
        // 获取任务
        var currentQuest = QuestManager.Instance.CurrentQuest;
        // 显示当前任务
        notice.ShowNotice(currentQuest.Value.Title, currentQuest.Value.Content, true, 0.5f, 2f);
        // 暂停
        GameManager.Instance.SetGamePause(true);
        DOVirtual.DelayedCall(3f, () =>
        {
            // 闭眼动画，完成后延迟1秒执行场景加载和切换
            DOTween.To(() => AwakeEffect.progress, x => AwakeEffect.progress = x, 0, 1)
                .OnComplete(() =>
                {
                    // 延迟1秒后执行场景预加载
                    DOVirtual.DelayedCall(1f, () =>
                    {
                        // 加载破损场景
                        InvisibleSceneLoader.Instance.PreloadSceneInvisibly("SchoolSceneAbandoned", null);
                        // 开始加载白天场景
                        InvisibleSceneLoader.Instance.PreloadSceneInvisibly("SchoolSceneDay", () =>
                        {
                            Debug.Log("SchoolSceneDay场景预加载完成，可以随时切换");
                            // 场景预加载完成后，立即切换场景
                            if (InvisibleSceneLoader.Instance.IsScenePreloaded("SchoolSceneDay"))
                            {
                                InvisibleSceneLoader.Instance.SwitchToPreloadedScene("SchoolSceneDay");
                            }
                        });
                    });
                });
        });
    }

    // 打开化学室的门
    public void OpenChemistryRoomDoor(GameObject obj)
    {
        GameObject door = GameObject.Find("/SchoolScene/Interior/Doors/ChemistryRoomDoor");
        AudioSource doorAudio = door.transform.Find("OpenDoor").GetComponent<AudioSource>();
        obj.GetComponent<ChemistryRoomLevel>().TurnOffCorridorLight();

        DOVirtual.DelayedCall(1f, () =>
        {
            door.transform.DORotate(new Vector3(0f, 45f, 0f), 1f).SetEase(Ease.OutBack);
            doorAudio.Play();
        });
        DOVirtual.DelayedCall(2f, () =>
        {
            obj.GetComponent<ChemistryRoomLevel>().TurnOnLight();
            Destroy(obj);
        });

    }

    public void ChemistryRoom(GameObject obj)
    {
        obj.GetComponent<BoxCollider>().enabled = false;
        // 关门
        GameObject door = GameObject.Find("/SchoolScene/Interior/Doors/ChemistryRoomDoor");
        AudioSource doorAudio = door.transform.Find("CloseDoor").GetComponent<AudioSource>();
        float targetAngle = CalculateDoorAngle(door.transform.eulerAngles.y);
        door.transform.DORotate(new Vector3(0f, targetAngle, 0f), 1f).SetEase(Ease.OutBack);
        doorAudio.Play();
        DOVirtual.DelayedCall(1f, () =>
        {
            obj.GetComponent<ChemistryRoomLevel>().ChangeLightColorToRed();
        });
        DOVirtual.DelayedCall(2f, () =>
        {
            // 获取震动对象
            CameraShake cameraShake = DontDestroyHelper.FindInDontDestroy("/Effect/Shake").GetComponent<CameraShake>();
            Camera camera = DontDestroyHelper.FindInDontDestroy("/Player/girls/Camera").GetComponent<Camera>();
            cameraShake.StartShake(camera, 0.3f);
            StartCoroutine(SwitchScene("SchoolSceneAbandoned"));
        });
    }

    public void EnterGym()
    {
        InvisibleSceneLoader.Instance.SwitchToSceneDirectly("SchoolSceneNight");
    }

    IEnumerator SwitchScene(string sceneName)
    {
        yield return new WaitForSeconds(1f);
        InvisibleSceneLoader.Instance.SwitchToSceneDirectly(sceneName);
    }

    [ContextMenu("TestDebug")]
    public void TestDebug()
    {
        
    }
}