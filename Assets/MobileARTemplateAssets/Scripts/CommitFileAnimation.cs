
using System.Collections;
using UnityEngine;

public class CommitFileAnimation : MonoBehaviour
{
    [Header("Objects")]
    public GameObject commitFile;
    public Transform stagingTarget;
    public Transform commitTarget;

    [Header("Animation Settings")]
    public float animationDuration = 1.5f;
    public float heightAboveTarget = 0.15f;

    private Coroutine moveCoroutine;

    void Start()
    {
        ResetAnimation();
    }

    public void PlayCommitAnimation()
    {
        if (commitFile == null ||
            stagingTarget == null ||
            commitTarget == null)
        {
            Debug.LogWarning("Commit animation references missing!");
            return;
        }

        if (moveCoroutine != null)
            StopCoroutine(moveCoroutine);

        moveCoroutine = StartCoroutine(MoveFile());
    }

    IEnumerator MoveFile()
    {
        Vector3 start = stagingTarget.position +
                        Vector3.up * heightAboveTarget;

        Vector3 end = commitTarget.position +
                      Vector3.up * heightAboveTarget;

        commitFile.transform.position = start;
        commitFile.SetActive(true);

        float elapsed = 0f;

        while (elapsed < animationDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(
                elapsed / animationDuration
            );

            t = t * t * (3f - 2f * t);

            commitFile.transform.position =
                Vector3.Lerp(start, end, t);

            yield return null;
        }

        commitFile.transform.position = end;
        moveCoroutine = null;

        Debug.Log("Commit File Movement Completed!");
    }

    public void ResetAnimation()
    {
        if (moveCoroutine != null)
        {
            StopCoroutine(moveCoroutine);
            moveCoroutine = null;
        }

        if (commitFile != null)
            commitFile.SetActive(false);
    }
}
