using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System.Linq;
using UnityEngine.AI;

public class PickUpManager : MonoBehaviour
{
    // 当前状态是否可以拾取
    public bool IsPickUp = false;
    // 预览视图
    public GameObject Preview;
    // 拾取提示图标
    public GameObject PickupPrompt;
    // 可拾取材质
    public Material PickupMaterial;
    // 提示材质
    public Material PropMaterial;
    // 密码面板

    private bool LeaveCabinetLock = false;
    private string callBackObj = "";
    private GameObject waitDestory;

    // 
    private void Start()
    {
        if (Preview == null)
        {
            Preview = DontDestroyHelper.FindInDontDestroy("/Canvas/Preview");
            Preview.GetComponent<PreviewManager>().OnExitCallback += ShakeAndSwitchScene;
        }
    }

    // 拾取道具
    public void PickUpProp()
    {
        // 判断是否可被拾取
        if (IsPickUp)
        {
            if (gameObject.name == "PigmentTubes")
            {
                // 添加物品到背包
                TabManager.Instance.Backpack.Add(new Prop("褪色颜料管", "颜料被实验溶剂污染过，似乎隐藏着与镜渊计划相关的线索。"));
                // 设置下一个任务
                Preview.GetComponent<PreviewManager>().NextQuestId = 3;
                // 显示预览页面
                Preview.GetComponent<PreviewManager>().ShowPreviewWindow(gameObject.name, "褪色颜料管", "颜料被实验溶剂污染过，似乎隐藏着与镜渊计划相关的线索。");
                // 如果可被拾取，拾取并销毁对象
                Destroy(gameObject);
            }
            else if (gameObject.name == "ArtClassClue")
            {
                // 添加物品到背包
                TabManager.Instance.Backpack.Add(new Prop("一些笔记", "记录着画架的摆放位置"));
                // 设置下一个任务
                Preview.GetComponent<PreviewManager>().NextQuestId = 4;
                // 显示预览页面
                Preview.GetComponent<PreviewManager>().ShowPreviewWindow(gameObject.name, "一些笔记", "记录着画架的摆放位置。");
                // 如果可被拾取，拾取并销毁对象
                Destroy(gameObject);
            }
            else if (gameObject.name == "HideCabinet")
            {
                // 判断当前柜子是否能离开
                if (LeaveCabinetLock == true) return;
                // 获取柜子门对象
                GameObject door = gameObject.transform.Find("main/Door").gameObject;
                // 判断当前玩家是否在柜子中
                if (!GameManager.Instance.PlayerIsHide)
                {
                    // 设置玩家为静止状态
                    GameManager.Instance.PlayerPush = true;
                    var seq = DOTween.Sequence();
                    // 打开柜门
                    seq.AppendCallback(() => { door.GetComponent<AudioSource>().Play(); });
                    seq.Append(door.transform.DORotate(new Vector3(0f, 50f, 0f), 1f).SetEase(Ease.OutBack));
                    // 进入柜子
                    seq.AppendCallback(() =>
                    {
                        gameObject.GetComponent<CabinetCameraController>().EnterCabinet();
                    });
                    seq.AppendInterval(1.3f);
                    // 关闭柜门
                    seq.Append(door.transform.DORotate(new Vector3(0f, 160f, 0f), 1f).SetEase(Ease.OutBack)); ;
                    // 设置玩家隐藏状态
                    seq.AppendCallback(() => { GameManager.Instance.PlayerIsHide = true; });
                    // 锁定柜子
                    seq.AppendCallback(() => { LeaveCabinetLock = true; });
                    // 准备切换场景
                    seq.AppendCallback(() => { StartCoroutine(SwitchScene("SchoolSceneAbandoned")); });
                    seq.Play();

                }
                else
                {
                    var seq = DOTween.Sequence();
                    // 打开柜门
                    seq.Append(door.transform.DORotate(new Vector3(0f, 50f, 0f), 1f).SetEase(Ease.OutBack));
                    // 离开柜子
                    seq.AppendCallback(() =>
                    {
                        gameObject.GetComponent<CabinetCameraController>().ExitCabinet();
                    });
                    seq.AppendInterval(1f);
                    // 关闭柜门
                    seq.Append(door.transform.DORotate(new Vector3(0f, 160f, 0f), 1f).SetEase(Ease.OutBack));
                    // 设置玩家隐藏状态
                    seq.AppendCallback(() => { GameManager.Instance.PlayerIsHide = false; });
                    // 取消玩家为状态
                    GameManager.Instance.PlayerPush = false;
                    // 销毁触发器
                    Destroy(gameObject.transform.Find("Collider").gameObject);
                    gameObject.transform.Find("Prompt").gameObject.SetActive(false);
                    seq.Play();
                }
            }
            else if (gameObject.name == "Mirror")
            {
                // 获取数字
                gameObject.transform.Find("Number").GetComponent<TextMeshTransparency>().FadeTo(0.5f, 0.5f);
                // 保存当前颜色信息
                //Color currentColor = number.color;
                // 修改透明度
                //DOVirtual.Color(currentColor, new Color(currentColor.r, currentColor.g, currentColor.b, 1f), 1f, color => number.color = color).SetEase(Ease.InOutQuad);
                // 隐藏提示
                PickupPrompt.SetActive(false);
                // 移除背包内的颜料
                TabManager.Instance.Backpack.Remove(TabManager.Instance.Backpack.FirstOrDefault(p => p.Name == "褪色颜料管"));
                // 显示下一个任务
                QuestManager.Instance.SetAndShowNexQuest(8);
            }
            else if (gameObject.name == "PropCabinet")
            {
                GameObject canvas = GameObject.FindGameObjectWithTag("MainCanvas");
                GameObject passwordPanelOBJ = canvas.transform.Find("PasswordPanel")?.gameObject;
                PasswordPanel passwordPanel = passwordPanelOBJ.GetComponent<PasswordPanel>();
                // 显示储物柜密码锁
                passwordPanel.NowUnlockingCabinet = gameObject;
                passwordPanel.NowUnlockingPassword = "0713";
                passwordPanelOBJ.SetActive(true);
                GameManager.Instance.PlayerPush = true;
                Cursor.lockState = CursorLockMode.None;
            }
            else if (gameObject.name == "UtilityKnife")
            {
                // 如果可被拾取，拾取并销毁对象
                waitDestory = gameObject;
                // 添加物品到背包
                TabManager.Instance.Backpack.Add(new Prop("美工刀", "获得刻着“07”、刀刃沾有暗红色痕迹的美工刀"));
                // 设置下一个任务
                //Preview.GetComponent<PreviewManager>().NextQuestId = 9;
                callBackObj = "UtilityKnife";
                Preview.GetComponent<PreviewManager>().IsCallBack = true;
                // 显示预览页面
                Preview.GetComponent<PreviewManager>().ShowPreviewWindow(gameObject.name, "美工刀", "获得刻着“07”、刀刃沾有暗红色痕迹的美工刀");
            }
            else if(gameObject.name == "X1024")
            {
                // 如果可被拾取，拾取并销毁对象
                Destroy(gameObject);
                // 添加物品到背包
                TabManager.Instance.Backpack.Add(new Prop("红色结晶X - 1024", "散发着神秘光芒，幽红的光晕在破烂的实验室中跳动，仿佛蕴含着足以改变局势的力量。"));
                // 设置下一个人物
                QuestManager.Instance.SetCurrentQuest(10);
                // 显示预览页面
                Preview.GetComponent<PreviewManager>().ShowPreviewWindow(gameObject.name, "红色结晶X - 1024", "散发着神秘光芒，幽红的光晕在破烂的实验室中跳动，仿佛蕴含着足以改变局势的力量。");
            }
            else if (gameObject.name == "ErlenmeyerFlasks")
            {
                TabManager.Instance.Backpack.Remove(TabManager.Instance.Backpack.FirstOrDefault(p => p.Name == "红色结晶X - 1024"));
                // 添加物品到背包
                TabManager.Instance.Backpack.Add(new Prop("镇定剂", "[镇静剂]由[红色结晶 X - 1024]与蓝色溶剂合成，共两支。药剂泛着幽蓝冷光，释放的蓝色烟雾可减缓雾魇行动50%持续10秒，是逃生的救命道具。"));
                TabManager.Instance.Backpack.Add(new Prop("镇定剂", "[镇静剂]由[红色结晶 X - 1024]与蓝色溶剂合成，共两支。药剂泛着幽蓝冷光，释放的蓝色烟雾可减缓雾魇行动50%持续10秒，是逃生的救命道具。"));
                // 设置下一个人物
                Preview.GetComponent<PreviewManager>().NextQuestId = 11;
                callBackObj = "ErlenmeyerFlasks";
                Preview.GetComponent<PreviewManager>().IsCallBack = true;
                // 显示预览页面
                Preview.GetComponent<PreviewManager>().ShowPreviewWindow(gameObject.name, "镇定剂", "[镇静剂]由[红色结晶 X - 1024]与蓝色溶剂合成，共两支。药剂泛着幽蓝冷光，释放的蓝色烟雾可减缓雾魇行动，是逃生的救命道具。");
                Destroy(gameObject);
            }
            else if (gameObject.name == "PropCabinetGym")
            {
                GameObject canvas = GameObject.FindGameObjectWithTag("MainCanvas");
                GameObject passwordPanelOBJ = canvas.transform.Find("PasswordPanel")?.gameObject;
                PasswordPanel passwordPanel = passwordPanelOBJ.GetComponent<PasswordPanel>();
                // 显示储物柜密码锁
                passwordPanel.NowUnlockingCabinet = gameObject;
                passwordPanel.NowUnlockingPassword = "3146";
                passwordPanelOBJ.SetActive(true);
                GameManager.Instance.PlayerPush = true;
                Cursor.lockState = CursorLockMode.None;
            }
            else if (gameObject.name == "Lighter")
            {
                // 添加物品到背包
                TabManager.Instance.Backpack.Add(new Prop("打火机", "一只普通的打火机，好像还能用。"));
                // 设置下一个任务
                Preview.GetComponent<PreviewManager>().NextQuestId = 13;
                callBackObj = "Lighter";
                Preview.GetComponent<PreviewManager>().IsCallBack = true;
                // 显示预览页面
                Preview.GetComponent<PreviewManager>().ShowPreviewWindow(gameObject.name, "打火机", "一只普通的打火机，好像还能用。");
                // 如果可被拾取，拾取并销毁对象
                Destroy(gameObject);
            }
            else if (gameObject.name == "Tips")
            {
                // 添加物品到背包
                TabManager.Instance.Backpack.Add(new Prop("标签", "纸上写着0702，并且写了个房间号“0203”。"));
                // 设置下一个任务
                Preview.GetComponent<PreviewManager>().NextQuestId = 14;
                // 显示预览页面
                Preview.GetComponent<PreviewManager>().ShowPreviewWindow(gameObject.name, "标签", "纸上写着0702，并且写了个房间号“0203”。");
                // 如果可被拾取，拾取并销毁对象
                Destroy(gameObject);
            }
            else if (gameObject.name == "PropCabinetGymPrincipalsOffice")
            {
                GameObject canvas = GameObject.FindGameObjectWithTag("MainCanvas");
                GameObject passwordPanelOBJ = canvas.transform.Find("PasswordPanel")?.gameObject;
                PasswordPanel passwordPanel = passwordPanelOBJ.GetComponent<PasswordPanel>();
                // 显示储物柜密码锁
                passwordPanel.NowUnlockingCabinet = gameObject;
                passwordPanel.NowUnlockingPassword = "0702";
                passwordPanelOBJ.SetActive(true);
                GameManager.Instance.PlayerPush = true;
                Cursor.lockState = CursorLockMode.None;
            }
            else if (gameObject.name == "Agreement")
            {
                // 添加物品到背包
                TabManager.Instance.Backpack.Add(new Prop("《镜渊计划同意书》", "《镜渊计划同意书》显示该人体实验通过神经介入技术向受试者植入微型传感器以监测潜意识与脑电波数据，在 72 小时内以特定声光刺激诱导记忆闪回并强制唤醒进行认知测试，虽告知可能导致记忆紊乱、现实认知障碍及 15% 概率触发未知 “镜渊综合征”，但隐瞒了数据用于军事神经技术研发的真实目的，末尾家属签字处残留的血渍暗示着实验背后潜藏的恐怖代价。"));
                // 显示预览页面
                Preview.GetComponent<PreviewManager>().ShowPreviewWindow(gameObject.name, "《镜渊计划同意书》", "《镜渊计划同意书》显示该人体实验通过神经介入技术向受试者植入微型传感器以监测潜意识与脑电波数据，在 72 小时内以特定声光刺激诱导记忆闪回并强制唤醒进行认知测试，虽告知可能导致记忆紊乱、现实认知障碍及 15% 概率触发未知 “镜渊综合征”，但隐瞒了数据用于军事神经技术研发的真实目的，末尾家属签字处残留的血渍暗示着实验背后潜藏的恐怖代价。",true);
                // 如果可被拾取，拾取并销毁对象
                Destroy(gameObject);
            }
            else if (gameObject.name == "PrincipalsOfficeDoorA")
            {
                gameObject.transform.Find("Prompt").gameObject.SetActive(false);
                GameObject door = GameObject.Find("/Doors/PrincipalsOfficeDoorA/PrincipalsOfficeDoor");
                door.transform.DORotate(new Vector3(0f, 40f, 0f), 1f).SetEase(Ease.OutBack);
            }
        }


    }

