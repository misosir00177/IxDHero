using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UI_Processor : MonoBehaviour
{
    [SerializeField] InputField InputField_StudentName;
    [SerializeField] Text Btn_NormalMode_Text;
    [SerializeField] Text Btn_RankMode_Text;
    [SerializeField] GameObject Panel_RankingAndTutorial;
    [SerializeField] GameObject Panel_Ranking;
    [SerializeField] Animator Mator_Panel_RankingAndTutorial;
    [SerializeField] Animator Mator_Panel_Ranking;
    [SerializeField] string PanelOutName = "Panel_RAT_Out";
    [SerializeField] string RankPanelOutName = "RankingOut";
    [SerializeField] AudioSource Win10_USB_Cntc;
    [SerializeField] AudioSource Win10_USB_DisCntc;
    [SerializeField] AudioSource Win10_Error;
    [SerializeField] GameObject TransitAnimationObject;
    [SerializeField] GameObject StartTimeline;
    [SerializeField] AudioSource BGM;
    [Header("ProfFu")]
    [SerializeField] Animator[] ProfFu_Mator;
    [Tooltip("正常版打招呼的音效，有四個，會隨機撥放")]
    [SerializeField] AudioSource[] Hello_Normal;
    [SerializeField] AudioSource MidTerm;
    [SerializeField] string WalkingAnimationName = "ProfFu_Walking";
    [SerializeField] string RunningAnimationName = "ProfFu_Running";

    [SerializeField] SO_UniveralManager UniveralManager;

    bool ISACTIVE = false;
    int wrongButtonCounter = 0;

    private void Awake()
    {
        UniveralManager.JustBegining = true;
    }
    public void TappedButton(string button)
    {
        switch (button)
        {
            case "Btn_RankMode":
                GoToGame(true);
                break;
            case "Btn_NormalMode":
                GoToGame(false);
                break;
            case "Btn_Ranking_Tutorial":
                openRankingAndTutorial();
                break;
            case "Btn_Ranking":
                SwitchMenu(ISACTIVE);
                break;
            case "Btn_Return":
                BackToMainMenu();
                break;
            case "Btn_Motion_Running":
                ChangeMotion(true);
                break;
            case "Btn_Motion_Walking":
                ChangeMotion(false);
                break;
            default:
                break;
        }
    }

    void SwitchMenu(bool isAvtice)
    {
        if (isAvtice)
        {
            ISACTIVE = false;
            Mator_Panel_Ranking.Play(RankPanelOutName);
            Win10_USB_DisCntc.Play();
        }
        else if (!isAvtice)
        {
            ISACTIVE = true;
            Panel_Ranking.SetActive(true);
            Win10_USB_Cntc.Play();
        }
    }


    void GoToGame(bool isRankingMode)
    {
        if (isRankingMode)
        {
            if (InputField_StudentName.text == "")
            {
                if (wrongButtonCounter == 2)
                {
                    UniveralManager.StudentName = "互動系的某人";
                    MidTerm.Play();
                    TransitAnimationObject.SetActive(true);
                    StartCoroutine(AudioFade(true, BGM, 2f, 0));
                    WainAndStart();
                }
                else
                {
                    Win10_Error.Play();
                    Btn_RankMode_Text.text = "↖先輸入姓名！";
                    Btn_RankMode_Text.color = Color.red;
                    wrongButtonCounter++;
                    WaitAndChangeText();
                }

            }
            else
            {
                UniveralManager.StudentName = InputField_StudentName.text;
                MidTerm.Play();
                TransitAnimationObject.SetActive(true);
                StartCoroutine(AudioFade(true, BGM, 2f, 0));
                WainAndStart();
            }
        }
        else if (!isRankingMode)
        {
            if (InputField_StudentName.text == "")
            {
                if (wrongButtonCounter == 2)
                {
                    UniveralManager.StudentName = "互動系的某人";
                    MidTerm.Play();
                    TransitAnimationObject.SetActive(true);
                    StartCoroutine(AudioFade(true, BGM, 2f, 0));
                    StartTimeline.SetActive(true);
                }
                else
                {
                    Win10_Error.Play();
                    Btn_NormalMode_Text.text = "←先輸入姓名！";
                    Btn_NormalMode_Text.color = Color.red;
                    wrongButtonCounter++;
                    WaitAndChangeText();
                }
            }
            else
            {
                UniveralManager.StudentName = InputField_StudentName.text;
                MidTerm.Play();
                TransitAnimationObject.SetActive(true);
                StartCoroutine(AudioFade(true, BGM, 2f, 0));
                StartTimeline.SetActive(true);
            }

        }

    }

    void openRankingAndTutorial()
    {
        Panel_RankingAndTutorial.SetActive(true);
        Win10_USB_Cntc.Play();
    }

    void BackToMainMenu()
    {
        Mator_Panel_RankingAndTutorial.Play(PanelOutName);
        Win10_USB_DisCntc.Play();
    }


    async void WaitAndChangeText()
    {
        await Task.Delay(1000);
        Btn_NormalMode_Text.text = "劇情模式";
        Btn_NormalMode_Text.color = Color.black;
        Btn_RankMode_Text.text = "排行模式";
        Btn_RankMode_Text.color = Color.black;

    }

    void ChangeMotion(bool isRunning)
    {
        var random_result = Random.Range(0, 4);
        Hello_Normal[random_result].Play();
        if (isRunning)
        {
            foreach (var FuMators in ProfFu_Mator)
            {
                FuMators.Play(RunningAnimationName);
            }
        }
        else
        {
            foreach (var FuMators in ProfFu_Mator)
            {
                FuMators.Play(WalkingAnimationName);
            }
        }
    }

    public async void WainAndStart()
    {
        await Task.Delay(3000);
        SceneManager.LoadScene("SampleScene");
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
}
