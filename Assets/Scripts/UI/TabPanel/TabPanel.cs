using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using DG.Tweening;
using UnityEngine.UI;

public class TabPanel : MonoBehaviour
{
    private bool TabPalneIsShow=false;
    public GameObject PropItemPrefab;
    public GameObject TabPanelObj;
    public GameObject TabPanelContentObj;
    public TextMeshProUGUI QuestTitle;
    public TextMeshProUGUI QuestContent;
    private List<GameObject> backpackList = new List<GameObject> ();

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            if (GameManager.Instance.ESCMenuIsShow) return;
            if (GameManager.Instance.PreviewIsShow) return;
            if (!TabPalneIsShow){
                showTabPanel();
            }else
            {
                closeTabPanel();
            }
        }
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (TabPalneIsShow) closeTabPanel();
        }
    }

    // 显示Tab面板
    private void showTabPanel() {
        // 解锁鼠标
        Cursor.lockState = CursorLockMode.None;
        // 读取数据
        foreach (var item in TabManager.Instance.Backpack)
        {
            GameObject itemObj = Instantiate(PropItemPrefab, PropItemPrefab.transform.parent);
            itemObj.SetActive(true);
            itemObj.name = item.Name;
            backpackList.Add(itemObj);
        }
        // 获取当前任务
        var currentQuest = QuestManager.Instance.CurrentQuest;
        QuestTitle.text = currentQuest.Value.Title;
        QuestContent.text = currentQuest.Value.Content;
        // 设置面板状态
        GameManager.Instance.TabPanelIsShow = true;
        TabPalneIsShow = true;
        GameManager.Instance.SetGamePause(true);
        // 显示TabPanel
        var s = DOTween.Sequence();
        Dissolve dissolve = new Dissolve();
        s.AppendCallback(() => { TabPanelObj.SetActive(true); });
        s.AppendCallback(() => { dissolve.MaterialManifested(TabPanelObj.GetComponent<Image>(), 0.5f); });
        s.AppendInterval(0.5f);
        s.AppendCallback(() => { TabPanelContentObj.SetActive(true); });
        s.Play();
    }

    private void closeTabPanel()
    {
        // 锁定鼠标
        Cursor.lockState = CursorLockMode.Locked;
        // 清除数据
        foreach (var item in backpackList)
        {
            Destroy(item);
        }
        // 设置面板状态
        GameManager.Instance.TabPanelIsShow = false;
        TabPalneIsShow = false;
        GameManager.Instance.SetGamePause(false);
        // 隐藏TabPanel
        var s = DOTween.Sequence();
        Dissolve dissolve = new Dissolve();
        s.AppendCallback(() => { TabPanelContentObj.SetActive(false); });
        s.AppendCallback(() => { dissolve.MaterialDissolve(TabPanelObj.GetComponent<Image>(), 0.5f); });
        s.AppendInterval(0.5f);
        s.AppendCallback(() => { TabPanelObj.SetActive(false); });
        s.Play();
    }
}
