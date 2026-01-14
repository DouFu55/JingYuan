using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class InitScene : MonoBehaviour
{
    // Õ£ÑÛÐ§¹û
    public AwakeScreenEffect AwakeEffect;

    private void Awake()
    {
    }

    void Start()
    {
        DOVirtual.DelayedCall(1f, () =>
        {
            // ÕöÑÛ¶¯»­
            DOTween.To(() => AwakeEffect.progress, x => AwakeEffect.progress = x, 1, 1);
            StartCoroutine(BackNightCcene());
        });
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // »Øµ½Ò¹Íí³¡¾°
    IEnumerator BackNightCcene()
    {
        yield return new WaitForSeconds(10f);
        // ±ÕÑÛ¶¯»­
        DOTween.To(() => AwakeEffect.progress, x => AwakeEffect.progress = x, 0, 1);
        DOVirtual.DelayedCall(2f, () => { InvisibleSceneLoader.Instance.ReturnToPreviousScene(); });
        
    }
}
