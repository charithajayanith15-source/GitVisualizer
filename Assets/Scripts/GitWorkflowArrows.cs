
using System.Collections;
using UnityEngine;

public class GitWorkflowArrows : MonoBehaviour
{
    [Header("Arrow Objects")]
    public GameObject arrowWorkingToStaging;
    public GameObject arrowStagingToCommit;

    [Header("Animation")]
    public float animationDuration = 0.6f;

    private Vector3 firstArrowScale;
    private Vector3 secondArrowScale;

    private Coroutine firstAnimation;
    private Coroutine secondAnimation;

    void Awake()
    {
        if (arrowWorkingToStaging != null)
            firstArrowScale =
                arrowWorkingToStaging.transform.localScale;

        if (arrowStagingToCommit != null)
            secondArrowScale =
                arrowStagingToCommit.transform.localScale;
    }

    public void ResetArrows()
    {
        if (firstAnimation != null)
        {
            StopCoroutine(firstAnimation);
            firstAnimation = null;
        }

        if (secondAnimation != null)
        {
            StopCoroutine(secondAnimation);
            secondAnimation = null;
        }

        if (arrowWorkingToStaging != null)
        {
            arrowWorkingToStaging.transform.localScale =
                firstArrowScale;

            arrowWorkingToStaging.SetActive(false);
        }

        if (arrowStagingToCommit != null)
        {
            arrowStagingToCommit.transform.localScale =
                secondArrowScale;

            arrowStagingToCommit.SetActive(false);
        }
    }

    public void ShowFirstArrow()
    {
        if (arrowWorkingToStaging != null)
        {
            firstAnimation = StartCoroutine(
                AnimateArrow(
                    arrowWorkingToStaging,
                    firstArrowScale));
        }
    }

    public void ShowSecondArrow()
    {
        if (arrowStagingToCommit != null)
        {
            secondAnimation = StartCoroutine(
                AnimateArrow(
                    arrowStagingToCommit,
                    secondArrowScale));
        }
    }

    IEnumerator AnimateArrow(
        GameObject arrow,
        Vector3 targetScale)
    {
        arrow.SetActive(true);
        arrow.transform.localScale = Vector3.zero;

        float elapsed = 0f;

        while (elapsed < animationDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(
                elapsed / animationDuration);

            t = t * t * (3f - 2f * t);

            arrow.transform.localScale =
                Vector3.Lerp(
                    Vector3.zero,
                    targetScale,
                    t);

            yield return null;
        }

        arrow.transform.localScale = targetScale;
    }
}
