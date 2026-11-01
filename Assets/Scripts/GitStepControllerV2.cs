
using System.Collections;
using TMPro;
using UnityEngine;

public class GitStepControllerV2 : MonoBehaviour
{
    [Header("UI")]
    public TMP_Text stepInfoText;
    public TMP_Text gitCommandText;
    public TMP_Text stepProgressText;

    [Header("Quiz Button")]
    public GameObject startQuizButton;

    [Header("Git Objects")]
    public GameObject workingFile;
    public GameObject stagingAreaModel;
    public GameObject commitNodeModel;

    [Header("File Animations")]
    public StagingFileAnimation stagingAnimation;
    public CommitFileAnimation commitAnimation;

    [Header("Workflow Arrows")]
    public GitWorkflowArrows workflowArrows;

    [Header("Animation Settings")]
    public float animationDuration = 0.6f;
    public float commitAnimationDuration = 1.5f;

    private int currentStep = 0;
    private bool isAnimating = false;

    private Vector3 workingFileScale;
    private Vector3 stagingAreaScale;
    private Vector3 commitNodeScale;

    void Awake()
    {
        HideStartQuizButton();
    }

    void Start()
    {
        if (workingFile != null)
            workingFileScale = workingFile.transform.localScale;

        if (stagingAreaModel != null)
            stagingAreaScale = stagingAreaModel.transform.localScale;

        if (commitNodeModel != null)
            commitNodeScale = commitNodeModel.transform.localScale;

        ResetSteps();
    }

    // Hide Start Quiz Button
    public void HideStartQuizButton()
    {
        if (startQuizButton != null)
        {
            startQuizButton.SetActive(false);

            Debug.Log("START QUIZ BUTTON HIDDEN!");
        }
        else
        {
            Debug.LogWarning(
                "Start Quiz Button is NOT assigned!");
        }
    }

    // Show Start Quiz Button
    void ShowStartQuizButton()
    {
        if (startQuizButton != null)
        {
            startQuizButton.SetActive(true);

            Debug.Log("START QUIZ BUTTON UNLOCKED!");
        }
    }

    // Next Step Button
    public void OnNextStepButtonPressed()
    {
        Debug.Log("NEXT STEP BUTTON CLICKED!");

        if (isAnimating)
            return;

        if (currentStep >= 3)
        {
            UpdateText(
                "Module 1 Completed!\n" +
                "You learned the basic Git workflow.");

            UpdateCommand("Git Workflow Completed!");

            UpdateProgress();
            return;
        }

        currentStep++;
        UpdateProgress();

        switch (currentStep)
        {
            case 1:

                ShowWithAnimation(
                    workingFile,
                    workingFileScale);

                UpdateText(
                    "Step 1: Working Directory\n" +
                    "Files are created or edited here.");

                UpdateCommand("git status");

                break;

            case 2:

                ShowWithAnimation(
                    stagingAreaModel,
                    stagingAreaScale);

                UpdateText(
                    "Step 2: Staging Area\n" +
                    "Moving file into the staging area.");

                UpdateCommand("git add .");

                if (workflowArrows != null)
                    workflowArrows.ShowFirstArrow();

                StartCoroutine(PlayStagingAfterDelay());

                break;

            case 3:

                HideStartQuizButton();

                ShowWithAnimation(
                    commitNodeModel,
                    commitNodeScale);

                UpdateText(
                    "Step 3: Commit\n" +
                    "Save staged changes in Git history.");

                UpdateCommand(
                    "git commit -m \"First commit\"");

                if (workflowArrows != null)
                    workflowArrows.ShowSecondArrow();

                StartCoroutine(PlayCommitAfterDelay());

                break;
        }
    }

    // Staging Animation
    IEnumerator PlayStagingAfterDelay()
    {
        yield return new WaitForSeconds(
            Mathf.Max(0f, animationDuration));

        if (stagingAnimation != null)
        {
            stagingAnimation.PlayStagingAnimation();
        }
        else
        {
            Debug.LogWarning(
                "Staging Animation not assigned!");
        }
    }

    // Commit Animation
    IEnumerator PlayCommitAfterDelay()
    {
        isAnimating = true;

        yield return new WaitForSeconds(
            Mathf.Max(0f, animationDuration));

        if (commitAnimation != null)
        {
            commitAnimation.PlayCommitAnimation();

            yield return new WaitForSeconds(
                Mathf.Max(0f, commitAnimationDuration));
        }
        else
        {
            Debug.LogWarning(
                "Commit Animation not assigned!");
        }

        isAnimating = false;

        UpdateText(
            "Module 1 Completed!\n" +
            "You learned the basic Git workflow.");

        UpdateCommand(
            "git commit -m \"First commit\"\n" +
            "Git Workflow Completed!");

        UpdateProgress();

        ShowStartQuizButton();

        Debug.Log("MODULE 1 COMPLETED!");
    }

    // Reset Button
    public void OnResetButtonPressed()
    {
        ResetSteps();

        Debug.Log("RESET BUTTON CLICKED!");
    }

    void ResetSteps()
    {
        StopAllCoroutines();

        currentStep = 0;
        isAnimating = false;

        HideStartQuizButton();

        if (stagingAnimation != null)
            stagingAnimation.ResetAnimation();

        if (commitAnimation != null)
            commitAnimation.ResetAnimation();

        if (workflowArrows != null)
            workflowArrows.ResetArrows();

        RestoreScaleAndHide(
            workingFile,
            workingFileScale);

        RestoreScaleAndHide(
            stagingAreaModel,
            stagingAreaScale);

        RestoreScaleAndHide(
            commitNodeModel,
            commitNodeScale);

        UpdateText(
            "Git Learning: Press Next Step to begin.");

        UpdateCommand("Git Commands");

        UpdateProgress();
    }

    // Restore Object
    void RestoreScaleAndHide(
        GameObject obj,
        Vector3 originalScale)
    {
        if (obj == null)
            return;

        obj.transform.localScale = originalScale;
        obj.SetActive(false);
    }

    // Show Object With Animation
    void ShowWithAnimation(
        GameObject obj,
        Vector3 originalScale)
    {
        if (obj == null)
        {
            Debug.LogWarning(
                "Git object is not assigned!");

            return;
        }

        obj.SetActive(true);
        obj.transform.localScale = Vector3.zero;

        StartCoroutine(
            ScaleUp(obj.transform, originalScale));
    }

    // Scale Animation
    IEnumerator ScaleUp(
        Transform target,
        Vector3 originalScale)
    {
        float elapsed = 0f;

        float duration =
            Mathf.Max(0.01f, animationDuration);

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(
                elapsed / duration);

            t = t * t * (3f - 2f * t);

            target.localScale = Vector3.Lerp(
                Vector3.zero,
                originalScale,
                t);

            yield return null;
        }

        target.localScale = originalScale;
    }

    // Update Information Text
    void UpdateText(string message)
    {
        if (stepInfoText != null)
            stepInfoText.text = message;
    }

    // Update Git Command Text
    void UpdateCommand(string command)
    {
        if (gitCommandText != null)
            gitCommandText.text = command;
    }

    // Update Progress Text
    void UpdateProgress()
    {
        if (stepProgressText != null)
        {
            stepProgressText.text =
                "Step " + currentStep + " / 3";
        }
    }
}
