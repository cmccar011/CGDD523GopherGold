using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(MinecartController))]
public class HatBoomerang : MonoBehaviour
{
    [Header("Hat")]
    [SerializeField] private GameObject hatPrefab;
    [SerializeField] private Sprite hatSprite;
    [SerializeField] private Transform throwOrigin;
    [SerializeField] private Vector2 originOffset = new Vector2(1f, 0.6f);
    [SerializeField] private GameObject helmetToHide;
    public float spinSpeed = 720f;

    [Header("Charge (hold the button)")]
    [SerializeField] private float minDistance = 4f;
    [SerializeField] private float maxDistance = 16f;
    [SerializeField] private float maxChargeTime = 1.2f;

    [Header("Flight")]
    [SerializeField] private float minSpeed = 8f;
    [SerializeField] private float maxSpeed = 28f;
    [SerializeField] private AnimationCurve speedCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
    public bool returnMirrorsDistance = false;
    public float catchDistance = 1.2f;
    public float maxFlightTime = 8f;

    [Header("Rail Following")]
    public float railOffset = 0.6f;
    public float railFollowDistance = 3f;
    public float railSnapSpeed = 12f;

    [Header("Hit")]
    public float hitRadius = 1f;
    public float laneTolerance = 0.75f;
    public bool canHitOnReturn = true;
    public float stunDuration = 1.5f;
    public float stunAnimDuration = 0.8f;
    public float liftHeight = 1f;
    public float liftDuration = 1f;
    public float shakeAmplitude = 0.3f;
    public float shakeDuration = 0.25f;

    private MinecartController cart;
    private InputAction boomerangAction;
    private GameObject activeHat;
    private bool charging;
    private float chargeTime;

    public Vector3 CatchPoint => throwOrigin != null ? throwOrigin.position : cart.transform.position + Vector3.up * originOffset.y;

    private void Awake()
    {
        cart = GetComponent<MinecartController>();
        boomerangAction = GetComponentInParent<PlayerInput>().currentActionMap["Boomerang"];
    }

    private bool CanAct => !cart.IsOut && !cart.Status.IsStunned && activeHat == null;

    public void OnBoomerang(InputValue value)
    {
        if (value.isPressed && CanAct)
        {
            charging = true;
            chargeTime = 0f;
        }
    }

    private void Update()
    {
        if (helmetToHide != null) helmetToHide.SetActive(activeHat == null);

        if (!charging) return;

        if (cart.IsOut || cart.Status.IsStunned)
        {
            charging = false;
            return;
        }

        chargeTime = Mathf.Min(chargeTime + Time.deltaTime, maxChargeTime);

        if (!boomerangAction.IsPressed())
        {
            charging = false;
            Throw(Mathf.Lerp(minDistance, maxDistance, chargeTime / maxChargeTime));
        }
    }

    private void Throw(float distance)
    {
        Vector2 direction = cart.transform.forward;
        direction = direction.sqrMagnitude < 0.01f ? Vector2.right : direction.normalized;

        Vector3 origin = throwOrigin != null
            ? throwOrigin.position
            : cart.transform.position + new Vector3(Mathf.Sign(direction.x) * originOffset.x, originOffset.y, 0f);
        origin.z = cart.LaneZ;

        if (hatPrefab != null)
        {
            activeHat = Instantiate(hatPrefab, origin, Quaternion.identity);
        }
        else
        {
            activeHat = new GameObject("HatBoomerang");
            activeHat.transform.position = origin;
            SpriteRenderer sr = activeHat.AddComponent<SpriteRenderer>();
            sr.sprite = hatSprite;
            sr.sortingOrder = 10;
        }

        HatProjectile projectile = activeHat.GetComponent<HatProjectile>();
        if (projectile == null) projectile = activeHat.AddComponent<HatProjectile>();
        projectile.Launch(this, cart, direction, distance);
    }

    public float SpeedAt(float t)
    {
        return Mathf.Lerp(minSpeed, maxSpeed, speedCurve.Evaluate(Mathf.Clamp01(t)));
    }
}