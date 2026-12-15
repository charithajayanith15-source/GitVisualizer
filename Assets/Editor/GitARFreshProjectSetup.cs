#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.ARFoundation;
using Unity.XR.CoreUtils;

/// <summary>Creates a clean, single-scene starting point for the five Git learning modules.</summary>
public static class GitARFreshProjectSetup
{
    private const string ScenePath = "Assets/Scenes/ARLearning.unity";
    [MenuItem("Git AR Learning/Create Fresh Single-Scene App")]
    public static void CreateFreshProject()
    {
        EnsureFolder("Assets/Scenes");
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var sessionObject = new GameObject("AR Session");
        sessionObject.AddComponent<ARSession>();
        var originObject = new GameObject("XR Origin");
        var origin = originObject.AddComponent<XROrigin>();
        origin.RequestedTrackingOriginMode = UnityEngine.XR.TrackingOriginModeFlags.Device;
        var cameraObject = new GameObject("AR Camera", typeof(Camera), typeof(AudioListener), typeof(ARCameraManager), typeof(ARCameraBackground));
        cameraObject.tag = "MainCamera";
        var poseDriver = Type.GetType("UnityEngine.InputSystem.XR.TrackedPoseDriver, Unity.InputSystem");
        if (poseDriver != null) cameraObject.AddComponent(poseDriver);
        cameraObject.transform.SetParent(originObject.transform, false);
        cameraObject.transform.localPosition = Vector3.zero;
        origin.Camera = cameraObject.GetComponent<Camera>();
        var planeManager = originObject.AddComponent<ARPlaneManager>();
        planeManager.requestedDetectionMode = UnityEngine.XR.ARSubsystems.PlaneDetectionMode.Horizontal | UnityEngine.XR.ARSubsystems.PlaneDetectionMode.Vertical;
        originObject.AddComponent<ARRaycastManager>();
        new GameObject("Git AR Learning App", typeof(GitARLearningApp));
        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        PlayerSettings.productName = "Git AR Learning";
        PlayerSettings.applicationIdentifier = "edu.gitar.learning";
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
        PlayerSettings.activeInputHandler = ActiveInputHandler.InputManager;
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "edu.gitar.learning");
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
        GitARLearningApp.CreateDefaultContentAsset();
        Selection.activeObject = AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath);
        AssetDatabase.SaveAssets();
        Debug.Log("Git AR Learning ready. One ARLearning scene contains all five Git modules, working menu/quiz controls and procedural 3D previews. Open Assets/Scenes/ARLearning.unity.");
    }
    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = Path.GetDirectoryName(path).Replace('\\', '/');
        string name = Path.GetFileName(path);
        if (!AssetDatabase.IsValidFolder(parent)) EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, name);
    }
}
#endif
