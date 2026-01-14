using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;


public class LoadScene : MonoBehaviour
{
    public GameObject progressObj;
    public Slider slider;
    public string sceneName;

    public void StartLoading()
    {
        slider.value = 0;
        StartCoroutine(LoadSceneAsync(slider));
    }

    IEnumerator LoadSceneAsync(Slider slider)
    {
        Debug.Log("开始加载场景");
        TextMeshProUGUI progress = progressObj.GetComponent<TextMeshProUGUI>();
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
        operation.allowSceneActivation = false;

        // 模拟加载进度（实际加载可能更快）
        float fakeProgress = 0f;
        while (fakeProgress < 1f)
        {
            fakeProgress += Time.deltaTime * 0.5f; // 控制模拟速度
            slider.value = fakeProgress;

            // 更新百分比文本显示
            if (progress != null)
            {
                int percentage = Mathf.RoundToInt(fakeProgress * 100);
                progress.text = $"{percentage}%";
            }

            yield return null;
        }

        // 确保显示100%
        if (progress != null)
        {
            progress.text = "100%";
        }

        // 实际激活场景
        operation.allowSceneActivation = true;
    }
}