using System.Collections.Generic;
using UnityEngine;

public class TabManager : MonoBehaviour
{
    // 单例实例
    private static TabManager _instance;

    // 公共静态访问器
    public static TabManager Instance
    {
        get
        {
            // 如果实例不存在，尝试查找或创建
            if (_instance == null)
            {
                _instance = FindAnyObjectByType<TabManager>();

                // 如果场景中没有，则新建一个
                if (_instance == null)
                {
                    GameObject go = new GameObject("TabManager");
                    _instance = go.AddComponent<TabManager>();
                    DontDestroyOnLoad(go); // 跨场景保留
                }
            }
            return _instance;
        }
    }

    // 游戏背包
    public List<Prop> Backpack = new List<Prop>();


    // Awake 确保唯一性
    private void Awake()
    {
        // 防止重复实例
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);
    }


}