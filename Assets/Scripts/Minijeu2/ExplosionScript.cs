using UnityEngine;

public class ExplosionScript : MonoBehaviour
{
    public GameObject projectile;
    public float speed = 1f;
    public ProjectileScript projectileScript;

    void Start()
    {
        Vector2[] directions = new Vector2[]
        {
            Vector2.up,                        
            Vector2.down,                   
            Vector2.left,                    
            Vector2.right,                  
            new Vector2(1, -1).normalized,    
            new Vector2(-1, -1).normalized,    
            new Vector2(1, 1).normalized,      
            new Vector2(-1, 1).normalized     
        };

        foreach (Vector2 direction in directions)
        {
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;

            GameObject newProjectile = Instantiate(projectile, transform.position, Quaternion.Euler(0, 0, angle));

            ProjectileScript projectileScript = newProjectile.GetComponent<ProjectileScript>();

            if (projectileScript != null)
            {
                projectileScript.direction = direction;
                projectileScript.speed = speed;
            }
        }
    }
}
