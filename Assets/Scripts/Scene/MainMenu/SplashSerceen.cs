/*************************************************************************************
 * 文 件 名:   SplashSerceen.cs
 * 描    述:   启动动画
 * 版    本：  V1.0
 * 创 建 者：  16676
 * 创建时间：  2025/5/14 14:00
*************************************************************************************/
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
// 引入DoTween
using DG.Tweening;


public class MainMenuLoad : MonoBehaviour
{
    [Header("Logo图片")]
    public Image LogoImage;
    [Header("启动画面Panel")]
    public Image SplashSerceenPanel;
    [Header("主菜单")]
    public GameObject MainMenu;

    private void Awake()
    {

        // 显示光标
        Cursor.lockState = CursorLockMode.None;
        if (!GameManager.Instance.GetFirstLoad())
        {
            SplashSerceenPanel.gameObject.SetActive(false);
            return;
        }
            

        GameManager.Instance.SetFirstLoad(false);
        Dissolve dissolve = new Dissolve();
        // 初始化序列
        var s = DOTween.Sequence();
        s.Append(LogoImage.transform.DOScale(new Vector3(1.5f, 1.5f, 1.5f), 2));
        s.Append(dissolve.MaterialDissolve(LogoImage,2f));
        s.Append(dissolve.MaterialDissolve(SplashSerceenPanel,1f));
        s.AppendCallback(() => { SplashSerceenPanel.gameObject.SetActive(false); });
        s.Play();
    }

    
}
