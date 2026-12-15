using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;

/// <summary>Navigation helpers for the app shell and the five existing module scenes.</summary>
public class GitARSceneNavigator : MonoBehaviour
{
    public void OpenScene(string sceneName)
    {
        if (Application.CanStreamedLevelBeLoaded(sceneName)) SceneManager.LoadScene(sceneName);
        else Debug.LogError("Scene is not in Build Settings: " + sceneName);
    }

    public void OpenModule(int moduleIndex)
    {
        moduleIndex = Mathf.Clamp(moduleIndex, 0, GitLearningContent.ModuleCount - 1);
        PlayerPrefs.SetInt("GitAR.SelectedModule", moduleIndex);
        PlayerPrefs.Save();
        GitARSingleSceneController singleScene = FindFirstObjectByType<GitARSingleSceneController>();
        if (singleScene != null) singleScene.SwitchToModule(moduleIndex);
        else if (Application.CanStreamedLevelBeLoaded("ARLearning")) SceneManager.LoadScene("ARLearning");
        else OpenScene(ModuleSceneName(moduleIndex));
    }

    public void OpenSelectedModule() => OpenModule(PlayerPrefs.GetInt("GitAR.SelectedModule", 0));
    public void OpenPreTest() => OpenScene("PreQuiz");
    public void OpenPostTest() => OpenScene("PostQuiz");
    public void OpenSettings() => OpenScene("Settings");
    public void OpenAbout() => OpenScene("About");
    public void OpenMenu() => OpenScene("MainMenu");
    public void OpenModuleSelection() => OpenScene("ModuleSelection");
    public void ExitApplication() => Application.Quit();

    public static string ModuleSceneName(int index)
    {
        string[] names = { "Module1_WorkingDirectory", "Module2_StagingArea", "Module3_GitCommit", "Module4_GitBranching", "Module5_GitMerging" };
        return names[Mathf.Clamp(index, 0, names.Length - 1)];
    }

    public void SetVolume(float value)
    {
        AudioListener.volume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat("GitAR.Volume", AudioListener.volume);
        PlayerPrefs.Save();
    }

    public void StartNarration(AudioClip clip, AudioSource source)
    {
        if (clip != null && source != null)
        {
            source.clip = clip;
            source.volume = PlayerPrefs.GetFloat("GitAR.Volume", 1f);
            source.Play();
        }
        else Debug.Log("Narration audio is not assigned yet. Add a recorded English AudioClip to the narration source.");
    }
}

/// <summary>Adds persistent app navigation to the existing AR scenes without replacing their content.</summary>
public class GitARModuleNavigation : MonoBehaviour
{
    private GitARSceneNavigator navigator;
    private GitARSingleSceneController singleScene;
    private GitModuleLearningGuide guide;
    private Button previousModule;
    private Button nextModule;
    private Button[] moduleTabs;

    private void Start()
    {
        AudioListener.volume = PlayerPrefs.GetFloat("GitAR.Volume", 1f);
        navigator = GetComponent<GitARSceneNavigator>();
        if (navigator == null) navigator = gameObject.AddComponent<GitARSceneNavigator>();
        singleScene = FindFirstObjectByType<GitARSingleSceneController>();
        if (singleScene != null) singleScene.ModuleChanged += OnModuleChanged;
        BuildNavigationBar();
    }

    private void OnDestroy()
    {
        if (singleScene != null) singleScene.ModuleChanged -= OnModuleChanged;
    }

    private void BuildNavigationBar()
    {
        if (FindFirstObjectByType<Canvas>() == null) return;
        EventSystem eventSystem = FindFirstObjectByType<EventSystem>();
        if (eventSystem == null) new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        else if (eventSystem.GetComponent<BaseInputModule>() == null) eventSystem.gameObject.AddComponent<InputSystemUIInputModule>();
        GameObject canvasObject = new GameObject("Git AR Navigation", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 1920);
        scaler.matchWidthOrHeight = 0.5f;

        GameObject bar = new GameObject("Navigation Bar", typeof(RectTransform), typeof(Image), typeof(HorizontalLayoutGroup));
        bar.transform.SetParent(canvas.transform, false);
        RectTransform rect = bar.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.03f, 0.02f); rect.anchorMax = new Vector2(0.97f, 0.09f);
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        bar.GetComponent<Image>().color = new Color(0.035f, 0.08f, 0.14f, 0.94f);
        HorizontalLayoutGroup layout = bar.GetComponent<HorizontalLayoutGroup>();
        layout.padding = new RectOffset(10, 10, 8, 8); layout.spacing = 8; layout.childControlWidth = true; layout.childForceExpandWidth = true;

