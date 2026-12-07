using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_CINEMACHINE
using Unity.Cinemachine;
#endif

public class SplitScreenCameraRig : MonoBehaviour
{
    [SerializeField] private int waitFrames = 5;

    [SerializeField] private bool onlyFirstRigListens = true;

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
            return;
        }

        if (manager.playerList == null || manager.playerList.Count == 0)
        {
            return;
        }

        List<(GameObject playerObj, Transform target, GameObject rig)> entries =
            new List<(GameObject, Transform, GameObject)>();

        foreach (GameObject playerObj in manager.playerList)
        {
            if (playerObj == null)
            {
                continue;
            }

            if (!playerObj.activeInHierarchy)
            {
                continue;
            }

            Transform rigTransform = FindNestedCameraRig(playerObj.transform);
            if (rigTransform == null)
            {
                continue;
            }

            Transform target = ResolveFollowTarget(playerObj.transform, rigTransform);
            entries.Add((playerObj, target, rigTransform.gameObject));
        }

        int count = entries.Count;
        if (count == 0)
        {
            return;
        }

        for (int i = 0; i < count; i++)
        {
            var entry = entries[i];
            entry.rig.SetActive(true);
            entry.rig.name = $"PlayerCameraRig_{i + 1}_{entry.target.name}";

            ConfigureCamera(entry.rig, i, count);
            ConfigureCinemachine(entry.rig, entry.target, i);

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
