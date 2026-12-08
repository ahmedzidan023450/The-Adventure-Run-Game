using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    public Color activeColor = Color.green;
    private bool isActivated = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !isActivated)
        {
            PlayerController player = other.GetComponent<PlayerController>();
            if (player != null)
            {
                // Spawn slightly above the checkpoint so the player doesn't get stuck in the floor
                player.SetCheckpoint(transform.position + Vector3.up * 1.5f);
                isActivated = true;

                // Change color to green as visual feedback
                Renderer rend = GetComponent<Renderer>();
                if (rend != null)
                {
                    rend.material.color = activeColor;
                }
            }
        }
    }
}