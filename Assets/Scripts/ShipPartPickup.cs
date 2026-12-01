using UnityEngine;

public class ShipPartPickup : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerStats stats = other.GetComponent<PlayerStats>();
        if (stats == null) stats = other.GetComponentInParent<PlayerStats>();
        if (stats == null || stats.shipParts >= stats.maxShipParts) return;

        stats.AddShipPart();

        PickupNotification notification = FindObjectOfType<PickupNotification>();
        if (notification != null) notification.ShowShipPart(stats.shipParts);

        Destroy(gameObject);
    }
}
