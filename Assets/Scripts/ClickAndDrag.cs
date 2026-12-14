using UnityEngine;
using UnityEngine.EventSystems;

public class ClickAndDrag : MonoBehaviour , IDragHandler
{
    [SerializeField] RectTransform window;
    Canvas canvas;

    void Awake()
    {
        // pour reprendre la taille du canvas et éviter un décalage entre le drag et la souris
        canvas = GetComponentInParent<Canvas>();
    }
    public void OnDrag(PointerEventData pointer)
    {
        // pareil déplacer la window en fonction de la taille du canva pour éviter le décalage encore
        window.anchoredPosition += pointer.delta / canvas.scaleFactor;
    }
}