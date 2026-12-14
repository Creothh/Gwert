using JetBrains.Annotations;
using UnityEngine;

public class PlateformeDeplace : MonoBehaviour
{
    public float speed;
    public Transform[] waypoints;
    public SpriteRenderer graphics;

    public bool canMove = false;

    private Transform target;
    private int destPoint = 0;

    void Start()
    {
        target = waypoints[0];
    }

    void Update()
    {
        if (!canMove) 
        {
            //Debug.Log("!canMove");
            return; 
        }

        Vector3 dir = target.position - transform.position;
        transform.Translate(dir.normalized * speed * Time.deltaTime, Space.World);

        if (Vector3.Distance(transform.position, target.position) < 0.3f )
        {
            //Debug.Log("Les plateformes sont censées de bouger mtn");
            destPoint = (destPoint + 1) % waypoints.Length;
            target = waypoints[destPoint];
        }
    }
}