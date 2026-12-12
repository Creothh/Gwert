
using UnityEngine;
using System.Collections;

public class LadderInteraction : MonoBehaviour
{
    [Header("Ladder Parts")]
    public Transform middlePart;
    public Transform topPart;

    [Header("Movement Settings")]
    public float moveDistance = 1f;
    public float moveDuration = 0.5f;

    private bool playerInRange;
    private bool isDeployed;

    void Update()
    {
        if (playerInRange && !isDeployed && Input.GetKeyDown(KeyCode.Q))
        {
            StartCoroutine(DeployLadder());
        }
    }

    IEnumerator DeployLadder()
    {
        isDeployed = true;

        Vector3 middleTarget = middlePart.localPosition
                             + Vector3.up * moveDistance;

        yield return StartCoroutine(
            MovePart(middlePart, middleTarget)
        );

        Vector3 topTarget = topPart.localPosition
                          + Vector3.up * moveDistance;

        yield return StartCoroutine(
            MovePart(topPart, topTarget)
        );
    }

    IEnumerator MovePart(Transform part, Vector3 target)
    {
        Vector3 startPosition = part.localPosition;
        float elapsedTime = 0f;

        while (elapsedTime < moveDuration)
        {
            elapsedTime += Time.deltaTime;

            float t = elapsedTime / moveDuration;

            part.localPosition = Vector3.Lerp(
                startPosition,
                target,
                t
            );

            yield return null;
        }

        part.localPosition = target;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            //Debug.Log("player in range");
            //Debug.Log(isDeployed);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            //Debug.Log("player exit range");
            //Debug.Log(isDeployed);
        }
    }
}
