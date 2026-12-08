using UnityEngine;

public class Coin : MonoBehaviour
{
    public int coinValue = 10;
    public float rotateSpeed = 120f;

    void Update()
    {
        // Spin smoothly around the world Y axis
        transform.Rotate(0f, rotateSpeed * Time.deltaTime, 0f, Space.World);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.AddScore(coinValue);
            }
            Destroy(gameObject);
        }
    }
}