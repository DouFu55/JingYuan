using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class PreviewManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _title;
    [SerializeField] private TextMeshProUGUI _subheading;
    [SerializeField] private GameObject _previewProp;
    [SerializeField] private GameObject _destoryProp;
    [SerializeField] private bool IsShowDestory;

    public int NextQuestId =0;
    public bool IsCallBack = false;
    public delegate void ExitCallback();
    public ExitCallback OnExitCallback;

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
        if (_previewProp == null)
        {
            _previewProp = GameObject.Find("PreviewProp");
        }

    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (IsShowDestory) return;
            if (GameManager.Instance.PreviewIsShow)
            {
                HidePreviewWindow();
                // 判断退出后是否需要开始下一个任务
                if (NextQuestId != 0)
                {
                    QuestManager.Instance.SetAndShowNexQuest(NextQuestId);
                    // 获取任务
                    var currentQuest = QuestManager.Instance.CurrentQuest;
                    // 显示当前任务
                    notice.ShowNotice(currentQuest.Value.Title, currentQuest.Value.Content, true, 0.5f, 5f);

                    // 复位NextQuestId
                    NextQuestId = 0;
                }

                if (IsCallBack && OnExitCallback != null)
                {
                    OnExitCallback();
                    IsCallBack = false;
                }
            }
        }
    }

    // 显示预览窗口
    public void ShowPreviewWindow(string PropName,string Title, string Subheading,bool isShowDestory = false)
    {
        IsShowDestory = isShowDestory;
        // 显示物体信息
        _title.text = Title;
        _subheading.text = Subheading;
        if (isShowDestory)
            _destoryProp.SetActive(true);
        else
            _destoryProp.SetActive(false);
        // 显示物体
        foreach (Transform childTr in _previewProp.transform)
        {
            if (childTr.gameObject.name == PropName)
            {
                childTr.gameObject.SetActive(true);
                GameManager.Instance.WaitToDestoryProp = childTr.gameObject;
                break;
            }
            else
                childTr.gameObject.SetActive(false);
        }
        // 解锁鼠标
        Cursor.lockState = CursorLockMode.None;
        // 设置预览窗口状态
        GameManager.Instance.PreviewIsShow = true;
        // 开启预览窗口
        gameObject.SetActive(true);
        // 暂停游戏
        GameManager.Instance.SetGamePause(true);
    }
    // 隐藏预览窗口
    public void HidePreviewWindow()
    {
        // 锁定鼠标
        Cursor.lockState = CursorLockMode.Locked;
        // 设置预览窗口状态
        GameManager.Instance.PreviewIsShow = false;
        // 关闭预览窗口
        gameObject.SetActive(false);
        // 开启游戏
        GameManager.Instance.SetGamePause(false);
    }
}
