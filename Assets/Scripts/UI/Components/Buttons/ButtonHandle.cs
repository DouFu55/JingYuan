/*************************************************************************************
 *
 * 文 件 名:   ButtonHandle.cs
 * 描    述:   处理所有UI按钮事件
 * 
 * 版    本：  V1.0
 * 创 建 者：  16676
 * 创建时间：  2025/5/16 0:09
 * 修改时间：  2025/5/23 17:00        
*************************************************************************************/
using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ButtonHandle
{
    // 退出游戏按钮
    public void QuitGame()
    {
        // 获取QuitGame
        GameObject quitGame = GameObject.Find("Canvas/Dailog/QuitGame");
        // 显示对话框毛玻璃
        quitGame.SetActive(true);
        // 获取对话框
        Transform dailogBg = quitGame.transform.Find("dailogBg");
        // 显示对话框背景
        dailogBg.gameObject.SetActive(true);
        Image bgImage = dailogBg.GetComponent<Image>();
        Dissolve dissolve = new Dissolve();
        // 显现背景
        var s = DOTween.Sequence();
        s.Append(dissolve.MaterialManifested(bgImage, 0.3f));
        s.AppendCallback(() => { dailogBg.Find("title").gameObject.SetActive(true); });
        s.AppendCallback(() => { dailogBg.Find("content").gameObject.SetActive(true); });
        s.AppendCallback(() => { dailogBg.Find("QuitGameCancel").gameObject.SetActive(true); });
        s.AppendCallback(() => { dailogBg.Find("QuitGameConfirm").gameObject.SetActive(true); });
    }

    // 退出游戏对话框取消按钮
    public void QuitGameCancel()
    {
        // 获取QuitGame
        GameObject quitGame = GameObject.Find("Canvas/Dailog/QuitGame");
        // 获取对话框
        Transform dailogBg = quitGame.transform.Find("dailogBg");

        Image bgImage = dailogBg.GetComponent<Image>();
        Dissolve dissolve = new Dissolve();
        // 溶解背景
        var s = DOTween.Sequence();
        s.AppendCallback(() => { dailogBg.Find("title").gameObject.SetActive(false); });
        s.AppendCallback(() => { dailogBg.Find("content").gameObject.SetActive(false); });
        s.AppendCallback(() => { dailogBg.Find("QuitGameCancel").gameObject.SetActive(false); });
        s.AppendCallback(() => { dailogBg.Find("QuitGameConfirm").gameObject.SetActive(false); });
        s.Append(dissolve.MaterialDissolve(bgImage, 0.3f));
        // 隐藏对话框毛玻璃
        s.AppendCallback(() => { quitGame.SetActive(false); });
        // 隐藏对话框背景
        s.AppendCallback(() => { dailogBg.gameObject.SetActive(false); });
        s.Play();
    }

    public void QuitGameConfirm()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
                Application.Quit();
#endif
    }

    // 设置
    public void Setting()
    {

        GameObject backgroundVolume = GameObject.Find("Canvas/Dailog/Setting/background/content/Audio/backgroundVolume");
        Slider bgvSlider = backgroundVolume.transform.Find("Slider").GetComponent<Slider>();
        // 设置背景音乐值
        bgvSlider.value = PlayerPrefs.GetFloat("backgroundAudioVolume");
        TextMeshProUGUI bgvValue = backgroundVolume.transform.Find("value").GetComponent<TextMeshProUGUI>();
        bgvValue.text = (Math.Round(PlayerPrefs.GetFloat("backgroundAudioVolume"), 2) * 100).ToString(); ;

        // 获取logo、menu、FullCorner/setting
        GameObject logo = GameObject.Find("Canvas/MainPanel/Logo");
        GameObject menu = GameObject.Find("Canvas/MainPanel/Menu");
        GameObject fullCorner = GameObject.Find("Canvas/MainPanel/BackGround/FullCorner");
        GameObject setting = GameObject.Find("Canvas/Dailog/Setting");
        Transform background = setting.transform.Find("background");
        Transform content = background.Find("content");
        Image bgImg = background.GetComponent<Image>();
        // 隐藏logo、menu
        logo.SetActive(false);
        menu.SetActive(false);
        // 溶解FullCorner
        Image fullCornerImage = fullCorner.GetComponent<Image>();
        Dissolve dissolve = new Dissolve();
        var s = DOTween.Sequence();
        s.Append(dissolve.MaterialDissolve(fullCornerImage, 0.1f));
        s.AppendCallback(() => { setting.SetActive(true); });
        s.AppendCallback(() => { background.gameObject.SetActive(true); });
        s.Append(dissolve.MaterialManifested(bgImg, 0.3f));
        s.AppendCallback(() => { content.gameObject.SetActive(true); });
        s.Play();

    }

    // 回到游戏
    public void BackGame()
    {
        ESCMenu escMenu = GameObject.Find("Canvas").GetComponent<ESCMenu>();
        escMenu.CloseEscMenu();
    }

    // 保存设置
    public void SettingSave()
    {
        // 获取背景音乐值
        GameObject backgroundVolume = GameObject.Find("Canvas/Dailog/Setting/background/content/Audio/backgroundVolume/Slider");
        Slider bgvSlider = backgroundVolume.GetComponent<Slider>();
        // 保存背景音乐大小
        PlayerPrefs.SetFloat("backgroundAudioVolume", bgvSlider.value);
    }

    // 开始游戏
    public void StartGame()
    {
        // 隐藏光标
        Cursor.lockState = CursorLockMode.Locked;
        // 获取logo、menu、FullCorner、Loading、content对象
        GameObject logo = GameObject.Find("Canvas/MainPanel/Logo");
        GameObject menu = GameObject.Find("Canvas/MainPanel/Menu");
        Image fullCornerImage = GameObject.Find("Canvas/MainPanel/BackGround/FullCorner").GetComponent<Image>();
        GameObject loading = GameObject.Find("Canvas").transform.Find("Loading").gameObject;
        GameObject content = loading.transform.Find("Content").gameObject;

        // 隐藏logo、menu
        logo.SetActive(false);
        menu.SetActive(false);

        // 获取Image组件
        Image loadImg = loading.GetComponent<Image>();

        Dissolve dissolve = new Dissolve();

        var s = DOTween.Sequence();
        // 溶解FullCorner
        s.Append(dissolve.MaterialDissolve(fullCornerImage, 0.1f));
        // 显示Loading
        s.AppendCallback(() => { loading.SetActive(true); });
        s.Append(dissolve.MaterialManifested(loadImg, 0.5f));
        // 显示content
        s.AppendCallback(() => { content.SetActive(true); });
        s.AppendInterval(0.5f);
        // 加载场景
        s.AppendCallback(() =>
        {
            LoadScene sceneLoader = GameObject.Find("SceneLoader").GetComponent<LoadScene>();
            sceneLoader.StartLoading();
        });
        s.Play();

    }

    // 返回主菜单
    public void ReturnMainMenu()
    {
        GameObject loading = GameObject.Find("Canvas").transform.Find("Loading").gameObject;
        GameObject content = loading.transform.Find("Content").gameObject;
        // 获取Image组件
        Image loadImg = loading.GetComponent<Image>();

        Dissolve dissolve = new Dissolve();

        var s = DOTween.Sequence();
        // 隐藏ESC菜单
        ESCMenu escMenu = GameObject.Find("Canvas").GetComponent<ESCMenu>();
        escMenu.CloseEscMenu();
        // 显示Loading
        s.AppendCallback(() => { loading.SetActive(true); });
        s.Append(dissolve.MaterialManifested(loadImg, 0.5f));
        // 显示content
        s.AppendCallback(() => { content.SetActive(true); });
        s.AppendInterval(0.5f);
        // 加载场景
        s.AppendCallback(() =>
        {
            LoadScene sceneLoader = GameObject.Find("SceneLoader").GetComponent<LoadScene>();
            sceneLoader.StartLoading();
        });
        s.Play();
    }

    public void DestoryProp()
    {
        Renderer img = GameManager.Instance.WaitToDestoryProp.GetComponent<Renderer>();
        Light redLight = GameObject.Find("/Lights/RedLight").GetComponent<Light>();
        float _threshold;
        Material _material;
        // 材质初始化
        _material = new Material(img.material);
        img.material = _material;
        _material.SetFloat("_Blend", 0);

        // 使用DoTween控制溶解动画
        Tweener tweenerReturn = DOVirtual.Float(0, 1, 5f, value =>
        {
            _threshold = value;
            _material.SetFloat("_Blend", _threshold);
        }).SetEase(Ease.Linear).OnComplete(() =>
        {
            DOTween.To(() => redLight.range, x => redLight.range = x, 10f, 1f).From(0f);

            // 隐藏Preview
            GameObject Preview = DontDestroyHelper.FindInDontDestroy("/Canvas/Preview");
            Preview.SetActive(false);
            Cursor.lockState = CursorLockMode.Locked;
            // 获取震动对象
            CameraShake cameraShake = DontDestroyHelper.FindInDontDestroy("/Effect/Shake").GetComponent<CameraShake>();
            Camera camera = DontDestroyHelper.FindInDontDestroy("/Player/girls/Camera").GetComponent<Camera>();
            cameraShake.StartShake(camera, 0.5f);
            DOVirtual.DelayedCall(3f, () =>
            {
                GameObject BlackMark = DontDestroyHelper.FindInDontDestroy("/Canvas/BlackMark");
                BlackMark.SetActive(true);
                TextMeshProUGUI tmp = BlackMark.transform.Find("TheEnd").GetComponent<TextMeshProUGUI>();
                DOVirtual.DelayedCall(1f, () =>
                { // 一行代码解决方案
                    tmp.DOColor(new Color(tmp.color.r, tmp.color.g, tmp.color.b, 1f), 3f)
               .From(new Color(tmp.color.r, tmp.color.g, tmp.color.b, 0f));
                });
            });
        });


    }
}
