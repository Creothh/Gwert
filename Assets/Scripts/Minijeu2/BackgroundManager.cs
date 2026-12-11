using UnityEngine;

public class BackgroundManager : MonoBehaviour
{
    void Update()
    {
        GetComponent<Renderer>().material.SetTextureOffset("_MainTex", new Vector2(0f, 0.5f * 10f));
    }
}
