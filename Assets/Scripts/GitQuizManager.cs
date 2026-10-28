
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GitQuizManager : MonoBehaviour
{
    [Header("Quiz UI")]
    public GameObject quizPanel;
    public TMP_Text questionText;
    public TMP_Text scoreText;
    public Button[] answerButtons;

    [Header("Answer Button Text")]
    public TMP_Text[] answerTexts;

    [Header("Quiz Settings")]
    public int passingScore = 3;

    private string[] questions =
    {
        "Where are files created and edited in Git?",
        "Which command checks the Git status?",
        "Which command stages changes?",
        "Which command saves staged changes?",
        "What is the purpose of the Staging Area?"
    };

    private string[,] answers =
    {
        { "Working Directory", "Commit History", "Branch", "Remote Repository" },
        { "git add .", "git status", "git push", "git log" },
        { "git commit", "git branch", "git add .", "git pull" },
        { "git status", "git log", "git push", "git commit" },
        { "Delete files", "Choose changes for a commit", "Create branches", "Download code" }
    };

    private int[] correctAnswers = { 0, 1, 2, 3, 1 };

    private int currentQuestion;
    private int score;
    private bool quizRunning;

    void Start()
    {
        if (quizPanel != null)
            quizPanel.SetActive(false);
    }

    public void StartQuiz()
    {
        if (quizPanel == null ||
            questionText == null ||
            scoreText == null ||
            answerButtons == null ||
            answerTexts == null ||
            answerButtons.Length < 4 ||
            answerTexts.Length < 4)
        {
            Debug.LogError("Quiz UI references are missing!");
            return;
        }

        currentQuestion = 0;
        score = 0;
        quizRunning = true;

        quizPanel.SetActive(true);
        ShowQuestion();
    }

    void ShowQuestion()
    {
        questionText.text =
            "Question " + (currentQuestion + 1) +
            "/" + questions.Length + "\n\n" +
            questions[currentQuestion];

        scoreText.text = "Score: " + score;

        for (int i = 0; i < 4; i++)
        {
            answerTexts[i].text = answers[currentQuestion, i];
            answerButtons[i].interactable = true;
        }
    }

    public void SelectAnswer(int answerIndex)
    {
        if (!quizRunning)
            return;

        if (answerIndex < 0 || answerIndex >= 4)
            return;

        quizRunning = false;

        if (answerIndex == correctAnswers[currentQuestion])
        {
            score++;
            scoreText.text = "Correct! Score: " + score;
        }
        else
        {
            scoreText.text =
                "Wrong! Correct answer: " +
                answers[currentQuestion,
                        correctAnswers[currentQuestion]];
        }

        currentQuestion++;

        if (currentQuestion < questions.Length)
        {
            Invoke(nameof(NextQuestion), 1.5f);
        }
        else
        {
            Invoke(nameof(ShowResult), 1.5f);
        }
    }

    void NextQuestion()
    {
        quizRunning = true;
        ShowQuestion();
    }

    void ShowResult()
    {
        quizRunning = false;

        questionText.text =
            "Quiz Completed!\n\n" +
            "Your Score: " + score +
            "/" + questions.Length;

        if (score >= passingScore)
        {
            scoreText.text = "PASSED!";
        }
        else
        {
            scoreText.text = "TRY AGAIN!";
        }

        for (int i = 0; i < answerButtons.Length; i++)
        {
            if (answerButtons[i] != null)
                answerButtons[i].interactable = false;
        }

        PlayerPrefs.SetInt("Module1QuizScore", score);
        PlayerPrefs.Save();

        Debug.Log("Module 1 Quiz Score: " + score);
    }

    public void CloseQuiz()
    {
        CancelInvoke();
        quizRunning = false;

        if (quizPanel != null)
            quizPanel.SetActive(false);
    }
}
