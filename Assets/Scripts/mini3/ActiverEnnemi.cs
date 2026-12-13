using InterfactionScript.Core;
using Unity.VisualScripting;
using UnityEngine;

public class ActiverEnnemi : InteractionBlock
{
    public GameObject objetAAgrandir;
    public GameObject groupeEnemis;

    public override bool InteractionCondition()
    {
        return (playerMovement.ReturnJumpCount() == 2) && (playerMovement.JumpFromBlock().GameObject() == objetAAgrandir);
    }

    public override void Interaction()
    {
        if (objetAAgrandir.transform.localScale.x < 5)
        {
            objetAAgrandir.transform.localScale = new Vector3(4f, 1, 1);
            ActiverEnemis();
        }
    }
    public void ActiverEnemis()
    {
        groupeEnemis.SetActive(true);
    }
}