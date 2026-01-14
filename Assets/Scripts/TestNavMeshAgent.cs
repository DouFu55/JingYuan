using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class TestNavMeshAgent : MonoBehaviour
{
    private NavMeshAgent agent1;
    [SerializeField] private float maxSampleDistance = 1.0f;
    [SerializeField] private LayerMask raycastLayerMask = ~0;
    public Camera mainCamera; // 缓存主相机引用

    void Start()
    {
        agent1 = GetComponent<NavMeshAgent>();
        if (agent1 == null)
        {
            Debug.LogError("NavMeshAgent component not found on this GameObject!");
        }

    }

    void Update()
    {
        // 如果缺少必要组件，提前返回
        if (agent1 == null || mainCamera == null) return;

        if (Input.GetMouseButtonDown(0))
        {
            // 使用缓存的主相机引用
            Ray ray1 = mainCamera.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray1, out hit, Mathf.Infinity, raycastLayerMask))
            {
                Vector3 point1 = hit.point;
                NavMeshHit navHit;

                if (NavMesh.SamplePosition(point1, out navHit, maxSampleDistance, NavMesh.AllAreas))
                {
                    agent1.SetDestination(navHit.position);
                }
                else
                {
                    Debug.LogWarning("Target position not on NavMesh: " + point1);
                }
            }
        }
    }
}