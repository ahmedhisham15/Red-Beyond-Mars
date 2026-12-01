using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float smoothSpeed = 5f;
    public Vector3 offset = new Vector3(0, 0, -15);

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 position = target.position + offset;
        transform.position = Vector3.Lerp(transform.position, position, smoothSpeed * Time.deltaTime);
    }
}
