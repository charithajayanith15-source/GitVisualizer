
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Module2QuizManager : MonoBehaviour
{
    [Header("Quiz UI")]
    public GameObject quizPanel;
    public TMP_Text questionText;
    public TMP_Text scoreText;
    public Button[] answerButtons;

    private string[] questions =
    {
        "What does the git add command do?",
        "Which command stages a single file?",
        "What is the staging area in Git?",
        "Which command stages all changes in the current directory?",
        "What command shows staged and unstaged changes?"
    };

    private string[,] answers =
    {
        {
            "Deletes a file",
            "Adds changes to the staging area",
            "Creates a new branch",
            "Pushes files to GitHub"
        },
        {
            "git commit file.txt",
            "git push file.txt",
            "git add file.txt",
            "git status file.txt"
        },
        {
            "A place to prepare changes for a commit",
            "A place to delete files",
            "A GitHub repository",
            "A place to run the application"
        },
        {
            "git push .",
            "git commit .",
            "git status",
            "git add ."
        },
        {
            "git log",
            "git status",
            "git branch",
            "git clone"
        }
    };

    private int[] correctAnswers = { 1, 2, 0, 3, 1 };

    private int currentQuestion = 0;
    private int score = 0;
    private bool quizFinished = false;

    void Start()
    {
        if (quizPanel != null)
        {
            quizPanel.SetActive(false);
        }

        Debug.Log("MODULE 2 QUIZ MANAGER STARTED!");
    }

    // Start Quiz
    public void StartQuiz()
    {
        Debug.Log("START QUIZ BUTTON CLICKED!");

        if (quizPanel == null)
        {
            Debug.LogError("Quiz Panel is not assigned!");
            return;
        }

        currentQuestion = 0;
        score = 0;
        quizFinished = false;

        quizPanel.SetActive(true);

        ShowQuestion();
    }

    // Display Question
    void ShowQuestion()
    {
        if (currentQuestion >= questions.Length)
        {
            FinishQuiz();
            return;
        }

        questionText.text =
            "Question " + (currentQuestion + 1) +
            "/" + questions.Length + "\n" +
            questions[currentQuestion];

        scoreText.text = "Score: " + score + "/5";

        for (int i = 0; i < answerButtons.Length && i < 4; i++)
        {
            answerButtons[i].gameObject.SetActive(true);

            TMP_Text buttonText =
                answerButtons[i].GetComponentInChildren<TMP_Text>();

            if (buttonText != null)
            {
                buttonText.text = answers[currentQuestion, i];
            }
        }
    }

    // Select Answer
    public void SelectAnswer(int answerIndex)
    {
        if (quizFinished)
        {
            return;
        }

        if (answerIndex < 0 || answerIndex >= 4)
        {
            Debug.LogWarning("Invalid answer index!");
            return;
        }

        if (answerIndex == correctAnswers[currentQuestion])
        {
            score++;
            Debug.Log("CORRECT ANSWER!");
        }
        else
        {
            Debug.Log("WRONG ANSWER!");
        }

        currentQuestion++;

        ShowQuestion();
    }

    // Finish Quiz
    void FinishQuiz()
    {
        quizFinished = true;

        questionText.text = "Quiz Completed!";

        scoreText.text = "Final Score: " + score + "/5";

        foreach (Button button in answerButtons)
        {
            if (button != null)
            {
                button.gameObject.SetActive(false);
            }
        }

        // Save Score
        PlayerPrefs.SetInt("Module2QuizScore", score);
        PlayerPrefs.Save();

        Debug.Log("MODULE 2 QUIZ COMPLETED!");
        Debug.Log("FINAL SCORE: " + score + "/5");
    }

    // View Saved Score
    public void ViewScore()
    {
        Debug.Log("VIEW SCORE BUTTON CLICKED!");

        if (quizPanel == null)
        {
            Debug.LogError("Quiz Panel is not assigned!");
            return;
        }

        quizPanel.SetActive(true);

        foreach (Button button in answerButtons)
        {
            if (button != null)
            {
                button.gameObject.SetActive(false);
            }
        }

        questionText.text = "Module 2 Quiz Result";

        if (PlayerPrefs.HasKey("Module2QuizScore"))
        {
            int savedScore =
                PlayerPrefs.GetInt("Module2QuizScore");

            scoreText.text =
                "Your Score: " + savedScore + "/5";
        }
        else
        {
            scoreText.text = "No quiz score saved yet!";
        }
    }

    // Close Quiz
    public void CloseQuiz()
    {
        Debug.Log("CLOSE QUIZ BUTTON CLICKED!");

        if (quizPanel != null)
        {
            quizPanel.SetActive(false);
        }
    }
}
