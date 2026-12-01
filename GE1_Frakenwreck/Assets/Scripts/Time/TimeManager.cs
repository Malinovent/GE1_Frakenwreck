using System.Collections;
using UnityEngine;

public class TimeManager : MonoBehaviour
{
    public static TimeManager Singleton;

    private Coroutine hitStopCoroutine;

    private void Awake()
    {
        if (Singleton == null)
        {
            Singleton = this;           
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void HitStop(float pauseTime, float duration)
    {
        if(hitStopCoroutine != null)
        {
            StopCoroutine(hitStopCoroutine);
        }

        hitStopCoroutine = StartCoroutine(HitStopCoroutine(pauseTime, duration));
    }

    private IEnumerator HitStopCoroutine(float pauseTime, float duration)
    {
        Time.timeScale = 0;

        yield return new WaitForSecondsRealtime(pauseTime);

        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.unscaledDeltaTime;
            float t = elapsedTime / duration;
            Time.timeScale = Mathf.Lerp(Time.timeScale, 1, t);
            yield return new WaitForEndOfFrame();
        }


        Time.timeScale = 1;
    }


    /*
    private bool isHitStopped = false;
    private float timer = 0;

    private void Update()
    {
        if(isHitStopped)
        {
            timer += Time.unscaledDeltaTime;
        }
    }
    */
    public void SetTimeScale(float timeScale)
    {
        Time.timeScale = timeScale;
    }
}
