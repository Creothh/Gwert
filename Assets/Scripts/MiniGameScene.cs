
using UnityEngine;
using UnityEngine.SceneManagement;

public class MiniGameScene : MonoBehaviour
{
    // nom des scenes a charger en string comme visiblement unity supporte pas de glisser des scenes
    [SerializeField] string sceneName;

    void OnEnable()
    {
        SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
    }

    private void OnDisable()
    {
        SceneManager.UnloadSceneAsync(sceneName);
    }
}
