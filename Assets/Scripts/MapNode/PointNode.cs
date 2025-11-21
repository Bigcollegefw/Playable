using System.Collections;
using System.Collections.Generic;
using Spine.Unity;
using UnityEngine;

public class PointNode : MonoBehaviour
{
    public SkeletonGraphic pointSkeleton;
    private PointLevel pointType;

    /// <summary>是否解锁</summary>
    [HideInInspector]
    public bool isUnLock = false;
    [HideInInspector]
    /// <summary>是否收集</summary>
    public bool isCollected = false;

    private MainData mainData => MainData.Instance;

    private List<string> spineNames = new List<string> { "Idle_Compass", "Idle_Map", "Idle_Point" };

    // 标识id, 用来区别是不是同一组的点位(组合型点位)
    [HideInInspector]
    public int commonId;

    /// <summary>
    /// 触碰是否会死亡
    /// </summary>
    /// <returns></returns>
    public bool isCanDead()
    {
        if (mainData.playerLevel < this.pointType)
        {
            return true;
        }
        return false;
    }

    /// <summary>
    /// 初始化点位
    /// </summary>
    /// <param name="_type">点位类型</param>
    /// <param name="_commonId">点位标识id，用来区别是不是同一组的点位(组合型点位)</param>
    public void InitPointNode(PointLevel _type, int _commonId)
    {
        this.gameObject.setCanvasShow(true);
        isUnLock = false;
        isCollected = false;
        this.SetPointType(_type);
        commonId = _commonId;
    }

    public void SetPointType(PointLevel type)
    {
        pointType = type;
        if (type == PointLevel.A)
        {
            int idx = UnityEngine.Random.Range(0, 3);
            pointSkeleton.playAnimation(spineNames[idx], true);
        }
        else
        {
            pointSkeleton.playAnimation("Idle_Fragment_Lock", true);
        }
    }
}
