using UnityEngine;

public class DetCameraTimeoffset : MonoBehaviour
{
    private bool cameraPlusTimeOffset = false;

    private void OnTriggerEnter2D(Collider2D other)
    {

        if (other.CompareTag("Player"))
        {
            cameraPlusTimeOffset = true;
            Debug.Log("cameraActivee = true");
        }
    }

    public bool ReturnDetCameraTimeoffset()
    {
        return cameraPlusTimeOffset;
    }

}
