using UnityEngine;

public class BoxButton : MonoBehaviour
{
    private bool playerInRange;
    private bool isTouched;

    private void OnTriggerEnter2D(Collider2D other)
    {

        if (other.CompareTag("Player"))
        {
            playerInRange = true;

            Debug.Log("player in range");
            //Debug.Log(isDeployed);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;

            Debug.Log("player exit range");
            //Debug.Log(isDeployed);
        }
    }
}
