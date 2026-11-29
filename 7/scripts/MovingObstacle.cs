using UnityEngine;

public class MovingObstacle : MonoBehaviour
{
    [SerializeField] private Vector3 localMoveDirection = Vector3.right;
    [SerializeField] private float distance = 3f;
    [SerializeField] private float moveSpeed = 1.5f;

    private Vector3 startPosition;

    private void Start()
    {
        startPosition = transform.position;
    }

    private void Update()
    {
        Vector3 direction = transform.parent == null
            ? localMoveDirection.normalized
            : transform.parent.TransformDirection(localMoveDirection.normalized);
        float offset = Mathf.Sin(Time.time * moveSpeed) * distance;
        transform.position = startPosition + direction * offset;
    }
}
