using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEditor.XR.ARCore;
using UnityEditor.XR.Management;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.Management;

/// <summary>One-time editor setup for app pages, shared AR plane visuals, and Android build scenes.</summary>
public static class GitARProjectBuilder
{
    private static readonly string[] AppScenes = { "SplashScreen", "MainMenu", "ModuleSelection", "PreQuiz", "PostQuiz", "Results", "Settings", "About" };

    [MenuItem("Git AR Learning/Build App Pages and Android Setup")]
    public static void BuildProject()
    {
        EnsureFolder("Assets/Resources");
        EnsureFolder("Assets/Resources/GitARModels");
        EnsureFolder("Assets/Scenes/App");
        CreatePlanePrefab();
        CreateEducationalModels();
        CreateSplash();
        CreateMainMenu();
        CreateModuleSelection();
        CreateQuizScene("PreQuiz");
        CreateQuizScene("PostQuiz");
        CreateResults();
        CreateSettings();
        CreateAbout();
        CreateCombinedLearningScene();
        SetupPlayerSettings();
        SetupBuildScenes();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Git AR Learning pages created. Open Assets/Scenes/App/ARLearning.unity to review the combined five-module AR scene.");
    }

    private static void CreateMainMenu()
    {
        var ui = CreateBaseScene("MainMenu", "GIT AR LEARNING", "Explore Git concepts through interactive augmented reality");
        AddPageButton(ui.content, "Start Learning", 0, GitARPageAction.StartLearning);
        AddPageButton(ui.content, "Select Modules", 1, GitARPageAction.ModuleSelection);
        AddPageButton(ui.content, "Pre-Test", 2, GitARPageAction.PreTest);
        AddPageButton(ui.content, "Post-Test", 3, GitARPageAction.PostTest);
        AddPageButton(ui.content, "Settings", 4, GitARPageAction.Settings);
        AddPageButton(ui.content, "About", 5, GitARPageAction.About);
        AddPageButton(ui.content, "Exit", 6, GitARPageAction.Exit);
        SaveScene("MainMenu");
    }

    private static void CreateSplash()
    {
        var ui = CreateBaseScene("SplashScreen", "GIT AR LEARNING", "Git version control · learned in augmented reality");
        AddText(ui.content, "Splash Tagline", "Working Directory   ·   Staging   ·   Commits   ·   Branches   ·   Merging", new Vector2(0.07f, 0.4f), new Vector2(0.93f, 0.5f), 24, TextAlignmentOptions.Center);
        ui.root.AddComponent<GitARSplashController>();
        SaveScene("SplashScreen");
    }

    private static void CreateModuleSelection()
    {
        var ui = CreateBaseScene("ModuleSelection", "CHOOSE A MODULE", "Move between modules at any time");
        for (int i = 0; i < GitLearningContent.ModuleCount; i++) AddPageButton(ui.content, (i + 1) + ".  " + GitLearningContent.ModuleNames[i], i, (GitARPageAction)((int)GitARPageAction.Module0 + i));
        AddPageButton(ui.content, "Home", 6, GitARPageAction.Home);
        SaveScene("ModuleSelection");
    }

