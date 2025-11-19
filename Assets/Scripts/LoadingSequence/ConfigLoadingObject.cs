using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ConfigLoadingObject : BasesLoadingObject
{
    public ConfigLoadingObject() : base()
    {
    }
    public override string desc => "正在加载配置……";

    enum LoadingState
    {
        None,
        Config,
        Over,
    }

    private LoadingState _loadingState;

    private LoadingState loadingState
    {
        get => this._loadingState;
        set
        {
            if(this._loadingState == value)
            {
                return;
            }
            this._loadingState = value;
            if (this._loadingState == LoadingState.Config)
            {
                DataBaseManager.Instance.load();
            }
            else if (this._loadingState == LoadingState.Over)
            {
                this.complete();
            }
        }
    }
}
