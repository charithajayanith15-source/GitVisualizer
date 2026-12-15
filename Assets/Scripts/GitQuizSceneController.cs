using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>Shared controller for the five-module pre-test and post-test scenes.</summary>
public class GitQuizSceneController : MonoBehaviour
{
    public TMP_Text titleText;
    public TMP_Text questionText;
    public TMP_Text progressText;
    public TMP_Text feedbackText;
    public Button[] answerButtons = new Button[4];
    public TMP_Text[] answerLabels = new TMP_Text[4];
    public Button nextButton;
    public TMP_Text nextButtonLabel;

    private GitLearningContent.Question[] questions;
    private int[] moduleScores = new int[GitLearningContent.ModuleCount];
    private int questionIndex;
    private int score;
    private bool answered;
    private bool postTest;

    private void Start()
    {
        postTest = SceneManager.GetActiveScene().name == "PostQuiz";
        System.Collections.Generic.List<GitLearningContent.Question> allQuestions = new System.Collections.Generic.List<GitLearningContent.Question>();
        for (int m = 0; m < GitLearningContent.ModuleCount; m++) allQuestions.AddRange(GitLearningContent.GetQuestions(m, postTest));
        questions = allQuestions.ToArray();
        if (titleText != null) titleText.text = (postTest ? "Post-Test" : "Pre-Test") + " · Git Foundations";
        if (nextButton != null) nextButton.onClick.AddListener(NextQuestion);
        for (int i = 0; i < answerButtons.Length; i++)
        {
            int captured = i;
            if (answerButtons[i] != null) answerButtons[i].onClick.AddListener(() => ChooseAnswer(captured));
        }
        DisplayQuestion();
    }

    private void DisplayQuestion()
    {
        if (questionIndex >= questions.Length) { FinishQuiz(); return; }
        answered = false;
        var q = questions[questionIndex];
        if (questionText != null) questionText.text = q.prompt;
        if (progressText != null) progressText.text = "Question " + (questionIndex + 1) + " of " + questions.Length + "   ·   Score " + score;
        if (feedbackText != null) feedbackText.text = "Choose the best answer.";
        for (int i = 0; i < 4; i++)
        {
            if (answerLabels != null && i < answerLabels.Length && answerLabels[i] != null) answerLabels[i].text = q.choices[i];
            if (answerButtons != null && i < answerButtons.Length && answerButtons[i] != null) answerButtons[i].interactable = true;
        }
        if (nextButton != null) nextButton.gameObject.SetActive(false);
    }

    private void ChooseAnswer(int selected)
    {
        if (answered) return;
        answered = true;
        var q = questions[questionIndex];
        bool correct = selected == q.answer;
        if (correct) { score++; moduleScores[questionIndex / 5]++; }
        if (feedbackText != null) feedbackText.text = (correct ? "Correct! " : "Not quite. The answer is " + q.choices[q.answer] + ". ") + q.explanation;
        for (int i = 0; i < answerButtons.Length; i++) if (answerButtons[i] != null) answerButtons[i].interactable = false;
        if (progressText != null) progressText.text = "Question " + (questionIndex + 1) + " of " + questions.Length + "   ·   Score " + score;
        if (nextButtonLabel != null) nextButtonLabel.text = questionIndex == questions.Length - 1 ? "See results" : "Next question";
        if (nextButton != null) nextButton.gameObject.SetActive(true);
        CancelInvoke(nameof(NextQuestion));
        Invoke(nameof(NextQuestion), 2.2f);
    }

    public void NextQuestion()
    {
        if (!answered) return;
        CancelInvoke(nameof(NextQuestion));
        questionIndex++;
        if (questionIndex < questions.Length) DisplayQuestion();
        else FinishQuiz();
    }

    private void FinishQuiz()
    {
        string key = postTest ? "GitAR.Post." : "GitAR.Pre.";
        for (int i = 0; i < GitLearningContent.ModuleCount; i++) PlayerPrefs.SetInt(key + "Module" + (i + 1), moduleScores[i]);
        PlayerPrefs.SetInt(key + "Total", score);
        PlayerPrefs.SetInt("GitAR.LastQuizScore", score);
        PlayerPrefs.SetInt("GitAR.LastQuizTotal", questions.Length);
        PlayerPrefs.SetInt("GitAR.LastQuizModule", -1);
        PlayerPrefs.SetInt("GitAR.LastQuizWasPost", postTest ? 1 : 0);
        PlayerPrefs.Save();
        SceneManager.LoadScene("Results");
    }

    public void ReturnToMenu()
    {
        CancelInvoke();
        SceneManager.LoadScene("MainMenu");
    }
}
