
using UnityEngine;

public class PlatformController : MonoBehaviour
{
    public PlateformeDeplace platform1;
    public PlateformeDeplace platform2;

    public void ActivatePlatforms()
    {
        platform1.canMove = true;
        platform2.canMove = true;

        Debug.Log("Platforms activated!");
    }
}
