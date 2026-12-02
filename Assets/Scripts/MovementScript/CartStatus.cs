using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(MinecartController))]
public class CartStatus : MonoBehaviour
{
    [Header("Stun Look")]
    [SerializeField] private SpriteRenderer stunRenderer;
    [SerializeField] private Sprite stunSpriteA;
    [SerializeField] private Sprite stunSpriteB;
    [SerializeField] private float stunSpriteInterval = 0.12f;

    [Header("Invulnerability")]
    [SerializeField] private float blinkHz = 8f;
    [SerializeField] private float graceAfterStun = 0.5f;

    public bool IsStunned { get; private set; }
    public bool IsInvulnerable => invulnTimer > 0f;
    public bool IsProtected => IsStunned || IsInvulnerable;
    public float Lift { get; private set; }

    private MinecartController cart;
    private float stunTimer;
    private float spriteTimer;
    private float spriteClock;
    private Sprite normalSprite;
    private bool normalEnabled;
    private float liftTimer, liftDuration, liftHeight;
    private float invulnTimer;
    private float blinkClock;
    private readonly List<Renderer> blinkRenderers = new List<Renderer>();

    private void Awake()
    {
        cart = GetComponent<MinecartController>();
    }

    private void Update()
    {
        float dt = Time.deltaTime;

        if (stunTimer > 0f)
        {
            stunTimer -= dt;
            if (stunTimer <= 0f)
            {
                IsStunned = false;
                SetInvulnerable(graceAfterStun);
            }
        }

        if (spriteTimer > 0f)
        {
            spriteTimer -= dt;
            spriteClock += dt;

            if (spriteTimer <= 0f) EndSprites();
            else stunRenderer.sprite = (int)(spriteClock / stunSpriteInterval) % 2 == 0 ? stunSpriteA : stunSpriteB;
        }

        if (liftTimer > 0f)
        {
            liftTimer -= dt;
            float k = Mathf.Clamp01(1f - liftTimer / liftDuration);
            Lift = liftTimer > 0f ? liftHeight * 4f * k * (1f - k) : 0f;
        }

        if (invulnTimer > 0f)
        {
            invulnTimer -= dt;
            blinkClock += dt * blinkHz;
            foreach (Renderer r in blinkRenderers) r.enabled = blinkClock % 1f < 0.5f;
            if (invulnTimer <= 0f) StopBlink();
        }
    }

    public bool Stun(float duration, float animDuration, float height, float liftTime)
    {
        if (IsProtected || cart.IsOut || duration <= 0f) return false;

        IsStunned = true;
        stunTimer = duration;

        if (cart.IsGrounded && height > 0f && liftTime > 0f)
        {
            liftHeight = height;
            liftDuration = liftTime;
            liftTimer = liftTime;
        }

        if (stunRenderer != null && stunSpriteA != null && stunSpriteB != null && spriteTimer <= 0f)
        {
            normalSprite = stunRenderer.sprite;
            normalEnabled = stunRenderer.enabled;
            stunRenderer.enabled = true;
            spriteTimer = Mathf.Min(animDuration, duration);
            spriteClock = 0f;
        }

        return true;
    }

    public void SetInvulnerable(float seconds)
    {
        if (seconds <= 0f) return;

        invulnTimer = Mathf.Max(invulnTimer, seconds);

        if (blinkRenderers.Count == 0)
        {
            foreach (Renderer r in cart.VisualRoot.GetComponentsInChildren<Renderer>())
                if (r.enabled) blinkRenderers.Add(r);
            blinkClock = 0f;
        }
    }

    public void CancelAll()
    {
        IsStunned = false;
        stunTimer = 0f;
        liftTimer = 0f;
        Lift = 0f;
        invulnTimer = 0f;
        if (spriteTimer > 0f) EndSprites();
        StopBlink();
    }

    private void EndSprites()
    {
        spriteTimer = 0f;
        stunRenderer.sprite = normalSprite;
        stunRenderer.enabled = normalEnabled;
    }

    private void StopBlink()
    {
        foreach (Renderer r in blinkRenderers) r.enabled = true;
        blinkRenderers.Clear();
    }
}