using UnityEngine;

public class SpinningTrap : MonoBehaviour
{
    [Header("Rotation Speed per Axis")]
    public Vector3 rotationSpeed = new Vector3(0f, 120f, 0f);

    void Update()
    {
        transform.Rotate(rotationSpeed * Time.deltaTime);
    }
}