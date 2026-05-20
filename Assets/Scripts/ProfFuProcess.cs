using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProfFuProcess : MonoBehaviour
{
    [SerializeField] ProfFuControl fuControl;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void Destroy_JumpAnimationEnd()
    {
        fuControl.doDestroyWhole();
    }
}
