using System.Collections;
using UnityEngine;
using TMPro;
using DG.Tweening;

public class Notice : MonoBehaviour
{
    [SerializeField] private RectTransform NoticePanel;
    [SerializeField] private TextMeshProUGUI Title;
    [SerializeField] private TextMeshProUGUI Content;
    [SerializeField] private AudioSource NoticeAudio;

    public void ShowNotice(string title, string content, bool playAudio, float showSecond, float staySecond)
    {
        HideNotice(showSecond);
        DOVirtual.DelayedCall(showSecond, () =>
        {
            Title.text = title;
            Content.text = content;
            NoticePanel.DOAnchorPos(new Vector3(620, 375, 0), showSecond);
            if (playAudio)
                NoticeAudio.Play();
            StartCoroutine(AutoHide(staySecond, showSecond));
        });
        
    }

    private IEnumerator AutoHide(float sec, float hideSec)
    {
        yield return new WaitForSeconds(sec);
        NoticePanel.DOAnchorPos(new Vector3(1340, 375, 0), hideSec);
    }

    public void HideNotice(float hideSecond)
    {
        NoticePanel.DOAnchorPos(new Vector3(1340, 375, 0), hideSecond);
    }
}