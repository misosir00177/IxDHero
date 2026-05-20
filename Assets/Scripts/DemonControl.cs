using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DemonControl : MonoBehaviour
{
    [SerializeField] CinemachineImpulseSource cinemachineImpulseSource;
    [SerializeField] float ImpulseForce = 1f;
    [SerializeField] Animator animator;
    [SerializeField] string CheerAnimationName = "Demon_Cheers";
    [SerializeField] string JumpOutAnimationName = "Demon_JumpOut";
    [SerializeField] GameObject HitEffect;
    [SerializeField] GameObject BonkEffect;
    [SerializeField] GameObject[] SmashEffect;
    [SerializeField] SoundsSystem soundSystem;
    [SerializeField] GameManager gameManager;
    [SerializeField] Transform EffectParent;
    // Start is called before the first frame update
    float timer;

    private void Awake()
    {
        gameManager = FindObjectOfType<GameManager>();
        soundSystem = FindObjectOfType<SoundsSystem>();
    }
    private void Start()
    {
        animator.Play(JumpOutAnimationName);
    }
    private void Update()
    {
        timer += Time.deltaTime;
        if (timer >= 0.1f)
        {
            timer = 0f;
            var random_result = Random.Range(0, SmashEffect.Length);
            var temp_smash = Instantiate(SmashEffect[random_result], EffectParent);
            Destroy(temp_smash,1.3f);
        }
    }

    private void OnMouseDown()
    {
        cinemachineImpulseSource.GenerateImpulseWithForce(ImpulseForce);
        var HitEffectObject = Instantiate(HitEffect,EffectParent);
        Destroy(HitEffectObject,3f);
        var BonkEffectObject = Instantiate(BonkEffect,EffectParent);
        Destroy(BonkEffectObject, 3f);
        soundSystem.PlayAudio("Bonk_Sound", 0);
        gameManager.CalculateScore(true, true);
        animator.Play(CheerAnimationName);
        
    }

    public void OnLand()
    {
        cinemachineImpulseSource.GenerateImpulseWithForce(ImpulseForce);
    }
}
