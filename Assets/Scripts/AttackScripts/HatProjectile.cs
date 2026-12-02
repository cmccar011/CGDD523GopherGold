using UnityEngine;

public class HatProjectile : MonoBehaviour
{
    private HatBoomerang owner;
    private MinecartController thrower;

    private Vector2 direction;
    private Vector2 heading;
    private float targetDistance;
    private float throwZ;
    private int railLane;

    private bool returning;
    private float legTravelled;
    private float returnLegLength;
    private float age;

    public void Launch(HatBoomerang hatOwner, MinecartController who, Vector2 dir, float distance)
    {
        owner = hatOwner;
        thrower = who;
        direction = dir;
        heading = dir;
        targetDistance = Mathf.Max(0.1f, distance);
        throwZ = transform.position.z;
        railLane = who.CurrentLane;
    }

    private void Update()
    {
        age += Time.deltaTime;
        if (thrower.IsOut || age > owner.maxFlightTime)
        {
            Destroy(gameObject);
            return;
        }

        transform.Rotate(0f, 0f, owner.spinSpeed * Time.deltaTime, Space.World);

        Vector3 pos = transform.position;

        if (!returning)
        {
            float step = owner.SpeedAt(legTravelled / targetDistance) * Time.deltaTime;

            if (!FollowRail(ref pos, step, direction)) pos += (Vector3)(heading * step);
            pos.z = throwZ;
            legTravelled += step;

            if (legTravelled >= targetDistance) BeginReturn(pos);
        }
        else
        {
            Vector3 toCatch = owner.CatchPoint - pos;
            float dist = toCatch.magnitude;

            float t = owner.returnMirrorsDistance ? dist / targetDistance : legTravelled / returnLegLength;
            float step = (owner.SpeedAt(t) + Mathf.Abs(thrower.CurrentSpeed)) * Time.deltaTime;

            if (dist <= owner.catchDistance || dist <= step)
            {
                Destroy(gameObject);
                return;
            }

            if (Mathf.Abs(toCatch.x) <= owner.catchDistance || !FollowRail(ref pos, step, toCatch)) pos += toCatch / dist * step;
            legTravelled += step;
        }

        transform.position = pos;
        CheckHits(pos);
    }

    private bool FollowRail(ref Vector3 pos, float step, Vector2 wanted)
    {
        if (!thrower.SampleRail(railLane, pos, out _, out Vector2 tangent, out _, out float distance)) return false;
        if (distance > owner.railFollowDistance) return false;

        Vector2 move = tangent * Mathf.Sign(Vector2.Dot(tangent, wanted)) * step;
        Vector3 next = pos + (Vector3)move;

        thrower.SampleRail(railLane, next, out Vector3 near, out _, out Vector2 normal, out _);
        float offset = Vector2.Dot((Vector2)(next - near), normal);
        offset = Mathf.Lerp(offset, owner.railOffset, 1f - Mathf.Exp(-owner.railSnapSpeed * Time.deltaTime));

        heading = move.normalized;
        pos = new Vector3(near.x + normal.x * offset, near.y + normal.y * offset, pos.z);
        return true;
    }

    private void BeginReturn(Vector3 from)
    {
        returning = true;
        legTravelled = 0f;
        returnLegLength = Mathf.Max(0.1f, (owner.CatchPoint - from).magnitude);
    }

    private void CheckHits(Vector3 pos)
    {
        if (returning && !owner.canHitOnReturn) return;

        foreach (MinecartController cart in MinecartController.All)
        {
            if (cart == thrower || cart.IsOut || cart.Status.IsProtected) continue;
            if (Mathf.Abs(cart.LaneZ - pos.z) > owner.laneTolerance) continue;
            if (Vector2.Distance(cart.transform.position, pos) > owner.hitRadius) continue;

            if (cart.Status.Stun(owner.stunDuration, owner.stunAnimDuration, owner.liftHeight, owner.liftDuration))
            {
                ScreenShake.Shake(owner.shakeAmplitude, owner.shakeDuration);
                if (!returning) BeginReturn(pos);
                return;
            }
        }
    }
}