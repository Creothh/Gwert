using UnityEngine;

public class CameraReilitialisation : MonoBehaviour
{
    public CamPoupeeDetecteur camPoupeeDetecteur;
    public CameraFollow cameraFollow;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && camPoupeeDetecteur.poupeeCamera)
        {
            cameraFollow.PosOffset.x = -0.7f ;
            cameraFollow.PosOffset.y = 0.8f;
            camPoupeeDetecteur.poupeeCamera = false;
            Debug.Log("poupeeCamera = false");
        }
    }
}
