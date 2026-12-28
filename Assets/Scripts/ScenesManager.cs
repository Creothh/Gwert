using UnityEngine;
using UnityEngine.SceneManagement;
public class ScenesManager : MonoBehaviour
{
    [SerializeField] string sceneName;

    // called by a button's OnClick
    public void LoadScene()
    {
        SceneManager.LoadScene(sceneName);
    }
}