    private static void CreateQuizScene(string sceneName)
    {
        var ui = CreateBaseScene(sceneName, sceneName == "PreQuiz" ? "PRE-TEST" : "POST-TEST", "25 questions · 5 for each learning module");
        TMP_Text progress = AddText(ui.content, "Quiz Progress", "Question 1 of 25", new Vector2(0.08f, 0.69f), new Vector2(0.92f, 0.74f), 22, TextAlignmentOptions.Center);
        TMP_Text question = AddText(ui.content, "Quiz Question", "", new Vector2(0.08f, 0.48f), new Vector2(0.92f, 0.68f), 28, TextAlignmentOptions.Center);
        TMP_Text feedback = AddText(ui.content, "Quiz Feedback", "Choose the best answer.", new Vector2(0.08f, 0.405f), new Vector2(0.92f, 0.46f), 20, TextAlignmentOptions.Center);
        Button[] answers = new Button[4]; TMP_Text[] answerLabels = new TMP_Text[4];
        for (int i = 0; i < 4; i++)
        {
            answers[i] = AddButton(ui.content, "Answer " + (i + 1), 1000 - i * 165, null, false);
            answerLabels[i] = answers[i].GetComponentInChildren<TMP_Text>();
            float bottom = 0.11f + i * 0.072f;
            RectTransform rect = answers[i].GetComponent<RectTransform>(); rect.anchorMin = new Vector2(0.1f, bottom); rect.anchorMax = new Vector2(0.9f, bottom + 0.065f); rect.offsetMin = rect.offsetMax = Vector2.zero;
        }
        Button next = AddButton(ui.content, "Next Question", 280, "Next question", false);
        RectTransform nextRect = next.GetComponent<RectTransform>(); nextRect.anchorMin = new Vector2(0.57f, 0.055f); nextRect.anchorMax = new Vector2(0.92f, 0.11f); nextRect.offsetMin = nextRect.offsetMax = Vector2.zero;
        AddPageButton(ui.content, "Menu", 70, GitARPageAction.Home, new Vector2(0.08f, 0.055f), new Vector2(0.35f, 0.11f));
        GitQuizSceneController controller = ui.root.AddComponent<GitQuizSceneController>();
        controller.titleText = ui.title; controller.progressText = progress; controller.questionText = question; controller.feedbackText = feedback;
        controller.answerButtons = answers; controller.answerLabels = answerLabels; controller.nextButton = next; controller.nextButtonLabel = next.GetComponentInChildren<TMP_Text>();
        SaveScene(sceneName);
    }

    private static void CreateResults()
    {
        var ui = CreateBaseScene("Results", "YOUR RESULTS", "Your scores are stored on this device");
        AddText(ui.content, "Result Summary", "", new Vector2(0.08f, 0.27f), new Vector2(0.92f, 0.72f), 24, TextAlignmentOptions.Center);
        AddPageButton(ui.content, "Retake Test", 1, GitARPageAction.RetryQuiz, new Vector2(0.08f, 0.15f), new Vector2(0.48f, 0.22f));
        AddPageButton(ui.content, "Home", 0, GitARPageAction.Home, new Vector2(0.52f, 0.15f), new Vector2(0.92f, 0.22f));
        SaveScene("Results");
    }

    private static void CreateSettings()
    {
        var ui = CreateBaseScene("Settings", "SETTINGS", "Adjust spoken narration volume");
        AddText(ui.content, "Audio Volume Label", "Narration volume", new Vector2(0.1f, 0.5f), new Vector2(0.9f, 0.58f), 25, TextAlignmentOptions.Center);
        CreateVolumeSlider(ui.content);
        AddText(ui.content, "Narration Note", "English narration clips are not included yet. Subtitles and replay controls are ready; add recorded clips to each module guide when available.", new Vector2(0.1f, 0.28f), new Vector2(0.9f, 0.45f), 20, TextAlignmentOptions.Center);
        AddPageButton(ui.content, "Home", 0, GitARPageAction.Home, new Vector2(0.25f, 0.12f), new Vector2(0.75f, 0.2f));
        SaveScene("Settings");
    }

    private static void CreateAbout()
    {
        var ui = CreateBaseScene("About", "ABOUT GIT AR LEARNING", "A beginner-friendly guide to Git version control");
        AddText(ui.content, "About Details", "Learn how files move from your working directory into the staging area and commits. Explore branches, practice merging, and check your understanding with pre-test and post-test quizzes.\n\nBuilt with Unity 6, AR Foundation, ARCore, and TextMesh Pro.\n\nPlace the app on a supported, ARCore-capable Android phone and allow camera access when prompted.", new Vector2(0.1f, 0.28f), new Vector2(0.9f, 0.68f), 23, TextAlignmentOptions.Center);
        AddPageButton(ui.content, "Home", 0, GitARPageAction.Home, new Vector2(0.25f, 0.12f), new Vector2(0.75f, 0.2f));
        SaveScene("About");
    }

