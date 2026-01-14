using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Init : MonoBehaviour
{
    void Start()
    {
        // 播放室外环境音
        AudioManager.Instance.SwitchToOutsideAmbience();
    }

}
