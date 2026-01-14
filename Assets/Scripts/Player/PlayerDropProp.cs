using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PlayerDropProp : MonoBehaviour
{
    public GameObject projectilePrefab; // 预制体
    public Transform firePoint; // 投掷点
    public float throwForce = 5f; // 投掷力

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            // if (!TabManager.Instance.Backpack.Any(prop => prop.Name == "镇定剂")) return;
            //TabManager.Instance.Backpack.Remove(TabManager.Instance.Backpack.FirstOrDefault(p => p.Name == "镇定剂"));
            GameObject projectile = Instantiate(projectilePrefab, firePoint.position, firePoint.rotation); // 在投掷点实例化预制体
            Rigidbody rb = projectile.GetComponent<Rigidbody>(); // 获取刚体组件
            rb.AddForce(firePoint.forward * throwForce, ForceMode.Impulse); // 给刚体添加投掷力
        }
    }
}
