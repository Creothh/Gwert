using UnityEngine;
using UnityEngine.UI;

public class DamageScript : MonoBehaviour
{
    public Image lifeBar;
    public float damagePoints;
    public float health;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Target")
        {
            Destroy(collision.gameObject);
            damagePoints -= 1f;
        }
    }

    private void Update()
    {
        lifeBar.fillAmount = damagePoints / health;
    }
}
