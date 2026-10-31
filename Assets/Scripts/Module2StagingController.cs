
using System.Collections;
using UnityEngine;
using TMPro;

public class Module2StagingController : MonoBehaviour
{
    [Header("3D Objects")]
    public GameObject modifiedFile;
    public Transform stagingTarget;

    [Header("UI Elements")]
    public GameObject gitCommandText;
    public TMP_Text progressText;
    public GameObject startQuizButton;
    public GameObject scoreButton;

    [Header("Animation Settings")]
    public float moveDuration = 1.5f;

    private Vector3 originalPosition;
    private bool isStaged = false;
    private Coroutine moveCoroutine;

    void Start()
    {
        Debug.Log("MODULE 2 CONTROLLER STARTED!");

        if (modifiedFile != null)
        {
            originalPosition =
                modifiedFile.transform.localPosition;
        }
        else
        {
            Debug.LogError("Modified File is NOT assigned!");
        }

        if (stagingTarget == null)
        {
            Debug.LogError("Staging Target is NOT assigned!");
        }

        if (gitCommandText != null)
        {
            gitCommandText.SetActive(false);
        }

        HideButtons();
        UpdateProgress(false);
    }

    // STAGE FILE BUTTON
    public void OnStageFilePressed()
    {
        Debug.Log("STAGE FILE BUTTON CLICKED!");

        if (modifiedFile == null)
        {
            Debug.LogError("Modified File is missing!");
            return;
        }

        if (stagingTarget == null)
        {
            Debug.LogError("Staging Target is missing!");
            return;
        }

        if (isStaged)
        {
            Debug.Log("File already staged!");
            return;
        }

        isStaged = true;

        HideButtons();

        if (gitCommandText != null)
        {
            gitCommandText.SetActive(true);

            TMP_Text commandText =
                gitCommandText.GetComponent<TMP_Text>();

            if (commandText != null)
            {
                commandText.text =
                    "git add filename.txt";
            }
        }

        moveCoroutine = StartCoroutine(MoveFile());
    }

    // FILE MOVEMENT ANIMATION
    IEnumerator MoveFile()
    {
        Debug.Log("FILE ANIMATION STARTED!");

        Vector3 startPosition =
            modifiedFile.transform.position;

        Vector3 targetPosition =
            stagingTarget.position + Vector3.up * 0.15f;

        float elapsed = 0f;

        while (elapsed < moveDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(
                elapsed / Mathf.Max(0.01f, moveDuration)
            );

            t = t * t * (3f - 2f * t);

            modifiedFile.transform.position =
                Vector3.Lerp(
                    startPosition,
                    targetPosition,
                    t
                );

            yield return null;
        }

        modifiedFile.transform.position =
            targetPosition;

        moveCoroutine = null;

        Debug.Log("FILE ANIMATION COMPLETED!");

        if (gitCommandText != null)
        {
            TMP_Text commandText =
                gitCommandText.GetComponent<TMP_Text>();

            if (commandText != null)
            {
                commandText.text =
                    "git add filename.txt\n" +
                    "File successfully staged!";
            }
        }

        UpdateProgress(true);

        ShowButtons();

        Debug.Log("MODULE 2 COMPLETED!");
    }

    // UPDATE PROGRESS TEXT
    void UpdateProgress(bool completed)
    {
        if (progressText == null)
        {
            Debug.LogWarning("Progress Text not assigned!");
            return;
        }

        if (completed)
        {
            progressText.text =
                "Step 1/1 - Completed!";

            progressText.color = Color.green;
        }
        else
        {
            progressText.text =
                "Step 0/1 - Not Staged";

            progressText.color = Color.white;
        }
    }

    // SHOW QUIZ AND SCORE BUTTONS
    void ShowButtons()
    {
        Debug.Log("SHOWING QUIZ AND SCORE BUTTONS!");

        if (startQuizButton != null)
        {
            startQuizButton.SetActive(true);
        }
        else
        {
            Debug.LogWarning(
                "Start Quiz Button not assigned!"
            );
        }

        if (scoreButton != null)
        {
            scoreButton.SetActive(true);
        }
        else
        {
            Debug.LogWarning(
                "Score Button not assigned!"
            );
        }
    }

    // HIDE QUIZ AND SCORE BUTTONS
    void HideButtons()
    {
        if (startQuizButton != null)
        {
            startQuizButton.SetActive(false);
        }

        if (scoreButton != null)
        {
            scoreButton.SetActive(false);
        }
    }

    // RESET BUTTON
    public void ResetStaging()
    {
        Debug.Log("RESET BUTTON CLICKED!");

        if (moveCoroutine != null)
        {
            StopCoroutine(moveCoroutine);
            moveCoroutine = null;
        }

        if (modifiedFile != null)
        {
            modifiedFile.transform.localPosition =
                originalPosition;
        }

        if (gitCommandText != null)
        {
            gitCommandText.SetActive(false);
        }

        isStaged = false;

        UpdateProgress(false);

        HideButtons();

        Debug.Log("MODULE 2 RESET SUCCESSFULLY!");
    }
}
