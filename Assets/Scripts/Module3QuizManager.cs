
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Module3QuizManager : MonoBehaviour
{
    [Header("Quiz UI")]
    public GameObject quizPanel;
    public TMP_Text questionText;
    public TMP_Text scoreText;
    public Button[] answerButtons;

    private string[] questions =
    {
        "What does git commit do?",
        "Which command creates a commit with a message?",
        "What does a commit represent in Git?",
        "Which command shows the commit history?",
        "Does git commit automatically upload changes to GitHub?"
    };

    private string[,] answers =
    {
        {
            "Deletes files",
            "Saves staged changes in the repository",
            "Creates a branch",
            "Uploads changes to GitHub"
        },
        {
            "git add file.txt",
            "git push",
            "git commit -m \"First commit\"",
            "git status"
        },
        {
            "A saved snapshot of the project",
            "A temporary folder",
            "A GitHub account",
            "A deleted file"
        },
        {
            "git status",
            "git log",
            "git add",
            "git clone"
        },
        {
            "Yes, always",
            "Only for large files",
            "Only on the main branch",
            "No, pushing is a separate action"
        }
    };

    private int[] correctAnswers = { 1, 2, 0, 1, 3 };

    private int currentQuestion;
    private int score;
    private bool quizFinished;

    void Start()
    {
        if (quizPanel != null)
            quizPanel.SetActive(false);
    }

    public void StartQuiz()
    {
        if (quizPanel == null)
        {
            Debug.LogError("Module 3 Quiz Panel is missing!");
            return;
        }

        currentQuestion = 0;
        score = 0;
        quizFinished = false;

        quizPanel.SetActive(true);
        ShowQuestion();
    }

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

        for (int i = 0; i < 4; i++)
        {
            answerButtons[i].gameObject.SetActive(true);

            TMP_Text buttonText =
                answerButtons[i].GetComponentInChildren<TMP_Text>();

            if (buttonText != null)
                buttonText.text = answers[currentQuestion, i];
        }
    }

    public void SelectAnswer(int answerIndex)
    {
        if (quizFinished || currentQuestion >= questions.Length)
            return;

        if (answerIndex < 0 || answerIndex > 3)
            return;

        if (answerIndex == correctAnswers[currentQuestion])
            score++;

        currentQuestion++;
        ShowQuestion();
    }

    void FinishQuiz()
    {
        quizFinished = true;

        questionText.text = "Quiz Completed!";
        scoreText.text = "Final Score: " + score + "/5";

        HideAnswers();

        PlayerPrefs.SetInt("Module3QuizScore", score);
        PlayerPrefs.Save();

        Debug.Log("Module 3 Score: " + score + "/5");
    }

    public void ViewScore()
    {
        if (quizPanel == null)
            return;

        quizPanel.SetActive(true);
        quizFinished = true;
        HideAnswers();

        questionText.text = "Module 3 Quiz Result";

        if (PlayerPrefs.HasKey("Module3QuizScore"))
        {
            int savedScore =
                PlayerPrefs.GetInt("Module3QuizScore");

            scoreText.text = "Your Score: " + savedScore + "/5";
        }
        else
        {
            scoreText.text = "No quiz score saved yet!";
        }
    }

    public void CloseQuiz()
    {
        if (quizPanel != null)
            quizPanel.SetActive(false);
    }

    void HideAnswers()
    {
        foreach (Button button in answerButtons)
        {
            if (button != null)
                button.gameObject.SetActive(false);
        }
    }
}
