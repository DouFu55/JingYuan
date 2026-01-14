using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DragManager : MonoBehaviour
{
    // 当前状态是否可以拖动
    public bool IsDrag = false;
    // 拖动提示图标
    public GameObject PickupPrompt;
    // 可拖动材质
    public Material PickupMaterial;
    // 提示材质
    public Material PropMaterial;
    // 人物拖动位置
    public GameObject DragPosition;

    public Transform EaselParent;

    // 是否正在拖动
    private bool isDragging = false;
    // 原始父物体
    private Transform originalParent;
    // 原始位置
    private Vector3 originalPosition;
    // 原始旋转
    private Quaternion originalRotation;
    // 刚体组件
    private Rigidbody rb;

    private void Start()
    {
        // 获取刚体组件
        rb = GetComponent<Rigidbody>();
    }

    // 拾取道具
    public void PickUpProp()
    {
        // 判断是否可被拖动
        if (IsDrag && !isDragging && rb != null)
        {
            // 记录原始信息
            originalParent = transform.parent;
            originalPosition = transform.position;
            originalRotation = transform.rotation;

            // 设置为拖动状态
            isDragging = true;

            // 禁用刚体物理效果
            rb.isKinematic = true;

            // 将物体设置为DragPosition的子物体，使其跟随移动
            transform.SetParent(DragPosition.transform);
            transform.localPosition = Vector3.zero;
            transform.localRotation = Quaternion.identity;

            Debug.Log($"已拾取物体: {gameObject.name}");
        }
    }

    // 放置道具
    public void PlaceProp()
    {
        // 判断是否正在拖动
        if (isDragging && rb != null)
        {
            // 移除父物体关系，物体留在当前位置
            transform.SetParent(EaselParent);

            // 启用刚体物理效果
            rb.isKinematic = false;

            // 重置拖动状态
            isDragging = false;

            Debug.Log($"已放置物体: {gameObject.name}");
        }
    }

    // 取消拾取（恢复到原始位置）
    public void CancelPickup()
    {
        if (isDragging && rb != null)
        {
            // 恢复到原始状态
            transform.SetParent(EaselParent);
            transform.position = originalPosition;
            transform.rotation = originalRotation;

            // 启用刚体物理效果
            rb.isKinematic = false;

            // 重置拖动状态
            isDragging = false;

            Debug.Log($"已取消拾取: {gameObject.name}");
        }
    }

    // 显示拖动提示
    public void ShowPickUpPrompt()
    {
        // 判断当前是否为可拖动状态
        if (IsDrag && !isDragging)
        {
            List<Material> materials = new List<Material>();
            materials.Add(PickupMaterial);
            // 如果可被拖动，修改拖动图标
            PickupPrompt.GetComponent<MeshRenderer>().SetMaterials(materials);
        }
    }

    // 隐藏拖动提示
    public void ShowPropPrompt()
    {
        // 判断当前是否为可拖动状态
        if (IsDrag && !isDragging)
        {
            List<Material> materials = new List<Material>();
            materials.Add(PropMaterial);
            // 如果可被拖动，修改拖动图标
            PickupPrompt.GetComponent<MeshRenderer>().SetMaterials(materials);
        }
    }
}
