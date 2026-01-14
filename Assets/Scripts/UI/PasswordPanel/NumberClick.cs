using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class NumberClick : MonoBehaviour
{
    private GraphicRaycaster graphicRaycaster;
    private EventSystem eventSystem;
    private string password = "";

    public TextMeshProUGUI PwdScreen;
    public GameObject PasswordPanel;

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
        if (gameObject.name != "Confirm" && gameObject.name!= "Close")
        {
            password = PwdScreen.text;
            password += gameObject.name;
            PwdScreen.text = password;
        }
        if(gameObject.name == "Close")
        {
            password = "";
            PwdScreen.text = password;
            PasswordPanel.SetActive(false);
            GameManager.Instance.PlayerPush = false;
            Cursor.lockState = CursorLockMode.Locked;
        }
        if (gameObject.name == "Confirm")
        {
            PasswordPanel UnlockingCabinet = PasswordPanel.GetComponent<PasswordPanel>();
            // 校验密码
            if (PwdScreen.text == UnlockingCabinet.NowUnlockingPassword)
            {
                GameObject door = UnlockingCabinet.NowUnlockingCabinet.transform.Find("main/Door").gameObject;
                // 打开柜门
                if (UnlockingCabinet.NowUnlockingCabinet.name == "PropCabinetGym")
                {
                    door.transform.DORotate(new Vector3(0f, -10f, 0f), 1f).SetEase(Ease.OutBack);
                    door.GetComponent<AudioSource>().Play();
                }
                else if (UnlockingCabinet.NowUnlockingCabinet.name == "PropCabinetGymPrincipalsOffice")
                {
                    door.transform.DORotate(new Vector3(0f, -200f, 0f), 1f).SetEase(Ease.OutBack);
                    door.GetComponent<AudioSource>().Play();
                }
                else
                {
                    door.transform.DORotate(new Vector3(0f, 50f, 0f), 1f).SetEase(Ease.OutBack);
                    door.GetComponent<AudioSource>().Play();
                }
                    
                // 隐藏面板
                PasswordPanel.SetActive(false);
                // 恢复参数
                UnlockingCabinet.NowUnlockingCabinet.transform.Find("Collider").gameObject.SetActive(false);
                UnlockingCabinet.NowUnlockingCabinet.transform.Find("Prompt").gameObject.SetActive(false);
                UnlockingCabinet.NowUnlockingCabinet.GetComponent<BoxCollider>().enabled = false;
                password = "";
                PwdScreen.text = "";
                UnlockingCabinet.NowUnlockingPassword = "";
                UnlockingCabinet.NowUnlockingCabinet = null;
                // 解除暂停
                GameManager.Instance.PlayerPush = false;
                // 锁定鼠标
                Cursor.lockState = CursorLockMode.Locked;
                // 设置下一个任务
                QuestManager.Instance.SetCurrentQuest(9);
            }
            else
            {
                // 隐藏密码显示框
                PasswordPanel.transform.Find("PwdScreen/Pwd").gameObject.SetActive(false);
                // 显示错误提示框
                PasswordPanel.transform.Find("PwdScreen/Error").gameObject.SetActive(true);
                StartCoroutine(ErrMsg());
            }
        }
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

    IEnumerator ErrMsg()
    {
        yield return new WaitForSeconds(0.5f);
        // 隐藏密码显示框
        PasswordPanel.transform.Find("PwdScreen/Pwd").gameObject.SetActive(true);
        // 显示错误提示框
        PasswordPanel.transform.Find("PwdScreen/Error").gameObject.SetActive(false);
    }
}
