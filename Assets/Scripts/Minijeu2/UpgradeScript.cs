using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UpgradeScript : MonoBehaviour
{
    Rigidbody2D rigidBoby2D;
    public float speed;

    private PlayerScript playerScript;

    private void Start()
    {
        rigidBoby2D = GetComponent<Rigidbody2D>();
        rigidBoby2D.linearVelocity = Vector2.down * speed;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            Destroy(gameObject);
            playerScript.BulletHell();
        }
    }

    private void Awake()
    {
        playerScript = FindFirstObjectByType<PlayerScript>();
    }
}
