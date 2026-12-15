# Git AR Learning

A Unity Android AR learning app for Topic 10, **Version Control with Git**. The five learning modules run inside one `ARLearning` scene: Working Tree & Staging, Commits & History, Branches, Merge & Conflicts, and Remotes & Pull Requests.

## Create the fresh app scene

1. Open this folder with Unity `6000.3.26f1` in Unity Hub and allow packages and assets to import.
2. In Unity, run **Git AR Learning → Create Fresh Single-Scene App**.
3. Open `Assets/Scenes/ARLearning.unity` and press Play. The generated scene includes an AR session, camera, horizontal/vertical plane detection, touch placement raycasts, app controls and the Git lesson controller.
4. Select one of the five modules. In Editor preview, the concept model appears in front of the camera. On a supported Android phone, scan a surface and tap it to place the model.

The menu command is repeatable and rebuilds the one-scene app shell and ScriptableObject lesson bank. Existing scenes, scripts, models, templates, APKs, and generated backups from the prior app were removed. Unity project settings, XR configuration, packages, URP configuration, and TextMesh Pro resources were kept so the project remains openable without re-downloading packages.

## Learning design

- Five objective-led modules, each with four steps, command examples, on-screen subtitles, and a matching procedural 3D Git concept model.
- 25 multiple-choice questions for each pre-lesson and post-lesson assessment; scores are saved locally with `PlayerPrefs`.
- Buttons bind their actions in code. Module switching stays in the same scene.
- Android plane placement uses AR Foundation. Detected surfaces get a cyan boundary outline, leaving the model and camera view unobstructed. A tap places the model on the selected plane and lifts its lowest point just above the surface. If AR tracking is unavailable (for example, in Editor preview), a visible camera-relative model is shown.
- Each lesson model has a matching motion cue: staged changes float, commit nodes pulse, branch rails breathe, merge/conflict parts move, and the pull-request card rises and turns.
- The setup command generates nine lightweight, original Git concept prefabs (working file, staging area, commit, commit history, branch rails, merge point, conflict marker, local repository, and remote repository/pull request).
- Narration recordings are not included; lesson text provides the subtitles and read-along content.

## Android build

After generating the scene, use **Git AR Learning → Build Debug Android APK** to create a development APK in `Builds/GitARLearning-debug.apk`, or build `Assets/Scenes/ARLearning.unity` from Android Build Profiles. The setup menu sets the app ID to `edu.gitar.learning`, portrait orientation, Android API 26 minimum, and both Unity input backends so AR pose tracking and touch controls are available. Confirm ARCore is enabled in **Project Settings → XR Plug-in Management → Android** and install on an ARCore-compatible device.

No APK, phone performance measurements, or learner study findings are included. Run the checklists in `Documentation/TESTING.md`, then record real device measurements and at least eight consenting undergraduate participants' anonymous results before claiming the PDF's performance and learning targets.

## Project structure

```text
Assets/Editor/GitARFreshProjectSetup.cs       One-click fresh scene generator
Assets/Scripts/GitARLearningApp.cs            UI, lessons, assessment, AR placement and models
Assets/Scripts/GitARLessonContent.cs          ScriptableObject content schema
Assets/Scenes/ARLearning.unity                Generated single scene (create from the menu)
Assets/Resources/GitARLessonContent.asset     Generated five-module and quiz content (create from the menu)
Assets/Resources/GitARModels/                 Generated low-poly Git concept prefabs
Documentation/                                User guide, study and validation plans
Packages/                                     Unity, AR Foundation, ARCore and URP dependencies
ProjectSettings/                              Android, XR and project configuration
```
