using UnityEngine;

public class PlayerSpawn : MonoBehaviour
{
    public GameObject player;
    public GameObject companion;
    public CameraFollow cameraFollow;

    public void Respawn()
    {
        player.transform.position = transform.position;
        companion.transform.position = transform.position + new Vector3(-1f, 0f, 0f);

        cameraFollow.PosOffset.x = -0.7f;
        cameraFollow.PosOffset.y = 0.8f;
    }
}
