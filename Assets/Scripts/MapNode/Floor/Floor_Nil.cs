using System.Collections;
using System.Collections.Generic;
using UnityEngine;


/// <summary>
/// 空白块
/// </summary>
public class Floor_Nil : Floor
{
    public override PassState isCanPass(int[] obstacle, Direction direction, ObstacleNode obNode = null, PointNode ptNode = null)
    {
        return PassState.Stay;
    }


    public override bool isCanDead(PointNode ptNode = null)
    {
        return true;
    }
}
