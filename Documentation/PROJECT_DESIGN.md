# Topic 10 project design

## Learning goal

For undergraduate learners, explain how Git records local changes and how developers collaborate through branches and shared repositories. Learners should be able to choose basic commands and describe what happens during staging, commit, branch, merge, conflict resolution and remote review.

## Lesson sequence

| Module | Measurable outcome | Model / interaction |
|---|---|---|
| Working tree and staging | Identify changed files, stage selected work and inspect the staged diff. | File and staging tray; tap parts and place the model. |
| Commits and history | Create an explanatory commit and interpret parent-linked history. | Commit nodes and history links; tap a node. |
| Branches | Create and switch a branch and explain independent development. | Main and feature rails; place, drag, rotate and scale. |
| Merge and conflicts | Identify a content conflict, resolve it, stage the result and explain a merge commit. | Incoming rails, merge point and conflict marker. |
| Remotes and pull requests | Distinguish fetch from push and explain pull-request review. | Local/remote repositories and a pull-request card. |

Each module contains four steps with an objective, explanation, Git command, on-screen subtitle text, a highlighted command line and a 3D interaction cue. The final step in each module includes an unscored model challenge. The assessment bank contains 25 multiple-choice questions and the app stores pre/post scores locally.

## AR and interaction design

The single `ARLearning` scene has the AR session, camera, XROrigin, plane detection and raycasting. Nine low-poly prefabs are generated into `Assets/Resources/GitARModels/`; lesson assemblies are generated procedurally so a model is visible in preview mode even without AR tracking. Learners tap planes to place objects, tap model parts for labels, drag on detected planes to reposition, and use a two-finger gesture to scale or rotate. Compact translucent panels leave a camera viewport visible.

## Content and asset provenance

The lesson bank is a Unity ScriptableObject. The generated concept meshes use Unity primitive geometry and project-authored colors; no external model pack or audio recording is used. The app currently includes English on-screen explanations and subtitles; recorded voice-over and Sinhala/Tamil translation remain future work. When extending the content, cite external assets, tutorials, AI assistance and tools in the final academic report, as required by the assignment.

## Evaluation and delivery plan

The assignment's targets are at least 30 FPS, app size at or below 150 MB (200 MB maximum), no crash during a 30-minute session, and SUS of at least 68. These are unmeasured targets. Use `TESTING.md` to capture actual device/build details and `USER_FEEDBACK_QUESTIONNAIRE.md` to gather anonymous feedback from at least eight consenting undergraduates. Report real score changes and usability observations; do not invent results.

| Weeks | Work and review point |
|---|---|
| 1–2 | Confirm scope, learning objectives, learner needs and Git topic sources. |
| 3–4 | Design one-scene navigation, module structure, quiz and accessibility details. |
| 5–7 | Build and review the nine low-poly Git concept prefabs and AR placement flow. |
| 8–10 | Implement lesson content, interaction cues, assessments and local score storage. |
| 11–12 | Integrate the app, profile Android devices and fix observed issues. |
| 13 | Run the consent-based undergraduate usability study and SUS survey. |
| 14 | Analyze actual results; complete learner guide and final report. |
| 15 | Prepare the source/APK, demo recording, time log and final submission package. |

The current workspace contains the source, generated-scene menu, content schema, guides and evaluation plan. APK, demo video, time log, device profile results and participant study results must be produced from actual runs before submission.
