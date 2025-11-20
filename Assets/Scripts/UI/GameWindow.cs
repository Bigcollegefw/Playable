using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameWindow : BaseUI
{
    public MapNode mapNode;

    // public TouchNode touchNode;

    public MainData mainData => MainData.Instance;

    public override void start(IUIData uiData)
    { 
        this.mainData.InitGameData(); // 这个必须放在base.start前面，
                                      // 因为在base.start里面会初始化地图，
                                      // 数据都是直接从DatabaseManager取的
        base.start(uiData);
        
        LevelData levelData = DataBaseManager.Instance.curLevelConfig;

        
    }
}
