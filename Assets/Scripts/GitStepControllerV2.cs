
using System.Collections;
using UnityEngine;
using TMPro;

public class GitStepControllerV2 : MonoBehaviour
{
    [Header("3D Models")]
    public GameObject workingFile;
    public GameObject stagingAreaModel;
    public GameObject commitNodeModel;

    [Header("UI")]
    public TMP_Text StepInfoText;
    public TMP_Text GitCommandText;
    public TMP_Text stepProgressText;
    public GameObject startQuizButton;

    [Header("Animations")]
    public StagingFileAnimation stagingAnimation;
    public CommitFileAnimation commitAnimation;
    public GitWorkflowArrows workflowArrows;

    [Header("Settings")]
    public float animationDuration = 0.6f;

    private int currentStep = 0;
    private Coroutine scaleCoroutine;

    void Start()
    {
        ResetSteps();
    }

    public void OnNextStepButtonPressed()
    {
        Debug.Log("NEXT STEP BUTTON CLICKED!");

        if (currentStep >= 3)
            return;

        currentStep++;

        switch (currentStep)
        {
            case 1:
                if (workingFile != null)
                {
                    workingFile.SetActive(true);
                    AnimateObject(workingFile);
                }

                SetText(
                    "Step 1: Working Directory",
                    "Create or modify a file in the working directory."
                );
                break;

            case 2:
                if (stagingAreaModel != null)
                {
                    stagingAreaModel.SetActive(true);
                    AnimateObject(stagingAreaModel);
                }

                SetText(
                    "Step 2: Staging Area",
                    "git add filename.txt"
                );

                if (stagingAnimation != null)
                    stagingAnimation.SendMessage(
                        "PlayAnimation",
                        SendMessageOptions.DontRequireReceiver
                    );
                break;

            case 3:
                if (commitNodeModel != null)
                {
                    commitNodeModel.SetActive(true);
                    AnimateObject(commitNodeModel);
                }

                SetText(
                    "Step 3: Commit",
                    "git commit -m \"Initial commit\""
                );

                StartCoroutine(PlayCommitAfterDelay());

                if (startQuizButton != null)
                    startQuizButton.SetActive(true);
                break;
        }

        UpdateProgress();
    }

    IEnumerator PlayCommitAfterDelay()
    {
        yield return new WaitForSeconds(0.3f);

        if (commitAnimation != null)
            commitAnimation.SendMessage(
                "PlayAnimation",
                SendMessageOptions.DontRequireReceiver
            );
    }

    void SetText(string info, string command)
    {
        if (StepInfoText != null)
            StepInfoText.text = info;

        if (GitCommandText != null)
            GitCommandText.text = command;
    }

    void AnimateObject(GameObject obj)
    {
        if (scaleCoroutine != null)
            StopCoroutine(scaleCoroutine);

        scaleCoroutine = StartCoroutine(ScaleAnimation(obj));
    }

    IEnumerator ScaleAnimation(GameObject obj)
    {
        Vector3 targetScale = obj.transform.localScale;

        obj.transform.localScale = Vector3.zero;

        float elapsed = 0f;

        while (elapsed < animationDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(
                elapsed / Mathf.Max(0.01f, animationDuration)
            );

            obj.transform.localScale =
                Vector3.Lerp(Vector3.zero, targetScale, t);

            yield return null;
        }

        obj.transform.localScale = targetScale;
        scaleCoroutine = null;
    }

    void UpdateProgress()
    {
        if (stepProgressText != null)
            stepProgressText.text =
                "Step " + currentStep + "/3";

        if (currentStep == 3 && stepProgressText != null)
            stepProgressText.text = "Step 3/3 - Completed!";
    }

    public void ResetSteps()
    {
        Debug.Log("GIT STEPS RESET!");

        StopAllCoroutines();
        scaleCoroutine = null;

        currentStep = 0;

        if (workingFile != null)
            workingFile.SetActive(false);

        if (stagingAreaModel != null)
            stagingAreaModel.SetActive(false);

        if (commitNodeModel != null)
            commitNodeModel.SetActive(false);

        if (startQuizButton != null)
            startQuizButton.SetActive(false);

        if (StepInfoText != null)
            StepInfoText.text = "Press Next Step to begin";

        if (GitCommandText != null)
            GitCommandText.text = "";

        UpdateProgress();
    }
}
