
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class Module5QuizController : MonoBehaviour
{
    [System.Serializable]
    public class Question
    {
        [TextArea]
        public string questionText;

        public string[] options = new string[4];

        [Range(0, 3)]
        public int correctAnswer;

        [TextArea]
        public string explanation;
    }

    [Header("Quiz Questions")]
    public Question[] questions;

    [Header("UI References")]
    public TMP_Text titleText;
    public TMP_Text questionText;
    public Button[] optionButtons;
    public TMP_Text[] optionTexts;
    public TMP_Text feedbackText;
    public TMP_Text scoreText;
    public Button nextButton;

    [Header("Panels")]
    public GameObject quizPanel;
    public GameObject resultPanel;

    public TMP_Text finalScoreText;

    private int currentQuestion = 0;
    private int score = 0;
    private bool answered = false;

    void Start()
    {
        if (quizPanel != null)
            quizPanel.SetActive(false);

        if (resultPanel != null)
            resultPanel.SetActive(false);

        nextButton.onClick.AddListener(NextQuestion);

        for (int i = 0; i < optionButtons.Length; i++)
        {
            int index = i;
            optionButtons[i].onClick.AddListener(
                () => CheckAnswer(index)
            );
        }
    }

    public void StartQuiz()
    {
        currentQuestion = 0;
        score = 0;

        if (resultPanel != null)
            resultPanel.SetActive(false);

        quizPanel.SetActive(true);

        DisplayQuestion();
    }

    void DisplayQuestion()
    {
        answered = false;

        feedbackText.text = "";
        nextButton.gameObject.SetActive(false);

        questionText.text =
            questions[currentQuestion].questionText;

        titleText.text =
            "Git Merging Quiz";

        scoreText.text =
            "Score: " + score;

        for (int i = 0; i < 4; i++)
        {
            optionTexts[i].text =
                questions[currentQuestion].options[i];

            optionButtons[i].interactable = true;
        }
    }

    void CheckAnswer(int selectedAnswer)
    {
        if (answered)
            return;

        answered = true;

        Question q = questions[currentQuestion];

        if (selectedAnswer == q.correctAnswer)
        {
            score++;

            feedbackText.text =
                "Correct Answer!\n" + q.explanation;
        }
        else
        {
            feedbackText.text =
                "Wrong Answer!\n" + q.explanation;
        }

        scoreText.text = "Score: " + score;

        foreach (Button button in optionButtons)
        {
            button.interactable = false;
        }

        nextButton.gameObject.SetActive(true);
    }

    void NextQuestion()
    {
        currentQuestion++;

        if (currentQuestion < questions.Length)
        {
            DisplayQuestion();
        }
        else
        {
            ShowResult();
        }
    }

    void ShowResult()
    {
        quizPanel.SetActive(false);

        if (resultPanel != null)
            resultPanel.SetActive(true);

        float percentage =
            questions.Length > 0
            ? (float)score / questions.Length * 100f
            : 0f;

        finalScoreText.text =
            "Quiz Completed!\n\n" +
            "Score: " + score + "/" + questions.Length +
            "\nPercentage: " + percentage.ToString("F0") + "%";
    }

    public void RetakeQuiz()
    {
        StartQuiz();
    }

    public void BackToModule()
    {
        quizPanel.SetActive(false);

        if (resultPanel != null)
            resultPanel.SetActive(false);
    }
}