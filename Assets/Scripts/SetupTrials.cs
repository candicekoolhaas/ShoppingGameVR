using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UXF;

public class SetupTrials : MonoBehaviour
{
    public void delayedStart()
    {
        StartCoroutine(WaitToStart());
    }

    IEnumerator WaitToStart()
    {
        yield return new WaitForSeconds(0.5f);
        Session.instance.BeginNextTrial();
    }
}