    private class BaseUI { public GameObject root; public Transform content; public TMP_Text title; }

    private static BaseUI CreateBaseScene(string sceneName, string title, string subtitle)
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        GameObject canvasObject = new GameObject("App Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasObject.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution = new Vector2(1080, 1920); scaler.matchWidthOrHeight = 0.5f;
        GameObject background = new GameObject("Background", typeof(RectTransform), typeof(Image)); background.transform.SetParent(canvas.transform, false);
        RectTransform bg = background.GetComponent<RectTransform>(); bg.anchorMin = Vector2.zero; bg.anchorMax = Vector2.one; bg.offsetMin = bg.offsetMax = Vector2.zero;
        background.GetComponent<Image>().color = new Color(0.035f, 0.07f, 0.12f);
        GameObject content = new GameObject("Page Content", typeof(RectTransform)); content.transform.SetParent(canvas.transform, false);
        RectTransform contentRect = content.GetComponent<RectTransform>(); contentRect.anchorMin = Vector2.zero; contentRect.anchorMax = Vector2.one; contentRect.offsetMin = contentRect.offsetMax = Vector2.zero;
        TMP_Text heading = AddText(content.transform, "Page Title", title, new Vector2(0.05f, 0.8f), new Vector2(0.95f, 0.92f), 46, TextAlignmentOptions.Center);
        AddText(content.transform, "Page Subtitle", subtitle, new Vector2(0.08f, 0.74f), new Vector2(0.92f, 0.8f), 21, TextAlignmentOptions.Center);
        new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        GameObject controller = new GameObject("App Page Controller");
        controller.AddComponent<GitARAppPageController>();
        return new BaseUI { root = controller, content = content.transform, title = heading };
    }

