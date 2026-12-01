using System.Collections;
using UnityEngine;

public class InvincibilityBehaviour : MonoBehaviour
{
    //1. Communicate with health script to make the player invincible.
    //2. Flash the player's sprite

    [SerializeField] private Health health;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private float flashDuration = 0.1f;
    [SerializeField] private int flashCount = 5;

    private Coroutine coroutine;

    public void StartInvincibility()
    {
        //StopAllCoroutines();

        if(coroutine != null)
        {
            StopCoroutine(coroutine);
        }

        coroutine = StartCoroutine(FlashPlayer());
    }

    private IEnumerator FlashPlayer()
    {
        health.SetInvincible(true);

        int currentFlashCount = 0;
        while (currentFlashCount < flashCount)
        {
            spriteRenderer.enabled = false;
            spriteRenderer.color = new Color(1,0.5f,0.5f,1);
            transform.localScale = new Vector3(0.8f, 0.8f, 0.8f);

            yield return new WaitForSeconds(flashDuration / 2);

            spriteRenderer.enabled = true;
            spriteRenderer.color = new Color(1,1, 1, 1);
            transform.localScale = new Vector3(1,1, 1);

            yield return new WaitForSeconds(flashDuration / 2);

            currentFlashCount++;
        }

        health.SetInvincible(false);
    }
}
