using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class PropClick : MonoBehaviour
{
    private GraphicRaycaster graphicRaycaster;
    private EventSystem eventSystem;
    public TextMeshProUGUI title;
    public TextMeshProUGUI desc;


    void Start()
    {
        // 获取必要的组件引用
        graphicRaycaster = GetComponentInParent<GraphicRaycaster>();
        eventSystem = EventSystem.current;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            // 检查是否点击了UI
            if (IsPointerOverUIElement())
            {
                OnClick();
            }
        }
    }

    private bool IsPointerOverUIElement()
    {
        // 创建一个指针事件数据
        PointerEventData eventData = new PointerEventData(eventSystem);
        eventData.position = Input.mousePosition;

        // 创建一个结果列表
        List<RaycastResult> results = new List<RaycastResult>();

        // 进行射线检测
        graphicRaycaster.Raycast(eventData, results);

        // 检查结果中是否包含当前对象
        foreach (RaycastResult result in results)
        {
            if (result.gameObject == gameObject)
            {
                return true;
            }
        }

        return false;
    }

    private void OnClick()
    {
        // 查询点击的物体的属性
        Prop prop = FindPropByName(gameObject.name);
        title.text = prop.Name;
        desc.text = prop.Description;
    }

    private Prop FindPropByName(string name)
    {
        foreach (Prop prop in TabManager.Instance.Backpack)
        {
            if (prop.Name == name)
            {
                return prop;
            }
        }
        return null;
    }
}