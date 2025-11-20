using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Floor_Common : Floor
{
    public override PassState isCanPass(int[] obstacle, Direction direction, ObstacleNode obNode = null, PointNode ptNode = null)
    {
        if (obNode != null)
        {
            return PassState.Dont;
        }
        if (obstacle != null && obstacle.Length > 0)
        {
            if (direction == Direction.Up)
            {
                if (obstacle.Contains(2)) { return PassState.Dont; }
                else if (obstacle.Contains(0))
                {
                    return PassState.Stay;
                }
                else
                {
                    return PtPass(ptNode);
                }
            }
            else if (direction == Direction.Down)
            {
                if (obstacle.Contains(0)) { return PassState.Dont; }
                else if (obstacle.Contains(2))
                {
                    return PassState.Stay;
                }
                else
                {
                    return PtPass(ptNode);
                }
            }
            else if (direction == Direction.Left)
            {
                if (obstacle.Contains(1)) { return PassState.Dont; }
                else if (obstacle.Contains(3))
                {
                    return PassState.Stay;
                }
                else
                {
                    return PtPass(ptNode);
                }
            }
            else if (direction == Direction.Right)
            {
                if (obstacle.Contains(3)) { return PassState.Dont; }
                else if (obstacle.Contains(1))
                {
                    return PassState.Stay;
                }
                else
                {
                    return PtPass(ptNode);
                }
            }
        }
        else
        {
            return PtPass(ptNode);
        }
        return PassState.Pass;
    }


    public override bool isCanDead(PointNode ptNode = null)
    {
        if (ptNode != null && ptNode.isCanDead())
        {
            return true;
        }
        return false;
    }

    public override bool LeaveSelf(int[] obstacle, Direction direction)
    {
        if (obstacle != null && obstacle.Length > 0)
        {
            if (direction == Direction.Up)
            {
                if (!obstacle.Contains(0)) { return true; }
                else
                {
                    return false;
                }

            }
            else if (direction == Direction.Down)
            {
                if (!obstacle.Contains(2)) { return true; }
                else
                {
                    return false;
                }
            }
            else if (direction == Direction.Left)
            {
                if (!obstacle.Contains(3)) { return true; }
                else
                {
                    return false;
                }
            }
            else if (direction == Direction.Right)
            {
                if (!obstacle.Contains(1)) { return true; }
                else
                {
                    return false;
                }
            }
        }
        return true;
    }



}
