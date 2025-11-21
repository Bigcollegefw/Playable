using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// 这个块主要是哪些放在哪些边缘栏杆的。
public class Floor_Edge : Floor_Common
{
    public List<GameObject> BgList;

    public override void InitFloor()
    {
        base.InitFloor();
        // 批量将 BgList 集合中所有元素的 “激活状态” 设置为未激活
        BgList.ForEach(e => { e.setActiveByCheck(false); });
        this.floorType = FloorType.EDGE;
        if (!parentFloorNode) return;
        var obstacleList = parentFloorNode.fData.obstacle;
        if (obstacleList != null && obstacleList.Length > 0)
        {
            for (int i = 0; i < obstacleList.Length; i++)
            {
                // 设置栏杆的父节点坐标与 bg 在屏幕上的显示位置一致
                int row = parentFloorNode.fData.pos.row;
                int col = parentFloorNode.fData.pos.col;
                var pos = mainData.GetVector2(col, row);
                int bgIndex = obstacleList[i];
                if (bgIndex >= 0 && bgIndex < BgList.Count)
                {
                    GameObject bg = BgList[bgIndex];
                    bg.setActiveByCheck(true);
                    if (bgIndex == 0)
                    {
                        pos.x += 2f;
                        pos.y += 21f;
                        SetSprite(bg, pos, row, 0);
                    }
                    else if (bgIndex == 1)
                    {
                        pos.x += 123f;
                        pos.y += 20f;
                        SetSprite(bg, pos, row, 1);
                    }
                    else if (bgIndex == 2)
                    {
                        pos.x += 2f;
                        pos.y -= 82f;
                        row++;
                        SetSprite(bg, pos, row, 2);
                    }
                    else if (bgIndex == 3)
                    {
                        pos.x -= 0f;
                        pos.y += 20f;
                        SetSprite(bg, pos, row, 3);
                    }
                }
            }
            
        }

    }

    /// <summary>
    /// 设置栏杆图片及位置
    /// </summary>
    public void SetSprite(GameObject bgImg, Vector2 pos, int row, int bgIndex)
    {
        Sprite sp = null;
        if (bgIndex == 0 || bgIndex == 2)
        {
            sp = CacheManager.Instance.loadResourceByAssetBundle<Sprite>("Art_SceneHorizontalFence_Happy.png");
        }
        else
        {
            sp = CacheManager.Instance.loadResourceByAssetBundle<Sprite>("Art_SceneVerticalFence_Happy.png");
        }
        bgImg.GetComponent<Image>().sprite = sp;
        Transform parentTransform = mainData.obstacleLayerList[$"ObLayer{row}"];
        bgImg.transform.SetParent(parentTransform, false);
        if (bgIndex == 1 || bgIndex == 3)
        {
            bgImg.transform.SetAsLastSibling();
        }
        else
        {
            bgImg.transform.SetAsFirstSibling();
        }
        bgImg.GetComponent<RectTransform>().anchoredPosition = pos;
    }
}
