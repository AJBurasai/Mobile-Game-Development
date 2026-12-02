using UnityEngine;
using System.Collections;

public class BackgroundMovement : MonoBehaviour
{

        /*  this script handles the movement of the background image, who would have guessed? */

    public float moveDistance = 600f;
    public float moveDuration = 20f;
    public float pauseDuration = 5f;

    private Vector3 startPosition;
    private Vector3 leftPosition;
    private Vector3 rightPosition;

    void Start()
    {
        startPosition = transform.localPosition;

        leftPosition = startPosition + Vector3.left * moveDistance;
        rightPosition = startPosition + Vector3.right * moveDistance;

        StartCoroutine(MoveBackground());
    }

    IEnumerator MoveBackground()        // moves background image left and right so the game looks a bit less boring
    {
        while (true)
        {
            yield return StartCoroutine(MoveTo(leftPosition));
            yield return new WaitForSeconds(pauseDuration);
            yield return StartCoroutine(MoveTo(rightPosition));
            yield return new WaitForSeconds(pauseDuration);
            yield return StartCoroutine(MoveTo(startPosition));
        }
    }

    IEnumerator MoveTo(Vector3 targetPosition)
    {
        Vector3 currentPosition = transform.localPosition;
        float elapsedTime = 0f;

        while (elapsedTime < moveDuration)
        {
            elapsedTime += Time.deltaTime;
            transform.localPosition = Vector3.Lerp(currentPosition, targetPosition, elapsedTime / moveDuration);
            yield return null;
        }

        transform.localPosition = targetPosition;
    }
}
