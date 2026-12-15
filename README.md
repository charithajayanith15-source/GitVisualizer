# Git AR Learning

Git AR Learning is a Unity Android learning app for Git beginners. It uses AR Foundation and the Google ARCore XR Plugin to explain the working directory, staging, commits, branches, and merges with step-by-step lessons and 3D models.

## Project status

The repository already contains the five original module scenes and AR packages. This conversion adds shared lesson content, pre/post quiz logic, app page controllers, AR support, a scene and prefab generator, and documentation. The generated app scenes and model prefabs are created when the editor setup command is run (instructions below). Recorded narration and phone performance measurements are not included or claimed.

## Open and prepare the project

1. In Unity Hub, open this folder with **Unity 6000.3.26f1**.
2. Wait for package import and script compilation to finish. Resolve any Console errors before proceeding.
3. In the Unity Editor menu, choose **Git AR Learning → Build App Pages and Android Setup**.
4. Wait for the confirmation message in the Console. This creates the app pages and eight mobile-friendly concept prefabs, combines all five lessons into `Assets/Scenes/App/ARLearning.unity`, sets the Android app ID and ARCore startup, and adds the app scenes to Build Settings.

The setup menu item is in `Assets/Editor/GitARProjectBuilder.cs`. It is safe to run again after importing the project; it rewrites the generated app pages and prefabs.

## Project structure

```text
Assets/
  Editor/                 Editor setup command and app scene generator
  Resources/GitARModels/  Eight generated educational prefabs
  Scenes/                 Five original lesson scenes retained as source content
  Scenes/App/             One combined ARLearning scene plus splash, menu, selection, quiz, results, settings, about
  Scripts/                Existing module scripts and shared learning systems
  XR/                     ARCore, AR Foundation, XR loader settings
  MobileARTemplateAssets/ Existing mobile AR interaction assets
Packages/                 AR Foundation, ARCore, TextMesh Pro, XR Interaction Toolkit
ProjectSettings/          Android player settings and Build Settings
Documentation/            Testing checklist, study plan, and learner questionnaire
```

## Main scripts

| Script | Purpose |
| --- | --- |
| `GitLearningContent.cs` | Shared explanations, commands, and distinct pre/post question sets for all five modules |
| `GitModuleLearningGuide.cs` | Previous, next, reset, step number, progress, explanation, command, and narration replay placeholder |
| `GitQuizSceneController.cs` | 25-question pre-test and post-test, feedback, automatic advance, retry path, and local score storage |
| `GitARSceneNavigator.cs` | Navigation between app pages and modules; adds the lesson guide and navigation bar |
| `GitARSingleSceneController.cs` | Activates one of the five lesson hierarchies inside the combined ARLearning scene |
| `GitARExperienceSupport.cs` | Horizontal plane detection, plane visualization, center reticle, touch placement, reposition, tap labels, pinch scaling, two-finger rotation, tracking status, and placement reset |
| `GitARAppPageController.cs` | App page actions, volume settings, and results summary |
| `GitARProjectBuilder.cs` | One-time editor setup that generates the app pages, eight distinct prefabs, and scene list |
| Existing `Module2StagingController.cs` … `Module5MergeController.cs` | Original module-specific demonstrations and animations |

Scores are stored locally using Unity `PlayerPrefs`. Pre-test and post-test questions cover the same five learning objectives with different wording. The score record remains on the device until the app data is cleared.

## Build an Android APK

1. Complete **Open and prepare the project** above.
2. Open **File → Build Profiles**, select Android, and switch the active platform if Unity requests it.
3. In **Project Settings → XR Plug-in Management → Android**, confirm **ARCore** is enabled. Android XR automatic loading is enabled in the project settings.
4. Confirm the package ID is `edu.gitar.learning`, then choose **Build** or **Build And Run**. Use a debug APK for classroom testing. Configure a release keystore in Player Settings before publishing.
5. Keep the first APK on the same computer and note its file size. Unity's generated APK is not included in this repository.

## Install and try on an Android phone

Use a supported Android device with Google Play Services for AR installed. Enable USB debugging, connect the phone, then either use Unity's **Build And Run** or install an APK with:

```powershell
adb install -r .\Builds\GitARLearning.apk
```

Allow camera access. Slowly move the phone across a textured horizontal surface until the plane visualization and center placement marker appear, then tap to place the lesson model. Tap a model part for its label, tap another detected point to reposition it, pinch with two fingers to scale, and twist two fingers to rotate. **Reset placement** removes the placed model so it can be placed again.

## Narration

No recorded narration clips are bundled. The lesson guide displays English explanations as on-screen subtitles and includes a replay button. To add voice audio, record one short English clip per lesson step, import the clips as `AudioClip` assets, assign them to the `narrationClips` list on the `GitModuleLearningGuide` component in each module scene, and assign an `AudioSource`. The Settings slider stores volume locally.

## Performance and test status

No Android phone build, student study, APK size measurement, or on-device FPS measurement has been completed in this workspace. Do not report the 30 FPS or 150 MB targets as achieved until they are measured on the intended test devices. See [Documentation/TESTING.md](Documentation/TESTING.md) for the device checklist and measurement procedure, and [Documentation/USER_FEEDBACK_QUESTIONNAIRE.md](Documentation/USER_FEEDBACK_QUESTIONNAIRE.md) for the learner form.

## Git workflow suggestions

Use focused branches such as `feature/module-guides`, `feature/ar-placement`, and `feature/quizzes`. Commit Unity scene and prefab changes together with their `.meta` files. Do not commit `Library`, `Temp`, build output, or generated APKs; the root `.gitignore` already excludes these. Merge feature branches into `main` after reviewing scene and script changes in Unity.
