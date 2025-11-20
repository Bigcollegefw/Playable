using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum FloorState
{
    None = 0,//  普通状态
    Enter = 1,// 进入状态
    Leave = 2// 离开状态
}
public class Floor : CustomUIComponent
{
    public MainData mainData => MainData.Instance;
    public FloorType floorType;

    /// <summary>
    /// 父 FloorNode 类型节点
    /// </summary>
    [HideInInspector]
    public FloorNode parentFloorNode;
    /// <summary>
    /// 父floorNode的 Transform
    /// </summary>
    [HideInInspector]
    public Transform parentTransform;


    /// <summary>
    /// 设置父节点FloorNode
    /// </summary>
    /// <param name="floorNode"></param>
    public void SetParentFloorNode(FloorNode floorNode, Transform parentTransform)
    {
        this.parentFloorNode = floorNode;
        this.parentTransform = parentTransform;
    }

    public override void startComponent()
    {

    }

    public override void stopComponent()
    {
        this.ResetFloor();
    }

    public virtual void InitFloor()
    {

    }

     public virtual void ResetFloor()
    {
        this.parentFloorNode = null;
    }

    /// <summary>
    /// 是否可以通过
    /// </summary>
    /// <param name="obstacle"></param>
    /// <param name="direction"></param>
    /// <returns></returns>
    public virtual PassState isCanPass(int[] obstacle, Direction direction, ObstacleNode obNode = null, PointNode ptNode = null)
    {
        return PassState.Pass;
    }

    /// <summary>
    /// 是否接触会死亡
    /// </summary>
    /// <returns></returns>
    public virtual bool isCanDead(PointNode ptNode = null)
    {
        return false;
    }

    /// <summary>
    /// 是否能穿过point点
    /// </summary>
    /// <param name="ptNode"></param>
    /// <returns></returns>
    public virtual PassState PtPass(PointNode ptNode)
    {
        if (ptNode != null)
        {
            return PassState.Stay;
        }
        else
        {
            return PassState.Pass;
        }
    }


    /// <summary>
    /// 能否离开自身点位
    /// </summary>
    /// <param name="obstacle"></param>
    /// <param name="direction"></param>
    /// <returns></returns>
    public virtual bool LeaveSelf(int[] obstacle, Direction direction)
    {
        return true;
    }
}
