using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Reusable step/progress control for all five module lessons.</summary>
public class GitModuleLearningGuide : MonoBehaviour
{
    public int moduleIndex;
    public TMP_Text moduleTitle;
    public TMP_Text explanationText;
    public TMP_Text commandText;
    public TMP_Text stepText;
    public Slider progress;
    public Button previousButton;
    public Button nextButton;
    public Button resetButton;
    public Button replayNarrationButton;
    public AudioSource narrationSource;
    public AudioClip[] narrationClips;
    private int stepIndex;

    private void Start()
    {
        moduleIndex = Mathf.Clamp(moduleIndex, 0, GitLearningContent.ModuleCount - 1);
        if (moduleTitle != null) moduleTitle.text = GitLearningContent.ModuleNames[moduleIndex];
        if (previousButton != null) previousButton.onClick.AddListener(PreviousStep);
        if (nextButton != null) nextButton.onClick.AddListener(NextStep);
        if (resetButton != null) resetButton.onClick.AddListener(ResetLesson);
        if (replayNarrationButton != null) replayNarrationButton.onClick.AddListener(ReplayNarration);
        DisplayStep();
    }

    public void PreviousStep() { if (stepIndex > 0) { stepIndex--; DisplayStep(); } }
    public void NextStep() { if (stepIndex < GitLearningContent.Steps[moduleIndex].Length - 1) { stepIndex++; DisplayStep(); } }
    public void ResetLesson() { stepIndex = 0; DisplayStep(); }

    public void SetModule(int index)
    {
        moduleIndex = Mathf.Clamp(index, 0, GitLearningContent.ModuleCount - 1);
        stepIndex = 0;
        if (moduleTitle != null) moduleTitle.text = GitLearningContent.ModuleNames[moduleIndex];
        DisplayStep();
    }

    private void DisplayStep()
    {
        var step = GitLearningContent.Steps[moduleIndex][stepIndex];
        if (explanationText != null) explanationText.text = step.explanation;
        if (commandText != null) commandText.text = step.command;
        if (stepText != null) stepText.text = "Step " + (stepIndex + 1) + " of " + GitLearningContent.Steps[moduleIndex].Length + "  ·  " + step.title;
        if (progress != null) progress.value = (stepIndex + 1f) / GitLearningContent.Steps[moduleIndex].Length;
        if (previousButton != null) previousButton.interactable = stepIndex > 0;
        if (nextButton != null) nextButton.interactable = stepIndex < GitLearningContent.Steps[moduleIndex].Length - 1;
        HighlightModel(step.modelHint);
    }

    private void HighlightModel(string hint)
    {
        GameObject target = GameObject.Find(hint) ?? GameObject.Find(hint + "Model") ?? GameObject.Find(hint + "File");
        if (target == null) return;
        MaterialPropertyBlock block = new MaterialPropertyBlock();
        foreach (Renderer renderer in target.GetComponentsInChildren<Renderer>())
        {
            renderer.GetPropertyBlock(block);
            block.SetColor("_EmissionColor", new Color(0.12f, 0.35f, 0.65f));
            renderer.SetPropertyBlock(block);
        }
    }

    public void ReplayNarration()
    {
        if (narrationClips != null && stepIndex < narrationClips.Length && narrationClips[stepIndex] != null && narrationSource != null)
        {
            narrationSource.clip = narrationClips[stepIndex];
            narrationSource.volume = PlayerPrefs.GetFloat("GitAR.Volume", 1f);
            narrationSource.Play();
        }
        else Debug.Log("Narration placeholder: record an English clip for this step, assign it to Narration Clips, and the subtitle remains on screen.");
    }
}
