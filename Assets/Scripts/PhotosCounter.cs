using UnityEngine;
using Yarn.Unity;

public class PhotoCounter : MonoBehaviour
{
    [SerializeField] int photosNeeded = 2; // le nombre de photos a voir pour déclencher narration 2 
    [SerializeField] DialogueRunner dialogueRunner;
    [SerializeField] string act2Node = "Act2"; // le nom du noeud de narration 2 dans Yarn
    [SerializeField] AppWindow pictoChat;

    int photosViewed = 0;
    bool act2Started = false;

    // sur le on click de chaque photo 
    public void PhotoViewed()
    {
        // Act 2 already started: rien faire 
        if (act2Started) return;

        photosViewed++;
        Debug.Log("Photos vues : " + photosViewed + "/" + photosNeeded);

        if (photosViewed >= photosNeeded)
        {
            act2Started = true;
            pictoChat.OpenWindow();
            dialogueRunner.StartDialogue(act2Node);
        }
    }
}