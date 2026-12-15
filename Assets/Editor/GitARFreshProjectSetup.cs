#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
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
        origin.RequestedTrackingOriginMode = XROrigin.TrackingOriginMode.Device;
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
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "edu.gitar.learning");
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
        GitARLearningApp.CreateDefaultContentAsset();
        CreateModelPrefabs();
        Selection.activeObject = AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath);
        AssetDatabase.SaveAssets();
        Debug.Log("Git AR Learning ready. One ARLearning scene contains all five Git modules, working menu/quiz controls and procedural 3D previews. Open Assets/Scenes/ARLearning.unity.");
    }
    [MenuItem("Git AR Learning/Build Debug Android APK")]
    public static void BuildDebugAndroidApk()
    {
        const string scene="Assets/Scenes/ARLearning.unity";
        string output=Path.GetFullPath("Builds/GitARLearning-debug.apk");Directory.CreateDirectory(Path.GetDirectoryName(output));
        var options=new BuildPlayerOptions{scenes=new[]{scene},locationPathName=output,target=BuildTarget.Android,options=BuildOptions.Development};
        var report=BuildPipeline.BuildPlayer(options);
        if(report.summary.result!=BuildResult.Succeeded)throw new System.Exception("Android APK build failed: "+report.summary.result+" ("+report.summary.totalErrors+" errors)");
        Debug.Log("Debug APK created: "+output+" ("+report.summary.totalSize+" bytes). Install on an ARCore-supported phone to verify camera permission and tracking.");
    }
    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = Path.GetDirectoryName(path).Replace('\\', '/');
        string name = Path.GetFileName(path);
        if (!AssetDatabase.IsValidFolder(parent)) EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, name);
    }
    private static void CreateModelPrefabs()
    {
        const string folder="Assets/Resources/GitARModels";EnsureFolder(folder);
        var blue=ModelMaterial(folder,"GitAR_Blue",new Color(.12f,.68f,.92f));var green=ModelMaterial(folder,"GitAR_Green",new Color(.27f,.82f,.58f));var orange=ModelMaterial(folder,"GitAR_Orange",new Color(1f,.53f,.19f));var red=ModelMaterial(folder,"GitAR_Conflict",new Color(.96f,.22f,.3f));
        SaveModel(folder,"WorkingFile",new[]{Part(PrimitiveType.Cube,"File",Vector3.zero,new Vector3(.75f,.9f,.12f),blue),Part(PrimitiveType.Cube,"File tab",new Vector3(-.18f,.5f,0),new Vector3(.36f,.1f,.12f),blue)});
        SaveModel(folder,"StagingArea",new[]{Part(PrimitiveType.Cube,"Staging tray",Vector3.zero,new Vector3(1.5f,.12f,.8f),green),Part(PrimitiveType.Cube,"Staged change A",new Vector3(-.38f,.17f,0),Vector3.one*.2f,orange),Part(PrimitiveType.Cube,"Staged change B",new Vector3(0,.17f,0),Vector3.one*.2f,orange),Part(PrimitiveType.Cube,"Staged change C",new Vector3(.38f,.17f,0),Vector3.one*.2f,orange)});
        SaveModel(folder,"CommitNode",new[]{Part(PrimitiveType.Sphere,"Commit snapshot",Vector3.zero,Vector3.one*.46f,blue),Part(PrimitiveType.Cube,"Parent link",new Vector3(-.42f,0,0),new Vector3(.48f,.07f,.07f),orange)});
        SaveModel(folder,"CommitHistory",new[]{Part(PrimitiveType.Sphere,"Commit 1",new Vector3(-.45f,0,0),Vector3.one*.3f,blue),Part(PrimitiveType.Sphere,"Commit 2",Vector3.zero,Vector3.one*.3f,green),Part(PrimitiveType.Sphere,"Commit 3",new Vector3(.45f,0,0),Vector3.one*.3f,blue),Part(PrimitiveType.Cube,"History edge A",new Vector3(-.23f,0,0),new Vector3(.23f,.06f,.06f),orange),Part(PrimitiveType.Cube,"History edge B",new Vector3(.23f,0,0),new Vector3(.23f,.06f,.06f),orange)});
        SaveModel(folder,"BranchRails",new[]{Part(PrimitiveType.Cube,"Main rail",Vector3.zero,new Vector3(1.5f,.08f,.08f),blue),Part(PrimitiveType.Cube,"Feature rail",new Vector3(0,.32f,0),new Vector3(1.2f,.08f,.08f),green),Part(PrimitiveType.Sphere,"Branch tip",new Vector3(.62f,.32f,0),Vector3.one*.2f,orange)});
        SaveModel(folder,"MergePoint",new[]{Part(PrimitiveType.Sphere,"Merge commit",Vector3.zero,Vector3.one*.38f,green),Part(PrimitiveType.Cube,"Incoming rail A",new Vector3(-.32f,.28f,0),new Vector3(.55f,.07f,.07f),blue),Part(PrimitiveType.Cube,"Incoming rail B",new Vector3(.32f,.28f,0),new Vector3(.55f,.07f,.07f),orange)});
        SaveModel(folder,"ConflictMarker",new[]{Part(PrimitiveType.Cube,"Conflict block",Vector3.zero,new Vector3(1.15f,.23f,.18f),red),Part(PrimitiveType.Cube,"Local side",new Vector3(-.3f,.23f,.2f),new Vector3(.45f,.08f,.08f),blue),Part(PrimitiveType.Cube,"Incoming side",new Vector3(.3f,.23f,-.2f),new Vector3(.45f,.08f,.08f),orange)});
        SaveModel(folder,"LocalRepository",new[]{Part(PrimitiveType.Cube,"Local repository",Vector3.zero,new Vector3(.82f,.62f,.48f),blue),Part(PrimitiveType.Sphere,"Local commit",new Vector3(0,.4f,0),Vector3.one*.22f,green)});
        SaveModel(folder,"RemoteRepository",new[]{Part(PrimitiveType.Cube,"Remote repository",Vector3.zero,new Vector3(.82f,.62f,.48f),green),Part(PrimitiveType.Cube,"Pull request card",new Vector3(0,.48f,0),new Vector3(.94f,.18f,.1f),orange)});
        AssetDatabase.SaveAssets();AssetDatabase.Refresh();
    }
    private static Material ModelMaterial(string folder,string name,Color color)
    {
        string path=folder+"/"+name+".mat";var material=AssetDatabase.LoadAssetAtPath<Material>(path);if(!material){var shader=Shader.Find("Universal Render Pipeline/Lit")??Shader.Find("Standard");material=new Material(shader){name=name,color=color};AssetDatabase.CreateAsset(material,path);}else material.color=color;return material;
    }
    private static GameObject Part(PrimitiveType type,string name,Vector3 position,Vector3 scale,Material material)
    {
        var part=GameObject.CreatePrimitive(type);part.name=name;part.transform.localPosition=position;part.transform.localScale=scale;part.GetComponent<Renderer>().sharedMaterial=material;return part;
    }
    private static void SaveModel(string folder,string name,GameObject[] parts)
    {
        string path=folder+"/"+name+".prefab";var root=new GameObject(name);foreach(var part in parts){part.transform.SetParent(root.transform,false);}PrefabUtility.SaveAsPrefabAsset(root,path);UnityEngine.Object.DestroyImmediate(root);
    }
}
#endif
