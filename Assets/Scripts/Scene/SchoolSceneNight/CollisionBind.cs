using UnityEngine;

public class CollisionBind : MonoBehaviour
{
    private CollisionHandle collisionHandle;

    void Start()
    {
        // 获取CollisionHandle组件
        collisionHandle = GameObject.Find("CollisionHandle").GetComponent<CollisionHandle>();

        // 安全检测
        if (collisionHandle == null)
        {
            Debug.LogError($"未找到CollisionHandle组件，请确保该脚本已挂载到{gameObject.name}上");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log(gameObject.name);
        if (other.name == "PropErlenmeyerFlasks(Clone)") return;
        // 安全调用
        if (collisionHandle != null)
        {
            if (gameObject.name == "SchoolGates")
            {
                collisionHandle.SchoolGates();
                Destroy(gameObject);
            }
            else if (gameObject.name == "SchoolBuildingGates")
            {
                collisionHandle.SchoolBuildingGates();
                Destroy(gameObject);
            }
            else if (gameObject.name == "CloseGroundFloorAllDoorR")
            {
                collisionHandle.CloseGroundFloorAllDoorR();
                Destroy(gameObject);
            }
            else if (gameObject.name == "CloseGroundFloorAllDoorL")
            {
                collisionHandle.CloseGroundFloorAllDoorL();
                Destroy(gameObject);
            }
            else if (gameObject.name == "CloseSecondFloorAllDoorR")
            {
                collisionHandle.CloseSecondFloorAllDoorR();
                Destroy(gameObject);
            }
            else if (gameObject.name == "CloseSecondFloorAllDoorL")
            {
                collisionHandle.CloseSecondFloorAllDoorL();
                Destroy(gameObject);
            }
            else if (gameObject.name == "ArtClassroom")
            {
                collisionHandle.ArtClassroom(gameObject);
                gameObject.GetComponent<BoxCollider>().enabled = false;
            }
            else if (gameObject.name == "EaselMArea")
            {
                collisionHandle.EaselMArea(other.gameObject);
            }
            else if (gameObject.name == "EaselLArea")
            {
                collisionHandle.EaselLArea(other.gameObject);
            }
            else if (gameObject.name == "EaselRArea")
            {
                collisionHandle.EaselRArea(other.gameObject);
            }
            else if (gameObject.name == "ChemistryRoomDoor")
            {
                if (QuestManager.Instance.CurrentQuest.Value.Id != 9) return;
                collisionHandle.OpenChemistryRoomDoor(gameObject);

            }
            else if (gameObject.name == "ChemistryRoom")
            {
                collisionHandle.ChemistryRoom(gameObject);
            }
            else if (gameObject.name == "PrincipalsOfficeRoom")
            {
                collisionHandle.PrincipalsOfficeRoom();
                Destroy(gameObject);
            }
            else if (gameObject.name == "EnterGym")
            {
                if (QuestManager.Instance.CurrentQuest.Value.Id != 11) return;
                if (other.name != "girls") return;
                collisionHandle.EnterGym();
                Destroy(gameObject);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (gameObject.name == "EaselMArea")
        {
            GameManager.Instance.EaselMStatus = false;
        }
        else if (gameObject.name == "EaselLArea")
        {
            GameManager.Instance.EaselLStatus = false;
        }
        else if (gameObject.name == "EaselRArea")
        {
            GameManager.Instance.EaselRStatus = false;
        }
    }
}

