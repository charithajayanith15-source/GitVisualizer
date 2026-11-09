
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Module5MergeController : MonoBehaviour
{
    [Header("Merge Objects")]
    public GameObject mergeCommit;
    public GameObject mergeConnection;

    [Header("UI Text")]
    public TMP_Text gitCommandText;
    public TMP_Text currentBranchText;

    [Header("Buttons")]
    public Button switchMainButton;
    public Button mergeButton;

    [Header("Animation")]
    public float animationDuration = 1f;

    private Vector3 commitScale;
    private Vector3 connectionScale;

    private Coroutine animationRoutine;
    private bool switchedToMain = false;
    private bool merged = false;

    void Start()
    {
        commitScale = mergeCommit.transform.localScale;
        connectionScale = mergeConnection.transform.localScale;

        ResetMerge();
    }

    public void SwitchToMain()
    {
        if (switchedToMain || animationRoutine != null)
            return;

        switchedToMain = true;

        gitCommandText.text = "git switch main";
        currentBranchText.text = "Current Branch: main";

        switchMainButton.interactable = false;
        mergeButton.interactable = true;

        Debug.Log("Switched to main branch!");
    }

    public void MergeBranch()
    {
        if (!switchedToMain || merged ||
            animationRoutine != null)
            return;

        gitCommandText.text = "git merge feature";

        animationRoutine =
            StartCoroutine(PlayMergeAnimation());
    }

    IEnumerator PlayMergeAnimation()
    {
        yield return AnimateScale(
            mergeConnection, connectionScale);

        yield return AnimateScale(
            mergeCommit, commitScale);

        merged = true;
        animationRoutine = null;

        gitCommandText.text =
            "Merge Completed Successfully!";

        mergeButton.interactable = false;

        Debug.Log("Git Merge Completed!");
    }

    IEnumerator AnimateScale(
        GameObject obj, Vector3 targetScale)
    {
        obj.SetActive(true);
        obj.transform.localScale = Vector3.zero;

        float elapsed = 0f;
        float duration = Mathf.Max(0.01f, animationDuration);

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / duration);
            t = t * t * (3f - 2f * t);

            obj.transform.localScale =
                Vector3.Lerp(Vector3.zero, targetScale, t);

            yield return null;
        }

        obj.transform.localScale = targetScale;
    }

    public void ResetMerge()
    {
        if (animationRoutine != null)
        {
            StopCoroutine(animationRoutine);
            animationRoutine = null;
        }

        switchedToMain = false;
        merged = false;

        mergeCommit.transform.localScale = commitScale;
        mergeConnection.transform.localScale = connectionScale;

        mergeCommit.SetActive(false);
        mergeConnection.SetActive(false);

        gitCommandText.text = "Git Commands";
        currentBranchText.text = "Current Branch: feature";

        switchMainButton.interactable = true;
        mergeButton.interactable = false;

        Debug.Log("Module 5 Reset!");
    }
}