    // 显示拾取提示
    public void ShowPickUpPrompt()
    {
        // 判断当前是否为可拾取状态
        if (IsPickUp)
        {
            List<Material> materials = new List<Material>();
            materials.Add(PickupMaterial);
            // 如果可被拾取，修改拾取图标
            PickupPrompt.GetComponent<MeshRenderer>().SetMaterials(materials);
        }
    }

    // 隐藏拾取提示
    public void ShowPropPrompt()
    {
        // 判断当前是否为可拾取状态
        if (IsPickUp)
        {
            List<Material> materials = new List<Material>();
            materials.Add(PropMaterial);
            // 如果可被拾取，修改拾取图标
            PickupPrompt.GetComponent<MeshRenderer>().SetMaterials(materials);
        }
    }

    public void ShakeAndSwitchScene()
    {
        if (callBackObj == "") return;
        if(callBackObj == "UtilityKnife")
        {
            Preview.GetComponent<PreviewManager>().IsCallBack = false;
            // 获取震动对象
            CameraShake cameraShake = DontDestroyHelper.FindInDontDestroy("/Effect/Shake").GetComponent<CameraShake>();
            Camera camera = DontDestroyHelper.FindInDontDestroy("/Player/girls/Camera").GetComponent<Camera>();
            cameraShake.StartShake(camera, 0.3f);
            InvisibleSceneLoader.Instance.SwitchToSceneDirectly("SchoolSceneNight");
        }
        if(callBackObj == "ErlenmeyerFlasks")
        {
            GameObject ghost = GameObject.Find("/Ghost");
            // 获取烟雾效果
            SmokeController smokeController = GameObject.Find("/Particles/GhostShow").GetComponent<SmokeController>();
            smokeController.PlaySmoke();
            DOVirtual.DelayedCall(1.5f, () => {
                ghost.transform.Find("GostModel").gameObject.SetActive(true);
            });
            DOVirtual.DelayedCall(2f, () => {
                GhostController ghostController = ghost.transform.Find("GostModel").GetComponent<GhostController>();
                // 获取玩家的游戏对象
                GameObject girlTargget = DontDestroyHelper.FindInDontDestroy("/Player/girls");
                ghostController.target = girlTargget;
                ghostController.IsFllow = true;
                ghostController.SetSpeed(3f);
            });
        }
        if(callBackObj == "Lighter")
        {
            // 打门
            GameObject door = GameObject.Find("/Doors/GymDoor");
            door.transform.DORotate(new Vector3(0f, -90f, 0f), 1f).SetEase(Ease.OutBack);
            door = GameObject.Find("/Doors/SportsEquipmentRoomDoor");
            door.transform.DORotate(new Vector3(0f, 0f, 0f), 1f).SetEase(Ease.OutBack);
            door = GameObject.Find("/SchoolScene/Interior/Doors/TeacherOfficeDoor");
            float targetAngle = CalculateDoorAngle(door.transform.eulerAngles.y);
            door.transform.DORotate(new Vector3(0f, targetAngle, 0f), 1f).SetEase(Ease.OutBack);
        }
        if (waitDestory != null) Destroy(waitDestory);
        waitDestory = null;
        callBackObj = "";
    }

    private float CalculateDoorAngle(float currentYAngle)
    {
        if (Mathf.Approximately(currentYAngle, 270f)) return 40f;
        if (Mathf.Approximately(currentYAngle, 328f)) return 90f;
        if (Mathf.Approximately(currentYAngle, 244f)) return 360f;
        if (Mathf.Approximately(currentYAngle, 350f)) return 90f;
        return 180f;
    }

    IEnumerator SwitchScene(string sceneName)
    {
        LeaveCabinetLock = false;
        yield return new WaitForSeconds(2f);
        InvisibleSceneLoader.Instance.SwitchToSceneDirectly(sceneName);
    }
}
