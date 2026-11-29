using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    [Header("Рух гравця")]
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float runSpeed = 9f;
    [SerializeField] private float jumpForce = 7f;

    [Header("Перевірка землі")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundRadius = 0.18f;
    [SerializeField] private LayerMask groundLayer;

    private Rigidbody body;
    private GameManager gameManager;
    private bool isGrounded;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        gameManager = FindFirstObjectByType<GameManager>();
        body.freezeRotation = true;
        body.interpolation = RigidbodyInterpolation.Interpolate;
    }

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.rKey.wasPressedThisFrame)
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

        if (gameManager != null && gameManager.IsGameOver)
            return;

        isGrounded = groundCheck != null && Physics.CheckSphere(
            groundCheck.position, groundRadius, groundLayer, QueryTriggerInteraction.Ignore);

        if (isGrounded && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            body.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }

    private void FixedUpdate()
    {
        if (Keyboard.current == null || (gameManager != null && gameManager.IsGameOver))
            return;

        float horizontal = 0f;
        float vertical = 0f;

        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) horizontal -= 1f;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) horizontal += 1f;
        if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) vertical -= 1f;
        if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) vertical += 1f;

        Vector3 direction = new Vector3(horizontal, 0f, vertical).normalized;
        float speed = Keyboard.current.leftShiftKey.isPressed || Keyboard.current.rightShiftKey.isPressed
            ? runSpeed
            : moveSpeed;

        Vector3 velocity = body.linearVelocity;
        velocity.x = direction.x * speed;
        velocity.z = direction.z * speed;
        body.linearVelocity = velocity;
    }

    private void LateUpdate()
    {
        if (transform.position.y < -8f && gameManager != null && !gameManager.IsGameOver)
            gameManager.LoseGame("Ви впали з маршруту!");
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null)
            return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(groundCheck.position, groundRadius);
    }
}
