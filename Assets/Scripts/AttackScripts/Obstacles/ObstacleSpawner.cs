using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Splines;
using Unity.Mathematics;

public class ObstacleSpawner : MonoBehaviour
{
    [Header("Obstacles")]
    [SerializeField] private GameObject[] obstaclePrefabs;
    [SerializeField] private int obstacleCount = 20;
    [SerializeField] private Transform parent;

    [Header("Tracks")]
    [SerializeField] private string railTag = "rail";
    [SerializeField] private string ignoreNameContains = "Reference";
    [SerializeField] private float startClearDistance = 30f;
    [SerializeField] private float endClearDistance = 10f;
    [SerializeField] private float segmentEdgeMargin = 2f;
    [SerializeField] private float minSpacing = 8f;

    [Header("Placement")]
    [SerializeField] private float surfaceOffset = 0f;
    [SerializeField] private bool matchTrackRotation = true;
    [SerializeField] private int seed = 0;
    [SerializeField] private bool spawnOnStart = true;

    private readonly List<GameObject> spawned = new List<GameObject>();
    private readonly List<Vector3> used = new List<Vector3>();
    private float trackMinX;
    private float trackMaxX;

    private class Track
    {
        public SplineContainer container;
        public float from;
        public float to;
    }

    private void Start()
    {
        if (spawnOnStart) Spawn();
    }

    public void Spawn()
    {
        Clear();

        List<Track> tracks = BuildTracks(out float total);

        bool clampRange = trackMaxX - trackMinX > startClearDistance + endClearDistance;

        System.Random rng = seed != 0 ? new System.Random(seed) : new System.Random();

        int attempts = 0;
        int maxAttempts = obstacleCount * 30;

        while (spawned.Count < obstacleCount && attempts++ < maxAttempts)
        {
            float pick = (float)rng.NextDouble() * total;
            Track track = tracks[0];
            foreach (Track t in tracks)
            {
                if (pick <= t.to - t.from) { track = t; break; }
                pick -= t.to - t.from;
            }

            float dist = track.from + pick;
            float normalized = SplineUtility.GetNormalizedInterpolation(track.container.Spline, dist, PathIndexUnit.Distance);
            track.container.Evaluate(normalized, out float3 p, out float3 tan, out float3 up);

            Vector3 pos = (Vector3)p;
            if (clampRange && (pos.x < trackMinX + startClearDistance || pos.x > trackMaxX - endClearDistance)) continue;
            if (TooClose(pos)) continue;

            Vector2 tangent = new Vector2(tan.x, tan.y);
            if (tangent.sqrMagnitude < 1e-6f) tangent = Vector2.right;
            tangent.Normalize();

            Vector2 normal = new Vector2(-tangent.y, tangent.x);
            if (normal.y < 0f) normal = -normal;

            pos += new Vector3(normal.x, normal.y, 0f) * surfaceOffset;

            GameObject prefab = obstaclePrefabs[rng.Next(obstaclePrefabs.Length)];
            if (prefab == null) continue;

            Quaternion rot = matchTrackRotation
                ? Quaternion.Euler(0f, 0f, Mathf.Atan2(tangent.y, tangent.x) * Mathf.Rad2Deg)
                : prefab.transform.rotation;

            GameObject go = Instantiate(prefab, pos, rot, parent);
            spawned.Add(go);
            used.Add(pos);
        }
    }

    public void Clear()
    {
        foreach (GameObject go in spawned) if (go != null) Destroy(go);
        spawned.Clear();
        used.Clear();
    }

    private bool TooClose(Vector3 pos)
    {
        float sqr = minSpacing * minSpacing;
        foreach (Vector3 u in used)
        {
            if (Mathf.Abs(u.z - pos.z) > 0.1f) continue;
            float dx = u.x - pos.x, dy = u.y - pos.y;
            if (dx * dx + dy * dy < sqr) return true;
        }
        return false;
    }

    private bool HasRailTag(SplineContainer c)
    {
        if (string.IsNullOrEmpty(railTag)) return true;

        try
        {
            return c.CompareTag(railTag);
        }
        catch (UnityException)
        {
            railTag = null;
            return true;
        }
    }

    private List<Track> BuildTracks(out float total)
    {
        List<Track> list = new List<Track>();
        total = 0f;
        trackMinX = float.MaxValue;
        trackMaxX = float.MinValue;

        SplineContainer[] all = FindObjectsByType<SplineContainer>();
        foreach (SplineContainer c in all)
        {
            if (c.Spline == null || c.Spline.Count < 2) continue;
            if (!string.IsNullOrEmpty(ignoreNameContains) && c.name.Contains(ignoreNameContains)) continue;
            if (!HasRailTag(c)) continue;

            float length = c.CalculateLength();
            float from = segmentEdgeMargin;
            float to = length - segmentEdgeMargin;
            if (to <= from) continue;

            float a = ((Vector3)c.EvaluatePosition(0f)).x;
            float b = ((Vector3)c.EvaluatePosition(1f)).x;
            trackMinX = Mathf.Min(trackMinX, Mathf.Min(a, b));
            trackMaxX = Mathf.Max(trackMaxX, Mathf.Max(a, b));

            list.Add(new Track { container = c, from = from, to = to });
            total += to - from;
        }

        return list;
    }
}