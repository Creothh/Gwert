using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class SpawnerScript : MonoBehaviour
{
    public GameObject target;
    BoxCollider2D boxCollider2D;
    public float spawnRate;
    float nextSpawnTime;
    public List<Sprite> spriteList;

    void Start()
    {
        boxCollider2D = GetComponent<BoxCollider2D>();
    }

    private void Update()
    {
        if (Time.time >= nextSpawnTime)
        {
            RandomSpawnX();
            nextSpawnTime = Time.time + spawnRate;
        }
    }

    public void RandomSpawnX()
    {
        Bounds bounds = boxCollider2D.bounds;
        float randomX = Random.Range(bounds.min.x, bounds.max.x);
        Vector2 spawnPosition = new Vector2(randomX, bounds.center.y);
        Instantiate(target, spawnPosition, Quaternion.identity, transform);

        Sprite randomSprite = spriteList[Random.Range(0, spriteList.Count)];
        target.GetComponent<SpriteRenderer>().sprite = randomSprite;
    }
}