    private static TMP_Text AddText(Transform parent, string name, string value, Vector2 min, Vector2 max, float size, TextAlignmentOptions alignment)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI)); go.transform.SetParent(parent, false);
        RectTransform rect = go.GetComponent<RectTransform>(); rect.anchorMin = min; rect.anchorMax = max; rect.offsetMin = rect.offsetMax = Vector2.zero;
        TextMeshProUGUI text = go.GetComponent<TextMeshProUGUI>(); text.text = value; text.fontSize = size; text.color = Color.white; text.alignment = alignment; text.textWrappingMode = TextWrappingModes.Normal;
        if (TMP_Settings.defaultFontAsset != null) text.font = TMP_Settings.defaultFontAsset;
        return text;
    }

    private static Button AddButton(Transform parent, string name, float y, string label, bool withAction = true)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button)); go.transform.SetParent(parent, false);
        RectTransform rect = go.GetComponent<RectTransform>(); rect.anchorMin = new Vector2(0.2f, 0.52f); rect.anchorMax = new Vector2(0.8f, 0.58f); rect.anchoredPosition = Vector2.zero; rect.offsetMin = rect.offsetMax = Vector2.zero;
        go.GetComponent<Image>().color = new Color(0.10f, 0.38f, 0.69f);
        TMP_Text text = AddText(go.transform, "Label", label ?? name, Vector2.zero, Vector2.one, 22, TextAlignmentOptions.Center);
        if (withAction) go.AddComponent<GitARPageButton>();
        return go.GetComponent<Button>();
    }

    private static void AddPageButton(Transform parent, string label, float y, GitARPageAction action, Vector2? min = null, Vector2? max = null)
    {
        Button button = AddButton(parent, label, y, label);
        GitARPageButton behavior = button.gameObject.GetComponent<GitARPageButton>(); behavior.action = action;
        if (min.HasValue && max.HasValue)
        {
            RectTransform rect = button.GetComponent<RectTransform>(); rect.anchorMin = min.Value; rect.anchorMax = max.Value; rect.anchoredPosition = Vector2.zero; rect.offsetMin = rect.offsetMax = Vector2.zero;
        }
        else
        {
            float top = 0.68f - y * 0.084f;
            RectTransform rect = button.GetComponent<RectTransform>(); rect.anchorMin = new Vector2(0.18f, top - 0.065f); rect.anchorMax = new Vector2(0.82f, top); rect.anchoredPosition = Vector2.zero; rect.offsetMin = rect.offsetMax = Vector2.zero;
        }
    }

    private static void CreateVolumeSlider(Transform parent)
    {
        GameObject go = new GameObject("Volume Slider", typeof(RectTransform), typeof(Slider)); go.transform.SetParent(parent, false);
        RectTransform rect = go.GetComponent<RectTransform>(); rect.anchorMin = new Vector2(0.18f, 0.42f); rect.anchorMax = new Vector2(0.82f, 0.48f); rect.offsetMin = rect.offsetMax = Vector2.zero;
        GameObject bg = new GameObject("Background", typeof(RectTransform), typeof(Image)); bg.transform.SetParent(go.transform, false);
        RectTransform bgRect = bg.GetComponent<RectTransform>(); bgRect.anchorMin = new Vector2(0, 0.35f); bgRect.anchorMax = new Vector2(1, 0.65f); bgRect.offsetMin = bgRect.offsetMax = Vector2.zero;
        bg.GetComponent<Image>().color = new Color(0.25f, 0.32f, 0.42f);
        GameObject fillArea = new GameObject("Fill Area", typeof(RectTransform)); fillArea.transform.SetParent(go.transform, false);
        RectTransform fillAreaRect = fillArea.GetComponent<RectTransform>(); fillAreaRect.anchorMin = new Vector2(0, 0.35f); fillAreaRect.anchorMax = new Vector2(1, 0.65f); fillAreaRect.offsetMin = fillAreaRect.offsetMax = Vector2.zero;
        GameObject fill = new GameObject("Fill", typeof(RectTransform), typeof(Image)); fill.transform.SetParent(fillArea.transform, false);
        RectTransform fillRect = fill.GetComponent<RectTransform>(); fillRect.anchorMin = Vector2.zero; fillRect.anchorMax = Vector2.one; fillRect.offsetMin = fillRect.offsetMax = Vector2.zero;
        fill.GetComponent<Image>().color = new Color(0.16f, 0.62f, 0.95f);
        GameObject handleArea = new GameObject("Handle Slide Area", typeof(RectTransform)); handleArea.transform.SetParent(go.transform, false);
        RectTransform handleAreaRect = handleArea.GetComponent<RectTransform>(); handleAreaRect.anchorMin = Vector2.zero; handleAreaRect.anchorMax = Vector2.one; handleAreaRect.offsetMin = new Vector2(10, 0); handleAreaRect.offsetMax = new Vector2(-10, 0);
        GameObject handle = new GameObject("Handle", typeof(RectTransform), typeof(Image)); handle.transform.SetParent(handleArea.transform, false);
        RectTransform handleRect = handle.GetComponent<RectTransform>(); handleRect.sizeDelta = new Vector2(34, 34); handle.GetComponent<Image>().color = Color.white;
        Slider slider = go.GetComponent<Slider>(); slider.fillRect = fillRect; slider.handleRect = handleRect; slider.targetGraphic = handle.GetComponent<Image>(); slider.direction = Slider.Direction.LeftToRight; slider.value = 1f;
    }

    private static void CreatePlanePrefab()
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Unlit/Color");
        Material material = AssetDatabase.LoadAssetAtPath<Material>("Assets/Resources/ARPlaneTint.mat");
        if (material == null) { material = new Material(shader); material.name = "AR Plane Tint"; AssetDatabase.CreateAsset(material, "Assets/Resources/ARPlaneTint.mat"); }
        material.color = new Color(0.08f, 0.55f, 0.95f, 0.18f);
        if (shader != null && shader.name.StartsWith("Universal Render Pipeline"))
        {
            material.SetFloat("_Surface", 1f);
            material.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
            material.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            material.SetFloat("_ZWrite", 0f);
            material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            material.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
        }
        GameObject plane = new GameObject("AR Plane Visual", typeof(MeshFilter), typeof(MeshRenderer), typeof(ARPlane), typeof(ARPlaneMeshVisualizer));
        plane.GetComponent<MeshRenderer>().sharedMaterial = material;
        PrefabUtility.SaveAsPrefabAsset(plane, "Assets/Resources/ARPlaneVisualizer.prefab");
        Object.DestroyImmediate(plane);
    }

    private static void CreateEducationalModels()
    {
        Material blue = ModelMaterial("Git AR Blue", new Color(0.12f, 0.48f, 0.86f));
        Material cyan = ModelMaterial("Git AR Cyan", new Color(0.08f, 0.77f, 0.86f));
        Material green = ModelMaterial("Git AR Green", new Color(0.18f, 0.68f, 0.43f));
        Material orange = ModelMaterial("Git AR Orange", new Color(1f, 0.53f, 0.17f));
        Material red = ModelMaterial("Git AR Conflict Red", new Color(0.88f, 0.20f, 0.24f));
        Material dark = ModelMaterial("Git AR Dark", new Color(0.12f, 0.20f, 0.30f));

        GameObject working = NewModel("WorkingDirectoryModel", "Files you create and edit before staging them.");
        Part(working, PrimitiveType.Cube, "Directory Board", new Vector3(0, 0, 0), new Vector3(0.9f, 0.12f, 0.65f), dark);
        Part(working, PrimitiveType.Cube, "Notes File", new Vector3(-0.23f, 0.18f, 0), new Vector3(0.24f, 0.26f, 0.34f), blue);
        Part(working, PrimitiveType.Cube, "Code File", new Vector3(0.12f, 0.18f, 0.08f), new Vector3(0.24f, 0.26f, 0.34f), cyan);
        Part(working, PrimitiveType.Cube, "New File", new Vector3(0.36f, 0.18f, -0.16f), new Vector3(0.18f, 0.26f, 0.26f), orange);
        SaveModel(working);

        GameObject file = NewModel("FileModel", "A project file is edited in the working directory and can be staged for a commit.");
        Part(file, PrimitiveType.Cube, "File Sheet", Vector3.zero, new Vector3(0.36f, 0.5f, 0.06f), blue);
        Part(file, PrimitiveType.Cube, "File Fold", new Vector3(0.11f, 0.2f, 0.04f), new Vector3(0.11f, 0.1f, 0.03f), cyan);
        for (int i = 0; i < 3; i++) Part(file, PrimitiveType.Cube, "File Line " + i, new Vector3(-0.03f, 0.11f - i * 0.1f, 0.04f), new Vector3(0.2f, 0.018f, 0.012f), dark);
        SaveModel(file);

        GameObject staging = NewModel("StagingAreaModel", "A preparation area where selected changes wait for the next commit.");
        Part(staging, PrimitiveType.Cube, "Staging Base", Vector3.zero, new Vector3(0.85f, 0.09f, 0.58f), green);
        Part(staging, PrimitiveType.Cylinder, "Stage Ring", new Vector3(0, 0.13f, 0), new Vector3(0.45f, 0.035f, 0.45f), cyan);
        Part(staging, PrimitiveType.Cube, "Staged File", new Vector3(0, 0.24f, 0), new Vector3(0.22f, 0.2f, 0.06f), blue);
        SaveModel(staging);

        GameObject commit = NewModel("CommitNodeModel", "A commit saves a snapshot of the staged changes in the repository history.");
        Part(commit, PrimitiveType.Cylinder, "Commit Pedestal", new Vector3(0, 0.03f, 0), new Vector3(0.34f, 0.06f, 0.34f), dark);
        Part(commit, PrimitiveType.Sphere, "Commit Node", new Vector3(0, 0.25f, 0), Vector3.one * 0.32f, blue);
        Part(commit, PrimitiveType.Cube, "Commit Parent Link", new Vector3(0, -0.14f, 0), new Vector3(0.045f, 0.22f, 0.045f), cyan);
        SaveModel(commit);

        GameObject branch = NewModel("BranchingRailModel", "Branches create separate lines of development that can later be merged.");
        Part(branch, PrimitiveType.Cube, "Branch Base", new Vector3(0, -0.06f, 0), new Vector3(0.9f, 0.08f, 0.58f), dark);
        Part(branch, PrimitiveType.Cube, "Main Rail", new Vector3(0, 0.06f, 0.05f), new Vector3(0.8f, 0.035f, 0.045f), blue);
        Part(branch, PrimitiveType.Cube, "Feature Rail A", new Vector3(-0.12f, 0.1f, -0.08f), new Vector3(0.55f, 0.035f, 0.045f), orange).transform.localRotation = Quaternion.Euler(0, 0, -18);
        Part(branch, PrimitiveType.Cube, "Feature Rail B", new Vector3(0.2f, 0.1f, -0.23f), new Vector3(0.38f, 0.035f, 0.045f), orange);
        Part(branch, PrimitiveType.Sphere, "Branch Commit", new Vector3(0.36f, 0.2f, -0.23f), Vector3.one * 0.15f, orange);
        SaveModel(branch);

        GameObject merge = NewModel("MergePointModel", "A merge integrates changes from a source branch into the currently checked out branch.");
        Part(merge, PrimitiveType.Cube, "Merge Main Rail", new Vector3(0, 0.02f, 0.16f), new Vector3(0.82f, 0.04f, 0.05f), blue);
        Part(merge, PrimitiveType.Cube, "Merge Feature Rail", new Vector3(0, 0.02f, -0.15f), new Vector3(0.82f, 0.04f, 0.05f), orange);
        Part(merge, PrimitiveType.Cube, "Merge Connector", new Vector3(0, 0.07f, 0), new Vector3(0.32f, 0.04f, 0.32f), cyan);
        Part(merge, PrimitiveType.Sphere, "Merge Commit", new Vector3(0.36f, 0.19f, 0), Vector3.one * 0.2f, green);
        SaveModel(merge);

        GameObject remote = NewModel("RemoteRepositoryModel", "A remote repository is another copy of a Git repository, often hosted for collaboration.");
        for (int i = 0; i < 3; i++) Part(remote, PrimitiveType.Cylinder, "Remote Repository Layer " + i, new Vector3(0, i * 0.16f, 0), new Vector3(0.48f, 0.07f, 0.48f), i == 1 ? cyan : blue);
        Part(remote, PrimitiveType.Sphere, "Remote Connection", new Vector3(0.34f, 0.4f, 0), Vector3.one * 0.16f, green);
        SaveModel(remote);

        GameObject conflict = NewModel("MergeConflictMarkerModel", "A conflict marks overlapping edits that need a person to choose the correct result.");
        Part(conflict, PrimitiveType.Cube, "Conflict Base", new Vector3(0, -0.08f, 0), new Vector3(0.72f, 0.1f, 0.5f), dark);
        Part(conflict, PrimitiveType.Cube, "Conflict Left", new Vector3(-0.15f, 0.12f, 0), new Vector3(0.25f, 0.3f, 0.09f), orange);
        Part(conflict, PrimitiveType.Cube, "Conflict Right", new Vector3(0.15f, 0.12f, 0), new Vector3(0.25f, 0.3f, 0.09f), red);
        Part(conflict, PrimitiveType.Cube, "Conflict Cross 1", new Vector3(0, 0.14f, 0.08f), new Vector3(0.42f, 0.055f, 0.08f), red).transform.localRotation = Quaternion.Euler(0, 0, 35);
        Part(conflict, PrimitiveType.Cube, "Conflict Cross 2", new Vector3(0, 0.14f, 0.08f), new Vector3(0.42f, 0.055f, 0.08f), red).transform.localRotation = Quaternion.Euler(0, 0, -35);
        SaveModel(conflict);
        AssetDatabase.SaveAssets();
    }

    private static Material ModelMaterial(string name, Color color)
    {
        string path = "Assets/Resources/" + name.Replace(' ', '_') + ".mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            material = new Material(shader); material.name = name; AssetDatabase.CreateAsset(material, path);
        }
        material.color = color;
        return material;
    }

    private static GameObject NewModel(string name, string information)
    {
        GameObject root = new GameObject(name); GitObjectInfo info = root.AddComponent<GitObjectInfo>(); info.information = information;
        return root;
    }

    private static GameObject Part(GameObject root, PrimitiveType type, string name, Vector3 position, Vector3 scale, Material material)
    {
        GameObject part = GameObject.CreatePrimitive(type); part.name = name; part.transform.SetParent(root.transform, false); part.transform.localPosition = position; part.transform.localScale = scale; part.GetComponent<Renderer>().sharedMaterial = material;
        return part;
    }

    private static void SaveModel(GameObject model)
    {
        PrefabUtility.SaveAsPrefabAsset(model, "Assets/Resources/GitARModels/" + model.name + ".prefab");
        Object.DestroyImmediate(model);
    }

    private static void SetupModuleScenes()
    {
        string[] paths = { "Assets/Scenes/Module1_WorkingDirectory.unity", "Assets/Scenes/Module2_StagingArea.unity", "Assets/Scenes/Module3_GitCommit.unity", "Assets/Scenes/Module4_GitBranching.unity", "Assets/Scenes/Module5_GitMerging.unity" };
        foreach (string path in paths)
        {
            Scene scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
            GitARModuleNavigation navigation = Object.FindFirstObjectByType<GitARModuleNavigation>();
            GameObject root = navigation != null ? navigation.gameObject : new GameObject("Git AR Runtime Support");
            if (root.GetComponent<GitARModuleNavigation>() == null) root.AddComponent<GitARModuleNavigation>();
            if (Object.FindFirstObjectByType<GitARExperienceSupport>() == null) root.AddComponent<GitARExperienceSupport>();
            if (Object.FindFirstObjectByType<EventSystem>() == null) new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
        }
    }

    private static void CreateCombinedLearningScene()
    {
        string[] modulePaths =
        {
            "Assets/Scenes/Module1_WorkingDirectory.unity",
            "Assets/Scenes/Module2_StagingArea.unity",
            "Assets/Scenes/Module3_GitCommit.unity",
            "Assets/Scenes/Module4_GitBranching.unity",
            "Assets/Scenes/Module5_GitMerging.unity"
        };
        Scene combined = EditorSceneManager.OpenScene(modulePaths[0], OpenSceneMode.Single);
        GameObject[] firstModuleObjects = combined.GetRootGameObjects();
        GameObject runtimeRoot = new GameObject("Git AR Runtime");
        GameObject modulesGroup = new GameObject("Five Git Learning Modules");
        modulesGroup.transform.SetParent(runtimeRoot.transform, false);
        GameObject[] roots = new GameObject[GitLearningContent.ModuleCount];
        roots[0] = GroupModuleRoots(firstModuleObjects, 0, modulesGroup.transform, true, runtimeRoot, modulesGroup);

        for (int i = 1; i < modulePaths.Length; i++)
        {
            Scene source = EditorSceneManager.OpenScene(modulePaths[i], OpenSceneMode.Additive);
            GameObject[] sourceObjects = source.GetRootGameObjects();
            EditorSceneManager.SetActiveScene(combined);
            EditorSceneManager.MergeScenes(source, combined);
            roots[i] = GroupModuleRoots(sourceObjects, i, modulesGroup.transform, false, runtimeRoot, modulesGroup);
        }

        EditorSceneManager.SetActiveScene(combined);
        GitARSingleSceneController controller = runtimeRoot.AddComponent<GitARSingleSceneController>();
        controller.moduleRoots = roots;
        controller.initialModule = 0;
        runtimeRoot.AddComponent<GitARModuleNavigation>();
        runtimeRoot.AddComponent<GitARExperienceSupport>();
        if (Object.FindFirstObjectByType<EventSystem>() == null)
        {
            GameObject events = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        }
        EditorSceneManager.MarkSceneDirty(combined);
        EditorSceneManager.SaveScene(combined, "Assets/Scenes/App/ARLearning.unity");
    }

    private static GameObject GroupModuleRoots(GameObject[] sourceObjects, int moduleIndex, Transform modulesParent, bool preserveSharedInfrastructure, GameObject runtimeRoot, GameObject modulesGroup)
    {
        string[] labels = { "1 Working Directory", "2 Staging Area", "3 Git Commit", "4 Git Branching", "5 Git Merging" };
        GameObject moduleRoot = new GameObject(labels[moduleIndex]);
        moduleRoot.transform.SetParent(modulesParent, false);
        moduleRoot.SetActive(moduleIndex == 0);
        foreach (GameObject root in sourceObjects)
        {
            if (root == moduleRoot || root == modulesGroup || root == runtimeRoot) continue;
            if (IsSharedInfrastructure(root.name))
            {
                if (!preserveSharedInfrastructure) Object.DestroyImmediate(root);
                continue;
            }
            root.transform.SetParent(moduleRoot.transform, true);
        }
        return moduleRoot;
    }

    private static bool IsSharedInfrastructure(string objectName)
    {
        return objectName == "AR Session" || objectName == "AR Session Origin" || objectName == "XR Origin" ||
               objectName == "Main Camera" || objectName == "EventSystem" || objectName == "Directional Light";
    }

    private static void SetupPlayerSettings()
    {
        PlayerSettings.productName = "Git AR Learning";
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "edu.gitar.learning");
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
        ARCoreSettings arCore = AssetDatabase.LoadAssetAtPath<ARCoreSettings>("Assets/XR/Settings/AR Core Settings.asset");
        if (arCore != null) { arCore.requirement = ARCoreSettings.Requirement.Required; EditorUtility.SetDirty(arCore); }
        XRGeneralSettings xrSettings = XRGeneralSettingsPerBuildTarget.XRGeneralSettingsForBuildTarget(BuildTargetGroup.Android);
        if (xrSettings != null && xrSettings.AssignedSettings != null)
        {
            xrSettings.InitManagerOnStart = true;
            xrSettings.AssignedSettings.automaticLoading = true;
            xrSettings.AssignedSettings.automaticRunning = true;
            EditorUtility.SetDirty(xrSettings);
            EditorUtility.SetDirty(xrSettings.AssignedSettings);
        }
    }

    private static void SetupBuildScenes()
    {
        List<EditorBuildSettingsScene> scenes = new List<EditorBuildSettingsScene>();
        scenes.Add(new EditorBuildSettingsScene("Assets/Scenes/App/SplashScreen.unity", true));
        scenes.Add(new EditorBuildSettingsScene("Assets/Scenes/App/MainMenu.unity", true));
        scenes.Add(new EditorBuildSettingsScene("Assets/Scenes/App/ModuleSelection.unity", true));
        scenes.Add(new EditorBuildSettingsScene("Assets/Scenes/App/ARLearning.unity", true));
        scenes.Add(new EditorBuildSettingsScene("Assets/Scenes/App/PreQuiz.unity", true));
        scenes.Add(new EditorBuildSettingsScene("Assets/Scenes/App/PostQuiz.unity", true));
        scenes.Add(new EditorBuildSettingsScene("Assets/Scenes/App/Results.unity", true));
        scenes.Add(new EditorBuildSettingsScene("Assets/Scenes/App/Settings.unity", true));
        scenes.Add(new EditorBuildSettingsScene("Assets/Scenes/App/About.unity", true));
        EditorBuildSettings.scenes = scenes.ToArray();
    }

    private static void SaveScene(string sceneName)
    {
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), "Assets/Scenes/App/" + sceneName + ".unity");
    }

    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = System.IO.Path.GetDirectoryName(path).Replace('\\', '/'); string name = System.IO.Path.GetFileName(path);
        if (!AssetDatabase.IsValidFolder(parent)) EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, name);
    }
}
