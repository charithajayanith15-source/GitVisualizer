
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

    private int currentStep = 0;

    private Vector3 workingFileScale;
    private Vector3 stagingAreaScale;
    private Vector3 commitNodeScale;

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

    public void OnNextStepButtonPressed()
    {
        Debug.Log("NEXT STEP BUTTON CLICKED!");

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

                // NEW: Show Quiz Button after Step 3
                if (startQuizButton != null)
                    startQuizButton.SetActive(true);

                break;
        }
    }

    IEnumerator PlayStagingAfterDelay()
    {
        yield return new WaitForSeconds(animationDuration);

        if (stagingAnimation != null)
            stagingAnimation.PlayStagingAnimation();
        else
            Debug.LogWarning(
                "Staging Animation is not assigned!");
    }

    IEnumerator PlayCommitAfterDelay()
    {
        yield return new WaitForSeconds(animationDuration);

        if (commitAnimation != null)
            commitAnimation.PlayCommitAnimation();
        else
            Debug.LogWarning(
                "Commit Animation is not assigned!");
    }

    public void OnResetButtonPressed()
    {
        ResetSteps();
        Debug.Log("RESET BUTTON CLICKED!");
    }

    void ResetSteps()
    {
        StopAllCoroutines();

        currentStep = 0;

        UpdateProgress();

        // NEW: Hide Quiz Button on Reset
        if (startQuizButton != null)
            startQuizButton.SetActive(false);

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
    }

    void RestoreScaleAndHide(
        GameObject obj,
        Vector3 originalScale)
    {
        if (obj == null)
            return;

        obj.transform.localScale = originalScale;
        obj.SetActive(false);
    }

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

    IEnumerator ScaleUp(
        Transform target,
        Vector3 originalScale)
    {
        float elapsed = 0f;

        while (elapsed < animationDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(
                elapsed / animationDuration);

            t = t * t * (3f - 2f * t);

            target.localScale = Vector3.Lerp(
                Vector3.zero,
                originalScale,
                t);

            yield return null;
        }

        target.localScale = originalScale;
    }

    void UpdateText(string message)
    {
        if (stepInfoText != null)
            stepInfoText.text = message;
    }

    void UpdateCommand(string command)
    {
        if (gitCommandText != null)
            gitCommandText.text = command;
    }

    void UpdateProgress()
    {
        if (stepProgressText != null)
        {
            stepProgressText.text =
                "Step " + currentStep + " / 3";
        }
    }
}
