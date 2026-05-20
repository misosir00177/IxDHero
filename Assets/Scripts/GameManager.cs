using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [Header("Game Status")]
    [SerializeField] Text TimeText;
    [SerializeField] Animator PhaseTextAnimator;
    [SerializeField] Text PhaseText;
    [SerializeField] Text CreditText;
    [SerializeField] Text ScoreText;
    int secsAnimationFlag = 1;
    [SerializeField] RectTransform CalculatingEffectTextParent;
    [SerializeField] GameObject Score_Adding_EffectText;
    [SerializeField] GameObject Score_Minus_EffectText;
    [SerializeField] GameObject Credit_Minus_EffectText;
    [Header("SO Ref / SO來源")]
    [SerializeField] SO_UniveralManager UniveralManager;
    [SerializeField] GenerateSystem genereteSystem;
    [SerializeField] GameObject GameStartCanvas;
    [SerializeField] GameObject StartTimeline;
    [SerializeField] public bool doCountDown = false;
    [SerializeField] Animator TransitAnimator;
    [SerializeField] string TransitInName = "TransitUI_In";
    [SerializeField] string TransitOutName = "TransitUI_Out";
    [SerializeField] AudioSource BGM;
    bool doLoaded = false;

    float raw_time;
    //float time_remain;
    float mins;
    float secs;
    string formatted_time;
    private void Awake()
    {
        UniveralManager.Credit = UniveralManager.MaximumCredit;
        UniveralManager.Score = 0;
        mins = Mathf.FloorToInt(UniveralManager.MaximumCountdownTime / 60);
        secs = Mathf.FloorToInt(UniveralManager.MaximumCountdownTime % 60);
        if (mins > 0)
        {
            formatted_time = string.Format("{0:0}分{1:00}秒", mins, secs);
        }
        else if (mins == 0)
        {
            formatted_time = string.Format("{0:00}秒", secs);
        }
        RefreshStatus();
    }
    void Update()
    {
        if (doCountDown)
        {
            raw_time += Time.deltaTime;
            UniveralManager.TimeRemaining = UniveralManager.MaximumCountdownTime - raw_time;

            mins = Mathf.FloorToInt(UniveralManager.TimeRemaining / 60);
            secs = Mathf.FloorToInt(UniveralManager.TimeRemaining % 60);
            if(secs == 59)
            {
                UniveralManager.JustBegining = false;
            }
            if (mins > 0)
            {
                formatted_time = string.Format("{0:0}分{1:00}秒", mins, secs);
            }
            else if (mins == 0)
            {
                formatted_time = string.Format("{0:00}秒", secs);
                switch (secs)
                {
                    case 30:
                        
                        if (secsAnimationFlag == 1)
                            SecEffectTextAnimationProcess();
                        break;
                    case 15:
                        if (secsAnimationFlag == 2)
                            SecEffectTextAnimationProcess();
                        break;
                    case 10:
                        if (secsAnimationFlag == 3)
                            SecEffectTextAnimationProcess();
                        break;
                    case 8:
                        if (secsAnimationFlag == 4)
                        {
                            secsAnimationFlag++;
                            PhaseText.text = "魔王出現!";
                            PhaseTextAnimator.SetTrigger("FadeUp");
                        }
                        break;
                    case 5:
                        if (secsAnimationFlag == 5)
                            SecEffectTextAnimationProcess();
                        break;
                    case 0:
                        if (secsAnimationFlag == 6)
                        {
                            if (!doLoaded)
                            {
                                doLoaded = true;
                                secsAnimationFlag++;
                                PhaseText.text = "Time Up!";
                                PhaseTextAnimator.SetTrigger("FadeUp");
                                TransitAnimator.Play(TransitInName);
                                StartCoroutine(AudioFade(true, BGM, 2f, 0));
                                WaitAndResult();
                            }
                        }
                        break;
                }
            }

            if (UniveralManager.TimeRemaining <= 0)
            {
                UniveralManager.TimeRemaining = 0;
                doCountDown = false;
            }

            TimeText.text = "剩餘時間：" + formatted_time;

            if(UniveralManager.TimeRemaining < 120 && UniveralManager.TimeRemaining > 0)
            {
                if(UniveralManager.Credit == 0)
                {
                    if (!doLoaded)
                    {
                        doLoaded = true;
                        PhaseText.text = "沒學分了!";
                        PhaseTextAnimator.SetTrigger("FadeUp");
                        TransitAnimator.Play(TransitInName);
                        StartCoroutine(AudioFade(true, BGM, 2f, 0));
                        WaitAndResult();
                    }
                }
            }

        }
    }

    private void SecEffectTextAnimationProcess()
    {
        secsAnimationFlag++;
        PhaseText.text = secs.ToString() + "秒";
        PhaseTextAnimator.SetTrigger("FadeUp");
    }

    public void CalculateScore(bool isTotalScore, bool isAdding = false)
    {
        if (isTotalScore)
        {
            if (isAdding)
            {
                UniveralManager.Score += 10;
                RefreshStatus();
                var temp = Instantiate(Score_Adding_EffectText, CalculatingEffectTextParent);
                Destroy(temp, 0.8f);
            }
            else if (!isAdding)
            {
                UniveralManager.Score -= 10;
                if(UniveralManager.Credit <= 0)
                    UniveralManager.Credit = 0;
                else
                    UniveralManager.Credit--;
                RefreshStatus();
                var temp = Instantiate(Score_Minus_EffectText, CalculatingEffectTextParent);
                Destroy(temp, 0.8f);

            }
        }
        else if (!isTotalScore)
        {
            var temp = Instantiate(Credit_Minus_EffectText, CalculatingEffectTextParent);
            Destroy(temp, 0.8f);
        }

    }

    void RefreshStatus()
    {
        CreditText.text = "剩餘學分：" + UniveralManager.Credit.ToString();
        ScoreText.text = UniveralManager.StudentName + "\n學期總分：" + UniveralManager.Score.ToString();
        TimeText.text = "剩餘時間：" + formatted_time;
    }

    public void ChangeCountDown(bool doCount)
    {
        GameStartCanvas.SetActive(false);
        StartTimeline.SetActive(false);
        doCountDown = doCount;
        PhaseText.text = "START!";
        PhaseTextAnimator.SetTrigger("FadeUp");
        genereteSystem.canGenerate = true;
    }
    /// <summary>
    /// 處理音源之淡出入的涵式
    /// </summary>
    /// <param name="FadeIn">是否為淡入，目前一併寫true即可</param>
    /// <param name="audioSource">欲處理的音源</param>
    /// <param name="Duration">淡出入的時長，指定單位為float</param>
    /// <param name="TargetVol">目標音量，指定單位為float，若為淡出則指定0f</param>
    /// <returns></returns>

    public IEnumerator AudioFade(bool FadeIn, AudioSource audioSource, float Duration, float TargetVol)
    {
        if (!FadeIn)
        {
            double lengthOfSource = (double)audioSource.clip.samples / audioSource.clip.frequency;
            yield return new WaitForSecondsRealtime((float)(lengthOfSource - Duration));

        }
        float time = 0f;
        float startVol = audioSource.volume;
        while (time < Duration)
        {
            time += Time.deltaTime;
            audioSource.volume = Mathf.Lerp(startVol, TargetVol, time / Duration);
            yield return null;
        }

        yield break;
    }

    async void WaitAndResult()
    {
        await Task.Delay(2500);
        SceneManager.LoadScene("SuccessUI");
    }
}
