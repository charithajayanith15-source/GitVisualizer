using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Switches among the five lessons while keeping the learner in one AR scene.</summary>
public class GitARSingleSceneController : MonoBehaviour
{
    public GameObject[] moduleRoots = new GameObject[GitLearningContent.ModuleCount];
    public TMP_Text activeModuleLabel;
    public Button previousModuleButton;
    public Button nextModuleButton;
    public int initialModule;

    public int CurrentModule { get; private set; }
    public System.Action<int> ModuleChanged;

    private void Start()
    {
        int saved = PlayerPrefs.GetInt("GitAR.SelectedModule", initialModule);
        SwitchToModule(saved);
    }

    public void SwitchToModule(int index)
    {
        if (moduleRoots == null || moduleRoots.Length < GitLearningContent.ModuleCount) return;
        CurrentModule = Mathf.Clamp(index, 0, GitLearningContent.ModuleCount - 1);
        for (int i = 0; i < GitLearningContent.ModuleCount; i++)
        {
            if (moduleRoots[i] != null) moduleRoots[i].SetActive(i == CurrentModule);
        }
        PlayerPrefs.SetInt("GitAR.SelectedModule", CurrentModule);
        PlayerPrefs.Save();
        if (activeModuleLabel != null) activeModuleLabel.text = (CurrentModule + 1) + "/5  ·  " + GitLearningContent.ModuleNames[CurrentModule];
        if (previousModuleButton != null) previousModuleButton.interactable = CurrentModule > 0;
        if (nextModuleButton != null) nextModuleButton.interactable = CurrentModule < GitLearningContent.ModuleCount - 1;

        GitARExperienceSupport ar = GetComponent<GitARExperienceSupport>();
        if (ar != null) ar.SetActiveModule(CurrentModule);
        ModuleChanged?.Invoke(CurrentModule);
    }

    public void PreviousModule() => SwitchToModule(CurrentModule - 1);
    public void NextModule() => SwitchToModule(CurrentModule + 1);
    public void SelectModule0() => SwitchToModule(0);
    public void SelectModule1() => SwitchToModule(1);
    public void SelectModule2() => SwitchToModule(2);
    public void SelectModule3() => SwitchToModule(3);
    public void SelectModule4() => SwitchToModule(4);
}
