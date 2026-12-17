using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;
using Yarn.Compiler.Upgrader;

public class TargetScript : MonoBehaviour
{
    Rigidbody2D rigidBoby2D;
    public float speed;
    private ScoreManager scoreManager;
    private DamageScript damageScript;
    public GameObject upgrade;
    public GameObject droppedScore;
    public GameObject explosion;

    public int points;

    private void Start()
    {
        rigidBoby2D = GetComponent<Rigidbody2D>();
        rigidBoby2D.linearVelocity = Vector2.down * speed;
    }

    private void FixedUpdate()
    {
        transform.Rotate(Vector3.forward, -1f);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Projectile")
        {
            if (upgrade != null)
            {
                Instantiate(upgrade, transform.position, Quaternion.identity);
            }

            if (droppedScore != null)
            {
                Instantiate(droppedScore, transform.position, Quaternion.identity);
            }

            if (explosion != null)
            {
                Instantiate(explosion, transform.position, Quaternion.identity);
            }

            Destroy(collision.gameObject);
            Destroy(gameObject);
            scoreManager.Scoring(points);
        }

        if (collision.gameObject.tag == "Damage")
        {
            Destroy(gameObject);
            damageScript.TakingDamage();
        }
    }

    private void Awake()
    {
        scoreManager = FindFirstObjectByType<ScoreManager>();
        damageScript = FindFirstObjectByType<DamageScript>();
    }
}