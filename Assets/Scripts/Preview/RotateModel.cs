using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class RotateModel : MonoBehaviour
{
    // 模型Transform
    public Transform modelTransform;
    // 当前是否旋转
    private bool isRotate;

    // 鼠标按下的起始点
    private Vector3 startPoint;
    // 鼠标按下时的模型角度
    private Vector3 startAngle;

    // 面板
    public GameObject PreviewPanel;

    // 拖动灵敏度
    public float rotateScale = 0.5f;

    void Update()
    {
        // 判断鼠标是否位于Previe界面按下且不处于拖动状态
        if(Input.GetMouseButtonDown(0) && !isRotate && PreviewPanel.activeSelf)
        {
            isRotate = true;
            // 记录鼠标起始点
            startPoint = Input.mousePosition;
            // 记录模型旋转角度
            startAngle = modelTransform.eulerAngles;

        }
        // 松开鼠标
        if (Input.GetMouseButtonUp(0))
        {
            // 拖动结束
            isRotate = false;
        }
        // 进入旋转状态时候
        if (isRotate)
        {
            // 获取当前鼠标位置
            var currentPoint = Input.mousePosition;
            // 记录x轴的变化
            var x = startPoint.x - currentPoint.x;
            var y = currentPoint.y -startPoint.y;
            modelTransform.eulerAngles = startAngle + new Vector3(y*rotateScale, x * rotateScale, 0);
        }
    }
}
