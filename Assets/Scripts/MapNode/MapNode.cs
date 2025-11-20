using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MapNode : CustomUIComponent
{
    private MainData mainData => MainData.Instance;
    public TouchNode touchNode;
    [Header("层级节点")]
    [SerializeField] private GameObject floorLayer; // 地面层
    public GameObject effectLayer; // 特效层
    public GameObject arrowNode; // 箭头节点
    [Header("预制件")]
    [SerializeField] private PlayerNode playerPrefab; // 玩家预制件
    [SerializeField] private FloorNode floorPrefab; // 地板预制件
    [SerializeField] private ObstacleNode obstaclePrefab; // 障碍物预制件
    [SerializeField] private PointNode pointPrefab; // 点位预制件

    public override void startComponent()
    {
        base.startComponent();
        this.InitMap();
    }

    public void InitMap()
    {
        mainData.mapNode = this;
        mainData.touchNode = this.touchNode;
        mainData.floorLayer = this.floorLayer;
        mainData.effectLayer = this.effectLayer;
        this.arrowNode.setActiveByCheck(false);
        this.FindParentLayer();
        //8 列 → 总宽 ≈ 800 像素 → scale = 1
        //4 列 → 总宽 ≈ 400 像素 → 太小了！→ 放大到 800 像素 → scale = 2
        //16 列 → 总宽 ≈ 1600 像素 → 太大了！→ 缩小到 800 像素 → scale = 0.5
        this.RecycleMapChildren();
        this.rectTransform.sizeDelta = new Vector2(1000f, 1000f);
        var scale = (float)8 / DataBaseManager.Instance.curLevelConfig.col;
        this.rectTransform.localScale = new Vector3(scale, scale, scale);
        this.CreateMapChildren();
    }

    /// <summary>找到所有父层级</summary>
    public void FindParentLayer()
    {
        mainData.floorLayerList.Clear();
        mainData.obstacleLayerList.Clear();
        mainData.playerLayerList.Clear();

        var children = this.floorLayer.GetComponentsInChildren<Transform>(true);
        foreach (var child in children)
        {
            if (child.name.Contains("FloorLayer"))
            {
                mainData.floorLayerList.Add(child.name, child);
            }
            else if (child.name.Contains("ObLayer"))
            {
                mainData.obstacleLayerList.Add(child.name, child);
            }
            else if (child.name.Contains("PlayerLayer"))
            {
                mainData.playerLayerList.Add(child.name, child);
            }
        }
    }

    public void CreateMapChildren()
    {
        var curLevelConfig = DataBaseManager.Instance.curLevelConfig;
        this.CreateFloorChildren(curLevelConfig);
        // this.CreatePlayer(curLevelConfig);
        // this.CreateObstacleChildren(curLevelConfig);
        // this.CreatePointChildren(curLevelConfig);
    }

    // 创建地板
    public void CreateFloorChildren(LevelData levelData)
    {
        foreach (var floorData in levelData.mapData.floor)
        {
            int floorCol = floorData.pos.col;
            int floorRow = floorData.pos.row;
            Vector2 position = mainData.GetVector2(floorCol, floorRow);
            
            Transform parent = mainData.floorLayerList[$"FloorLayer{floorRow}"];

            FloorNode floorNode = CacheManager.Instance.popCompent<FloorNode>(
            typeof(FloorNode).toString(), floorPrefab, parent);

            GridPos grid = new GridPos(floorCol, floorRow);
            mainData.floorNodes.Add(floorNode, grid);
            floorNode.InitFloorNode(floorData, this);
            RectTransform rectTransform = floorNode.GetComponent<RectTransform>();
            if (rectTransform != null)
            {
                rectTransform.anchoredPosition = position;
            }
            // 每一行中的节点设置不同的层级顺序
            floorNode.transform.SetSiblingIndex(floorCol); // 索引为 0 表示排在最前面（最先渲染）
        }
    }

    public void RecycleMapChildren()
    {
        if (mainData.player != null)
        {
            Destroy(mainData.player.gameObject);
        }
        mainData.player = null;

        var effectChildren = effectLayer.GetComponentsInChildren<Transform>(true);

        foreach (var child in effectChildren)
        {
            if (child == effectLayer.transform) continue;
            if (child != null)
            {
                Destroy(child.gameObject);
            }
        }

        foreach (var floorNode in mainData.floorNodes.Keys)
        {
            CacheManager.Instance.pushCompent<FloorNode>(typeof(FloorNode).toString(), floorNode);
        }

        mainData.floorNodes.Clear();

        foreach (var obstacleNode in mainData.obstacleNodes.Keys)
        {
            CacheManager.Instance.pushCompent<ObstacleNode>(typeof(ObstacleNode).toString(), obstacleNode);
        }
        mainData.obstacleNodes.Clear();
        foreach (var pointNode in mainData.pointNodes.Keys)
        {
            // pointNode.Reset();
            CacheManager.Instance.pushCompent<PointNode>(typeof(PointNode).toString(), pointNode);
        }
        mainData.pointNodes.Clear();
    }
}
