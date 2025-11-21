using System;
using System.Collections;
using System.Collections.Generic;
using Spine.Unity;
using UnityEngine;

public class PlayerNode : MonoBehaviour
{
    private float moveSpeed = 1200f;

    private MainNode mainNode => MainNode.Instance;
    private MainData mainData => MainData.Instance;
    private DataBaseManager dataIns => DataBaseManager.Instance;
    public SkeletonGraphic playerSpine;
    public GameObject spineParentObj;
    private GameObject floorLayer;
    public List<GameObject> arrowObjs;
    public GameObject pickupEffectPrefab;

    [HideInInspector]
    public Direction moveDirection = Direction.None;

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
        SetPlayerLayer();
        HandleMovement();
    }

    public void OnInitPlayer(int rowIndex,GameObject floorLayer)
    {
        this.rowIndex = rowIndex;
        this.floorLayer = floorLayer;
        
        string spineName = $"Player_White_SkeletonData.asset";
        if (spineName == "_SkeletonData.asset")
            spineName = "Player_White_SkeletonData.asset";
        playerSpine.skeletonDataAsset = CacheManager.Instance.loadResourceByAssetBundle<SkeletonDataAsset>(spineName);
        if (playerSpine.AnimationState != null)
        {
            playerSpine.AnimationState.SetAnimation(0, "Idle_Front", true);
            moveDirection = Direction.None;
            spineParentObj.transform.localScale = new Vector3(1, 1, 1);
        }
    }

    /// <summary>
    /// 根据 y 轴坐标设置玩家所在的层级
    /// </summary>
    private void SetPlayerLayer()
    {
        float posY = rectTransform.anchoredPosition.y - 125f / 2f + 1f;
        int row = mainData.GetRowFromY(posY);
        if (row == rowIndex) return;
        if (row != -1)
        {
            Transform floorTransform = mainData.playerLayerList[$"PlayerLayer{row}"];
            if (floorTransform != null)
            {
                rowIndex = row;
                rectTransform.SetParent(floorTransform, false); // 保留世界坐标系不变，变动本地坐标系
            }
        }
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
        mainNode.gameWindow.mapNode.CheckGameResult();

        SetIdleAnimation();
        onMoveEnd?.Invoke();
    }

    public void StartMovement(Direction direction)
    {
        // AudioManager.Instance.PlaySound(AudiosType.Sound_CoreGame_Move, true, AudioPriority.High);
        mainData.isMoving = true;
        moveDirection = direction;
        //通过 AnimationState 提供了对动画播放全生命周期的控制，是 Spine 动画在 Unity 中交互逻辑的核心入口。
        if (playerSpine.AnimationState == null) return;
        if (direction == Direction.Up)
        {
            playerSpine.AnimationState.SetAnimation(0, "Walk_Back", true);
        }
        else if (direction == Direction.Down)
        {
            playerSpine.AnimationState.SetAnimation(0, "Walk_Front", true);
        }
        else if (direction == Direction.Left)
        {
            playerSpine.AnimationState.SetAnimation(0, "Walk_Front", true);
            spineParentObj.transform.localScale = new Vector3(1, 1, 1);
        }
        else if (direction == Direction.Right)
        {
            playerSpine.AnimationState.SetAnimation(0, "Walk_Front", true);
            spineParentObj.transform.localScale = new Vector3(-1, 1, 1);
        }
    }

    /// <summary>
    /// 设置待机动画
    /// </summary>
    private void SetIdleAnimation()
    {
        if (playerSpine.AnimationState == null) return;
        if (moveDirection == Direction.Up)
        {
            playerSpine.AnimationState.SetAnimation(0, "Idle_Back", true);
        }
        else if (moveDirection == Direction.Down)
        {
            playerSpine.AnimationState.SetAnimation(0, "Idle_Front", true);
        }
        else if (moveDirection == Direction.Left)
        {
            playerSpine.AnimationState.SetAnimation(0, "Idle_Front", true);
        }
        else if (moveDirection == Direction.Right)
        {
            playerSpine.AnimationState.SetAnimation(0, "Idle_Front", true);
        }
        else if (moveDirection == Direction.None)
        {
            spineParentObj.transform.localScale = new Vector3(1, 1, 1);
            playerSpine.AnimationState.SetAnimation(0, "Idle_Front", true);
        }
    }


    /// <summary>
    /// 播放拾取特效
    /// </summary>
    /// <param name="isSuccess"></param>
    public void PlayPickUpEffect(bool isSuccess, Action onComplete = null)
    {
        if (pickupEffectPrefab != null)
        {
            GameObject effectObj = Instantiate(pickupEffectPrefab, mainData.effectLayer.transform);
            effectObj.transform.localPosition = rectTransform.anchoredPosition;

            PickUpEffect pickUpEffect = effectObj.GetComponent<PickUpEffect>();
            if (pickUpEffect != null)
            {
                if (isSuccess)
                {
                    pickUpEffect.PlaySuccessEffect(onComplete);
                }
                else
                {
                    pickUpEffect.PlayFailEffect(onComplete);
                }
            }
        }
    }

    /// <summary>
    /// 游戏失败特效
    /// </summary>
    public void PlayFailEffect()
    {
        PlayPickUpEffect(false, () => { if (this != null) this.gameObject.setActiveByCheck(false); });
    }


}
