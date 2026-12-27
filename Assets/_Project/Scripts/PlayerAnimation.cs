using UnityEngine;

[RequireComponent(typeof(Rigidbody),
    typeof(PlayerMovement), typeof(SphereCollider))]
public class PlayerAnimation : MonoBehaviour
{
    Animator animator;
    Rigidbody rb;
    PlayerMovement movement;

    float rollRadius;

    // 구르기 애니메이션 한 바퀴의 재생 시간
    const float RollDuration = 5f / 24f;

    private void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        rb = GetComponent<Rigidbody>();
        movement = GetComponent<PlayerMovement>();

        rollRadius = GetComponent<SphereCollider>().radius;

        if (animator == null || rollRadius <= 0f)
        {
            Debug.LogError(
                "Animator와 Sphere Collider의 반지름을 확인해 줘.",
                this
            );

            enabled = false;
        }
    }

    private void Update()
    {
        Vector3 velocity = rb.linearVelocity;
        velocity.y = 0f;

        bool isRolling = movement.IsRolling;
        bool isMoving = velocity.sqrMagnitude > 0.01f;

        // 내적을 활용한 전진 및 후진 판정
        float forwardSpeed = Vector3.Dot(
            transform.forward, velocity
        );

        float walkSpeed = forwardSpeed < -0.1f
            ? -1f : 1f;

        // 구체의 둘레 계산
        float circumference = 2f * Mathf.PI * rollRadius;

        // 실제 이동 거리에 맞춰 애니메이션 배율 계산
        float rollSpeed = isMoving
            ? velocity.magnitude * RollDuration / circumference
            : 0f;

        animator.SetBool("Open_Anim", true);
        animator.SetBool("Walk_Anim", !isRolling && isMoving);
        animator.SetBool("Roll_Anim", isRolling);

        animator.SetFloat("WalkSpeed", walkSpeed);
        animator.SetFloat("RollSpeed", rollSpeed);
    }
}