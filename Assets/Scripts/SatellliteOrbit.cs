using UnityEngine;

public class SatelliteOrbit : MonoBehaviour
{
    [Header("Pusat & Parameter Orbit")]
    public Transform centerTarget;
    [Min(1f)] public float orbitRadius = 5f;
    public float orbitSpeedDegPerSec = 25f;
    [Range(-90f, 90f)] public float inclinationDeg = 0f;
    public float startAngleDeg = 0f;

    [Header("Rotasi Satelit")]
    public Vector3 selfRotationSpeed = new Vector3(0f, 40f, 0f);
    public bool faceOrbitDirection = true;

    [Header("Visualisasi Jalur (Tanpa LineRenderer)")]
    [Range(12, 180)] public int segments = 72;
    public Color pathColor = Color.cyan;
    public bool drawInGameDebug = true;

    private float currentAngleDeg;
    private Vector3 previousPosition;

    void Start()
    {
        currentAngleDeg = startAngleDeg;
        previousPosition = CalculateOrbitPosition(currentAngleDeg);
        transform.position = previousPosition;
    }

    void Update()
    {
        if (centerTarget == null) return;

        currentAngleDeg += orbitSpeedDegPerSec * Time.deltaTime;
        if (currentAngleDeg >= 360f) currentAngleDeg -= 360f;
        if (currentAngleDeg < 0f) currentAngleDeg += 360f;

        Vector3 nextPosition = CalculateOrbitPosition(currentAngleDeg);
        transform.position = nextPosition;

        if (faceOrbitDirection)
        {
            Vector3 moveDir = nextPosition - previousPosition;
            if (moveDir.sqrMagnitude > 0.000001f)
            {
                transform.rotation = Quaternion.LookRotation(moveDir.normalized, Vector3.up);
            }
        }

        transform.Rotate(selfRotationSpeed * Time.deltaTime, Space.Self);

        if (drawInGameDebug)
        {
            DrawOrbitDebugLines();
        }

        previousPosition = nextPosition;
    }

    public Vector3 CalculateOrbitPosition(float angleDeg)
    {
        float rad = angleDeg * Mathf.Deg2Rad;
        Vector3 flatPoint = new Vector3(Mathf.Cos(rad) * orbitRadius, 0f, Mathf.Sin(rad) * orbitRadius);
        Quaternion tilt = Quaternion.Euler(inclinationDeg, 0f, 0f);
        Vector3 centerPos = centerTarget != null ? centerTarget.position : Vector3.zero;
        return centerPos + (tilt * flatPoint);
    }

    private void DrawOrbitDebugLines()
    {
        float step = 360f / segments;
        for (int i = 0; i < segments; i++)
        {
            Vector3 p1 = CalculateOrbitPosition(i * step);
            Vector3 p2 = CalculateOrbitPosition((i + 1) * step);
            Debug.DrawLine(p1, p2, pathColor);
        }
    }

    void OnDrawGizmos()
    {
        if (centerTarget == null) return;

        Gizmos.color = pathColor;
        float step = 360f / segments;
        for (int i = 0; i < segments; i++)
        {
            Vector3 p1 = CalculateOrbitPosition(i * step);
            Vector3 p2 = CalculateOrbitPosition((i + 1) * step);
            Gizmos.DrawLine(p1, p2);
        }
    }
}