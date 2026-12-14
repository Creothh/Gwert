using UnityEngine;

public class Bonus : MonoBehaviour
{
    public GameObject canvasBonus;
    public GameObject compagnon;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject == compagnon)
        {
            canvasBonus.SetActive(true);
        }
    }
}
