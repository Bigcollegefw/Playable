using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 主要给地块这些东西使用，挂上之后就可以在BaseUI中驱动了。
public class CustomUIComponent : MonoBehaviour
{
    [Header("出缓存栈的时候是否被移除")]
    public bool unused;
    public DataBaseManager dataIns => DataBaseManager.Instance;
    public RectTransform rectTransform => this.transform as RectTransform;
    public Rect rect => this.rectTransform.rect;
    private bool isStart;

    public virtual void startComponent()
    {

    }

    public virtual void stopComponent()
    {

    }

    public void changeParent(Transform tr)
    {
        this.transform.SetParent(tr);
    }

    //通过 GetWorldCorners 获取 UI 元素四个角的世界坐标，计算中心点后转换为屏幕坐标
    public Vector2 getScreenPosByCenter()
    {
        var vec4 = new Vector3[4];
        this.rectTransform.GetWorldCorners(vec4);
        var center = Vector3.zero;
        foreach (var vec in vec4)
        {
            center += vec;
        }

        center = center / vec4.Length;
        return RectTransformUtility.WorldToScreenPoint(Camera.main, center);
    }
}
