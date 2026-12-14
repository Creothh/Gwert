using Unity.VisualScripting;
using UnityEngine;

public class CamPoupeeDetecteur : MonoBehaviour
{
    public CameraFollow CameraFollow;
    public CameraReilitialisation cameraReilitialisation;

    public float PosOffsetMoinsX;
    public float PosOffsetMoinsY;
    public bool poupeeCamera;

    private void OnTriggerEnter2D(Collider2D other)
    {

        if (other.CompareTag("Player"))
        {
            CameraFollow.PosOffset.x -= PosOffsetMoinsX;
            CameraFollow.PosOffset.y -= PosOffsetMoinsY;
            poupeeCamera = true;
            Debug.Log("poupeeCamera = true");
        }
    }

}
