/*************************************************************************************
 * 文 件 名:   GameManager.cs
 * 描    述:   游戏管理单例
 * 版    本：  V1.0
 * 创 建 者：  16676
 * 创建时间：  2025/5/23 18:09
 * 修改时间：  2025/5/23 18:09         
*************************************************************************************/

using DG.Tweening;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    // 单例实例
    private static GameManager _instance;

    // 公共静态访问器
    public static GameManager Instance
    {
        get
        {
            // 如果实例不存在，尝试查找或创建
            if (_instance == null)
            {
                _instance = FindAnyObjectByType<GameManager>();

                // 如果场景中没有，则新建一个
                if (_instance == null)
                {
                    GameObject go = new GameObject("GameManager");
                    _instance = go.AddComponent<GameManager>();
                    DontDestroyOnLoad(go); // 跨场景保留
                }
            }
            return _instance;
        }
    }

    // 游戏暂停
    public bool gamePause;
    // 第一次加载场景
    private bool firstLoad;
    // Esc菜单显示状态
    public bool ESCMenuIsShow = false;
    // 预览显示状态
    public bool PreviewIsShow = false;
    public bool TabPanelIsShow = false;
    // 3个画架的状态
    public bool EaselRStatus = false;
    public bool EaselLStatus = false;
    public bool EaselMStatus = false;
    // 场景切换次数
    public int SceneBackTimes = 0;
    // 眨眼效果
    public AwakeScreenEffect AwakeEffect;
    // 通知
    private Notice notice;
    // 玩家是否在柜子中
    public bool PlayerIsHide = false;
    // 玩家状态
    public bool PlayerPush = false;
    //private bool isProcessing = false; // 处理状态标记
    // 待烧毁处理
    public GameObject WaitToDestoryProp;
    private void Awake()
    {
        // 防止重复实例
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);

        gamePause = false;
        firstLoad = true;
    }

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
    }

    //private void Update()
    //{
    //    if (SceneBackTimes != 0 && !isProcessing)
    //    {
    //        isProcessing = true; // 标记为正在处理

    //        // 取消暂停游戏
    //        gamePause = false;

    //        // 首次返回场景
    //        if (SceneBackTimes == 1)
    //        {
    //            AwakeEffect = GameObject.Find("/Player/girls/Camera").GetComponent<AwakeScreenEffect>();
    //            // 设置为闭眼
    //            AwakeEffect.progress = 0;
    //            // 延迟2秒后睁眼
    //            DOVirtual.DelayedCall(2f, () =>
    //            {
    //                // 睁眼动画
    //                DOTween.To(() => AwakeEffect.progress, x => AwakeEffect.progress = x, 1, 1)
    //                            .OnComplete(() =>
    //                            {
    //                                // 延迟2秒显示任务
    //                                DOVirtual.DelayedCall(1f, () =>
    //                                {
    //                                    // 设置任务
    //                                    QuestManager.Instance.SetCurrentQuest(6);
    //                                    // 获取任务
    //                                    var currentQuest = QuestManager.Instance.CurrentQuest;
    //                                    // 显示当前任务
    //                                    notice.ShowNotice(currentQuest.Value.Title, currentQuest.Value.Content, true, 0.5f, 5f);
    //                                    // 恢复返回次数
    //                                    SceneBackTimes = 0;
    //                                    isProcessing = false; // 标记为处理完成
    //                                });
    //                            });
    //            });
    //        }
    //        else
    //        {
    //            isProcessing = false; // 非首次返回，重置标记
    //        }
    //    }
    //}

    // 获取游戏状态
    public bool GetGamePause()
    {
        return gamePause;
    }
    // 设置游戏状态
    public void SetGamePause(bool status)
    {
        this.gamePause = status;
    }

    // 获取场景加载次数
    public bool GetFirstLoad()
    {
        return firstLoad;
    }
    // 获取场景加载次数
    public void SetFirstLoad(bool status)
    {
        this.firstLoad = status;
    }
}