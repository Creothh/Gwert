using InterfactionScript.Core;
using Unity.VisualScripting;
using UnityEngine;

public class InteractableButton : InteractionBlock
{
    public PlatformController platformController;
    public GameObject boutonBlock;

    public override bool InteractionCondition()
    {
        return playerMovement.ReturnJumpCount() == 2 && (playerMovement.JumpFromBlock().GameObject() == boutonBlock);
    }

    public override void Interaction()
    {
        platformController.ActivatePlatforms();
    }
}
