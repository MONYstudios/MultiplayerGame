using UnityEngine;

public class RespawnAnimationEvent : MonoBehaviour
{
    public Health health;

    public void OnRespawnAnimationFinished()
    {
        health = GetComponentInParent<Health>();
        if (health != null)
            health.OnRespawnAnimationFinished();
    }
}