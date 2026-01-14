using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChemistryRoomLevel : MonoBehaviour
{
    public Light firstLight;
    public Light corridorLight;
    public void TurnOnLight()
    {
        firstLight.range = Mathf.Clamp(12f, 0.1f, 20f);
    }
    public void TurnOffCorridorLight()
    {
        corridorLight.range = Mathf.Clamp(0f, 0.1f, 20f);
    }

    // 渐变到红色（带强度变化）
    public void ChangeLightColorToRed()
    {
        DontDestroyOnLoad(firstLight.gameObject);
        if (firstLight == null) return;

        // 同时改变颜色和强度
        DOTween.Sequence()
            .Append(
                DOTween.To(
                    () => firstLight.color,
                    x => firstLight.color = x,
                    Color.red,
                    5f
                )
            )
            .Join(
                DOTween.To(
                    () => firstLight.intensity,
                    x => firstLight.intensity = x,
                    5f,
                    5f
                )
            )
            .SetEase(Ease.InOutCubic)
            .OnComplete(() =>{DOTween.To(
            () => firstLight.range, // 获取当前值
            (x) => firstLight.range = x, // 设置新值
            0, // 目标值
            3f // 动画时间
        );
                Debug.Log("灯光变化完成");
            });
    }
}
