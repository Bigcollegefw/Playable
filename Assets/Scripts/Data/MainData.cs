using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class MainData
{
    private DataBaseManager dataBaseMgr = DataBaseManager.Instance;
    public static MainData Instance;

    public MainData()
    {
        Instance = this;
    }

}
