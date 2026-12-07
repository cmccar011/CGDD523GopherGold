using System.Collections;
using UnityEngine;

public class WhenHitScript : MonoBehaviour
{
    [Header("Prefab References")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite normalSprite;
    [SerializeField] private Sprite hitSprite;

    [Header("Settings")]
    [SerializeField] private float hitDuration = 3f;

    private Coroutine hitCoroutine;

    private void Awake()
    {
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        if (spriteRenderer != null && normalSprite != null)
        {
            spriteRenderer.sprite = normalSprite;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        TriggerHit();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        TriggerHit();
    }

    public void TriggerHit()
    {
        if (hitCoroutine != null)
        {
            StopCoroutine(hitCoroutine);
        }
        hitCoroutine = StartCoroutine(HitSpriteRoutine());
    }

    private IEnumerator HitSpriteRoutine()
    {
        if (spriteRenderer != null && hitSprite != null)
        {
            spriteRenderer.sprite = hitSprite;
        }

        yield return new WaitForSeconds(hitDuration);

        if (spriteRenderer != null && normalSprite != null)
        {
            spriteRenderer.sprite = normalSprite;
        }

        hitCoroutine = null;
    }
}