using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GenerateSystem : MonoBehaviour
{
    [Tooltip("前次的生成過了指定秒數才會再次隨機生成腳色")]
    [SerializeField] float PrePhaseTimeRange = 60;
    [SerializeField] float NomalPhaseTimeRange = 50;
    [SerializeField] float NormalPhaseSpawnRate = 1;
    [SerializeField] float RushPhaseTimeRange = 20;
    [SerializeField] float MiddlePhaseTimeRange = 30;
    [SerializeField] float RushPhaseSpawnRate = 0.5f;
    [SerializeField] float LastPhaseTimeRange = 8;
    [SerializeField] float LastPhaseSpawnRate = 0.2f;
    [SerializeField] GameObject[] ProfFu;
    [SerializeField] GameObject Demon;
    [SerializeField] GameObject TransformArea;
    [SerializeField] SO_UniveralManager UniveralManager;
    public bool canGenerate = false;
    float localTime;
    bool demonGenerated = false;
    private void Start()
    {

    }
    // Update is called once per frame
    void Update()
    {
        if (canGenerate)
        {
            if (UniveralManager.TimeRemaining >= PrePhaseTimeRange)
            {
                localTime += Time.deltaTime;
                if (localTime >= 1.8f)
                {
                    localTime = 0;
                    var random_result = Random.Range(0, 2);
                    if (random_result == 0)
                        Spawn(true, false, false);
                    if (random_result == 1)
                        Spawn(false, false, false);

                }
            }
            else if (UniveralManager.TimeRemaining < PrePhaseTimeRange && UniveralManager.TimeRemaining > NomalPhaseTimeRange)
            {
                localTime += Time.deltaTime;
                if (localTime >= 1.5f)
                {
                    localTime = 0;
                    var random_result = Random.Range(0, 5);
                    if (random_result == 0)
                        Spawn(true, true, false);
                    if (random_result == 1)
                        Spawn(true, false, false);
                    if (random_result == 2)
                        Spawn(false, true, false);
                    if (random_result == 3)
                        Spawn(false, false, false);
                }
            }
            else if (UniveralManager.TimeRemaining <= NomalPhaseTimeRange && UniveralManager.TimeRemaining > MiddlePhaseTimeRange)
            {
                TransformArea.SetActive(true);
                localTime += Time.deltaTime;
                if (localTime >= 1.4f)
                {
                    localTime = 0;
                    var random_result = Random.Range(0, 2);
                    if (random_result == 0)
                        Spawn(true, false, true);
                    if (random_result == 1)
                        Spawn(false, false, true);
                }
            }
            else if (UniveralManager.TimeRemaining <= MiddlePhaseTimeRange && UniveralManager.TimeRemaining > RushPhaseTimeRange)
            {
                localTime += Time.deltaTime;
                if (localTime >= 1.4f)
                {
                    localTime = 0;
                    var random_result = Random.Range(0, 5);
                    if (random_result == 0)
                        Spawn(true, true, true);
                    if (random_result == 1)
                        Spawn(true, false, true);
                    if (random_result == 2)
                        Spawn(false, true, true);
                    if (random_result == 3)
                        Spawn(false, false, true);
                }
            }
            else if (UniveralManager.TimeRemaining <= RushPhaseTimeRange && UniveralManager.TimeRemaining > LastPhaseTimeRange)
            {
                localTime += Time.deltaTime;
                if (localTime >= 0.9f)
                {
                    localTime = 0;
                    var random_result = Random.Range(0, 5);
                    if (random_result == 0)
                        Spawn(true, true, true);
                    if (random_result == 1)
                        Spawn(true, false, true);
                    if (random_result == 2)
                        Spawn(false, true, true);
                    if (random_result == 3)
                        Spawn(false, false, true);
                }
            }
            else if (UniveralManager.TimeRemaining < LastPhaseTimeRange && UniveralManager.TimeRemaining > 0)
            {
                if (!demonGenerated)
                {
                    Debug.Log("Demon Generated");
                    demonGenerated = true;
                    Demon.SetActive(true);
                }
            }
            else if(UniveralManager.TimeRemaining <= 0 && !UniveralManager.JustBegining)
            {
                canGenerate = false;
                Demon.SetActive(false);
            }

            
        }
    }

    public void Spawn(bool isNormal, bool isRunning, bool doRandomOutfit = true)
    {
        var random_result = Random.Range(0, ProfFu.Length);
        var spawned = Instantiate(ProfFu[random_result]);
        spawned.gameObject.GetComponent<ProfFuControl>().SpawnCheck(isNormal, isRunning, doRandomOutfit);
        if (spawned.gameObject.GetComponent<ProfFuControl>().DistanceLayer == 1 || spawned.gameObject.GetComponent<ProfFuControl>().DistanceLayer == 2)
        {
            if (isRunning)
            {
                Destroy(spawned, 4f);
            }
            else
            {
                Destroy(spawned, 8f);
            }
        }
    }
}
