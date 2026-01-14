using System.Collections;
using UnityEngine;

public class ParticleCollisionDetector : MonoBehaviour
{
    private new ParticleSystem particleSystem;

    void Start()
    {
        particleSystem = GetComponent<ParticleSystem>();
    }

    // 粒子碰撞回调函数
    void OnParticleCollision(GameObject other)
    {
        if (other.CompareTag("Ghost"))
        {
            Debug.Log("怪物触碰到烟雾弹");
            // 减速怪物
            other.GetComponent<GhostController>().SetSpeed(1.5f);
            StartCoroutine(recoverSpeed(other));
        }
    }

    IEnumerator recoverSpeed(GameObject obj)
    {
        yield return new WaitForSeconds(10f);
        obj.GetComponent<GhostController>().SetSpeed(3f);
    }
}