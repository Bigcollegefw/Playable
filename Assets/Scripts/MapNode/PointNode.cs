using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PointNode : MonoBehaviour
{
    private PointLevel pointType;

    private MainData mainData => MainData.Instance;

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
}
