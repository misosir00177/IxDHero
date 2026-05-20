using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterDetection : MonoBehaviour
{
    [Tooltip("無論從何而來，一定要隨機取絕變/不變身，適用於中間的變身區域")]
    [SerializeField] bool AbsoluteRandomTransform = false;

    [SerializeField] bool doDetectFlippedCharacters = false;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (AbsoluteRandomTransform)
        {
            var randomResult = Random.Range(0, 2);
            Debug.Log("變身隨機數：" + randomResult);
            if (randomResult == 1)
                collision.gameObject.GetComponent<ProfFuControl>().doTransform();

        }else if (!AbsoluteRandomTransform)
        {
            if (doDetectFlippedCharacters)
            {
                if (collision.gameObject.GetComponent<ProfFuControl>().isFlipped)
                {
                    var randomResult = Random.Range(0, 2);
                    Debug.Log("變身隨機數：" + randomResult);
                    if (randomResult == 1)
                        collision.gameObject.GetComponent<ProfFuControl>().doTransform();

                }
            }
            else if (!doDetectFlippedCharacters)
            {
                if (!collision.gameObject.GetComponent<ProfFuControl>().isFlipped)
                {
                    var randomResult = Random.Range(0, 2);
                    Debug.Log("變身隨機數：" + randomResult);
                    if (randomResult == 1)
                        collision.gameObject.GetComponent<ProfFuControl>().doTransform();

                }
            }
        }
        

        
        
    }


}
