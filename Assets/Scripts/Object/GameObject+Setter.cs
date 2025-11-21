using System;
using Spine;
using Spine.Unity;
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

    /// <summary>
    /// 播放 Spine 动画，返回动画时长
    /// </summary>
    /// <param name="sa">SkeletonGraphic 实例</param>
    /// <param name="name">动画名称</param>
    /// <param name="loop">是否循环播放</param>
    /// <param name="timeScale">播放速率，默认 1 倍速</param>
    /// <param name="onComplete">动画完成回调，仅在非循环播放时有效</param>
    /// <param name="allowMultipleCanvasRenderers">是否允许 Multiple CanvasRenderers，默认 null 表示不修改</param>
    /// <returns>动画时长</returns>
    public static float playAnimation(this SkeletonGraphic sa, string name, bool loop, float timeScale = 1f, Action onComplete = null, bool? allowMultipleCanvasRenderers = null)
    {
        if (sa == null)
        {
            return 0f;
        }
        try
        {
            // 确保 Skeleton 已初始化
            if (sa.Skeleton == null || sa.Skeleton.Data == null)
            {
                Debug.LogWarning($"SkeletonGraphic {sa.name} 未初始化或无 SkeletonData");
                return 0f;
            }
            sa.Initialize(false);

            // 如果指定了 allowMultipleCanvasRenderers 参数，则设置
            if (allowMultipleCanvasRenderers.HasValue && sa.allowMultipleCanvasRenderers != allowMultipleCanvasRenderers.Value)
            {
                sa.allowMultipleCanvasRenderers = allowMultipleCanvasRenderers.Value;
            }

            TrackEntry e = sa.AnimationState.SetAnimation(0, name, loop);
            if (e != null)
            {
                e.TimeScale = timeScale;
                if (onComplete != null && !loop)
                {
                    e.Complete += (TrackEntry trackEntry) => { onComplete(); };
                }
                return e.Animation.Duration;
            }
            return 0;
        }
        catch (Exception ex)
        {
            Debug.LogError($"{sa.name}没有{name}动画: {ex.Message}");
            return 0;
        }
    }
}