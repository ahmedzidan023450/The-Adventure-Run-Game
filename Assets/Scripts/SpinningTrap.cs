using UnityEngine;

public class SpinningTrap : MonoBehaviour
{
    [Header("Rotation Speed per Axis")]
    public Vector3 rotationSpeed = new Vector3(0f, 120f, 0f);

    void Update()
    {
        float mult = GameManager.Instance != null ? GameManager.difficultyMultiplier : 1f;
        transform.Rotate(rotationSpeed * mult * Time.deltaTime);
    }
}