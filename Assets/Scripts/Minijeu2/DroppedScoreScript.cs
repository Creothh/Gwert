using UnityEngine;
using Unity.VisualScripting;

public class DroppedScoreScript : MonoBehaviour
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
        if (collision.gameObject.tag == "Player")
        {
            Destroy(gameObject);
            scoreManager.Scoring(100);
        }
    }

    private void Awake()
    {
        scoreManager = FindFirstObjectByType<ScoreManager>();
    }
}
