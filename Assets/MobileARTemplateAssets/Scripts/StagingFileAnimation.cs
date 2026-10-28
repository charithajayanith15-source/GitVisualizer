
using System.Collections;
using UnityEngine;

public class StagingFileAnimation : MonoBehaviour
{
    [Header("Objects")]
    public GameObject stagedFile;
    public Transform workingFile;
    public Transform stagingTarget;

    [Header("Animation")]
    public float animationDuration = 1.5f;
    public float heightAboveTarget = 0.15f;

    private Coroutine moveCoroutine;

    void Start()
    {
        ResetAnimation();
    }

    public void PlayStagingAnimation()
    {
        if (stagedFile == null ||
            workingFile == null ||
            stagingTarget == null)
        {
            Debug.LogWarning(
                "Staging animation references missing!"
            );
            return;
        }

        if (moveCoroutine != null)
            StopCoroutine(moveCoroutine);

        moveCoroutine = StartCoroutine(MoveFile());
    }

    IEnumerator MoveFile()
    {
        Vector3 start = workingFile.position;
        Vector3 end = stagingTarget.position +
                      Vector3.up * heightAboveTarget;

        stagedFile.transform.position = start;
        stagedFile.SetActive(true);

        float elapsed = 0f;

        while (elapsed < animationDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(
                elapsed / animationDuration
            );

            t = t * t * (3f - 2f * t);

            stagedFile.transform.position =
                Vector3.Lerp(start, end, t);

            yield return null;
        }

        stagedFile.transform.position = end;

        moveCoroutine = null;

        Debug.Log("Staging File Movement Completed!");
    }

    public void ResetAnimation()
    {
        if (moveCoroutine != null)
        {
            StopCoroutine(moveCoroutine);
            moveCoroutine = null;
        }

        if (stagedFile != null)
            stagedFile.SetActive(false);
    }
}
