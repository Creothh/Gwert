using UnityEngine;

public class CompanionGapDetection : MonoBehaviour
{
    [Header("Gap Detection")]
    public Transform feetPosition;
    public float forwardOffset = 0.5f;
    public float checkDistance = 1.5f;
    public LayerMask groundLayer;

    public bool HasGroundAhead(float direction)
    {
        Vector2 origin = (Vector2)feetPosition.position
            + Vector2.right * direction * forwardOffset;

        RaycastHit2D hit = Physics2D.Raycast(
            origin,
            Vector2.down,
            checkDistance,
            groundLayer
        );

        return hit.collider != null;
    }

    private void OnDrawGizmos()
    {
        if (feetPosition == null) return;

        Gizmos.color = Color.red;

        Vector3 rightOrigin = feetPosition.position
            + Vector3.right * forwardOffset;

        Vector3 leftOrigin = feetPosition.position
            - Vector3.right * forwardOffset;

        Gizmos.DrawLine(
            rightOrigin,
            rightOrigin + Vector3.down * checkDistance
        );

        Gizmos.DrawLine(
            leftOrigin,
            leftOrigin + Vector3.down * checkDistance
        );
    }
}
