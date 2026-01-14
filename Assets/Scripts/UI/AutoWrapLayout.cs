using UnityEngine;
using UnityEngine.UI;

[ExecuteAlways]
public class AutoWrapLayout : LayoutGroup
{
    public float spacingX = 10;
    public float spacingY = 10;
    public float itemWidth = 150;  // 子项固定宽度
    public float itemHeight = 150;  // 子项固定高度

    // 标记是否正在设置布局，防止递归
    private bool isSettingLayout = false;

    public override void CalculateLayoutInputHorizontal()
    {
        base.CalculateLayoutInputHorizontal();
        CalculateLayoutInput();
    }

    public override void CalculateLayoutInputVertical()
    {
        CalculateLayoutInput();
    }

    public override void SetLayoutHorizontal()
    {
        SetLayout();
    }

    public override void SetLayoutVertical()
    {
        SetLayout();
    }

    void CalculateLayoutInput()
    {
        float minWidth = padding.horizontal;
        float minHeight = padding.vertical;

        if (rectChildren.Count > 0)
        {
            float containerWidth = rectTransform.rect.width - padding.horizontal;
            int itemsPerRow = Mathf.Max(1, Mathf.FloorToInt((containerWidth + spacingX) / (itemWidth + spacingX)));
            int rows = Mathf.CeilToInt((float)rectChildren.Count / itemsPerRow);

            minWidth += itemWidth;
            minHeight += rows * itemHeight + (rows - 1) * spacingY;
        }

        SetLayoutInputForAxis(minWidth, minWidth, -1, 0);
        SetLayoutInputForAxis(minHeight, minHeight, -1, 1);
    }

    void SetLayout()
    {
        // 防止递归调用
        if (isSettingLayout)
            return;

        isSettingLayout = true;

        try
        {
            if (rectChildren.Count == 0)
                return;

            float containerWidth = rectTransform.rect.width - padding.left - padding.right;
            float xPos = padding.left;
            float yPos = padding.top;
            float currentRowHeight = 0;

            for (int i = 0; i < rectChildren.Count; i++)
            {
                RectTransform child = rectChildren[i];
                float childWidth = itemWidth;
                float childHeight = itemHeight;

                if (xPos + childWidth > containerWidth && i > 0)
                {
                    xPos = padding.left;
                    yPos += currentRowHeight + spacingY;
                    currentRowHeight = 0;
                }

                SetChildAlongAxis(child, 0, xPos, childWidth);
                SetChildAlongAxis(child, 1, yPos, childHeight);

                xPos += childWidth + spacingX;
                if (childHeight > currentRowHeight)
                    currentRowHeight = childHeight;
            }

            float totalHeight = yPos + currentRowHeight + padding.bottom;

            // 只在高度变化时更新，避免不必要的重建
            if (!Mathf.Approximately(rectTransform.rect.height, totalHeight))
            {
                rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, totalHeight);
                // 移除了导致递归的 LayoutRebuilder 调用
            }
        }
        finally
        {
            isSettingLayout = false;
        }
    }
}