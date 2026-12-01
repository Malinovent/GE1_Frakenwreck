using UnityEngine;

public class TimeHandler : MonoBehaviour
{
    [SerializeField] private float pauseTime = 0.1f;
    [SerializeField] private float duration = 1.5f;

    public void HitStop()
    {
        TimeManager.Singleton.HitStop(pauseTime, duration);
    }
}