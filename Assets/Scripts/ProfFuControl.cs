using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.Burst.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering.UI;
using UnityEngine.U2D.Animation;
using UnityEngine.VFX;

public class ProfFuControl : MonoBehaviour
{
    [Header("Main Settings / 主要設定")]
    [Tooltip("由近~遠 1~3")]
    [SerializeField] public int DistanceLayer;
    [SerializeField] public bool isFlipped = false;
    [SerializeField] public bool isNormal = false;
    [SerializeField] bool doMoving = true;
    [SerializeField] GameManager gameManager;
    [SerializeField] GenerateSystem generateSystem;
    [Header("Sprite Resolver / 表情轉換")]
    [SerializeField] SpriteResolver SpriteResolver_VRGogle;
    [SerializeField] SpriteResolver SpriteResolver_VRGogleDarkside;
    [SerializeField] SpriteResolver SpriteResolver_Head;
    [SerializeField] SpriteResolver SpriteResolver_LeftVRHandle;
    [SerializeField] SpriteResolver SpriteResolver_RightVRHandle;
    [Header("Animation / 動畫")]
    [SerializeField] bool isRunning = false;
    [SerializeField] Animator ProfFu_Mator;
    [SerializeField] Animator FarFu_Mator;
    [SerializeField] string WalkingAnimationName;
    [SerializeField] string RunningAnimationName;
    [SerializeField] string JumpOutAnimationName;
    [SerializeField] string Far_Main_JumpOutAnimationName;
    [SerializeField] string DamegedAnimationName;
    [SerializeField] VisualEffect Shine;
    [SerializeField] GameObject DarksideTransform;
    [SerializeField] GameObject ImpactGlowing;
    [SerializeField] GameObject DarksideFireSheild;
    [SerializeField] GameObject HitEffect;
    [SerializeField] GameObject BonkEffect;
    [SerializeField] GameObject WrongEffect;


    [Header("Audio / 語音")]
    [SerializeField] SoundsSystem SoundSystem;
    //[Tooltip("正常版被打時的音效，有兩個，會隨機撥放")]
    //[SerializeField] AudioSource[] Dameged_Normal;
    //[Tooltip("魔化版被打時的音效，有兩個，會隨機撥放")]
    //[SerializeField] AudioSource[] Dameged_Darkside;
    //[Tooltip("正常版打招呼的音效，有四個，會隨機撥放")]
    //[SerializeField] AudioSource[] Spawn_Normal;
    //[Tooltip("魔化版打招呼的音效，有三個，會隨機撥放")]
    //[SerializeField] AudioSource[] Spawn_Darkside;
    //[SerializeField] AudioSource Bonk_Sound;
    [Header("Cinemachine(Camera)/ 相機設定")]
    [SerializeField] CinemachineImpulseSource CinemachineImpulseSource;
    [SerializeField] float ImpulseForce = 1f;

    /// <summary>
    /// 0 = Dameged_Normal<br />
    /// 1 = Dameged_Darkside<br />
    /// 2 = Spawn_Normal<br />
    /// 3 = Spawn_Darkside
    /// </summary>
    int[] audio_randomResults = { 0, 0, 0, 0 };

    //[Header("Dev Inspect&Test / 開發監測")]
    //[SerializeField] bool VFXTest;
    // Start is called before the first frame update
    //void Start()
    //{
    //    RandomOutfit();

    //}

    // Update is called once per frame

    private void Awake()
    {
        gameManager = FindObjectOfType<GameManager>();
        CinemachineImpulseSource = FindObjectOfType<CinemachineImpulseSource>();
        SoundSystem = FindObjectOfType<SoundsSystem>();
        generateSystem = FindObjectOfType<GenerateSystem>();
    }

