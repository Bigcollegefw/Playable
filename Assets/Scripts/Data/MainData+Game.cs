using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum GameResult
{
    // 游戏中
    common,
    // 胜利
    win,
    // 失败
    fail
}

public partial class MainData
{


    public Dictionary<FloorNode, GridPos> floorNodes = new();
    public Dictionary<ObstacleNode, GridPos> obstacleNodes = new();
    /// <summary>所有点位集合</summary>
    public Dictionary<PointNode, GridPos> pointNodes = new();
    /// <summary>所有还未收集点位集合</summary>
    public Dictionary<PointNode, GridPos> unCollectedPointNodes = new();



    /// <summary>玩家节点</summary>
    public PlayerNode player;
    /// <summary>地图节点</summary>
    public MapNode mapNode;
    /// <summary>特效层级</summary>
    public GameObject effectLayer;
    /// <summary>触摸节点</summary>
    public TouchNode touchNode;
    /// <summary>地板层级</summary>
    public GameObject floorLayer;


    /// <summary>地板层级列表</summary>
    public Dictionary<string, Transform> floorLayerList = new();

    /// <summary>障碍物层级列表</summary>
    public Dictionary<string, Transform> obstacleLayerList = new();

    /// <summary>玩家层级列表</summary>
    public Dictionary<string, Transform> playerLayerList = new();


    public void InitGameData()
    {
        this.gameResult = GameResult.common;
        this.countdownTime = dataBaseMgr.curLevelConfig.timeLimit;
        this.remainStep = dataBaseMgr.curLevelConfig.stepLimit;
        this.playerLevel = dataBaseMgr.curLevelConfig.playerLevel;
        this.maxPlayerLevel = dataBaseMgr.GetMaxPlayerLevel();
        this.playerGrid = new GridPos(0, 0);
        this.targetGrid = this.playerGrid;
        this.isMoving = false;
        this.playerDead = false;
        this.arriveEnd = false;
        this.hasStepLimit = dataBaseMgr.curLevelConfig.stepLimit != 0;
    }

    public void stopGameData()
    {
        
    }

    public void UpdateTime(float dt)
    {
        if (this.gameResult != GameResult.common)
        {
            return; // 游戏结束就停止更新时间了。
        }

        // 倒计时减少
        countdownTime -= dt;

        // 确保倒计时不会变成负数
        if (countdownTime <= 0)
        {
            countdownTime = 0;
            if (this.gameResult == GameResult.common)
            {
                // 时间结束失败
                this.gameResult = GameResult.fail;
                MainNode.Instance.gameWindow.touchNode.enableTouchEvents = false;
                Debug.LogWarning("Game Fail");
            }
        }
    }


    private bool _playerDead;
    /// <summary>玩家是否死亡或将死</summary>
    public bool playerDead
    {
        get { return _playerDead; }
        set { _playerDead = value; }
    }
    private PointLevel _playerLevel;
    /// <summary>玩家等级</summary>
    public PointLevel playerLevel
    {
        get { return _playerLevel; }
        set { _playerLevel = value; }
    }
    private bool _isMoving;
    /// <summary>玩家是否正在移动</summary>
    public bool isMoving
    {
        get { return _isMoving; }
        set { _isMoving = value; }
    }
    private GameResult _gameResult = GameResult.common;
    /// <summary>游戏结果</summary>
    public GameResult gameResult
    {
        get { return _gameResult; }
        set
        {
            _gameResult = value;
        }
    }
    private Vector2 _targetPos;
    /// <summary>目标位置坐标点</summary>
    public Vector2 targetPos
    {
        get { return _targetPos; }
        set { _targetPos = value; }
    }
    private GridPos _playerGrid;
    /// <summary>玩家当前位置格子点</summary>
    public GridPos playerGrid
    {
        get { return _playerGrid; }
        set
        {
            _playerGrid = value;
            this._curFloor = GetFloorNodeAtGrid(value.col, value.row);
        }
    }
    private FloorNode _curFloor;
    /// <summary>当前玩家脚底下的floor</summary>
    public FloorNode curFloor
    {
        get { return _curFloor; }
        set { _curFloor = value; }
    }
    private GridPos _targetGrid;
    /// <summary>目标位置格子</summary>
    public GridPos targetGrid
    {
        get { return _targetGrid; }
        set { _targetGrid = value; }
    }
    // 是否有步数限制
    public bool hasStepLimit;
    private int _remainStep;
    /// <summary>剩余步数</summary>
    public int remainStep
    {
        get { return _remainStep; }
        set
        {
            _remainStep = value;
        }
    }
    private float _countdownTime;
    /// <summary>倒计时时间</summary>
    public float countdownTime
    {
        get { return _countdownTime; }
        set
        {
            _countdownTime = value;
        }
    }
    // 玩家是否到达终点或将到达终点,收集完最后一个点位
    private bool _arriveEnd;
    public bool arriveEnd
    {
        get { return _arriveEnd; }
        set { _arriveEnd = value; }
    }
    /// <summary>最大玩家等级</summary>
    private PointLevel _maxPlayerLevel;
    public PointLevel maxPlayerLevel
    {
        get { return _maxPlayerLevel; }
        set { _maxPlayerLevel = value; }
    }

