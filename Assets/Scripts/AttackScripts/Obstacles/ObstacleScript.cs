using UnityEngine;

public class ObstacleScript : MonoBehaviour
{
    [Header("Hit")]
    [SerializeField] private float hitRadius = 0.8f;
    [SerializeField] private float laneTolerance = 0.75f;
    [SerializeField] private bool jumpingClearsIt = true;
    [SerializeField] private float stunDuration = 1.5f;
    [SerializeField] private float stunAnimDuration = 0.8f;
    [SerializeField] private float liftHeight = 1f;
    [SerializeField] private float liftDuration = 1f;

    [Header("Feedback")]
    [SerializeField] private float shakeAmplitude = 0.3f;
    [SerializeField] private float shakeDuration = 0.25f;

    [Header("Debug")]
    [SerializeField] private bool debugLogging = false;

    private void Update()
    {
        Vector3 pos = transform.position;
        float radiusSqr = hitRadius * hitRadius;

        foreach (MinecartController cart in MinecartController.All)
        {
            if (cart.IsOut) continue;
            if (jumpingClearsIt && !cart.IsGrounded) continue;

            CartStatus status = cart.Status;
            if (status == null || status.IsProtected) continue;
            if (Mathf.Abs(cart.LaneZ - pos.z) > laneTolerance) continue;

            Vector3 p = cart.transform.position;
            float dx = p.x - pos.x, dy = p.y - pos.y;
            if (dx * dx + dy * dy > radiusSqr) continue;

            if (status.Stun(stunDuration, stunAnimDuration, liftHeight, liftDuration))
            {
                if (debugLogging) Debug.Log($"[{name}] hit {cart.name}");
                ScreenShake.Shake(shakeAmplitude, shakeDuration);
                Break();
                return;
            }
        }
    }

    private void Break()
    {

        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, hitRadius);
    }
}