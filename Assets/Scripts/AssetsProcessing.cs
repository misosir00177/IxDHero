using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class AssetsProcessing : MonoBehaviour
{
    [SerializeField]
    ScriptableObject[] Table;
    void Start()
    {
        foreach (var item in Table)
        {
            EditorUtility.SetDirty(item);
        }
        
        AssetDatabase.SaveAssets();
    }
}
