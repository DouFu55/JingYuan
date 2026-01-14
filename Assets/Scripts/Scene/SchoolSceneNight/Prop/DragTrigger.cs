using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DragTrigger : MonoBehaviour
{
    public GameObject PickUpPrompt;
    public GameObject Prop;
    public int QuestId;

    private void OnTriggerEnter(Collider other)
    {
        // 判断当前任务是否正确
        var currentQuest = QuestManager.Instance.CurrentQuest;
        if (currentQuest.Value.Id != QuestId) return;
        // 显示拾取提示
        PickUpPrompt.SetActive(true);
        // 设置为可拾取状态
        Prop.GetComponent<DragManager>().IsDrag = true;
    }
    private void OnTriggerExit(Collider other)
    {
        // 隐藏拾取提示
        PickUpPrompt?.SetActive(false);
        // 取消可拾取状态
        Prop.GetComponent<DragManager>().IsDrag = false;
    }
}
