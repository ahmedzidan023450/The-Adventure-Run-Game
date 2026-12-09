using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    [Header("Movement Settings")]
    public Vector3 moveOffset = new Vector3(0f, 0f, 8f); // Distance & direction from start
    public float speed = 3f;

    private Vector3 startPosition;
    private Vector3 endPosition;
    private Vector3 targetPosition;

    void Start()
    {
        startPosition = transform.position;
        endPosition = startPosition + moveOffset;
        targetPosition = endPosition;
    }

    void FixedUpdate()
    {
        float mult = GameManager.Instance != null ? GameManager.difficultyMultiplier : 1f;
        float currentSpeed = speed * mult;

        transform.position = Vector3.MoveTowards(transform.position, targetPosition, currentSpeed * Time.fixedDeltaTime);

        if (Vector3.Distance(transform.position, targetPosition) < 0.05f)
        {
            targetPosition = (targetPosition == endPosition) ? startPosition : endPosition;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.transform.SetParent(transform);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.transform.SetParent(null);
        }
    }
}