using UnityEngine;

public class ClickAndDrag : MonoBehaviour
{
    public GameObject windowScreen;
    Vector3 offset;

    void Update()
    {
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        if (Input.GetMouseButtonDown(0))
        {
            Collider2D targetObject = Physics2D.OverlapPoint(mousePosition);

            if (targetObject)
            {
                windowScreen = targetObject.transform.gameObject;
                offset = windowScreen.transform.position - mousePosition;
            }
        }

        if (windowScreen)
        {
            windowScreen.transform.position = mousePosition + offset;
        }

        if (Input.GetMouseButtonUp(0) && windowScreen)
        {
            windowScreen = null;
        }
    }
}