    /// <summary>
    /// 根据 y 轴坐标判断处于第几个 row
    /// </summary>
    /// <param name="posY">y 轴坐标</param>
    /// <returns>对应的 row 值，如果超出范围返回 -1</returns>
    public int GetRowFromY(float posY)
    {
        float gridWidth = 125f;
        int levelRow = dataBaseMgr.curLevelConfig.row;

        float totalHeight = levelRow * gridWidth;
        float startY = totalHeight / 2f - gridWidth / 2f;

        // 计算 row：row = (startY - posY) / gridWidth
        int row = Mathf.RoundToInt((startY - posY) / gridWidth);

        return row;
    }

    /// <summary>
    /// 通过格子坐标转为实际坐标
    /// </summary>
    /// <param name="col"></param>
    /// <param name="row"></param>
    /// <returns></returns>
    /// 
    /// GetVector2() 给出 原始布局尺寸下的位置，在MapNode 的局部空间（Local Space） 中计算的坐标
    /// MapNode.localScale 控制 整体视觉大小
    /// Unity 最后渲染时会自动计算：
    /// 最终屏幕位置 = MapNode.worldPosition + (localPosition × MapNode.lossyScale)
    public Vector2 GetVector2(int col,int row) //MapNode 的 localScale 是控制整体缩放，对这里并没有影响
    {
        float gridWidth = 125f;
        int levelCol = dataBaseMgr.curLevelConfig.col;
        int levelRow = dataBaseMgr.curLevelConfig.row;

        float totalWidth = levelCol * gridWidth;
        float totalHeight = levelRow * gridWidth;

        float startX = -totalWidth / 2f + gridWidth / 2f;
        float startY = totalHeight / 2f - gridWidth / 2f;

        float posX = startX + col * gridWidth;
        float posY = startY - row * gridWidth;

        return new Vector2(posX, posY);
    }    

    /// <summary>
    /// 根据位置获取FloorNode
    /// </summary>
    public FloorNode GetFloorNodeAtGrid(int col, int row)
    {
        foreach (var kvp in floorNodes)
        {
            if (kvp.Value.col == col && kvp.Value.row == row)
            {
                return kvp.Key;
            }
        }
        return null;
    }

    /// <summary>
    /// 根据位置获取ObstacleNode
    /// </summary>
    public ObstacleNode GetObstacleNodeAtGrid(int col, int row)
    {
        foreach (var kvp in obstacleNodes)
        {
            if (kvp.Value.col == col && kvp.Value.row == row)
            {
                return kvp.Key;
            }
        }

        return null;
    }
    
    /// <summary>
    /// 根据位置获取还没收集的PointNode
    /// </summary>
    public PointNode GetUnCollectPointNodeAtGrid(int col, int row)
    {
        foreach (var kvp in unCollectedPointNodes)
        {
            if (kvp.Value.col == col && kvp.Value.row == row)
            {
                return kvp.Key;
            }
        }

        return null;
    }
}
