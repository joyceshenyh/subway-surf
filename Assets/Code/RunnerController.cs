using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class RunnerController : MonoBehaviour
{
    [Header("Running")]
    [SerializeField] private float forwardSpeed = 6f;
    [SerializeField] private float laneWidth = 3f;
    [SerializeField] private float laneChangeSpeed = 12f;

    [Header("Jumping")]
    [SerializeField] private float jumpHeight = 2f;
    [SerializeField] private float gravity = -20f;

    private CharacterController controller;
    private int currentLane = 0;
    private float verticalSpeed;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    private void Update()
    {
        float dt = Time.deltaTime;
        Keyboard keyboard = Keyboard.current;

        // Lane -1 is left, 0 is center, and 1 is right.
        if (keyboard != null)
        {
            if (keyboard.aKey.wasPressedThisFrame)
                currentLane = Mathf.Max(-1, currentLane - 1);
            else if (keyboard.dKey.wasPressedThisFrame)
                currentLane = Mathf.Min(1, currentLane + 1);
        }

        float targetX = currentLane * laneWidth;
        float nextX = Mathf.MoveTowards(
            transform.position.x, targetX, laneChangeSpeed * dt
        );

        if (controller.isGrounded && verticalSpeed <= 0f)
        {
            // A small downward speed keeps contact with the ground.
            verticalSpeed = -2f;

            if (keyboard != null && keyboard.spaceKey.wasPressedThisFrame)
                verticalSpeed = Mathf.Sqrt(-2f * gravity * jumpHeight);
        }

        verticalSpeed += gravity * dt;

        Vector3 movement = new Vector3(
            nextX - transform.position.x,
            verticalSpeed * dt,
            forwardSpeed * dt
        );

        controller.Move(movement);
    }
}