using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
public class NoticeManager : MonoBehaviour
{
    // 单例实例
    private static NoticeManager _instance;

    // 公共静态访问器
    public static NoticeManager Instance
    {
        get
        {
            // 如果实例不存在，尝试查找或创建
            if (_instance == null)
            {
                _instance = FindAnyObjectByType<NoticeManager>();

                // 如果场景中没有，则新建一个
                if (_instance == null)
                {
                    GameObject go = new GameObject("NoticeManager");
                    _instance = go.AddComponent<NoticeManager>();
                    DontDestroyOnLoad(go); // 跨场景保留
                }
            }
            return _instance;
        }
    }



    public RectTransform Notice = GameObject.Find("Canvas/Notice").GetComponent<RectTransform>();
    public TextMeshProUGUI Title = GameObject.Find("Canvas/Notice/Title").GetComponent<TextMeshProUGUI>();
    public TextMeshProUGUI Content = GameObject.Find("Canvas/Notice/Content").GetComponent<TextMeshProUGUI>();
    public AudioSource NoticeAudio = GameObject.Find("Canvas/Notice/NoticeAudio").GetComponent<AudioSource>();

    // Awake 确保唯一性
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
    }

    public void ShowNotice(string title, string content, bool playAudio, float showSecond, float staySecond)
    {
        Debug.Log(Notice);
        Title.text = title;
        Content.text = content;
        Notice.DOAnchorPos(new Vector3(620, 375, 0), showSecond);
        if (playAudio)
            NoticeAudio.Play();
        StartCoroutine(AutoHide(staySecond, showSecond));
    }

    public void HideNotice(float hideSecond)
    {
        Notice.DOAnchorPos(new Vector3(1340, 375, 0), hideSecond);
    }

    IEnumerator AutoHide(float sec, float hidSec)
    {
        yield return new WaitForSeconds(sec);
        HideNotice(hidSec);
    }
}