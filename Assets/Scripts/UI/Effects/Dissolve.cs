/*************************************************************************************
 * 文 件 名:   Dissolve.cs
 * 描    述:   溶解，显现效果
 * 版    本：  V1.0
 * 创 建 者：  16676
 * 创建时间：  2025/5/16 1:00
*************************************************************************************/
using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Dissolve {
    // 图片材质溶解消失
    public Tweener MaterialDissolve(Image img, float dissolveTime)
    {
        float _threshold;
        Material _material;
        // 材质初始化
        _material = new Material(img.material);
        img.material = _material;
        _material.SetFloat("_Threshold", 0);

        // 使用DoTween控制溶解动画
        Tweener tweenerReturn = DOVirtual.Float(0, 1, dissolveTime, value => {
            _threshold = value;
            _material.SetFloat("_Threshold", _threshold);
        }).SetEase(Ease.Linear);
        return tweenerReturn;
    }
    // 图片材质溶解显现
    public Tweener MaterialManifested(Image img, float dissolveTime)
    {
        float _threshold;
        Material _material;
        // 材质初始化
        _material = new Material(img.material);
        img.material = _material;
        _material.SetFloat("_Threshold", 1);
        // 使用DoTween控制溶解动画
        Tweener tweenerReturn = DOVirtual.Float(1, 0, dissolveTime, value => {
            _threshold = value;
            _material.SetFloat("_Threshold", _threshold);
        }).SetEase(Ease.Linear);
        return tweenerReturn;
    }
}
