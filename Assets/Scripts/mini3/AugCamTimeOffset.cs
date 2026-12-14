using UnityEngine;

public class AugCamTimeOffset : MonoBehaviour
{
    public CameraFollow cameraFollow;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            cameraFollow.timeOffset += 0.05f;
        }
    }
}
