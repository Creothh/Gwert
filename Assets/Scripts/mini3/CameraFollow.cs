using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public GameObject player;
    public float timeOffset;
    public Vector3 PosOffset;

    public DetecteurEtatCamera detecteurEtatCamera;
    //public DetCameraTimeoffset detCameraTimeoffset;

    //private bool cameraActivee = false;

    private Vector3 velocity;

    void Update()
    {
        if (detecteurEtatCamera.ReturnValueCameraEtat())
            transform.position = Vector3.SmoothDamp(transform.position, player.transform.position + PosOffset, ref velocity, timeOffset - 0.2f);
        else if (detecteurEtatCamera.ReturnValueCameraEtat())
            transform.position = Vector3.SmoothDamp(transform.position, player.transform.position + PosOffset, ref velocity, timeOffset);
    }

}
