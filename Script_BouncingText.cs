using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Script_BouncingText : MonoBehaviour
{
    [SerializeField] AnimationCurve myCurve;
    [SerializeField] float myBounceTime = 1.5f;
    [SerializeField] float myScaleModifier = 0.7f;

    float myTimer;

    private void Update()
    {
        if(myTimer > 0f)
        {
            myTimer = Mathf.Max(0f, myTimer - Time.deltaTime);
            transform.localScale = Vector3.one * (1f + myCurve.Evaluate(myTimer / myBounceTime) * myScaleModifier);
        }
        
    }
    public void StartBounce()
    {
        myTimer = myBounceTime;
    }
}
