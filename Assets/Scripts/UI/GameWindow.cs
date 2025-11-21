using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameWindow : BaseUI
{
    public MapNode mapNode;
    public TouchNode touchNode;

    [Header("上UI区域")]
    public TopArea topArea;

    public MainData mainData => MainData.Instance;

    public override void start(IUIData uiData)
    { 
        this.mainData.InitGameData(); // 这个必须放在base.start前面，
                                      // 因为在base.start里面会初始化地图，
                                      // 数据都是直接从DatabaseManager取的
        base.start(uiData);
        
        LevelData levelData = DataBaseManager.Instance.curLevelConfig;

        
    }


    protected override void stop()
    {
        this.mainData.stopGameData();

        base.stop();
    }

    // 自动跳转下一关
    public void JumpNextLevel(bool isRestart = true)
    {
        if (!isRestart)
        {
            if (dataIns.curLevel < dataIns.levelIdLimit)
            {
                dataIns.curLevel += 1;
            }
            else
            {
                Debug.Log("跳转下载");
                return;
            }
        }
        this.mainData.InitGameData();
        this.mapNode.InitMap();
        this.touchNode.InitTouch();
        this.topArea.InitTopArea();
    }

}
