using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GeneralProcess : MonoBehaviour
{
    public void InactivateThisObject()
    {
        this.gameObject.SetActive(false);
    }
}
