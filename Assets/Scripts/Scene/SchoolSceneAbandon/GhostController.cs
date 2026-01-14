using UnityEngine;
using UnityEngine.AI;

public class GhostController : MonoBehaviour
{
    public bool IsFllow = false;
    public GameObject target;
    private NavMeshAgent agent;

    [Header("Movement Settings")]
    public float speed = 3.5f;
    public float stoppingDistance = 1f;

    [Header("Rotation Settings")]
    public float rotationSpeed = 360f;
    public float minRotationDistance = 0.5f;
    public float rotationOffset = -90f; // 新增：模型旋转偏移（度）

    [Header("Debug")]
    public bool showDirectionGizmos = true;
    public Color gizmoColor = Color.magenta;

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.speed = speed;
        agent.stoppingDistance = stoppingDistance;
        agent.updateRotation = false; // 禁用NavMeshAgent的自动旋转
    }

    void Update()
    {
        if (target != null && agent.isActiveAndEnabled)
        {
            // 只有目标位置变化超过阈值时才更新路径
            if (Vector3.Distance(agent.destination, target.transform.position) > 0.5f)
            {
                agent.SetDestination(target.transform.position);
            }

            // 手动控制旋转
            HandleRotation();
        }
    }

    // 手动旋转处理（带偏移修正）
    private void HandleRotation()
    {
        if (agent.pathPending || agent.remainingDistance < minRotationDistance)
            return;

        // 获取方向向量
        Vector3 direction = (agent.steeringTarget - transform.position).normalized;

        // 忽略Y轴差异，保持水平旋转
        direction.y = 0;

        // 确保方向有效（非零向量）
        if (direction.magnitude > 0.01f)
        {
            // 创建基础朝向旋转
            Quaternion baseRotation = Quaternion.LookRotation(direction);

            // 应用旋转偏移
            Quaternion offsetRotation = Quaternion.Euler(0, rotationOffset, 0);
            Quaternion targetRotation = baseRotation * offsetRotation;

            // 平滑旋转
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }
    }

    // 设置移动速度
    public void SetSpeed(float newSpeed)
    {
        agent.speed = newSpeed;
    }

    // 设置旋转速度
    public void SetRotationSpeed(float newSpeed)
    {
        rotationSpeed = newSpeed;
    }

    // 设置旋转偏移（度）
    public void SetRotationOffset(float offset)
    {
        rotationOffset = offset;
    }

    // 向左增加旋转偏移（度）
    public void AddRotationOffset(float offset)
    {
        rotationOffset += offset;
        rotationOffset = Mathf.Repeat(rotationOffset, 360); // 保持在0-360范围内
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Trigger entered: " + other.name);
        // 场景加载逻辑（取消注释后使用）
        //LoadScene sceneLoader = GameObject.Find("SceneLoader").GetComponent<LoadScene>();
        //sceneLoader.StartLoading();
    }

    // 调试可视化
    private void OnDrawGizmos()
    {
        if (!showDirectionGizmos || !Application.isPlaying || !agent.isActiveAndEnabled)
            return;

        Gizmos.color = gizmoColor;

        // 绘制当前朝向
        Vector3 forwardEnd = transform.position + transform.forward * 2f;
        Gizmos.DrawLine(transform.position, forwardEnd);
        Gizmos.DrawSphere(forwardEnd, 0.2f);

        // 绘制目标方向
        if (target != null)
        {
            Vector3 targetDir = (target.transform.position - transform.position).normalized;
            Vector3 targetEnd = transform.position + targetDir * 1.5f;
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(transform.position, targetEnd);
        }

        // 绘制路径点方向
        if (agent.hasPath)
        {
            Gizmos.color = Color.cyan;
            for (int i = 0; i < agent.path.corners.Length - 1; i++)
            {
                Gizmos.DrawLine(agent.path.corners[i], agent.path.corners[i + 1]);
            }
        }
    }
}