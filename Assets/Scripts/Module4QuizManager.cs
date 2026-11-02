
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Module4QuizManager : MonoBehaviour
{
    [Header("Quiz Panel")]
    public GameObject quizPanel;

    [Header("Question UI")]
    public TMP_Text questionText;
    public Button[] answerButtons;
    public Button nextQuestionButton;

    [Header("Score UI")]
    public TMP_Text quizScoreText;

    [Header("Branch Controller")]
    public Module4BranchController branchController;

    private string[] questions =
    {
        "What is a Git branch?",
        "Which command creates a new branch?",
        "Which command switches to a branch?",
        "What is the default branch commonly called?",
        "Why do developers use Git branches?"
    };

    private string[,] answers =
    {
        {
            "A separate line of development",
            "A deleted file",
            "A programming language",
            "A Git error"
        },
        {
            "git status",
            "git branch feature",
            "git add .",
            "git commit"
        },
        {
            "git push",
            "git switch feature",
            "git log",
            "git init"
        },
        {
            "feature",
            "test",
            "main",
            "backup"
        },
        {
            "To delete repositories",
            "To work on features separately",
            "To remove Git history",
            "To format code"
        }
    };

    private int[] correctAnswers = { 0, 1, 1, 2, 1 };

    private int currentQuestion = 0;
    private int score = 0;
    private bool answered = false;

    void Start()
    {
        if (quizPanel != null)
            quizPanel.SetActive(false);
    }

    public void StartQuiz()
    {
        currentQuestion = 0;
        score = 0;
        answered = false;

        if (branchController != null)
            branchController.HideStartQuizButton();

        quizPanel.SetActive(true);

        ShowQuestion();
    }

    void ShowQuestion()
    {
        answered = false;

        questionText.text =
            "Question " + (currentQuestion + 1) +
            " / " + questions.Length + "\n\n" +
            questions[currentQuestion];

        for (int i = 0; i < answerButtons.Length && i < 4; i++)
        {
            int index = i;

            TMP_Text buttonText =
                answerButtons[i].GetComponentInChildren<TMP_Text>();

            if (buttonText != null)
                buttonText.text = answers[currentQuestion, i];

            answerButtons[i].interactable = true;
            answerButtons[i].onClick.RemoveAllListeners();
            answerButtons[i].onClick.AddListener(
                () => SelectAnswer(index));
        }

        nextQuestionButton.interactable = false;

        if (quizScoreText != null)
            quizScoreText.gameObject.SetActive(false);
    }

    public void SelectAnswer(int selectedAnswer)
    {
        if (answered)
            return;

        answered = true;

        if (selectedAnswer == correctAnswers[currentQuestion])
        {
            score++;
            Debug.Log("Correct Answer!");
        }
        else
        {
            Debug.Log("Wrong Answer!");
        }

        foreach (Button button in answerButtons)
            button.interactable = false;

        nextQuestionButton.interactable = true;
    }

    public void NextQuestion()
    {
        if (!answered)
            return;

        currentQuestion++;

        if (currentQuestion < questions.Length)
        {
            ShowQuestion();
        }
        else
        {
            ShowFinalScore();
        }
    }

    void ShowFinalScore()
    {
        questionText.text = "Quiz Completed!";

        foreach (Button button in answerButtons)
            button.gameObject.SetActive(false);

        nextQuestionButton.gameObject.SetActive(false);

        quizScoreText.gameObject.SetActive(true);
        quizScoreText.text =
            "Your Score: " + score + " / " + questions.Length;
    }

    public void CloseQuiz()
    {
        quizPanel.SetActive(false);

        foreach (Button button in answerButtons)
            button.gameObject.SetActive(true);

        nextQuestionButton.gameObject.SetActive(true);

        if (branchController != null)
            branchController.HideStartQuizButton();
    }
}
