using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] float walkSpeed = 4f;
    [SerializeField] float rollSpeed = 12f;
    [SerializeField] float acceleration = 20f;
    [SerializeField] float deceleration = 8f;

    [Header("Boost")]
    [SerializeField] float boostSpeed = 18f;
    [SerializeField] float boostCooldown = 1.5f;

    Rigidbody rb;
    Vector2 moveInput;

    bool isRolling;
    bool boostRequested;

    Vector3 boostDirection;

    float nextBoostTime;
    float steeringResumeTime;

    public bool IsRolling => isRolling;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    // 이동 입력
    private void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    // 형태 전환
    private void OnSwitchMode()
    {
        isRolling = !isRolling;
        steeringResumeTime = 0f;
        boostRequested = false;
    }

    // 부스트 입력
    private void OnBoost()
    {
        boostRequested = false;

        if (!isRolling || Mouse.current == null)
            return;

        Camera cam = Camera.main;

        if (cam == null)
            return;

        // 플레이어 중심 높이의 가상 평면 생성
        Vector3 center = rb.worldCenterOfMass;
        Plane plane = new Plane(Vector3.up, center);

        // 카메라에서 마우스 위치를 향하는 광선 생성
        Ray ray = cam.ScreenPointToRay(
            Mouse.current.position.ReadValue()
        );

        // 광선과 평면의 교차 여부 확인
        if (!plane.Raycast(ray, out float distance))
            return;

        // 플레이어에서 마우스를 향하는 방향 벡터
        Vector3 aim = ray.GetPoint(distance) - center;
        aim.y = 0f;

        // 방향 벡터의 크기가 너무 작으면 중단
        if (aim.sqrMagnitude < 0.01f)
            return;

        boostDirection = aim.normalized;
        boostRequested = true;
    }

    private void FixedUpdate()
    {
        if (isRolling)
            RollMovement();
        else
            WalkMovement();
    }

    // 보행 모드 이동
    private void WalkMovement()
    {
        Vector3 velocity = ToXZVector(moveInput) * walkSpeed;

        velocity.y = rb.linearVelocity.y;

        rb.linearVelocity = velocity;
    }

    // 구체 모드 이동
    private void RollMovement()
    {
        Vector3 current = rb.linearVelocity;

        // 현재 수평 속도 추출
        Vector3 flat = current;
        flat.y = 0f;

        // 부스트 요청 처리
        if (boostRequested)
        {
            boostRequested = false;

            // 이동 중이며 쿨타임이 끝났을 경우
            if (flat.sqrMagnitude > 0.0001f &&
                Time.fixedTime >= nextBoostTime)
            {
                // 마우스 방향으로 순간 가속
                Vector3 boost = boostDirection * boostSpeed;

                // 기존 Y축 속도 유지
                boost.y = current.y;

                rb.linearVelocity = boost;

                // 쿨타임 설정
                nextBoostTime = Time.fixedTime + boostCooldown;

                // 부스트 직후 0.12초 동안 조향 제한
                steeringResumeTime = Time.fixedTime + 0.12f;

                return;
            }
        }

        // 부스트 직후 WASD 입력에 의한 방향 변경 방지
        if (Time.fixedTime < steeringResumeTime)
            return;

        // 목표 속도 계산
        Vector3 target = ToXZVector(moveInput) * rollSpeed;

        target.y = current.y;

        // 일반 최고 속력 초과 여부
        bool overSpeed = flat.sqrMagnitude > rollSpeed * rollSpeed;

        // 가속 및 감속 선택
        float rate = moveInput.sqrMagnitude > 0f || overSpeed
            ? acceleration : deceleration;

        // 현재 속도에서 목표 속도로 점진적 변경
        rb.linearVelocity = Vector3.MoveTowards(
            current,
            target,
            rate * Time.fixedDeltaTime
        );
    }

    // 2차원 입력 벡터를 3차원 XZ 평면 벡터로 변환
    private Vector3 ToXZVector(Vector2 vec2)
    {
        return new Vector3(vec2.x, 0f, vec2.y);
    }
}