using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        LevelManager manager = FindObjectOfType<LevelManager>();
        if (manager != null)
            manager.currentCheckpoint = transform;
    }
}
