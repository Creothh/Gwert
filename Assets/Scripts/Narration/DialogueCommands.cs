using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using Yarn.Unity;

public class DialogueCommands : MonoBehaviour
{
    [SerializeField] DialogueRunner dialogueRunner;
    [SerializeField] AppWindow appWindow;
    [SerializeField] ChatPresenter chatPresenter;
    [SerializeField] Sprite[] drawings;

    [SerializeField] GameObject gameOverScreen;
    [SerializeField] GameObject folderIcon;

    void Awake()
    {
        dialogueRunner.AddCommandHandler("ferme_fenetre", appWindow.CloseWindow);
        dialogueRunner.AddCommandHandler("relance_logiciel", appWindow.OpenWindow);
        dialogueRunner.AddCommandHandler<string>("affiche_dessin", ShowDrawing);
        dialogueRunner.AddCommandHandler("game_over", GameOver);
        dialogueRunner.AddCommandHandler("dossier_apparait", ShowFolder);
    }

    void ShowDrawing(string drawingName)
    {
        foreach (Sprite drawing in drawings)
        {

            if (drawing.name == drawingName)
            {
                chatPresenter.AddDrawing(drawing);
                return;
            }
        }

        // si on arrive ici, aucun dessin n'a ce nom
        Debug.LogWarning("Dessin introuvable : " + drawingName);
    }

    public void GameOver()
    {
 
        gameOverScreen.SetActive(true);
    }

    public void RestartGame()
    {
        gameOverScreen.SetActive(false);
    }

    
    void ShowFolder()
    {
        folderIcon.SetActive(true);
    }

    void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            dialogueRunner.RequestNextLine();
        }
    }
}
