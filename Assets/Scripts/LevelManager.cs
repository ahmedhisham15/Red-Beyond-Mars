using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public Transform currentCheckpoint;
    public Transform player;

    public void RespawnPlayer()
    {
        if (player == null) return;

        if (currentCheckpoint != null)
            player.position = currentCheckpoint.position;

        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        if (rb != null) rb.velocity = Vector2.zero;

        PlayerStats stats = player.GetComponent<PlayerStats>();
        if (stats != null) stats.RestoreFullHealth();
    }
}
