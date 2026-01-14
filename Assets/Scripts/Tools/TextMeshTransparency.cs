using System.Collections;
using UnityEngine;

[RequireComponent(typeof(MeshRenderer))]
public class TextMeshTransparency : MonoBehaviour
{
    [Range(0, 1)]
    public float textAlpha = 0f;
    
    private Material textMaterial;
    private Color originalColor;

    void Start()
    {
        // 获取材质实例（避免修改原始材质）
        MeshRenderer renderer = GetComponent<MeshRenderer>();
        textMaterial = renderer.material;
        originalColor = textMaterial.GetColor("_Color");
        
        // 初始设置
        SetAlpha(textAlpha);
    }

    void Update()
    {
        // 实时更新透明度（可选）
        if (textMaterial != null)
        {
            SetAlpha(textAlpha);
        }
    }
    
    public void SetAlpha(float alpha)
    {
        if (textMaterial == null) return;
        
        // 设置材质属性
        textMaterial.SetFloat("_Alpha", alpha);
        
        // 同时更新颜色Alpha（如果需要）
        Color newColor = originalColor;
        newColor.a = alpha;
        textMaterial.SetColor("_Color", newColor);
    }
    
    // 淡入淡出效果
    public void FadeTo(float targetAlpha, float duration)
    {
        StartCoroutine(FadeCoroutine(targetAlpha, duration));
    }
    
    private IEnumerator FadeCoroutine(float targetAlpha, float duration)
    {
        float startAlpha = textAlpha;
        float elapsed = 0;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            textAlpha = Mathf.Lerp(startAlpha, targetAlpha, elapsed / duration);
            SetAlpha(textAlpha);
            yield return null;
        }
        
        textAlpha = targetAlpha;
    }
    
    void OnDestroy()
    {
        // 清理动态创建的材质
        if (textMaterial != null && Application.isPlaying)
        {
            Destroy(textMaterial);
        }
    }
}