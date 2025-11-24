using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameCtrlStatus
{
    public const int None = 0;
    public const int Loading = 1;
    public const int Stay = 2;
    public const int Over = 3;
}
public class GameCtrl : MonoBehaviour
{
    private MainNode _mainNode;

    [Header("UI层级")]
    [SerializeField] private Canvas systemCanvas;
    [SerializeField] private Canvas noneCanvas;
    private Dictionary<UICanvasType, Canvas> canvasMap;
    public Canvas getCanvas(UICanvasType type) => this.canvasMap[type];
    public static GameCtrl instance;
    private List<BasesLoadingObject> _loadingObjectList;
     private float totalLoadingCount;
    private float loadingDelay; // 让加载时候延长一点等待时间。
    private StateObject _stateObject;
    public static List<string> LoadingObjectSeq = new List<string>()
    {
        // typeof(InitSettingLoadingObject).toString(),
        typeof(AssetBundleLoadObject).toString(),
        typeof(ConfigLoadingObject).toString(),
    };

    private bool isStepComplete;

    protected Dictionary<int, Action> statusActions => _stateObject.statusActions;
    //也是关联到 _stateObject 内部的字典，赋值操作都会直接作用于 _stateObject 中的对应字典。
    protected Dictionary<int, Action<float>> updateActions => _stateObject.updateActions;
    protected Dictionary<int, Action> leaveActions => _stateObject.leaveActions;

    private int baseState
    {
        get => this._stateObject.status;
        set => this._stateObject.status = value;
    }

    void Awake()
    {
        instance = this;
        this._mainNode = new MainNode();
        this._stateObject = new StateObject();
        this._loadingObjectList = new List<BasesLoadingObject>();
        this.canvasMap = new Dictionary<UICanvasType, Canvas>();
        this.canvasMap[UICanvasType.None] = this.noneCanvas;
        this.canvasMap[UICanvasType.System] = this.systemCanvas;

        this.statusActions[GameCtrlStatus.Loading] = this.runLoading;
        this.updateActions[GameCtrlStatus.Loading] = this.updateLoading;
        this.leaveActions[GameCtrlStatus.Loading] = this.leaveLoading;
    }

    void Start()
    {
        this.baseState = 1;
    }
    void Update()
    {
        this._stateObject.update(Time.deltaTime);
        if (this.isStepComplete)
        {
            this.isStepComplete = false;
            this.baseState += 1;
        }
        UIManager.Instance.update(Time.deltaTime);
        AudioManager.Instance.update(Time.deltaTime);
    }

    void runLoading()
    {
        Debug.Log("runLoading");
        // 创建要进行的步骤
        foreach (var className in LoadingObjectSeq)
        {
            var o = DataUtils.Instance.getActivator<BasesLoadingObject>(className); // 创建一个对象
            o.start();
            Debug.Log(o.toString());
            this._loadingObjectList.Add(o);
        }
        this.loadingDelay = 0.01f;
        this.totalLoadingCount = this._loadingObjectList.Count;
        Debug.Log("加载出来了" + totalLoadingCount + "个需要加载的东西");
    }

    void updateLoading(float dt)
    {
        if (this._loadingObjectList.Count == 0)
        {
            this.loadingDelay -= dt;
            if (this.loadingDelay <= 0)
            {
                this.isStepComplete = true;
            }
            return;
        }
        var o = this._loadingObjectList[0];
        o.update(dt);
        if (o.isComplete)
        {
            o.stop();
            this._loadingObjectList.RemoveAt(0);
        }
    }

    void leaveLoading()
    {
        Debug.Log("leaveLoading");
        foreach (var o in this._loadingObjectList)
        {
            o.stop();
        }
        this._loadingObjectList.Clear();
        _mainNode.ShowGameWindow();
    }
}
