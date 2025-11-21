using System;
using System.Collections;
using System.Collections.Generic;
using CustomJson;
using UnityEngine;

public partial class DataBaseManager : SingletonData<DataBaseManager>
{
    // 解析成json字串
    private string _levelJson;
    public string levelJson
    {
        get { return _levelJson; }
        set
        {
            _levelJson = value;
            // 解析关卡配置
            ParseLevelConfig();
        }
    }
        // 当前关卡号
    private int _curLevel = 1;
    public int curLevel
    {
        get { return _curLevel; }
        set { _curLevel = value; }
    }

        // 最大关卡号
    private int _levelIdLimit;
    public int levelIdLimit
    {
        get { return _levelIdLimit; }
        set { _levelIdLimit = value; }
    }

    // 数据读取出来存到这个配置表中
    private List<LevelData> _levelConfigs = new List<LevelData>();
    /// <summary> 关卡配置列表，每100关为一组 </summary>   
    public List<LevelData> levelConfigs
    {
        get { return _levelConfigs; }
    }

    /// <summary>
    /// 当前关卡数据
    /// </summary>
    public LevelData curLevelConfig => GetCurLevelConfig();

    private LevelData GetCurLevelConfig()
    {
        if (_levelConfigs == null || _levelConfigs.Count == 0)
        {
            Debug.LogError("关卡配置列表为空，请检查配置加载流程！");
            return null; // 或返回默认关卡数据
        }
        if (_curLevel < 1 || _curLevel > _levelConfigs.Count)
        {
            Debug.LogError($"当前关卡号{_curLevel}无效，超出配置范围（1-{_levelConfigs.Count}）");
            return null; // 或返回默认关卡数据
        }

        LevelData config =  _levelConfigs[_curLevel - 1]; 
        FloorData[] floorDatas = config.mapData.floor;
        var maxLength = config.col * config.row;

        if (floorDatas.Length < maxLength)
        {
            FloorData[] newFloorDatas = new FloorData[maxLength];

            // 先复制已有的地板数据
            for (int i = 0; i < floorDatas.Length; i++)
            {
                newFloorDatas[i] = floorDatas[i];
            }
            // 创建位置索引字典，用于快速查找已存在的位置
            HashSet<string> existingPositions = new HashSet<string>();
            foreach (var floor in floorDatas)
            {
                existingPositions.Add($"{floor.pos.col}_{floor.pos.row}");
            }
            // 补充缺失的地板数据
            int currentIndex = floorDatas.Length;
            for (var i = 0; i < config.col; i++)
            {
                for (var j = 0; j < config.row; j++)
                {
                    string posKey = $"{i}_{j}";

                    // 如果这个位置没有地板数据，就创建一个默认的
                    if (!existingPositions.Contains(posKey))
                    {
                        FloorData defaultFloor = new FloorData
                        {
                            type = FloorType.FLOOR,  // 默认为普通地板类型(0)
                            pos = new GridPos(i, j),
                        };

                        newFloorDatas[currentIndex] = defaultFloor;
                        currentIndex++;
                    }
                }
            }

            // 更新配置中的地板数据
            config.mapData.floor = newFloorDatas;
        }
        return config;
    }


    private void ParseLevelConfig()
    {
        if (string.IsNullOrEmpty(this._levelJson)) return;
        try
        {
            var rootObj = MiniJson.JsonDecode(this._levelJson) as Dictionary<string, object>;
            if (rootObj != null && rootObj.ContainsKey("levels"))
            {
                // 获取 levels 数组
                var levelsArray = rootObj["levels"] as List<object>;
                if(levelsArray != null)
                {
                    _levelConfigs.Clear();  
                    foreach (var levelObj in levelsArray)
                    {
                        var levelDic = levelObj as Dictionary<string, object>;
                        if (levelDic != null)
                        {
                            LevelData levelData = ParseLevelData(levelDic);
                            if (levelData != null)
                            {
                                _levelConfigs.Add(levelData);
                            }
                        }
                    }
                    levelIdLimit = _levelConfigs.Count;
                    Debug.Log($"成功加载 {_levelConfigs.Count} 个关卡");                  
                }
                else
                {
                    Debug.LogError("JSON中的levels字段不是数组格式");
                }
            }else
            {
                Debug.LogError("JSON格式错误: 缺少levels字段");
            }
        }catch (Exception e)
        {
            Debug.LogError($"解析关卡数据失败: {e.Message}\n{e.StackTrace}");
        }
    }


