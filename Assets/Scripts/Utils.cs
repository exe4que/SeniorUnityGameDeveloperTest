
using System;
using System.Collections;
using UnityEngine;

public static class Utils
{
    public static Coroutine DelayedCallInSeconds(this MonoBehaviour caller, float seconds, Action method,
        bool unscalled = false)
    {
        if (caller.isActiveAndEnabled)
        {
            return caller.StartCoroutine(DelayedCallInSecondsCo(seconds, method, unscalled));
        }

        return null;
    }
    

    private static IEnumerator DelayedCallInSecondsCo(float seconds, Action method, bool unscaled = false)
    {
        var startTime = unscaled ? Time.unscaledTime : Time.time;
        float time = 0;
        do
        {
            yield return null;
            time = unscaled ? Time.unscaledTime : Time.time;
        } while (time < startTime + seconds);

        method.Invoke();
    }
}
