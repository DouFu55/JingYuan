/*************************************************************************************
 * 文 件 名:   Audio.cs
 * 描    述:   主菜单场景背景音乐
 * 版    本：  V1.0
 * 创 建 者：  16676
 * 创建时间：  2025/5/15 20:56
*************************************************************************************/
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Main_Menu_Audio : MonoBehaviour
{
    private void Awake()
    {
        // 开始播放主菜单阴乐
        AudioSource audioSource = transform.GetComponent<AudioSource>();
        // 设置音量
        // Todo：从配置文件中读取音量大小
        audioSource.volume = 0.088f;
        audioSource.Play();
    }
}
