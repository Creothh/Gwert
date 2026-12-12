using UnityEngine;

public class DetecteurEtatCamera : MonoBehaviour
{
    private bool cameraActivee = false;

    private void OnTriggerEnter2D(Collider2D other)
    {

        if (other.CompareTag("Player"))
        {
            cameraActivee = true;
            Debug.Log("cameraActivee = true");
        }
    }

    public bool ReturnValueCameraEtat()
    {
        return cameraActivee;
    }
}
