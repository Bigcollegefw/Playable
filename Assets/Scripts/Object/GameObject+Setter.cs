using System;
using UnityEngine;
using Animation = UnityEngine.Animation;

public static class GameObjectSetter
{
    public static void setActiveByCheck(this GameObject go, bool isActive)
    {
        if (go == null)
        {
            return;
        }
        if (go.activeSelf == isActive)
        {
            return;
        }

        go.SetActive(isActive);
    }

    /// <summary>
    /// 设置显示状态，控制可见性、交互性和射线检测
    /// </summary>
    /// <param name="go">目标游戏对象</param>
    /// <param name="isShow">是否显示：true=显示且可交互，false=隐藏且不可交互</param>
    public static GameObject setCanvasShow(this GameObject go, bool isShow)
    {
        // 获取或添加 CanvasGroup 组件
        CanvasGroup canvasGroup = go.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            canvasGroup = go.AddComponent<CanvasGroup>();
        }

        if (isShow)
        {
            // 显示状态：完全可见、可交互、阻挡射线
            canvasGroup.alpha = 1f;
            canvasGroup.interactable = true;
            canvasGroup.blocksRaycasts = true;
        }
        else
        {
            // 隐藏状态：完全透明、不可交互、射线穿透
            canvasGroup.alpha = 0f;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
        }
        return go;
    }

}