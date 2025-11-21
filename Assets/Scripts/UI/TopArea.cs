using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TopArea : CustomUIComponent
{
    [SerializeField] private Text countdownText;
    [SerializeField] private Text stepCountText;
    [SerializeField] private List<GameObject> chapterNodeList;
    [SerializeField] private Image ImageFillBridge;


    public MainData mainData => MainData.Instance;


    public override void startComponent()
    {
        this.InitTopArea();
    }

    public void InitTopArea()
    {
        if (this.mainData.hasStepLimit)
        {
            this.stepCountText.gameObject.setActiveByCheck(true);
        }
        else
        {
            this.stepCountText.gameObject.setActiveByCheck(false);
        }



    }

    public void Update()
    {
        mainData.UpdateTime(Time.deltaTime);
        this.countdownText.text = Mathf.Round(this.mainData.countdownTime).ToString() + "s";
        if (this.mainData.hasStepLimit)
        {
            this.stepCountText.text = this.mainData.remainStep.ToString();
        }
    }
}