    #region 解析关卡数据
    private LevelData ParseLevelData(Dictionary<string, object> levelDic)
    {
        try
        {
            LevelData levelData = new LevelData();
            if (levelDic.ContainsKey("id"))
                    levelData.id = Convert.ToInt32(levelDic["id"]);
            if (levelDic.ContainsKey("playerLevel"))
                levelData.playerLevel = (PointLevel)Convert.ToInt32(levelDic["playerLevel"]);
            if (levelDic.ContainsKey("row"))
                levelData.row = Convert.ToInt32(levelDic["row"]);

            if (levelDic.ContainsKey("col"))
                levelData.col = Convert.ToInt32(levelDic["col"]);

            if (levelDic.ContainsKey("stepLimit"))
                levelData.stepLimit = Convert.ToInt32(levelDic["stepLimit"]);

            if (levelDic.containsKey("timeLimit"))
            {
                levelData.timeLimit = Convert.ToInt32(levelDic["timeLimit"]);
            }
            // 解析开始位置
            if (levelDic.ContainsKey("startPos"))
            {
                var startPosArray = levelDic["startPos"] as List<object>;
                if (startPosArray != null && startPosArray.Count >= 2)
                {
                    levelData.startPos = new GridPos(
                        Convert.ToInt32(startPosArray[0]),
                        Convert.ToInt32(startPosArray[1])
                    );
                }
            }

            // 解析地图数据
            if (levelDic.ContainsKey("mapData"))
            {
                var mapDic = levelDic["mapData"] as Dictionary<string, object>;
                if (mapDic != null)
                {
                    levelData.mapData = ParseMapData(mapDic);
                }
            }
            return levelData;
        }catch (Exception e)
        {
            Debug.LogError($"解析LevelData失败: {e.Message}");
            return null;
        }
    }

    private MapData ParseMapData(Dictionary<string, object> mapDic)
    {
        try
        {
            MapData mapData = new MapData();

            if (mapDic.ContainsKey("floor"))
            {
                var floorArray = mapDic["floor"] as List<object>;
                if (floorArray != null)
                {
                    mapData.floor = new FloorData[floorArray.Count];
                    for (int i = 0; i < floorArray.Count; i++)
                    {
                        var floorObj = floorArray[i] as Dictionary<string, object>;
                        if (floorObj != null)
                        {
                            mapData.floor[i] = ParseFloorData(floorObj);
                        }
                    }
                }
            }

            // 解析障碍物数据
            if (mapDic.ContainsKey("obstacle"))
            {
                var obstacleArray = mapDic["obstacle"] as List<object>;
                if (obstacleArray != null)
                {
                    mapData.obstacle = new ObstacleData[obstacleArray.Count];
                    for (int i = 0; i < obstacleArray.Count; i++)
                    {
                        var obstacleObj = obstacleArray[i] as Dictionary<string, object>;
                        if (obstacleObj != null)
                        {
                            mapData.obstacle[i] = ParseObstacleData(obstacleObj);
                        }
                    }
                }
            }

             // 解析点位数据
            if (mapDic.ContainsKey("point"))
            {
                var pointArray = mapDic["point"] as List<object>;
                if (pointArray != null)
                {
                    mapData.point = new PointData[pointArray.Count];
                    for (int i = 0; i < pointArray.Count; i++)
                    {
                        var pointObj = pointArray[i] as Dictionary<string, object>;
                        if (pointObj != null)
                        {
                            mapData.point[i] = ParsePointData(pointObj);
                        }
                    }
                }
            }

            return mapData;
        }
        catch (Exception e)
        {
            Debug.LogError($"解析MapData失败: {e.Message}");
            return null;
        }
    }

