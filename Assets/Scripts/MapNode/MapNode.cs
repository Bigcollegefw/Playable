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
    [SerializeField] private FloorNode floorPrefab; // 地板预制件
    [SerializeField] private PlayerNode playerPrefab; // 玩家预制件
    [SerializeField] private ObstacleNode obstaclePrefab; // 障碍物预制件
    [SerializeField] private PointNode pointPrefab; // 点位预制件
}
