
using System.Collections;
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

    [Header("Buttons")]
    public Button nextButton;
    public Button closeButton;
    public GameObject startQuizButton;

    [Header("Panels")]
    public GameObject quizPanel;
    public GameObject resultPanel;

    public TMP_Text finalScoreText;

    [Header("Settings")]
    public float autoNextDelay = 2f;

    private int currentQuestion = 0;
    private int score = 0;
    private bool answered = false;

    private Coroutine autoNextCoroutine;

    void Start()
    {
        if (quizPanel != null)
            quizPanel.SetActive(false);

        if (resultPanel != null)
            resultPanel.SetActive(false);

        if (startQuizButton != null)
            startQuizButton.SetActive(true);

        if (nextButton != null)
        {
            nextButton.onClick.RemoveListener(NextQuestion);
            nextButton.onClick.AddListener(NextQuestion);
            nextButton.gameObject.SetActive(false);
        }

        if (closeButton != null)
        {
            closeButton.onClick.RemoveListener(BackToModule);
            closeButton.onClick.AddListener(BackToModule);
        }

        if (optionButtons != null)
        {
            for (int i = 0; i < optionButtons.Length; i++)
            {
                if (optionButtons[i] == null)
                    continue;

                int index = i;

                optionButtons[i].onClick.RemoveAllListeners();

                optionButtons[i].onClick.AddListener(
                    () => CheckAnswer(index)
                );
            }
        }
    }

    public void StartQuiz()
    {
        StopAutoNext();

        if (questions == null || questions.Length == 0)
        {
            Debug.LogError("No quiz questions added!");
            return;
        }

        currentQuestion = 0;
        score = 0;

        if (startQuizButton != null)
            startQuizButton.SetActive(false);

        if (resultPanel != null)
            resultPanel.SetActive(false);

        if (quizPanel != null)
            quizPanel.SetActive(true);

        DisplayQuestion();
    }

    void DisplayQuestion()
    {
        answered = false;

        if (feedbackText != null)
            feedbackText.text = "";

        if (nextButton != null)
            nextButton.gameObject.SetActive(false);

        Question q = questions[currentQuestion];

        if (titleText != null)
            titleText.text = "Git Merging Quiz";

        if (questionText != null)
        {
            questionText.text =
                "Question " + (currentQuestion + 1) +
                " / " + questions.Length + "\n\n" +
                q.questionText;
        }

        if (scoreText != null)
            scoreText.text = "Score: " + score;

        for (int i = 0; i < 4; i++)
        {
            if (optionTexts != null &&
                i < optionTexts.Length &&
                optionTexts[i] != null &&
                q.options != null &&
                i < q.options.Length)
            {
                optionTexts[i].text = q.options[i];
            }

            if (optionButtons != null &&
                i < optionButtons.Length &&
                optionButtons[i] != null)
            {
                optionButtons[i].interactable = true;
            }
        }
    }

    void CheckAnswer(int selectedAnswer)
    {
        if (answered)
            return;

        if (currentQuestion >= questions.Length)
            return;

        answered = true;

        Question q = questions[currentQuestion];

        if (selectedAnswer == q.correctAnswer)
        {
            score++;

            if (feedbackText != null)
            {
                feedbackText.text =
                    "Correct Answer!\n\n" +
                    q.explanation;
            }
        }
        else
        {
            if (feedbackText != null)
            {
                feedbackText.text =
                    "Wrong Answer!\n\n" +
                    "Correct Answer: " +
                    q.options[q.correctAnswer] +
                    "\n\n" +
                    q.explanation;
            }
        }

        if (scoreText != null)
            scoreText.text = "Score: " + score;

        if (optionButtons != null)
        {
            foreach (Button button in optionButtons)
            {
                if (button != null)
                    button.interactable = false;
            }
        }

        autoNextCoroutine = StartCoroutine(AutoNextQuestion());
    }

    IEnumerator AutoNextQuestion()
    {
        yield return new WaitForSeconds(autoNextDelay);

        autoNextCoroutine = null;

        NextQuestion();
    }

    void NextQuestion()
    {
        StopAutoNext();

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
        if (quizPanel != null)
            quizPanel.SetActive(false);

        if (resultPanel != null)
            resultPanel.SetActive(true);

        float percentage =
            (float)score / questions.Length * 100f;

        if (finalScoreText != null)
        {
            finalScoreText.text =
                "Quiz Completed!\n\n" +
                "Score: " + score + "/" + questions.Length +
                "\nPercentage: " +
                percentage.ToString("F0") + "%";
        }
    }

    void StopAutoNext()
    {
        if (autoNextCoroutine != null)
        {
            StopCoroutine(autoNextCoroutine);
            autoNextCoroutine = null;
        }
    }

    public void RetakeQuiz()
    {
        StartQuiz();
    }

    public void BackToModule()
    {
        StopAutoNext();

        if (quizPanel != null)
            quizPanel.SetActive(false);

        if (resultPanel != null)
            resultPanel.SetActive(false);

        if (startQuizButton != null)
            startQuizButton.SetActive(true);
    }
}
