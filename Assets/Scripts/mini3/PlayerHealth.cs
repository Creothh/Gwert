using System.Collections;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;

    public bool isInvinsible = false;
    public float invinsibilityFlashDelay = 0.2f;
    public float invinsibilityTimeAfterHit = 1.5f;

    public SpriteRenderer graphics;
    public HealthBar healthBar;

    void Start()
    {
        currentHealth = maxHealth;
        healthBar.SetMaxHealth(maxHealth);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.H))
            TakeDamage(25);
    }

    public void TakeDamage (int damage)
    {
       if(!isInvinsible)
        {   currentHealth -= damage;
            healthBar.SetHealth(currentHealth);

            isInvinsible=true;
            StartCoroutine(InvincibilityFlash());
            StartCoroutine(HandleInvinsibilityDelay());
        }
    }

    public IEnumerator InvincibilityFlash()
    {
        while (isInvinsible)
        {
            graphics.color = new Color(1f, 1f, 1f, 0f);
            yield return new WaitForSeconds(invinsibilityFlashDelay);
            graphics.color = new Color(1f, 0f, 0f, 0.9f);
            yield return new WaitForSeconds(invinsibilityFlashDelay);
        }
    }

    public IEnumerator HandleInvinsibilityDelay()
    {
        yield return new WaitForSeconds(invinsibilityTimeAfterHit);
        graphics.color = new Color(1f, 1f, 1f, 1f);
        isInvinsible = false;
    }
}
