using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_CINEMACHINE
using Unity.Cinemachine;
#endif

public class SplitScreenCameraRig : MonoBehaviour
{
    [Header("Timing")]
    [Tooltip("How many frames to wait after Start before building split-screen rigs")]
    [SerializeField] private int waitFrames = 5;

    [Header("Audio")]
    [SerializeField] private bool onlyFirstRigListens = true;

    [Header("Debug")]
    [SerializeField] private bool debugLogs = true;

    private IEnumerator Start()
    {
        int frames = Mathf.Max(0, waitFrames);
        for (int i = 0; i < frames; i++)
        {
            yield return null;
        }

        RebuildSplitScreen();
    }

    public void RebuildSplitScreen()
    {
        var manager = GGameManager.instance;
        if (manager == null)
        {
            if (debugLogs) Debug.LogWarning("[SplitScreen] GGameManager.instance is null.");
            return;
        }

        if (manager.playerList == null || manager.playerList.Count == 0)
        {
            if (debugLogs) Debug.LogWarning("[SplitScreen] GGameManager.instance.playerList is null or empty.");
            return;
        }

        List<(GameObject playerObj, Transform target, GameObject rig)> entries =
            new List<(GameObject, Transform, GameObject)>();

        foreach (GameObject playerObj in manager.playerList)
        {
            if (playerObj == null)
            {
                if (debugLogs) Debug.LogWarning("[SplitScreen] Found null entry in playerList.");
                continue;
            }

            if (!playerObj.activeInHierarchy)
            {
                if (debugLogs) Debug.LogWarning($"[SplitScreen] '{playerObj.name}' in playerList is inactive in hierarchy.");
                continue;
            }

            // Look for a nested PlayerCameraRig child first; fall back to the object holding a Camera/CinemachineCamera
            Transform rigTransform = FindNestedCameraRig(playerObj.transform);
            if (rigTransform == null)
            {
                if (debugLogs) Debug.LogWarning($"[SplitScreen] No camera rig found inside '{playerObj.name}'.");
                continue;
            }

            Transform target = ResolveFollowTarget(playerObj.transform, rigTransform);
            entries.Add((playerObj, target, rigTransform.gameObject));
        }

        int count = entries.Count;
        if (count == 0)
        {
            if (debugLogs) Debug.LogWarning("[SplitScreen] No active player camera rigs found from playerList.");
            return;
        }

        for (int i = 0; i < count; i++)
        {
            var entry = entries[i];
            entry.rig.SetActive(true);
            entry.rig.name = $"PlayerCameraRig_{i + 1}_{entry.target.name}";

            ConfigureCamera(entry.rig, i, count);
            ConfigureCinemachine(entry.rig, entry.target, i);

            if (debugLogs)
            {
                Debug.Log($"[SplitScreen] Configured '{entry.rig.name}' on '{entry.playerObj.name}' following '{entry.target.name}'");
            }
        }
    }

    private Transform FindNestedCameraRig(Transform playerRoot)
    {
        foreach (Transform child in playerRoot.GetComponentsInChildren<Transform>(true))
        {
            if (child == playerRoot) continue;

            if (child.name.StartsWith("PlayerCameraRig") ||
                child.GetComponentInChildren<Camera>(true) != null)
            {
                return child;
            }
        }

        return null;
    }

    private Transform ResolveFollowTarget(Transform playerRoot, Transform rigTransform)
    {
        // Prefer a child that isn't the camera rig itself; otherwise fall back to playerRoot
        foreach (Transform child in playerRoot)
        {
            if (child != rigTransform && !child.name.StartsWith("PlayerCameraRig"))
            {
                return child;
            }
        }

        return playerRoot;
    }

    private void ConfigureCamera(GameObject rig, int index, int totalCount)
    {
        Camera cam = rig.GetComponentInChildren<Camera>(true);
        if (cam != null)
        {
            cam.enabled = true;
            cam.rect = GetViewportRect(totalCount, index);
            cam.depth = index;
        }

        AudioListener listener = rig.GetComponentInChildren<AudioListener>(true);
        if (listener != null)
        {
            listener.enabled = !onlyFirstRigListens || index == 0;
        }
    }

    private void ConfigureCinemachine(GameObject rig, Transform target, int index)
    {
#if UNITY_CINEMACHINE
        OutputChannels channel = (OutputChannels)(1 << index);

        CinemachineBrain[] brains = rig.GetComponentsInChildren<CinemachineBrain>(true);
        foreach (var brain in brains)
        {
            brain.enabled = true;
            brain.ChannelMask = channel;
        }

        CinemachineCamera[] vCams = rig.GetComponentsInChildren<CinemachineCamera>(true);
        foreach (var vc in vCams)
        {
            vc.enabled = true;
            vc.OutputChannel = channel;
            vc.Follow = target;
            vc.LookAt = target;
            vc.Priority = 10;
        }
#endif
    }

    private Rect GetViewportRect(int playerCount, int index)
    {
        if (playerCount <= 1)
            return new Rect(0f, 0f, 1f, 1f);

        if (playerCount == 2)
            return new Rect(index == 0 ? 0f : 0.5f, 0f, 0.5f, 1f);

        float xPos = (index % 2 == 0) ? 0f : 0.5f;
        float yPos = (index < 2) ? 0.5f : 0f;
        return new Rect(xPos, yPos, 0.5f, 0.5f);
    }
}
