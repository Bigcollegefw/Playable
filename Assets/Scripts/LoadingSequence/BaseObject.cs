using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 加载序列类
public class BaseObject 
{
    public MainNode mainNode => MainNode.Instance;
    public MainData mainData => this.mainNode.mainData;
    public string key { get; private set; }
    public BaseObject()
    {
        this.init();
    }

    public virtual void init()
    {
        this.key = $"{this.GetType().toString()}{int.MaxValue.toCCRandomIndex()}";
    }

    public virtual void start()
    {
        
    }

    public virtual void update(float dt)
    {
        
    }

    public virtual void stop()
    {
        
    }
}
