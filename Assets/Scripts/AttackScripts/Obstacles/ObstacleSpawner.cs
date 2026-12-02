using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Splines;
using Unity.Mathematics;

public class ObstacleSpawner : MonoBehaviour
{
    [SerializeField] private GameObject[] obstaclePrefabs;
    [SerializeField] private int obstacleCount = 20;
    [SerializeField] private Transform parent;
    [SerializeField] private string railTag = "rail";
    [SerializeField] private float startClearDistance = 30f;
    [SerializeField] private float endClearDistance = 10f;
    [SerializeField] private float segmentEdgeMargin = 2f;
    [SerializeField] private float minSpacing = 8f;
    [SerializeField] private float surfaceOffset = 0f;

    private void Start()
    {
        List<SplineContainer> rails = new List<SplineContainer>();
        float totalLength = 0f;
        float minX = float.MaxValue, maxX = float.MinValue;

        foreach (SplineContainer c in FindObjectsByType<SplineContainer>())
        {
            if (!c.CompareTag(railTag)) continue;

            rails.Add(c);
            totalLength += c.CalculateLength();

            float a = c.EvaluatePosition(0f).x;
            float b = c.EvaluatePosition(1f).x;
            minX = Mathf.Min(minX, a, b);
            maxX = Mathf.Max(maxX, a, b);
        }

        List<Vector3> placed = new List<Vector3>();
        int attempts = 0;

        while (placed.Count < obstacleCount && attempts++ < obstacleCount * 30)
        {
            float pick = UnityEngine.Random.value * totalLength;
            SplineContainer rail = rails[0];
            foreach (SplineContainer c in rails)
            {
                rail = c;
                float length = c.CalculateLength();
                if (pick <= length) break;
                pick -= length;
            }

            float t = Mathf.Clamp(pick, segmentEdgeMargin, rail.CalculateLength() - segmentEdgeMargin);
            t = SplineUtility.GetNormalizedInterpolation(rail.Spline, t, PathIndexUnit.Distance);
            rail.Evaluate(t, out float3 p, out float3 tan, out float3 up);

            Vector3 pos = p;
            if (pos.x < minX + startClearDistance || pos.x > maxX - endClearDistance) continue;
            if (IsTooClose(pos, placed)) continue;

            Vector2 tangent = new Vector2(tan.x, tan.y).normalized;
            Vector2 normal = new Vector2(-tangent.y, tangent.x);
            if (normal.y < 0f) normal = -normal;

            pos += (Vector3)(normal * surfaceOffset);
            Quaternion rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(tangent.y, tangent.x) * Mathf.Rad2Deg);

            Instantiate(obstaclePrefabs[UnityEngine.Random.Range(0, obstaclePrefabs.Length)], pos, rotation, parent);
            placed.Add(pos);
        }
    }

    private bool IsTooClose(Vector3 pos, List<Vector3> placed)
    {
        foreach (Vector3 other in placed)
        {
            if (Mathf.Abs(other.z - pos.z) < 0.1f && Vector2.Distance(other, pos) < minSpacing) return true;
        }
        return false;
    }
}