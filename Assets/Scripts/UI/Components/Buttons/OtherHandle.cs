/*************************************************************************************
 * 文 件 名:   OtherHandle.cs
 * 描    述:   设置页面事件
 * 版    本：  V1.0
 * 创 建 者：  16676
 * 创建时间：  2025/5/16 18:46
*************************************************************************************/
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;

public class OtherHandle : MonoBehaviour
{
    // 音量条事件
    public void BackgroundVolumeSilderChange(float volumeValue)
    {
        GameObject backgroundVolume = GameObject.Find("Canvas/Dailog/Setting/background/content/Audio/backgroundVolume");
        TextMeshProUGUI value = backgroundVolume.transform.Find("value").GetComponent<TextMeshProUGUI>();
        value.text = (Math.Round(volumeValue, 2) * 100).ToString();
        Debug.Log(volumeValue);
    }
}
