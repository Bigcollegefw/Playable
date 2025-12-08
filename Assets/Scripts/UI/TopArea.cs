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

    private Coroutine fillAnimationCoroutine;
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
        int chapterIndex = GetChapterIndex();
        for (int i = 0; i < chapterNodeList.Count; i++)
        {
            Image imgPass = chapterNodeList[i].GetComponent<Transform>().Find("imgPass").gameObject.GetComponent<Image>();
            Image imgUnPass = chapterNodeList[i].GetComponent<Transform>().Find("imgUnPass").gameObject.GetComponent<Image>();
            Image imgCurrent = chapterNodeList[i].GetComponent<Transform>().Find("imgCurrent").gameObject.GetComponent<Image>();
            Text txt = chapterNodeList[i].GetComponent<Transform>().Find("Text").gameObject.GetComponent<Text>();
            txt.text = (i+1).ToString();
            if (i == chapterIndex - 1)
            {
                imgCurrent.gameObject.setActiveByCheck(true);
            }
            else if (i < chapterIndex - 1)
            {
                imgCurrent.gameObject.setActiveByCheck(false);
                imgUnPass.gameObject.setActiveByCheck(false);
            }
            else
            {
                imgCurrent.gameObject.setActiveByCheck(false);
                imgUnPass.gameObject.setActiveByCheck(true);
            }
        }


        StartCoroutine(PlayAnimationAfterFrame());
    }

    private IEnumerator PlayAnimationAfterFrame()
    {
        // 等待一帧，确保UI已经可见
        yield return null;
        PlayEnterAnimation();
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

    private int GetChapterIndex()
    {
        int index = DataBaseManager.Instance.curLevel % 5;
        return index == 0 ? 5 : index; // 处理5的倍数关卡（如第5关、第10关等）
    }

    public void PlayEnterAnimation()
    {
        if (ImageFillBridge != null && chapterNodeList.Count > 1)
        {
            int chapterIndex = GetChapterIndex();
            float targetFillAmount = (float)(chapterIndex - 1) / (chapterNodeList.Count - 1);
            float startFillAmount = (chapterIndex > 1) ? (chapterIndex - 2f) / (chapterNodeList.Count - 1) : 0f;
            Debug.Log($"动画触发：start={startFillAmount}, target={targetFillAmount}, 时间={Time.time}");
            // 停止当前正在播放的动画（替代 Dotween 的 DOKill()）
            if (fillAnimationCoroutine != null)
            {
                StopCoroutine(fillAnimationCoroutine);
            }
            
            // 启动新的插值动画协程（时长0.5秒，线性插值，和原Dotween效果一致）
            fillAnimationCoroutine = StartCoroutine(FillAmountLerpCoroutine(startFillAmount, targetFillAmount, 0.5f));
         
        } 

    }

    /// <summary>
    /// 原生线性插值动画协程
    /// </summary>
    /// <param name="startValue">起始fillAmount</param>
    /// <param name="targetValue">目标fillAmount</param>
    /// <param name="duration">动画时长</param>
    private IEnumerator FillAmountLerpCoroutine(float startValue, float targetValue, float duration)
    {
        float elapsedTime = 0f; // 已流逝时间
        ImageFillBridge.fillAmount = startValue; // 初始值
        
        while (elapsedTime < duration)
        {
            // 线性插值计算当前fillAmount（Ease.Linear效果）
            float t = elapsedTime / duration;
            ImageFillBridge.fillAmount = Mathf.Lerp(startValue, targetValue, t);
            
            elapsedTime += Time.deltaTime;
            yield return null; // 等待下一帧
        }
        
        // 动画结束后确保设置为目标值（避免浮点误差）
        ImageFillBridge.fillAmount = targetValue;
        fillAnimationCoroutine = null; // 重置动画标记
    }

    private void OnDestroy()
    {
    // 组件销毁时，停止当前动画协程（避免协程还在访问已销毁的ImageFillBridge）
    if (fillAnimationCoroutine != null)
    {
        StopCoroutine(fillAnimationCoroutine);
        fillAnimationCoroutine = null;
    }
    }
}
