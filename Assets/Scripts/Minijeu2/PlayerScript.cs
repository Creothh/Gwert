using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Unity.VisualScripting;
using System.Collections;

public class PlayerScript : MonoBehaviour
{
    Rigidbody2D rigidBody;
    public GameObject projectile;
    Transform position;
    public Image ammunitionBar;

    public float speed = 5f;
    public float fireRate;
    public float ammunition;
    public float reloading;
    public float maxAmmo;

    public float upgradeDuration;       
    public float bulletHellFireRate;

    private bool canUseSpace = true;

    float nextFireTime;

    private Animator animator;

    void Start()
    {
        rigidBody = GetComponent<Rigidbody2D>();
        position = GetComponent<Transform>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (ammunition < maxAmmo)
        {
            ammunition += reloading * Time.deltaTime;
        }
       
        Vector2 moveInput = Vector2.zero;

        if (Keyboard.current != null)
        {
            moveInput.x = 0;

            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
                moveInput.x = -1;

            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
                moveInput.x = 1;
        }

        rigidBody.linearVelocity = moveInput.normalized * speed;

        if (Keyboard.current.spaceKey.isPressed && ammunition > 1f && Time.time >= nextFireTime && canUseSpace != false)
        {
            Instantiate(projectile, transform.position, Quaternion.identity);
            ammunition -= 1f;
            nextFireTime = Time.time + fireRate;
            animator.SetBool("Shooting", true);
        }

        if (Keyboard.current.spaceKey.wasReleasedThisFrame)
        {
            animator.SetBool("Shooting", false);
        }

        ammunitionBar.fillAmount = ammunition / maxAmmo;
    }

    public void BulletHell()
    {
        StartCoroutine(SpawnBullets());
    }

    private IEnumerator SpawnBullets()
    {
        canUseSpace = false;

        float timer = 0f;

        while (timer < upgradeDuration)
        {
            Instantiate(projectile, transform.position, transform.rotation);
            animator.SetBool("BulletHell", true);

            yield return new WaitForSeconds(bulletHellFireRate);

            timer += bulletHellFireRate;
        }

        canUseSpace = true;
        animator.SetBool("BulletHell", false);
    }
}