using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class EnemyCombat : MonoBehaviour
{
    public enum Zone { Front, Left, Right, Back }

    [SerializeField, Min(1f)] float maxHealth = 30f;
    [SerializeField, Min(0f)] float minimumSpeed = 5f;

    Rigidbody body;

    public float MaxHealth => maxHealth;
    public float Health { get; private set; }
    public Zone? LastHit { get; private set; }

    void Awake()
    {
        body = GetComponent<Rigidbody>();
        Health = maxHealth;
    }

    void OnCollisionEnter(Collision collision)
    {
        Rigidbody other = collision.rigidbody;
        if (Health <= 0f || other == null ||
            !other.TryGetComponent(out PlayerMovement player) || !player.IsRolling)
            return;

        // 충돌 해결 후의 속도 대신 충돌 순간의 수평 상대 속도를 사용한다.
        Vector3 incoming = collision.relativeVelocity;
        incoming.y = 0f;
        float speed = incoming.magnitude;
        if (speed < minimumSpeed)
            return;

        Vector3 direction = other.worldCenterOfMass - body.worldCenterOfMass;
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.0001f)
            return;

        direction.Normalize();
        Vector3 forward = body.rotation * Vector3.forward;
        LastHit = GetZone(forward, direction);

        if (LastHit == Zone.Front)
        {
            // 상대 속도의 방향을 플레이어에서 방패 쪽으로 맞춘다.
            if (Vector3.Dot(incoming, direction) > 0f)
                incoming = -incoming;

            Vector3 rebound = Vector3.Reflect(incoming, direction);
            rebound.y = other.linearVelocity.y;
            other.linearVelocity = rebound;
            return;
        }

        float damage = LastHit == Zone.Back ? speed * 2f : speed;
        Health = Mathf.Max(0f, Health - damage);
        if (Health == 0f)
            Destroy(gameObject);
    }

    static Zone GetZone(Vector3 forward, Vector3 direction)
    {
        float dot = Vector3.Dot(forward, direction);
        if (dot >= 0.5f)
            return Zone.Front;
        if (dot <= -0.5f)
            return Zone.Back;

        return Vector3.Cross(forward, direction).y > 0f ? Zone.Right : Zone.Left;
    }
}
