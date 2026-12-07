using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(MinecartController))]
public class CartStatus : MonoBehaviour
{
    [Header("Target Sprite")]
    [SerializeField] private SpriteRenderer targetSpriteRenderer;

    [Header("Stun / Hit Sprite")]
    [SerializeField] private Sprite stunHitSprite;
    [SerializeField] private Sprite stunAltSprite;
    [SerializeField] private float stunSpriteInterval = 0.12f;

    [Header("Blink / Invulnerability")]
    [SerializeField] private float blinkHz = 8f;
    [SerializeField] private float graceAfterStun = 0.5f;
    [SerializeField] private Sprite blinkSpriteA;
    private Vector3 baseScale;
    [SerializeField] private Sprite blinkSpriteB;

    public bool IsStunned { get; private set; }
    public bool IsInvulnerable => invulnTimer > 0f;
    public bool IsProtected => IsStunned || IsInvulnerable;
    public float Lift { get; private set; }

    private MinecartController cart;
    private Sprite baseSprite;
    private bool hasSavedBaseSprite;

    private float stunTimer;
    private float stunAnimClock;
    private bool useAltStunSprite;

    private float liftTimer, liftDuration, liftHeight;

    private float invulnTimer;
    private float blinkClock;
    private bool blinkVisibleState;
    private bool useAltBlinkSprite;

    private readonly List<Renderer> blinkRenderers = new List<Renderer>();

    private void Awake()
    {
        cart = GetComponent<MinecartController>();

        if (targetSpriteRenderer == null && cart != null && cart.VisualRoot != null)
        {
            targetSpriteRenderer = cart.VisualRoot.GetComponentInChildren<SpriteRenderer>();
        }
    }

    private void Update()
    {
        float dt = Time.deltaTime;

        // 1. Stunned / Hit phase
        if (stunTimer > 0f)
        {
            stunTimer -= dt;
            UpdateStunSprite(dt);

            if (stunTimer <= 0f)
            {
                IsStunned = false;
                targetSpriteRenderer.transform.localScale = baseScale;
                SetInvulnerable(graceAfterStun);
            }
        }

        // 2. Vertical hop / lift
        if (liftTimer > 0f)
        {
            liftTimer -= dt;
            float k = Mathf.Clamp01(1f - liftTimer / liftDuration);
            Lift = liftTimer > 0f ? liftHeight * 4f * k * (1f - k) : 0f;
        }

        // 3. Blinking / Invulnerability phase
        if (invulnTimer > 0f)
        {
            invulnTimer -= dt;
            blinkClock += dt * blinkHz;

            bool nextVisible = blinkClock % 1f < 0.5f;
            foreach (Renderer r in blinkRenderers)
            {
                r.enabled = nextVisible;
            }

            if (nextVisible != blinkVisibleState)
            {
                blinkVisibleState = nextVisible;
                StepBlinkSprite();
            }

            if (invulnTimer <= 0f)
            {
                StopBlink();
            }
        }
    }

    public bool Stun(float duration, float animDuration, float height, float liftTime)
    {
        if (IsProtected || cart.IsOut || duration <= 0f) return false;

        CaptureBaseSpriteIfNeeded();

        IsStunned = true;
        stunTimer = duration;
        stunAnimClock = 0f;
        useAltStunSprite = false;

        if (cart.IsGrounded && height > 0f && liftTime > 0f)
        {
            liftHeight = height;
            liftDuration = liftTime;
            liftTimer = liftTime;
        }

        ApplyHitSpriteNow();
        return true;
    }

    public void SetInvulnerable(float seconds)
    {
        if (seconds <= 0f) return;

        CaptureBaseSpriteIfNeeded();
        invulnTimer = Mathf.Max(invulnTimer, seconds);

        if (blinkRenderers.Count == 0 && cart != null && cart.VisualRoot != null)
        {
            foreach (Renderer r in cart.VisualRoot.GetComponentsInChildren<Renderer>())
            {
                if (r.enabled)
                {
                    blinkRenderers.Add(r);
                }
            }

            blinkClock = 0f;
            blinkVisibleState = true;
            useAltBlinkSprite = false;

            if (!IsStunned && targetSpriteRenderer != null && blinkSpriteA != null)
            {
                targetSpriteRenderer.sprite = blinkSpriteA;
            }
        }
    }

    public void CancelAll()
    {
        IsStunned = false;
        stunTimer = 0f;
        liftTimer = 0f;
        Lift = 0f;
        invulnTimer = 0f;

        StopBlink();
        RestoreBaseSprite();
    }

    private void CaptureBaseSpriteIfNeeded()
    {
        if (!hasSavedBaseSprite && targetSpriteRenderer != null)
        {
            baseSprite = targetSpriteRenderer.sprite;
            baseScale = targetSpriteRenderer.transform.localScale;
            hasSavedBaseSprite = true;
        }
    }

    private void ApplyHitSpriteNow()
    {
        if (targetSpriteRenderer == null) return;

        if (stunHitSprite != null)
        {
            targetSpriteRenderer.sprite = stunHitSprite;
            targetSpriteRenderer.transform.localScale = baseScale * 0.85f;
        }
    }

    private void UpdateStunSprite(float dt)
    {
        if (targetSpriteRenderer == null || stunHitSprite == null) return;

        // If a second stun sprite is assigned, alternate while stunned; otherwise hold stunHitSprite
        if (stunAltSprite != null && stunSpriteInterval > 0f)
        {
            stunAnimClock += dt;
            if (stunAnimClock >= stunSpriteInterval)
            {
                stunAnimClock -= stunSpriteInterval;
                useAltStunSprite = !useAltStunSprite;
                targetSpriteRenderer.sprite = useAltStunSprite ? stunAltSprite : stunHitSprite;
            }
        }
        else
        {
            targetSpriteRenderer.sprite = stunHitSprite;
        }
    }

    private void StepBlinkSprite()
    {
        // Don't override active stun sprite if both stun and invulnerability overlap
        if (IsStunned || targetSpriteRenderer == null) return;

        if (blinkSpriteA != null && blinkSpriteB != null)
        {
            useAltBlinkSprite = !useAltBlinkSprite;
            targetSpriteRenderer.sprite = useAltBlinkSprite ? blinkSpriteA : blinkSpriteB;
        }
        else if (blinkSpriteA != null)
        {
            targetSpriteRenderer.sprite = blinkVisibleState ? blinkSpriteA : baseSprite;
        }
    }

    private void StopBlink()
    {
        foreach (Renderer r in blinkRenderers)
        {
            if (r != null) r.enabled = true;
        }
        blinkRenderers.Clear();

        useAltBlinkSprite = false;

        if (!IsStunned)
        {
            RestoreBaseSprite();
        }
    }

    private void RestoreBaseSprite()
    {
        if (hasSavedBaseSprite && targetSpriteRenderer != null && baseSprite != null)
        {
            targetSpriteRenderer.sprite = baseSprite;
        }
        hasSavedBaseSprite = false;
    }
}