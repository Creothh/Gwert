using System.Collections;
using UnityEngine;
using static UnityEditor.Experimental.GraphView.GraphView;

public class ZoneElinimation : MonoBehaviour
{
    public PlayerSpawn playerSpawn;
    public Animator fonduSysteme;

    private bool isSpawning;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !isSpawning)
        {
            StartCoroutine(RespawnAnime());
        }
    }

    public IEnumerator RespawnAnime()
    {
        isSpawning = true;

        fonduSysteme.SetTrigger("FonduIn");
        yield return new WaitForSeconds(.5f);
        playerSpawn.Respawn();

        isSpawning = false;
    }
}
