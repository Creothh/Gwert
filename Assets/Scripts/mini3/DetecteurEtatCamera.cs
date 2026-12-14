using UnityEngine;

public class DetecteurEtatCamera : MonoBehaviour
{
    private bool cameraActivee = false;
    public GameObject BarreVieActiver;
    public Camera Camera;
    public GameObject ArrierePlan;

    private void OnTriggerEnter2D(Collider2D other)
    {

        if (other.CompareTag("Player"))
        {
            cameraActivee = true;
            Debug.Log("cameraActivee = true");
            BarreVieActiver.SetActive(true);
            Camera.main.orthographicSize = 4f;
            ArrierePlan.transform.localScale = new Vector3(4.5f,4.5f,4.5f);
        }
    }

    public bool ReturnValueCameraEtat()
    {
        return cameraActivee;
    }
}
