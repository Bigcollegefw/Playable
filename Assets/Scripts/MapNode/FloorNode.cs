using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public enum PassState
{
    Dont = 0,// 不能进入
    Stay = 1,// 可以进入，但不能通过
    Pass = 2 // 可以通过
}

public class FloorNode : CustomUIComponent
{
    /// <summary>
    /// 地块父节点
    /// </summary>
    public Transform floorParent;
    [Header("地块预制件")]
    public List<GameObject> prefabs;
    [Header("草地图片")]
    public List<GameObject> floorSprites;


    /// <summary>
    /// 地块数据
    /// </summary>
    public FloorData fData; // 专门用来拷贝一份原的数据
    /// <summary>
    /// 地块类型
    /// </summary>
    [HideInInspector]
    public FloorType floorType;
    /// <summary>
    /// 地块的子节点
    /// </summary>
    [HideInInspector]
    public Floor floor;

    private MainData mainData => MainData.Instance;
    
    [HideInInspector]
    public MapNode mapNode;

    public void InitFloorNode(FloorData data, MapNode mapNode)
    {
        this.Reset();
        this.mapNode = mapNode;
        this.fData = data.DeepCopy();
        this.floorType = fData.type;
        
        this.gameObject.name = $"FloorNode_{fData.type.toString()}_{fData.pos.col}_{fData.pos.row}";

        ShowFloorSprite();

        GameObject floorPrefab = this.prefabs[this.floorType.toInt()]; // 这里体现出枚举的好处了。
        this.floor = CacheManager.Instance.popCompent<Floor>(this.floorType.toString(), floorPrefab.GetComponent<Floor>(), floorParent);
        this.floor.SetParentFloorNode(this, this.transform);
        floor.InitFloor();
    }

    public void Reset()
    {
        if (this.floor != null)
        {
            CacheManager.Instance.pushCompent<Floor>(this.floorType.toString(), this.floor);
            this.floor = null;
        }
        this.mapNode = null;
    }

    /// <summary>
    /// 显示地块图片
    /// </summary>
    public void ShowFloorSprite()
    {
        int count = floorSprites.Count;

        if (floorType != FloorType.EDGE && floorType != FloorType.FLOOR)
        {
            for (int i = 0; i < count; i++)
            {
                floorSprites[i].setActiveByCheck(false);
            }
            return;
        }

        int random = new System.Random().Next(0, count);

        for (int i = 0; i < count; i++)
        {
            if (i == random)
            {
                floorSprites[i].setActiveByCheck(true);
            }
            else
            {
                floorSprites[i].setActiveByCheck(false);
            }
        }

    }


    /// <summary>
    /// 是否可以通过,由它下面的floor的isCanPass来决定
    /// </summary>
    /// <param name="direction"></param>
    /// <param name="obNode"></param>
    /// <param name="ptNode"></param>
    /// <returns></returns>
    public PassState isCanPass(Direction direction, ObstacleNode obNode = null, PointNode ptNode = null)
    {
        return this.floor.isCanPass(GetCombinedObstacle(), direction, obNode, ptNode);
    }

    /// <summary>
    /// 是否接触会死亡
    /// </summary>
    /// <returns></returns>
    public bool isCanDead(PointNode ptNode = null)
    {
        return this.floor.isCanDead(ptNode);
    }


    /// <summary>
    /// 能否离开自身点位
    /// </summary>
    /// <returns></returns>
    public bool LeaveSelf(Direction direction)
    {
        return this.floor.LeaveSelf(GetCombinedObstacle(), direction);
    }


    // 获取合并后的阻挡方向
    public int[] GetCombinedObstacle()
    {
        HashSet<int> combinedSet = new HashSet<int>();

        // 添加原始阻挡方向
        if (fData != null && fData.obstacle != null)
        {
            foreach (int ob in fData.obstacle)
            {
                combinedSet.Add(ob);
            }
        }
        return combinedSet.ToArray();
    }
}
