using InterfactionScript.Core;
using Unity.VisualScripting;
using UnityEngine;

public class Agrandissement : InteractionBlock
{
    public GameObject objetAAgrandir;

    public override bool InteractionCondition()
    {
        return (playerMovement.ReturnJumpCount() == 2) && (playerMovement.JumpFromBlock().GameObject() == objetAAgrandir);
    }

    public override void Interaction()
    {
        if (objetAAgrandir.transform.localScale.x < 5)
        {
            objetAAgrandir.transform.localScale = new Vector3( 4f, 1, 1) ;
        }
            //objetAAgrandir.transform.localScale *= 2.5f;
    }
}