    void Update()
    {

        if (isNormal)
        {
            DarksideFireSheild.SetActive(false);
        }
        else if (!isNormal)
        {
            DarksideFireSheild.SetActive(true);
        }
        if (doMoving)
        {
            if (DistanceLayer != 3)
            {
                if (isRunning)
                {
                    ProfFu_Mator.Play(RunningAnimationName);
                    if (isFlipped)
                    {
                        gameObject.transform.Translate(0.15f, 0, 0);
                    }
                    else
                    {
                        gameObject.transform.Translate(-0.15f, 0, 0);
                    }
                }
                else if (!isRunning)
                {
                    ProfFu_Mator.Play(WalkingAnimationName);
                    if (isFlipped)
                    {
                        gameObject.transform.Translate(0.05f, 0, 0);
                    }
                    else
                    {
                        gameObject.transform.Translate(-0.05f, 0, 0);
                    }
                }
            }
            if (DistanceLayer == 3)
            {
                ProfFu_Mator.Play(JumpOutAnimationName);
                FarFu_Mator.Play(Far_Main_JumpOutAnimationName);
            }
        }
    }

    private void OnMouseDown()
    {
        doMoving = false;
        CinemachineImpulseSource.GenerateImpulseWithForce(ImpulseForce);
        HitEffect.SetActive(true);
        SoundSystem.PlayAudio("Bonk_Sound", 0);
        //Bonk_Sound.Play();
        Debug.Log("Hit");
        if (isNormal)
        {
            gameManager.CalculateScore(false);
            gameManager.CalculateScore(true, false);
            WrongEffect.SetActive(true);
            audio_randomResults[0] = Random.Range(0, 2);
            SoundSystem.PlayAudio("Dameged_Normal", audio_randomResults[0]);
            //Dameged_Normal[audio_randomResults[0]].Play();
        }
        else if (!isNormal)
        {
            gameManager.CalculateScore(true, true);
            BonkEffect.SetActive(true);
            audio_randomResults[1] = Random.Range(0, 2);
            SoundSystem.PlayAudio("Dameged_Darkside", audio_randomResults[1]);
            //Dameged_Darkside[audio_randomResults[1]].Play();
        }
        ProfFu_Mator.Play(DamegedAnimationName);

        Destroy(this.gameObject, 0.5f);
    }

    public void doDestroyWhole()
    {
        Destroy(gameObject);
    }

    public async void doTransform()
    {
        if (isNormal)
        {
            DarksideTransform.SetActive(true);
            ImpactGlowing.SetActive(true);
            await Task.Delay(300);
            isNormal = false;
            RandomOutfit();
            audio_randomResults[3] = Random.Range(0, 3);
            SoundSystem.PlayAudio("Spawn_Darkside", audio_randomResults[3]);
            //Spawn_Darkside[audio_randomResults[3]].Play();
            CinemachineImpulseSource.GenerateImpulseWithForce(ImpulseForce);
        }
        else if (!isNormal)
        {
            DarksideTransform.SetActive(true);
            ImpactGlowing.SetActive(true);
            await Task.Delay(300);
            isNormal = true;
            RandomOutfit();
            audio_randomResults[2] = Random.Range(0, 4);
            SoundSystem.PlayAudio("Spawn_Normal", audio_randomResults[2]);
            //Spawn_Normal[audio_randomResults[2]].Play();
            CinemachineImpulseSource.GenerateImpulseWithForce(ImpulseForce);
        }

    }

    public void doShineVFX()
    {
        if (!isNormal)
        {
            Shine.SendEvent("Shine");
        }
    }

    public void SpawnCheck(bool IsNormal, bool IsRunning, bool doRandomOutfit = true)
    {
        isNormal = IsNormal;
        isRunning = IsRunning;
        if (isNormal)
        {
            audio_randomResults[2] = Random.Range(0, 4);
            SoundSystem.PlayAudio("Spawn_Normal", audio_randomResults[2]);

        }
        else if (!isNormal)
        {
            audio_randomResults[3] = Random.Range(0, 3);
            SoundSystem.PlayAudio("Spawn_Darkside", audio_randomResults[3]);
        }
        if (doRandomOutfit)
        {
            RandomOutfit();
        }
        else if (!doRandomOutfit)
        {
            RegularOutfit();
        }
    }

