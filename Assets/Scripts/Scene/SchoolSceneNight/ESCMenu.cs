/*************************************************************************************
 * 文 件 名:   ESCMenu.cs
 * 描    述:   游戏中ESC菜单呼出关闭
 * 版    本：  V1.0
 * 创 建 者：  16676
 * 创建时间：  2025/5/23 11:12
*************************************************************************************/
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;

public class ESCMenu : MonoBehaviour
{
    void Start()
    {
        
    }
    void Update()
    {
        // 按下ESC打开菜单
        if (Input.GetKeyDown(KeyCode.Escape))
        {

            if (GameManager.Instance.PreviewIsShow) return;
            if (GameManager.Instance.TabPanelIsShow) return;

            // 判断当前菜单状态，判断Preview是否显示
            if (GameManager.Instance.ESCMenuIsShow)
                CloseEscMenu();
            else
                OpenEscMenu();
        }
    }
    // 打开ESC菜单
    private void OpenEscMenu()
    {
        // 解锁鼠标
        Cursor.lockState = CursorLockMode.None;
        // 暂停游戏
        GameManager.Instance.SetGamePause(true);
        GameManager.Instance.ESCMenuIsShow = true;
        // 获取ESCMenu
        GameObject escMenu = transform.Find("ESCMenu").gameObject;
        // 获取Background
        GameObject background = transform.Find("ESCMenu/Background").gameObject;
        // 获取Menu
        GameObject menu = transform.Find("ESCMenu/Background/Menu").gameObject;
        // 获取Background Image属性
        Image backgroundImage = background.GetComponent<Image>();
        var s = DOTween.Sequence();
        Dissolve dissolve = new Dissolve();
        s.AppendCallback(() => { escMenu.SetActive(true); });
        s.AppendCallback(() => { background.SetActive(true); });
        s.AppendCallback(() => { dissolve.MaterialManifested(backgroundImage, 0.5f); });
        s.AppendInterval(0.3f);
        s.AppendCallback(() => { menu.SetActive(true); });
        s.Play();
    }
    
    // 关闭菜单
    public void CloseEscMenu()
    {
        // 锁定鼠标
        Cursor.lockState = CursorLockMode.Locked;
        // 开始游戏
        GameManager.Instance.SetGamePause(false);
        GameManager.Instance.ESCMenuIsShow = false;
        // 获取ESCMenu
        GameObject escMenu = transform.Find("ESCMenu").gameObject;
        // 获取Background
        GameObject background = transform.Find("ESCMenu/Background").gameObject;
        // 获取Menu
        GameObject menu = transform.Find("ESCMenu/Background/Menu").gameObject;
        // 获取Background Image属性
        Image backgroundImage = background.GetComponent<Image>();
        var s = DOTween.Sequence();
        Dissolve dissolve = new Dissolve();
        s.AppendCallback(() => { menu.SetActive(false); });
        s.AppendCallback(() => { dissolve.MaterialDissolve(backgroundImage, 0.5f); });
        s.AppendCallback(() => { background.SetActive(true); });
        s.AppendCallback(() => { escMenu.SetActive(true); });
        s.Play();
    }
}
