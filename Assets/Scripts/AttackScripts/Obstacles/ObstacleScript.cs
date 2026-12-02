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
    [SerializeField] private GameObject breakEffect;

    private void Update()
    {
        foreach (MinecartController cart in MinecartController.All)
        {
            if (cart.IsOut || cart.Status.IsProtected) continue;
            if (jumpingClearsIt && !cart.IsGrounded) continue;
            if (Mathf.Abs(cart.LaneZ - transform.position.z) > laneTolerance) continue;
            if (Vector2.Distance(cart.transform.position, transform.position) > hitRadius) continue;

            cart.Status.Stun(stunDuration, stunAnimDuration, liftHeight, liftDuration);
            ScreenShake.Shake(shakeAmplitude, shakeDuration);

            if (breakEffect != null) Destroy(Instantiate(breakEffect, transform.position, transform.rotation), 2f);
            Destroy(gameObject);
            return;
        }
    }
}