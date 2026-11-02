
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Module4BranchController : MonoBehaviour
{
    [Header("Feature Branch Objects")]
    public GameObject featureBranchLine;
    public GameObject featureCommit1;
    public GameObject featureCommit2;

    [Header("Git Command UI")]
    public TMP_Text gitCommandText;
    public TMP_Text currentBranchText;

    [Header("Buttons")]
    public Button switchBranchButton;

    [Header("Quiz Button")]
    public GameObject startQuizButton;

    [Header("Animation Settings")]
    public float animationDuration = 1f;
    public float highlightDuration = 0.6f;
    public float highlightMultiplier = 1.2f;

    private Vector3 lineScale;
    private Vector3 commit1Scale;
    private Vector3 commit2Scale;

    private Coroutine animationRoutine;

    private bool branchCreated = false;
    private bool switchedToFeature = false;

    void Awake()
    {
        HideStartQuizButton();
    }

    void Start()
    {
        if (featureBranchLine != null)
            lineScale = featureBranchLine.transform.localScale;

        if (featureCommit1 != null)
            commit1Scale = featureCommit1.transform.localScale;

        if (featureCommit2 != null)
            commit2Scale = featureCommit2.transform.localScale;

        ResetBranch();
    }

    // CREATE BRANCH
    public void CreateBranch()
    {
        if (animationRoutine != null || branchCreated)
            return;

        if (gitCommandText != null)
            gitCommandText.text = "git branch feature";

        animationRoutine = StartCoroutine(BranchAnimation());
    }

    // BRANCH CREATION ANIMATION
    IEnumerator BranchAnimation()
    {
        if (featureBranchLine != null)
            yield return ScaleObject(
                featureBranchLine, lineScale);

        if (featureCommit1 != null)
            yield return ScaleObject(
                featureCommit1, commit1Scale);

        if (featureCommit2 != null)
            yield return ScaleObject(
                featureCommit2, commit2Scale);

        branchCreated = true;
        animationRoutine = null;

        if (switchBranchButton != null)
            switchBranchButton.interactable = true;

        Debug.Log("Feature Branch Created!");
    }

    // SWITCH BRANCH
    public void SwitchBranch()
    {
        if (!branchCreated ||
            switchedToFeature ||
            animationRoutine != null)
            return;

        switchedToFeature = true;

        if (gitCommandText != null)
            gitCommandText.text = "git switch feature";

        if (currentBranchText != null)
            currentBranchText.text = "Current Branch: feature";

        HideStartQuizButton();

        animationRoutine =
            StartCoroutine(HighlightFeatureBranch());
    }

    // SWITCH BRANCH ANIMATION
    IEnumerator HighlightFeatureBranch()
    {
        if (featureBranchLine != null)
            yield return PulseObject(
                featureBranchLine, lineScale);

        if (featureCommit1 != null)
            yield return PulseObject(
                featureCommit1, commit1Scale);

        if (featureCommit2 != null)
            yield return PulseObject(
                featureCommit2, commit2Scale);

        animationRoutine = null;

        // Show quiz only after animation
        ShowStartQuizButton();

        Debug.Log("Switched to feature branch!");
        Debug.Log("Module 4 Quiz Unlocked!");
    }

    // HIGHLIGHT ANIMATION
    IEnumerator PulseObject(
        GameObject obj,
        Vector3 originalScale)
    {
        float duration =
            Mathf.Max(0.01f, highlightDuration);

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / duration);

            float pulse = Mathf.Sin(t * Mathf.PI);

            obj.transform.localScale =
                originalScale *
                (1f + pulse * (highlightMultiplier - 1f));

            yield return null;
        }

        obj.transform.localScale = originalScale;
    }

    // SCALE ANIMATION
    IEnumerator ScaleObject(
        GameObject obj,
        Vector3 targetScale)
    {
        obj.SetActive(true);
        obj.transform.localScale = Vector3.zero;

        float elapsed = 0f;
        float duration =
            Mathf.Max(0.01f, animationDuration);

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / duration);
            t = t * t * (3f - 2f * t);

            obj.transform.localScale =
                Vector3.Lerp(
                    Vector3.zero,
                    targetScale,
                    t);

            yield return null;
        }

        obj.transform.localScale = targetScale;
    }

    // SHOW QUIZ BUTTON
    void ShowStartQuizButton()
    {
        if (startQuizButton != null)
        {
            startQuizButton.SetActive(true);

            Debug.Log("START QUIZ BUTTON VISIBLE!");
        }
    }

    // HIDE QUIZ BUTTON
    public void HideStartQuizButton()
    {
        if (startQuizButton != null)
        {
            startQuizButton.SetActive(false);

            Debug.Log("START QUIZ BUTTON HIDDEN!");
        }
    }

    // RESET BRANCH
    public void ResetBranch()
    {
        if (animationRoutine != null)
        {
            StopCoroutine(animationRoutine);
            animationRoutine = null;
        }

        branchCreated = false;
        switchedToFeature = false;

        HideObject(featureBranchLine, lineScale);
        HideObject(featureCommit1, commit1Scale);
        HideObject(featureCommit2, commit2Scale);

        if (gitCommandText != null)
            gitCommandText.text = "Git Commands";

        if (currentBranchText != null)
            currentBranchText.text =
                "Current Branch: main";

        if (switchBranchButton != null)
            switchBranchButton.interactable = false;

        HideStartQuizButton();

        Debug.Log("Module 4 Branch Reset!");
    }

    // HIDE 3D OBJECT
    void HideObject(
        GameObject obj,
        Vector3 originalScale)
    {
        if (obj == null)
            return;

        obj.transform.localScale = originalScale;
        obj.SetActive(false);
    }
}
