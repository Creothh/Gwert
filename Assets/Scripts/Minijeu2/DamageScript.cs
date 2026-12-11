using UnityEngine;
using UnityEngine.UI;

public class DamageScript : MonoBehaviour
{
    public Image lifeBar;
    public float damagePoints;
    public float health;


    public void TakingDamage()
    {
        damagePoints -= 1f;
    }

    private void Update()
    {
        lifeBar.fillAmount = damagePoints / health;
    }
}
