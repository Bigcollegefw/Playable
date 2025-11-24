using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class MapNode : CustomUIComponent
{
    /// <summary>
    /// 移动之前检查路径
    /// </summary>
    /// <param name="gridPos"></param>
    /// <param name="direction"></param>
    /// <returns></returns>
    public GridPos CheckPath(GridPos startPos, Direction direction)
    {
        int currentCol = startPos.col;
        int currentRow = startPos.row;
        // 记录开始的位置
        int lastValidCol = currentCol;
        int lastValidRow = currentRow;

        // 按距离从近到远逐格检查
        int step = 1;
        while (true)
        {
            // 根据方向和步数计算下一个位置
            int nextCol = currentCol;
            int nextRow = currentRow;

            switch (direction)
            {
                case Direction.Up:
                    nextRow = currentRow - step;
                    break;
                case Direction.Down:
                    nextRow = currentRow + step;
                    break;
                case Direction.Left:
                    nextCol = currentCol - step;
                    break;
                case Direction.Right:
                    nextCol = currentCol + step;
                    break;
                default:
                    return new GridPos(lastValidCol, lastValidRow); 
            }
            FloorNode flNode = mainData.curFloor;
            if (nextCol < 0 || nextCol >= DataBaseManager.Instance.curLevelConfig.col ||
                nextRow < 0 || nextRow >= DataBaseManager.Instance.curLevelConfig.row)
            {
                // 如果下一个位置是超过边界的且这个flNode仍能够离开去下一个位置那就玩家死亡。
                if (flNode.LeaveSelf(direction))
                {
                    mainData.playerDead = true; // 玩家死亡
                    // ERROR 到达边界，返回最后一个有效位置
                    return new GridPos(nextCol, nextRow);
                }
            }

            if (lastValidCol == mainData.playerGrid.col && lastValidRow == mainData.playerGrid.row)
            {
                if (!flNode.LeaveSelf(direction)) // 不能离开直接返回
                {
                    return new GridPos(lastValidCol, lastValidRow);
                }
            }
            
            FloorNode floorNode = mainData.GetFloorNodeAtGrid(nextCol, nextRow);
            ObstacleNode obstacleNode = mainData.GetObstacleNodeAtGrid(nextCol, nextRow);
            PointNode pointNode = mainData.GetUnCollectPointNodeAtGrid(nextCol, nextRow);
            // 如果没有找到FloorNode，说明该位置不可通行
            if (floorNode == null)
            {
                return new GridPos(lastValidCol, lastValidRow);
            }
            
            // 检查FloorNode是否可通过
            if (floorNode.isCanPass(direction, obstacleNode, pointNode) == PassState.Dont)
            {
                return new GridPos(lastValidCol, lastValidRow);
            }
            else if (floorNode.isCanPass(direction, obstacleNode, pointNode) == PassState.Stay)
            {
                // 检查FloorNode是否会导致死亡
                if (floorNode.isCanDead(pointNode))
                {
                    mainData.playerDead = true;
                }
                return new GridPos(nextCol, nextRow);
            }
            else
            {
                // 如果可通过，更新最后一个有效位置，继续检查下一个格子
                lastValidCol = nextCol;
                lastValidRow = nextRow;
                step++;
            }
        }
        // 达到最大步数仍未终止，返回最后有效位置（避免无限循环）
        return new GridPos(lastValidCol, lastValidRow);
    }

    /// <summary>
    /// 检查并移动玩家
    /// </summary>
    /// <param name="direction">移动方向</param>
    /// <param name="addWayPoint">是否添加途径点位</param>
    public void CheckAndMovePlayer(Direction direction, bool addWayPoint = true)
    {
        if (mainData.player == null || mainData?.playerGrid == null) return;

        // 检查路径
        GridPos targetGrid = CheckPath(mainData.playerGrid, direction);
        mainData.targetGrid = targetGrid;
        // 通过格子位置获取坐标位置
        mainData.targetPos = mainData.GetVector2(targetGrid.col, targetGrid.row);

        if (targetGrid.col != mainData.playerGrid.col || targetGrid.row != mainData.playerGrid.row)
        {
            if (addWayPoint)
            {
                //mainData.AddWayPoint(mainData.playerGrid); // 途径点位可能用于悔步
            }
            // 移动玩家到新位置
            MovePlayerToPosition(targetGrid.col, targetGrid.row,direction);
        }
        else
        {
            // 写在这里实在是太难受了。
            touchNode.enableTouchEvents = true;
        }
    }

    /// <summary>
    /// 移动玩家到指定位置
    /// </summary>
    /// <param name="col">目标行</param>
    /// <param name="row">目标列</param>
    /// <param name="cb"></param>
    public void MovePlayerToPosition(int col, int row, Direction direction,Action cb = null)
    {
        if (mainData.player == null) return;
        mainData.targetGrid = new GridPos(col, row);
        mainData.targetPos = mainData.GetVector2(col, row);

        if (mainData.hasStepLimit && mainData.remainStep > 0) // 是否有步数限制且剩余步数大于0
        {
            mainData.remainStep -= 1;
        }

        cb?.Invoke();

        mainData.player.StartMovement(direction);
    }

    // <summary>
    /// 停下来之后检查游戏的结果
    /// </summary>
    public void CheckGameResult()
    {

        if (mainData.playerDead)
        {
            AudioManager.Instance.PlaySound(AudiosType.Sound_CoreGame_Death_Drop, false, AudioPriority.High);
            // 玩家死亡
            mainData.gameResult = GameResult.fail;
            // TODO
            Debug.LogWarning("Game Fail"); 
            Debug.LogWarning("跳转下载");
            mainData.player.PlayFailEffect();
            return;
        }

        this.CheckPlayerLevel();

        if (mainData.arriveEnd)
        {
            mainData.gameResult = GameResult.win;
            // TODO
            Debug.LogWarning("Game Win"); 
            Debug.LogWarning("跳转下载");
            mainNode.gameWindow.JumpNextLevel(false);
            return;
        }

        // 如果有步数限制，检查步数和时间
        if (mainData.hasStepLimit)
        {
            if (mainData.remainStep > 0 && mainData.countdownTime > 0)
            {
                touchNode.enableTouchEvents = true;
            }
            else
            {
                // 时间或步数耗尽
                mainData.gameResult = GameResult.fail;
                Debug.LogWarning("Game Fail"); 
                mainData.player.PlayFailEffect();
                return;
            }
        }else
        {
            if (mainData.countdownTime > 0)
            {
                touchNode.enableTouchEvents = true;
            }
            else
            {
                // 时间或步数耗尽
                mainData.gameResult = GameResult.fail;
                Debug.LogWarning("Game Fail");
                mainData.player.PlayFailEffect(); 
                return;
            }
        }
    }


    public void CheckPlayerLevel()
    {
        // 若玩家当前位置的点位等级和玩家相同
        int curCol = mainData.playerGrid.col;
        int curRow = mainData.playerGrid.row;

        PointNode curPoint = mainData.GetUnCollectPointNodeAtGrid(curCol, curRow);
        PointLevel currentLevelInt = mainData.playerLevel;
        if (curPoint != null && curPoint.GetPointType() == currentLevelInt)
        {
            int commonId = curPoint.commonId;
            List<PointNode> list = new List<PointNode>();
            foreach (var p in mainData.unCollectedPointNodes.Keys)
            {
                // 标识id相同，是同一组(组合型点位)，同时消除
                if (p.commonId == commonId)
                {
                    list.Add(p);
                }
            }
            foreach (var c in list)
            {
                c.Collect();
            }
            mainData.player.PlayPickUpEffect(true);
            AudioManager.Instance.PlaySound(AudiosType.Sound_CoreGame_Collect, false, AudioPriority.High); // 新增拾取音效
        }

        // 若还有与玩家当前等级相同的点位，则不升级
        bool hasSameLevelPoint = false;
        foreach (var kvp in mainData.unCollectedPointNodes)
        {
            PointNode pointNode = kvp.Key;
            if (pointNode != null && pointNode.GetPointType() == currentLevelInt)
            {
                hasSameLevelPoint = true;
                break;
            }
        }

        // 没有同级点位，且未达到上限，则升级
        if (!hasSameLevelPoint && mainData.playerLevel < mainData.maxPlayerLevel)
        {
            mainData.playerLevel = (PointLevel)(mainData.playerLevel.toInt() + 1);
        }

        if (mainData.unCollectedPointNodes.Count == 0)
        {
            mainData.arriveEnd = true;
        }

        // 解锁下一层级
        foreach (var p in mainData.unCollectedPointNodes.Keys)
        {
            p.ShowUnLock();
        }
    }


}