    // 添加解析其他数据类型的辅助方法
    private FloorData ParseFloorData(Dictionary<string, object> floorDic)
    {
        //这个时候的字典里面就有很多键值对 如：“type”:4,"pos":[0,0]
        FloorData floorData = new FloorData();
        if (floorDic.ContainsKey("type"))
            floorData.type = (FloorType)Convert.ToInt32(floorDic["type"]);
        if (floorDic.ContainsKey("pos"))
        {
            var posArray = floorDic["pos"] as List<object>;
            if (posArray != null && posArray.Count >= 2)
            {
                floorData.pos = new GridPos(
                    Convert.ToInt32(posArray[0]),
                    Convert.ToInt32(posArray[1])
                );
            }
        }
        // 边缘障碍方位
        if (floorDic.ContainsKey("obstacle"))
        {
            var obstacleArray = floorDic["obstacle"] as List<object>;
            if (obstacleArray != null && obstacleArray.Count > 0)
            {
                floorData.obstacle = new int[obstacleArray.Count];
                for (int i = 0; i < obstacleArray.Count; i++)
                {
                    floorData.obstacle[i] = Convert.ToInt32(obstacleArray[i]);
                }
            }
        }
        return floorData;
    }

    private ObstacleData ParseObstacleData(Dictionary<string, object> obstacleDic)
    {
        ObstacleData obstacleData = new ObstacleData();
        if (obstacleDic.ContainsKey("type"))
            obstacleData.type = (ObstacleType)Convert.ToInt32(obstacleDic["type"]);
        if (obstacleDic.ContainsKey("pos"))
        {
            var posArray = obstacleDic["pos"] as List<object>;
            if (posArray != null && posArray.Count >= 2)
            {
                obstacleData.pos = new GridPos(
                    Convert.ToInt32(posArray[0]),
                    Convert.ToInt32(posArray[1])
                );
            }
        }
        return obstacleData;
    }


    private PointData ParsePointData(Dictionary<string, object> pointDic)
    {
        PointData pointData = new PointData();
        if (pointDic.ContainsKey("type"))
            pointData.level = (PointLevel)Convert.ToInt32(pointDic["type"]);
        if (pointDic.ContainsKey("pos"))
        {
            var posArray = pointDic["pos"] as List<object>;
            if (posArray != null && posArray.Count > 0)
            {
                // 检查第一个元素是否是数组（多个位置）还是单个位置:一个大点位占多个格子。
                var firstElement = posArray[0];
                if (firstElement is List<object>)
                {
                    // 多个位置的情况：[[x1,y1], [x2,y2], ...]
                    pointData.pos = new GridPos[posArray.Count];
                    for (int i = 0; i < posArray.Count; i++)
                    {
                        var singlePos = posArray[i] as List<object>;
                        if (singlePos != null && singlePos.Count >= 2)
                        {
                            pointData.pos[i] = new GridPos(
                                Convert.ToInt32(singlePos[0]),
                                Convert.ToInt32(singlePos[1])
                            );
                        }
                    }
                }
                else
                {
                    // 单个位置的情况：[x, y]
                    if (posArray.Count >= 2)
                    {
                        pointData.pos = new GridPos[1];
                        pointData.pos[0] = new GridPos(
                            Convert.ToInt32(posArray[0]),
                            Convert.ToInt32(posArray[1])
                        );
                    }
                }
            }
        }
        return pointData;
    }


    #endregion

    /// <summary>
    /// 获取本关卡玩家等级上限
    /// </summary>
    /// <returns></returns>
    public PointLevel GetMaxPlayerLevel()
    {
        var list = this.curLevelConfig.mapData.point;
        var max = PointLevel.A;
        for (var i = 0; i < list.Length; i++)
        {
            if (list[i].level >= max)
            {
                max = list[i].level;
            }
        }
        return max;
    }


}
