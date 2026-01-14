using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    // 上一个道具的对象
    private GameObject LastProp;
    // 当前拾取对象
    private GameObject NowDrag;

    [Header("射线设置")]
    [Tooltip("需要穿透的图层（如UI提示）")]
    public LayerMask ignoreLayers; // 在Inspector中设置需要忽略的图层

    void Update()
    {
        // 创建图层掩码：忽略指定的图层
        int layerMask = ~ignoreLayers.value;

        // 射线检测（添加图层过滤）
        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hitInfo;

        // 使用图层掩码进行射线检测
        if (Physics.Raycast(ray, out hitInfo, Mathf.Infinity, layerMask))
        {
            Debug.DrawLine(transform.position, hitInfo.point, Color.yellow);

            // 判断物体是否为道具
            if (hitInfo.collider.gameObject.tag == "PropPickUp")
            {
                // 储存道具对象
                LastProp = hitInfo.collider.gameObject;
                // 显示拾取提示
                hitInfo.collider.gameObject.GetComponent<PickUpManager>()?.ShowPickUpPrompt();
            }
            else if (hitInfo.collider.gameObject.tag == "PropDrag")
            {
                // 储存道具对象
                LastProp = hitInfo.collider.gameObject;
                // 显示拾取提示
                hitInfo.collider.gameObject.GetComponent<DragManager>()?.ShowPickUpPrompt();
            }
            else
            {
                // 否则恢复提示为道具提示
                // 判断上一个储存的对象是否为Prop
                if (LastProp != null && LastProp.tag == "PropPickUp")
                {
                    LastProp.GetComponent<PickUpManager>().ShowPropPrompt();
                    // 清除物体对象
                    LastProp = null;
                }
                if (LastProp != null && LastProp.tag == "PropDrag")
                {
                    LastProp.GetComponent<DragManager>().ShowPropPrompt();
                    // 清除物体对象
                    LastProp = null;
                }
            }
        }

        // 按下拾取按键
        if (Input.GetKeyDown(KeyCode.E))
        {
            Ray pickUpray = new Ray(transform.position, transform.forward);
            RaycastHit PropInfo;

            // 使用相同的图层掩码进行拾取检测
            if (Physics.Raycast(pickUpray, out PropInfo, Mathf.Infinity, layerMask))
            {
                Debug.Log(PropInfo.collider.gameObject);
                Debug.Log(QuestManager.Instance.CurrentQuest.Value.Id);
                // 判断物体是否为道具
                if (PropInfo.collider.gameObject.tag == "PropPickUp")
                {
                    // 拾取道具
                    PropInfo.collider.gameObject.GetComponent<PickUpManager>().PickUpProp();
                }
                else if (PropInfo.collider.gameObject.tag == "PropDrag")
                {
                    NowDrag = PropInfo.collider.gameObject;
                    PropInfo.collider.gameObject.GetComponent<DragManager>().PickUpProp();
                }
            }
        }

        // 添加空引用检查，防止NowDrag为null时出错
        if (NowDrag != null && Input.GetKeyUp(KeyCode.E) && NowDrag.tag == "PropDrag")
        {
            NowDrag.GetComponent<DragManager>().PlaceProp();
        }
    }
}