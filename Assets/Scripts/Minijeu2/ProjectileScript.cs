using UnityEngine;
using UnityEngine.InputSystem;

public class ProjectileScript : MonoBehaviour
{
    public float speed;
    Rigidbody2D rigidBody2D;
    public float maxRange;
    public float minRange;
    public float minHorRange;
    public float maxHorRange;

    public Vector2 direction = Vector2.up;

    void Start()
    {
        rigidBody2D = GetComponent<Rigidbody2D>();
    }
    
    void Update()
    {
        rigidBody2D.linearVelocity = direction.normalized * speed;

        if (transform.position.y > maxRange || transform.position.y < minRange || transform.position.x < minHorRange || transform.position.x > maxHorRange)
        {
            Destroy(gameObject);
        }
    }
}
