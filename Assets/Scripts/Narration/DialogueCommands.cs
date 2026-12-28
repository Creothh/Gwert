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
    [SerializeField] GameObject spacecakeIcon;



    void Awake()
    {
        dialogueRunner.AddCommandHandler("game_over", GameOver);
        // Acte 1 
        dialogueRunner.AddCommandHandler("ferme_fenetre", appWindow.CloseWindow);
        dialogueRunner.AddCommandHandler("relance_logiciel", appWindow.OpenWindow);
        dialogueRunner.AddCommandHandler<string>("affiche_dessin", ShowDrawing);
        dialogueRunner.AddCommandHandler("dossier_apparait", ShowFolder);

        // Acte 2 
        dialogueRunner.AddCommandHandler("notification_tchat", appWindow.OpenWindow);
        dialogueRunner.AddCommandHandler("temps_attente_18h", TimeSkip);
        dialogueRunner.AddCommandHandler("jeu_ouvrable_sur_bureau", ShowSpacecakeIcon);
    }

    // fonctions acte 1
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


    // fonctions Acte 2
    void ShowSpacecakeIcon()
    {
        spacecakeIcon.SetActive(true);
    }

    // placeholder: later clock at 18:00 et "1 hour later" truc
    void TimeSkip()
    {
        Debug.Log("18h");
    }

    void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            dialogueRunner.RequestNextLine();
        }
    }
}
