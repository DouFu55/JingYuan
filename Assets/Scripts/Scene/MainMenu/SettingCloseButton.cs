/*************************************************************************************
 * 文 件 名:   SettingCloseButton.cs
 * 描    述:   设置页面关闭按钮动画和事件处理
 * 版    本：  V1.0
 * 创 建 者：  16676
 * 创建时间：  2025/5/16 16:28
*************************************************************************************/
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using DG.Tweening;
using UnityEngine.UI;

public class CloseButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    // 鼠标移入
    public void OnPointerEnter(PointerEventData eventData)
    {
        // 获取背景动画RectTransform
        RectTransform rectTransform = transform.Find("bg").GetComponent<RectTransform>();
        rectTransform.DOScale(new Vector3(1, 1, 1), 0.1f).SetEase(Ease.InOutSine);
        Image icon = transform.Find("icon").GetComponent<Image>();
        icon.color = Color.black;
    }
    public void OnPointerExit(PointerEventData eventData){
        // 获取背景动画RectTransform
        RectTransform rectTransform = transform.Find("bg").GetComponent<RectTransform>();
        rectTransform.DOScale(new Vector3(0, 0, 1), 0.1f).SetEase(Ease.InOutSine);
        Image icon = transform.Find("icon").GetComponent<Image>();
        icon.color = Color.white;
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        OnPointerExit(eventData);
        // 获取logo、menu、FullCorner/setting
        GameObject logo = GameObject.Find("Canvas/MainPanel/Logo");
        GameObject menu = GameObject.Find("Canvas/MainPanel/Menu");
        GameObject fullCorner = GameObject.Find("Canvas/MainPanel/BackGround/FullCorner");
        GameObject setting = GameObject.Find("Canvas/Dailog/Setting");
        Transform background = setting.transform.Find("background");
        Transform content = background.Find("content");
        Image bgImg = background.GetComponent<Image>();

        // 溶解FullCorner
        Image fullCornerImage = fullCorner.GetComponent<Image>();
        Dissolve dissolve = new Dissolve();
        var s = DOTween.Sequence();
        // 隐藏设置内容
        s.AppendCallback(() => { content.gameObject.SetActive(false); });
        // 溶解设置面板背景
        s.Append(dissolve.MaterialDissolve(bgImg, 0.2f));
        // 隐藏毛玻璃遮罩层
        s.AppendCallback(() => { setting.SetActive(false); });
        // 隐藏面板背景
        s.AppendCallback(() => { background.gameObject.SetActive(false); });
        // 显现菜单背景
        s.Append(dissolve.MaterialManifested(fullCornerImage, 0.1f));
        // 显示logo
        s.AppendCallback(() => { logo.SetActive(true); });
        // 显示菜单
        s.AppendCallback(() => { menu.SetActive(true); });
        s.Play();
    }
}
