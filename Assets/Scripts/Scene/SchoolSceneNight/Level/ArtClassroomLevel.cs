using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArtClassroomLevel : MonoBehaviour
{
    [SerializeField]
    private List<Light> lights = new List<Light>(); // 确保初始化

    void Start()
    {
        CleanLightList(); // 启动时自动清理
    }

    public void TurnOnAllLights()
    {
        CleanLightList(); // 操作前先清理

        foreach (var light in lights)
        {
            // 添加范围保护
            light.range = Mathf.Clamp(4f, 0.1f, 20f);
        }
    }

    public void TurnOffAllLights()
    {
        CleanLightList(); // 操作前先清理
        float time = 0f;
        foreach (var light in lights)
        {
            time += 0.5f;
            // 添加范围保护
            //light.range = Mathf.Clamp(0f, 0.1f, 20f);
            StartCoroutine(turnOff(time,light));
        }
        time = 0f;
    }

    // 自动清理无效引用
    private void CleanLightList()
    {
        for (int i = lights.Count - 1; i >= 0; i--)
        {
            if (lights[i] == null)
            {
                lights.RemoveAt(i);
            }
        }
    }

    IEnumerator turnOff(float sec,Light light)
    {
        yield return new WaitForSeconds(sec);
        light.range = Mathf.Clamp(0f, 0.1f, 20f);
    }
}