using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody), typeof(PlayerMovement))]
public class PlayerRotation : MonoBehaviour
{
    [SerializeField, Min(0f)]
    float rotationSpeed = 720f;

    Rigidbody rb;
    PlayerMovement movement;
    Camera mainCamera;
    Plane groundPlane;

    Vector2 mousePosition;
    bool hasAimInput;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        movement = GetComponent<PlayerMovement>();
        mainCamera = Camera.main;
        groundPlane = new Plane(Vector3.up, Vector3.zero);
    }

    private void OnAim(InputValue value)
    {
        mousePosition = value.Get<Vector2>();
        hasAimInput = true;
    }

    private void FixedUpdate()
    {
        Vector3 direction;

        if (movement.IsRolling)
        {
            // 구체는 실제 이동 방향을 바라본다.
            direction = rb.linearVelocity;
        }
        else
        {
            // 보행 중에는 마우스 방향을 바라본다.
            if (!hasAimInput || mainCamera == null)
                return;

            Ray ray = mainCamera.ScreenPointToRay(mousePosition);

            if (!groundPlane.Raycast(ray, out float distance))
                return;

            direction = ray.GetPoint(distance) - rb.position;
        }

        direction.y = 0f;

        if (direction.sqrMagnitude <= 0.0001f)
            return;

        Quaternion target = Quaternion.LookRotation(direction);

        float maxDegrees = rotationSpeed * Time.fixedDeltaTime;

        rb.MoveRotation(
            Quaternion.RotateTowards(
                rb.rotation, target, maxDegrees
            )
        );
    }
}