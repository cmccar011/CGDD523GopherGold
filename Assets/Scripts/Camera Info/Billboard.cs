using UnityEngine;

public class Billboard : MonoBehaviour
{
    public bool isBillboarded = true;

    private Camera cachedFallbackCamera;

    private void LateUpdate()
    {
        IsBillboarding();
    }

    private Camera GetTargetCamera()
    {
        if (Camera.main != null)
            return Camera.main;

        if (Camera.current != null)
            return Camera.current;

        if (cachedFallbackCamera == null)
            cachedFallbackCamera = FindFirstObjectByType<Camera>();

        return cachedFallbackCamera;
    }

    void IsBillboarding()
    {
        Camera cam = GetTargetCamera();
        if (cam == null) return;

        if (isBillboarded)
            transform.rotation = Quaternion.Euler(0f, cam.transform.rotation.eulerAngles.y, 0f);
        else
            transform.rotation = cam.transform.rotation;
    }
}