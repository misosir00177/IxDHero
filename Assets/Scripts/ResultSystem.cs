using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ResultSystem : MonoBehaviour
{
    [SerializeField] SO_UniveralManager UniveralManager;
    [SerializeField] Text Title;
    [SerializeField] Text Score;
    [SerializeField] Text Credit;
    [SerializeField] Text Grade;
    [SerializeField] Animator TransitAnimator;
    [SerializeField] string TransitInName = "TransitUI_In";
    [SerializeField] string TransitOutName = "TransitUI_Out";
    [SerializeField] AudioSource BGM;
    // Start is called before the first frame update
    void Start()
    {
        TransitAnimator.Play(TransitOutName);
        Title.text = UniveralManager.StudentName + "的學期總成績";
        Credit.text = UniveralManager.Credit.ToString();
        Score.text = UniveralManager.Score.ToString();
        if (UniveralManager.Credit == 5)
        {
            Grade.text = "歐趴";
            Grade.color = Color.green;
        }
        else if (UniveralManager.Credit < 5 && UniveralManager.Credit >= 1)
        {
            Grade.text = "表現普通";
            Grade.color = Color.black;
        }
        else if (UniveralManager.Credit == 0)
        {
            Grade.text = "死當";
            Grade.color = Color.red;
        }

    }

    public void ButtonClick()
    {
        TransitAnimator.Play(TransitInName);
        StartCoroutine(AudioFade(true, BGM, 2f, 0));
        WaitAndHome();
    }

    async void WaitAndHome()
    {
        await Task.Delay(2000);
        SceneManager.LoadScene("StartUI");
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
