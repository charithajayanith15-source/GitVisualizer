
using System.Collections;
using UnityEngine;
using TMPro;

public class Module3CommitController : MonoBehaviour
{
    [Header("3D Objects")]
    public GameObject stagedFile;
    public Transform commitNode;

    [Header("UI Elements")]
    public GameObject gitCommandText;
    public TMP_Text progressText;
    public GameObject startQuizButton;
    public GameObject scoreButton;

    [Header("Animation Settings")]
    public float moveDuration = 1.5f;

    private Vector3 originalPosition;
    private Coroutine moveCoroutine;
    private bool isCommitted = false;

    void Awake()
    {
        // Hide buttons before the scene starts
        HideButtons();
    }

    void Start()
    {
        Debug.Log("MODULE 3 CONTROLLER STARTED!");

        if (stagedFile != null)
        {
            originalPosition = stagedFile.transform.localPosition;
        }
        else
        {
            Debug.LogError("Staged File NOT assigned!");
        }

        if (commitNode == null)
        {
            Debug.LogError("Commit Node NOT assigned!");
        }

        if (gitCommandText != null)
        {
            gitCommandText.SetActive(false);
        }

        HideButtons();
        UpdateProgress(false);
    }

    // Hide both buttons
    void HideButtons()
    {
        if (startQuizButton != null)
        {
            startQuizButton.SetActive(false);
            Debug.Log("START QUIZ BUTTON HIDDEN!");
        }
        else
        {
            Debug.LogError("Start Quiz Button NOT assigned!");
        }

        if (scoreButton != null)
        {
            scoreButton.SetActive(false);
            Debug.Log("SCORE BUTTON HIDDEN!");
        }
    }

    // Commit Button
    public void OnCommitPressed()
    {
        Debug.Log("COMMIT BUTTON CLICKED!");

        if (stagedFile == null || commitNode == null)
        {
            Debug.LogError("Missing 3D object references!");
            return;
        }

        if (isCommitted)
            return;

        isCommitted = true;

        HideButtons();

        if (gitCommandText != null)
        {
            gitCommandText.SetActive(true);

            TMP_Text command =
                gitCommandText.GetComponent<TMP_Text>();

            if (command != null)
            {
                command.text =
                    "git commit -m \"First commit\"";
            }
        }

        moveCoroutine = StartCoroutine(AnimateCommit());
    }

    // Commit Animation
    IEnumerator AnimateCommit()
    {
        Debug.Log("COMMIT ANIMATION STARTED!");

        Vector3 start = stagedFile.transform.position;
        Vector3 target = commitNode.position;

        float elapsed = 0f;
        float duration = Mathf.Max(0.01f, moveDuration);

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / duration);

            t = t * t * (3f - 2f * t);

            stagedFile.transform.position =
                Vector3.Lerp(start, target, t);

            yield return null;
        }

        stagedFile.transform.position = target;
        moveCoroutine = null;

        UpdateProgress(true);

        if (gitCommandText != null)
        {
            TMP_Text command =
                gitCommandText.GetComponent<TMP_Text>();

            if (command != null)
            {
                command.text =
                    "git commit -m \"First commit\"\n" +
                    "Commit created successfully!";
            }
        }

        // Unlock ONLY Start Quiz after Step 1
        if (startQuizButton != null)
        {
            startQuizButton.SetActive(true);
            Debug.Log("START QUIZ BUTTON UNLOCKED!");
        }

        // Keep Score Button hidden
        if (scoreButton != null)
        {
            scoreButton.SetActive(false);
        }

        Debug.Log("MODULE 3 STEP 1 COMPLETED!");
    }

    // Progress
    void UpdateProgress(bool completed)
    {
        if (progressText == null)
            return;

        if (completed)
        {
            progressText.text = "Step 1/1 - Committed!";
            progressText.color = Color.green;
        }
        else
        {
            progressText.text = "Step 0/1 - Not Committed";
            progressText.color = Color.white;
        }
    }

    // Reset Button
    public void ResetCommit()
    {
        Debug.Log("RESET BUTTON CLICKED!");

        if (moveCoroutine != null)
        {
            StopCoroutine(moveCoroutine);
            moveCoroutine = null;
        }

        if (stagedFile != null)
        {
            stagedFile.transform.localPosition =
                originalPosition;
        }

        isCommitted = false;

        if (gitCommandText != null)
        {
            gitCommandText.SetActive(false);
        }

        UpdateProgress(false);
        HideButtons();

        Debug.Log("MODULE 3 RESET SUCCESSFUL!");
    }
}


