using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName ="SO_UniveralManager")]
public class SO_UniveralManager : ScriptableObject
{
    public string StudentName;
    [Tooltip("倒數的最大值(秒)")]
    public float MaximumCountdownTime;
    public float TimeRemaining;
    [Tooltip("學分最大值")]
    public int MaximumCredit;
    public int Credit;
    [Tooltip("學期總分")]
    public int Score;

    public bool JustBegining = true;

}
