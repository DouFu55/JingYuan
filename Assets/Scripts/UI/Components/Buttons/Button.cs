/*************************************************************************************
 * 文 件 名:   Button.cs
 * 描    述:   为所有按钮添加动画并绑定事件
 * 版    本：  V1.0
 * 创 建 者：  16676
 * 创建时间：  2025/5/15 20:18
*************************************************************************************/
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using DG.Tweening;
using TMPro;
using UnityEngine.SceneManagement;

public class MainMenuButtonEvent : MonoBehaviour, IPointerExitHandler,IPointerEnterHandler,IPointerClickHandler
{
    // 背景图片宽度
    [Tooltip("背景图片宽度")]
    public float backgroundWidth = 300;

    // 鼠标移入
    public void OnPointerEnter(PointerEventData eventData)
    {
        // 获取背景动画RectTransform
        RectTransform rectTransform = transform.Find("background").GetComponent<RectTransform>();
        // 修改背景动画宽度300 时长0.1s，
        rectTransform.DOSizeDelta(new Vector2(backgroundWidth, 100),0.05f).SetEase(Ease.InOutSine);
        // 获取标题
        TextMeshProUGUI textMesh = transform.Find("title").GetComponent<TextMeshProUGUI>();
        // 修改标题的颜色
        textMesh.color = Color.black;
        // 获取纸张展开音乐
        AudioSource pageOpen = GameObject.Find("PageOpen").GetComponent<AudioSource>();
        pageOpen.Play();
    }

    // 鼠标移出
    public void OnPointerExit(PointerEventData eventData)
    {
        // 获取背景动画RectTransform
        RectTransform rectTransform = transform.Find("background").GetComponent<RectTransform>();
        // 修改背景动画宽度0 时长0.1s
        rectTransform.DOSizeDelta(new Vector2(0, 100), 0.05f).SetEase(Ease.InOutSine);
        // 获取标题
        TextMeshProUGUI textMesh = transform.Find("title").GetComponent<TextMeshProUGUI>();
        // 修改标题的颜色
        textMesh.color = Color.white;
        // 获取纸张收起音乐
        AudioSource pageClose = GameObject.Find("PageClose").GetComponent<AudioSource>();
        pageClose.Play();
    }

    // 鼠标点击
    public void OnPointerClick(PointerEventData eventData)
    {
        OnPointerExit(eventData);
        ButtonHandle buttonHandle = new ButtonHandle();
        // 获取点击按钮的名字
        string buttonName = transform.name;
        switch (buttonName)
        {
            // 开始游戏
            case "StartGame":
                Debug.Log("StartGame");
                buttonHandle.StartGame();
                break;
            // 加载游戏
            case "LoadGame":
                Debug.Log("LoadGame");
                break;
            // 设置
            case "Setting":
                Debug.Log("Setting");
                buttonHandle.Setting();
                break;
            // 退出
            case "Quit":
                Debug.Log("Quit");
                buttonHandle.QuitGame();
                break;
            // 退出对话框取消
            case "QuitGameCancel":
                Debug.Log("QuitGameCancel");
                buttonHandle.QuitGameCancel();
                break;
            // 退出对话框确定
            case "QuitGameConfirm":
                Debug.Log("QuitGameConfirm");
                buttonHandle.QuitGameConfirm();
                break;
            // 回到游戏
            case "BackGame":
                Debug.Log("BackGame");
                buttonHandle.BackGame();
                break;
            // 保存设置
            case "SettingSave":
                buttonHandle.SettingSave();
                break;
            // 返返回主菜单
            case "ReturnMainMenu":
                buttonHandle.ReturnMainMenu();
                break;
            // 销毁道具
            case "DestoryProp":
                buttonHandle.DestoryProp();
                gameObject.SetActive(false);
                break;
        }
    }
}