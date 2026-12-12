using InterfactionScript.Core;
using System.Runtime.InteropServices.WindowsRuntime;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class CroixInteraction : InteractionBlock
{
    public GameObject objetADetruire;
    public override bool InteractionCondition()
    {
        //Debug.Log(playerMovement.JumpFromBlock());
        return (playerMovement.ReturnJumpCount() == 2) && (playerMovement.JumpFromBlock().GameObject() == objetADetruire);
    }

    public override void Interaction()
    {
        Destroy(objetADetruire);
    }
}
