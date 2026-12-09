using System.Collections;
using UnityEngine;

public class Coin : MonoBehaviour
{
    public int coinValue = 10;
    public float rotateSpeed = 120f;
    public float respawnTime = 3f;
    public float heightOffset = 1f;

    [Header("المنصات اللي العملة هتظهر عليها عشوائي")]
    public Collider[] platforms;

    private Renderer[] renderers;
    private Collider coinCollider;

    void Start()
    {
        renderers = GetComponentsInChildren<Renderer>();
        coinCollider = GetComponent<Collider>();
    }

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
            StartCoroutine(RespawnRoutine());
        }
    }

    private IEnumerator RespawnRoutine()
    {
        coinCollider.enabled = false;
        foreach (Renderer r in renderers)
        {
            r.enabled = false;
        }

        yield return new WaitForSeconds(respawnTime);

        MoveToRandomPlatform();

        coinCollider.enabled = true;
        foreach (Renderer r in renderers)
        {
            r.enabled = true;
        }
    }

    private void MoveToRandomPlatform()
    {
        if (platforms == null || platforms.Length == 0) return;

        Collider randomPlatform = platforms[Random.Range(0, platforms.Length)];
        if (randomPlatform == null) return;

        Bounds b = randomPlatform.bounds;
        float padding = 0.8f; // مسافة أمان عشان متظهرش على حرف المنصة أوي

        float minX = Mathf.Min(b.min.x + padding, b.center.x);
        float maxX = Mathf.Max(b.max.x - padding, b.center.x);
        float minZ = Mathf.Min(b.min.z + padding, b.center.z);
        float maxZ = Mathf.Max(b.max.z - padding, b.center.z);

        float randomX = Random.Range(minX, maxX);
        float randomZ = Random.Range(minZ, maxZ);
        float topY = b.max.y + heightOffset;

        transform.position = new Vector3(randomX, topY, randomZ);
    }
}