        int current = singleScene != null ? singleScene.CurrentModule : ModuleIndex(SceneManager.GetActiveScene().name);
        if (singleScene != null)
        {
            AddButton(bar.transform, "Home", navigator.OpenMenu);
            AddButton(bar.transform, "Modules", navigator.OpenModuleSelection);
        }
        else AddButton(bar.transform, "Working", () => navigator.OpenModule(0));
        if (current >= 0)
        {
            previousModule = AddButton(bar.transform, "Previous", GoPreviousModule);
            nextModule = AddButton(bar.transform, "Next", GoNextModule);
            previousModule.interactable = current > 0; nextModule.interactable = current < 4;
        }
        if (singleScene != null)
        {
            AddButton(bar.transform, "Pre-Test", navigator.OpenPreTest);
            AddButton(bar.transform, "Post-Test", navigator.OpenPostTest);
        }

        int moduleIndex = singleScene != null ? singleScene.CurrentModule : current;
        if (moduleIndex >= 0) BuildModuleTabs(canvas.transform, moduleIndex);
        if (moduleIndex >= 0) BuildLessonGuide(canvas.transform, moduleIndex);
    }

    private void BuildModuleTabs(Transform canvas, int currentModule)
    {
        GameObject rowObject = new GameObject("Module Tabs", typeof(RectTransform), typeof(HorizontalLayoutGroup));
        rowObject.transform.SetParent(canvas, false);
        RectTransform rect = rowObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.03f, 0.155f); rect.anchorMax = new Vector2(0.97f, 0.205f); rect.offsetMin = rect.offsetMax = Vector2.zero;
        HorizontalLayoutGroup layout = rowObject.GetComponent<HorizontalLayoutGroup>();
        layout.spacing = 6; layout.childControlWidth = true; layout.childForceExpandWidth = true;
        string[] labels = { "Working", "Staging", "Commit", "Branch", "Merge" };
        moduleTabs = new Button[GitLearningContent.ModuleCount];
        for (int i = 0; i < moduleTabs.Length; i++)
        {
            int index = i;
            moduleTabs[i] = AddButton(rowObject.transform, labels[i], () =>
            {
                if (singleScene != null) singleScene.SwitchToModule(index);
                else navigator.OpenModule(index);
            });
        }
        OnModuleChanged(currentModule);
    }

    private void GoPreviousModule()
    {
        if (singleScene != null) singleScene.PreviousModule();
        else navigator.OpenModule(ModuleIndex(SceneManager.GetActiveScene().name) - 1);
    }

    private void GoNextModule()
    {
        if (singleScene != null) singleScene.NextModule();
        else navigator.OpenModule(ModuleIndex(SceneManager.GetActiveScene().name) + 1);
    }

    private void OnModuleChanged(int index)
    {
        if (previousModule != null) previousModule.interactable = index > 0;
        if (nextModule != null) nextModule.interactable = index < GitLearningContent.ModuleCount - 1;
        if (moduleTabs != null)
        {
            for (int i = 0; i < moduleTabs.Length; i++)
                if (moduleTabs[i] != null) moduleTabs[i].image.color = i == index ? new Color(0.12f, 0.68f, 0.46f) : new Color(0.12f, 0.42f, 0.76f);
        }
        if (guide != null) guide.SetModule(index);
    }

    private void BuildLessonGuide(Transform canvas, int moduleIndex)
    {
        guide = gameObject.AddComponent<GitModuleLearningGuide>();
        guide.moduleIndex = moduleIndex;
        guide.narrationSource = gameObject.AddComponent<AudioSource>();
        GameObject panel = new GameObject("Lesson Guide", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup));
        panel.transform.SetParent(canvas, false);
        RectTransform panelRect = panel.GetComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0.06f, 0.73f); panelRect.anchorMax = new Vector2(0.94f, 0.97f);
        panelRect.offsetMin = panelRect.offsetMax = Vector2.zero;
        panel.GetComponent<Image>().color = new Color(0.035f, 0.08f, 0.14f, 0.92f);
        VerticalLayoutGroup vertical = panel.GetComponent<VerticalLayoutGroup>();
        vertical.padding = new RectOffset(18, 18, 10, 10); vertical.spacing = 4; vertical.childControlHeight = true; vertical.childForceExpandHeight = false;
        guide.moduleTitle = AddGuideText(panel.transform, 26, FontStyles.Bold);
        guide.stepText = AddGuideText(panel.transform, 19, FontStyles.Bold);
        guide.explanationText = AddGuideText(panel.transform, 17, FontStyles.Normal);
        guide.commandText = AddGuideText(panel.transform, 18, FontStyles.Bold);
        GameObject progressObject = new GameObject("Lesson Progress", typeof(RectTransform), typeof(Slider));
        progressObject.transform.SetParent(panel.transform, false);
        guide.progress = progressObject.GetComponent<Slider>(); guide.progress.minValue = 0; guide.progress.maxValue = 1; guide.progress.interactable = false;
        GameObject controls = new GameObject("Lesson Controls", typeof(RectTransform), typeof(HorizontalLayoutGroup));
        controls.transform.SetParent(panel.transform, false);
        HorizontalLayoutGroup row = controls.GetComponent<HorizontalLayoutGroup>(); row.spacing = 8; row.childForceExpandWidth = true;
        guide.previousButton = AddButton(controls.transform, "Previous step", guide.PreviousStep);
        guide.nextButton = AddButton(controls.transform, "Next step", guide.NextStep);
        guide.resetButton = AddButton(controls.transform, "Reset lesson", guide.ResetLesson);
        guide.replayNarrationButton = AddButton(controls.transform, "Replay narration", guide.ReplayNarration);
    }

    private static TMP_Text AddGuideText(Transform parent, float size, FontStyles style)
    {
        GameObject textObject = new GameObject("Lesson Text", typeof(RectTransform), typeof(TextMeshProUGUI));
        textObject.transform.SetParent(parent, false);
        TextMeshProUGUI text = textObject.GetComponent<TextMeshProUGUI>(); text.fontSize = size; text.fontStyle = style; text.color = Color.white; text.textWrappingMode = TextWrappingModes.Normal;
        return text;
    }

    private static Button AddButton(Transform parent, string label, UnityEngine.Events.UnityAction action)
    {
        GameObject buttonObject = new GameObject(label, typeof(RectTransform), typeof(Image), typeof(Button));
        buttonObject.transform.SetParent(parent, false);
        buttonObject.GetComponent<Image>().color = new Color(0.12f, 0.42f, 0.76f, 1f);
        Button button = buttonObject.GetComponent<Button>(); button.onClick.AddListener(action);
        GameObject textObject = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
        textObject.transform.SetParent(buttonObject.transform, false);
        RectTransform textRect = textObject.GetComponent<RectTransform>(); textRect.anchorMin = Vector2.zero; textRect.anchorMax = Vector2.one; textRect.offsetMin = Vector2.zero; textRect.offsetMax = Vector2.zero;
        TextMeshProUGUI text = textObject.GetComponent<TextMeshProUGUI>(); text.text = label; text.fontSize = 22; text.alignment = TextAlignmentOptions.Center; text.color = Color.white;
        return button;
    }

    private static int ModuleIndex(string sceneName)
    {
        for (int i = 0; i < 5; i++) if (GitARSceneNavigator.ModuleSceneName(i) == sceneName) return i;
        return -1;
    }
}

public static class GitARStartup
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void AttachModuleNavigation()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
        OnSceneLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name.StartsWith("Module") && UnityEngine.Object.FindFirstObjectByType<GitARModuleNavigation>() == null)
        {
            GameObject support = new GameObject("Git AR Module Support");
            support.AddComponent<GitARModuleNavigation>();
            support.AddComponent<GitARExperienceSupport>();
        }
    }
}
