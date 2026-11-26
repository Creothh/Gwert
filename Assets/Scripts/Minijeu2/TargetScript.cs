using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class TargetScript : MonoBehaviour
{
    Rigidbody2D rigidBoby2D;
    public float speed;
    private ScoreManager scoreManager;

    
    private void Start()
    {
        rigidBoby2D = GetComponent<Rigidbody2D>();
        rigidBoby2D.linearVelocity = Vector2.down * speed;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Projectile")
        {
            Destroy(collision.gameObject);
            Destroy(gameObject);
            scoreManager.Scoring();
        }
    }

    private void Awake()
    {
        scoreManager = FindFirstObjectByType<ScoreManager>();
    }
}