using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class AwakeScreenEffect : MonoBehaviour
{
    public Shader shader;

    [Range(0f, 1f)]
    [Tooltip("苏醒进度")]
    public float progress;

    private Material material;

    void OnEnable()
    {
        // 确保shader有效
        if (shader == null || !shader.isSupported)
        {
            this.enabled = false;
            return;
        }
    }

    void OnDisable()
    {
        // 只在编辑器模式下销毁材质
        if (!Application.isPlaying && material != null)
        {
            // 使用正确的方式销毁临时材质
            DestroyImmediate(material, true);
            material = null;
        }
    }

    void OnDestroy()
    {
        // 在游戏运行时，在对象销毁时销毁材质
        if (Application.isPlaying && material != null)
        {
            Destroy(material);
            material = null;
        }
    }

    void OnRenderImage(RenderTexture src, RenderTexture dest)
    {
        if (shader == null || !shader.isSupported)
        {
            Graphics.Blit(src, dest);
            return;
        }

        // 延迟创建材质直到需要使用时
        if (material == null)
        {
            material = new Material(shader);
            material.hideFlags = HideFlags.HideAndDontSave; // 使用更强的隐藏标志
        }

        material.SetFloat("_Progress", progress);
        Graphics.Blit(src, dest, material);
    }
}
