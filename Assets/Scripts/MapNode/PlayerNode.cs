using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerNode : MonoBehaviour
{
    private float moveSpeed = 1200f;

    private MainNode mainNode => MainNode.Instance;
    private MainData mainData => MainData.Instance;
    private DataBaseManager dataIns => DataBaseManager.Instance;
    public GameObject spineParentObj;

    private GameObject floorLayer;

    public List<GameObject> arrowObjs;
    public GameObject pickupEffectPrefab;

    /// <summary>
    /// 玩家层级索引，用于设置玩家的层级
    /// </summary>
    private int rowIndex;

    [HideInInspector]
    public RectTransform rectTransform; // RectTransform组件

    //移动结束事件
    public Action onMoveEnd;

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    void Update()
    {
        HandleMovement();
    }

    // 处理移动逻辑
    private void HandleMovement()
    {
        if (!mainData.isMoving) return;
        if (mainData.gameResult != GameResult.common) return;

        // 计算当前位置到目标位置的距离
        Vector2 currentPos = rectTransform.anchoredPosition;
        Vector2 targetPosition = mainData.targetPos;
        float distance = Vector2.Distance(currentPos, targetPosition);

        // 如果距离很小，认为到达目标
        if (distance < 0.1f)
        {
            rectTransform.anchoredPosition = targetPosition;
            moveEnd();
            return;
        }

        // 计算移动方向
        Vector2 direction = (targetPosition - currentPos).normalized;

        // 计算这一帧的移动距离，限制deltaTime避免突然的大跳跃
        float clampedDeltaTime = Mathf.Min(Time.deltaTime, 1f / 60f);
        float moveDistance = this.moveSpeed * clampedDeltaTime;
        // Debug.Log("deltaTime:" + Time.deltaTime);

        // 如果这一帧的移动距离会超过目标，直接移动到目标
        if (moveDistance >= distance)
        {
            rectTransform.anchoredPosition = targetPosition;
            moveEnd();
            return;
        }

        // 移动玩家
        rectTransform.anchoredPosition = currentPos + direction * moveDistance;
    }

    public void moveEnd()
    {
        // AudioManager.Instance.StopLoopSoundAfterCurrentCycle(AudiosType.Sound_CoreGame_Move);
        Debug.Log("玩家移动结束");
        mainData.isMoving = false;
        // 更新玩家位置到目标格子位置
        mainData.playerGrid = mainData.targetGrid;
        Debug.Log($"玩家位置已更新到: ({mainData.targetGrid.col}, {mainData.targetGrid.row})");
        // mainNode.gameWindow.mapNode.CheckGameResult();

        // SetIdleAnimation();
        onMoveEnd?.Invoke();
    }
}
