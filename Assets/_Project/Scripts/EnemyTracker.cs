using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class EnemyTracker : MonoBehaviour
{
    [SerializeField] Transform player;
    [SerializeField, Min(0f)] float viewRange = 8f;
    [SerializeField, Range(0f, 360f)] float viewAngle = 120f;
    [SerializeField, Min(0f)] float turnSpeed = 90f;

    Rigidbody rb;
    Material lineMaterial;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        DrawViewRange();
    }

    private void DrawViewRange()
    {
        const int segments = 48;
        LineRenderer line = gameObject.AddComponent<LineRenderer>();
        line.useWorldSpace = false;
        line.loop = true;
        line.widthMultiplier = 0.09f;
        line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        lineMaterial = new Material(Shader.Find("Sprites/Default"));
        line.sharedMaterial = lineMaterial;
        line.startColor = line.endColor = new Color(1f, 0.65f, 0.15f);

        // 적의 로컬 좌표로 그리면 회전할 때 시야도 함께 돌아간다.
        Vector3 center = Vector3.up * 0.03f;
        line.positionCount = segments + 2;
        line.SetPosition(0, center);

        for (int i = 0; i <= segments; i++)
        {
            float angle = Mathf.Lerp(-viewAngle / 2f, viewAngle / 2f, (float)i / segments);
            Vector3 direction = Quaternion.Euler(0f, angle, 0f) * Vector3.forward;
            line.SetPosition(i + 1, center + direction * viewRange);
        }
    }

    private void OnDestroy()
    {
        Destroy(lineMaterial);
    }

    private void FixedUpdate()
    {
        if (player == null)
            return;

        // 1. 적에서 플레이어로 향하는 수평 벡터
        Vector3 toPlayer = player.position - rb.position;
        toPlayer.y = 0f;

        // 2. 탐지 거리 판정
        float distanceSqr = toPlayer.sqrMagnitude;

        if (distanceSqr < 0.0001f ||
            distanceSqr > viewRange * viewRange)
            return;

        // 3. 내적으로 시야각 판정
        Vector3 forward = rb.rotation * Vector3.forward;
        Vector3 dir = toPlayer.normalized;

        float dot = Vector3.Dot(forward, dir);
        float threshold = Mathf.Cos(
            viewAngle * 0.5f * Mathf.Deg2Rad
        );

        if (dot < threshold)
            return;

        // 4. 외적으로 회전 방향 판정
        float side = Vector3.Cross(forward, dir).y;

        // 5. 회전해야 하는 각도 계산
        float angle = Mathf.Atan2(side, dot) * Mathf.Rad2Deg;

        // 6. 회전 속도 제한
        float limit = turnSpeed * Time.fixedDeltaTime;
        float step = Mathf.Clamp(angle, -limit, limit);

        // 7. Quaternion 회전 적용
        Quaternion turn = Quaternion.AngleAxis(
            step, Vector3.up
        );

        rb.MoveRotation(turn * rb.rotation);
    }
}