    public void RegularOutfit()
    {
        if (isNormal)
        {
            SpriteResolver_Head.SetCategoryAndLabel("Head", "Normal");
            SpriteResolver_VRGogle.SetCategoryAndLabel("VRGogle", "None");
            SpriteResolver_VRGogleDarkside.SetCategoryAndLabel("VRGogleDarkSide", "None");
            SpriteResolver_LeftVRHandle.SetCategoryAndLabel("VRHandleL", "Off");
            SpriteResolver_RightVRHandle.SetCategoryAndLabel("VRHandleR", "Off");
        }
        else if (!isNormal)
        {
            SpriteResolver_Head.SetCategoryAndLabel("Head", "DarkSide");
            SpriteResolver_VRGogle.SetCategoryAndLabel("VRGogle", "None");
            SpriteResolver_VRGogleDarkside.SetCategoryAndLabel("VRGogleDarkSide", "DarkSide");
            SpriteResolver_LeftVRHandle.SetCategoryAndLabel("VRHandleL", "On");
            SpriteResolver_RightVRHandle.SetCategoryAndLabel("VRHandleR", "On");
        }
    }

    public void RandomOutfit()
    {
        if (!isNormal)
        {
            SpriteResolver_Head.SetCategoryAndLabel("Head", "DarkSide");
            var random_result_Gogle = Random.Range(0, 3);
            var random_result_LeftHandle = Random.Range(0, 2);
            var random_result_RightHandle = Random.Range(0, 2);
            if (random_result_Gogle == 0)
            {
                SpriteResolver_VRGogle.SetCategoryAndLabel("VRGogle", "None");
                SpriteResolver_VRGogleDarkside.SetCategoryAndLabel("VRGogleDarkSide", "None");
            }
            else if (random_result_Gogle == 1)
            {
                SpriteResolver_VRGogle.SetCategoryAndLabel("VRGogle", "Nomal");
                SpriteResolver_VRGogleDarkside.SetCategoryAndLabel("VRGogleDarkSide", "None");
            }
            else if (random_result_Gogle == 2)
            {
                SpriteResolver_VRGogle.SetCategoryAndLabel("VRGogle", "None");
                SpriteResolver_VRGogleDarkside.SetCategoryAndLabel("VRGogleDarkSide", "DarkSide");
            }
            if (random_result_LeftHandle == 0)
                SpriteResolver_LeftVRHandle.SetCategoryAndLabel("VRHandleL", "Off");
            else if (random_result_LeftHandle == 1)
                SpriteResolver_LeftVRHandle.SetCategoryAndLabel("VRHandleL", "On");
            if (random_result_RightHandle == 0)
                SpriteResolver_RightVRHandle.SetCategoryAndLabel("VRHandleR", "Off");
            else if (random_result_RightHandle == 1)
                SpriteResolver_RightVRHandle.SetCategoryAndLabel("VRHandleR", "On");


        }
        else if (isNormal)
        {
            SpriteResolver_Head.SetCategoryAndLabel("Head", "Normal");
            var random_result_Gogle = Random.Range(0, 2);
            var random_result_LeftHandle = Random.Range(0, 2);
            var random_result_RightHandle = Random.Range(0, 2);
            if (random_result_Gogle == 0)
            {
                SpriteResolver_VRGogle.SetCategoryAndLabel("VRGogle", "None");
                SpriteResolver_VRGogleDarkside.SetCategoryAndLabel("VRGogleDarkSide", "None");
            }
            else if (random_result_Gogle == 1)
            {
                SpriteResolver_VRGogle.SetCategoryAndLabel("VRGogle", "Nomal");
                SpriteResolver_VRGogleDarkside.SetCategoryAndLabel("VRGogleDarkSide", "None");
            }
            if (random_result_LeftHandle == 0)
                SpriteResolver_LeftVRHandle.SetCategoryAndLabel("VRHandleL", "Off");
            else if (random_result_LeftHandle == 1)
                SpriteResolver_LeftVRHandle.SetCategoryAndLabel("VRHandleL", "On");
            if (random_result_RightHandle == 0)
                SpriteResolver_RightVRHandle.SetCategoryAndLabel("VRHandleR", "Off");
            else if (random_result_RightHandle == 1)
                SpriteResolver_RightVRHandle.SetCategoryAndLabel("VRHandleR", "On");

        }
    }
}
