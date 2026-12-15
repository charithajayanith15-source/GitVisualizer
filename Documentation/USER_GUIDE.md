# Learner and teacher guide

## Start the app

The app needs an ARCore-compatible Android phone for camera tracking. In the Unity Editor it opens in preview mode, where lesson models are shown in front of the camera.

1. Scan a well-lit flat surface. Detected planes appear with a cyan boundary outline; tap the point where you want the model placed.
2. Pick a module from the menu. The app covers Git's working tree and staging area, commits, branches, merges and conflicts, and remotes and pull requests.
3. Read each step and its Git command, then use **NEXT** to continue. **BACK** returns one step; **MODULES** returns to the list.
4. Select a model part to show its name and the current lesson cue.
5. On the final step of each module, follow the **TRY** prompt and tap the requested model part. Use the **CHALLENGE** control to check your progress.
6. Complete the pre-quiz before studying and the post-quiz after all five modules. Each assessment has 25 questions; the app saves scores locally on the device.

## Model gestures

- Tap a detected surface to place or move the active model.
- Drag on another detected part of the surface to reposition it.
- Pinch with two fingers to scale the model.
- Move two fingers sideways to rotate it.

Each module's 3D objects animate while the lesson is open, with motion matched to the Git idea shown (for example, commit nodes pulse and the pull-request card rises and turns).

If tracking does not start, check camera permission, use brighter light, point the camera toward a textured flat surface, and move the phone slowly. A model is shown in preview mode when AR tracking is unavailable.

## Teacher use

Introduce the pre-quiz as a baseline. Present the five modules in order, invite students to read the Git command and inspect the associated model, and discuss why they would run that command in a real repository. Finish with the post-quiz and compare scores as a learning check. The project stores quiz scores locally using Unity PlayerPrefs; it does not upload learner data.

For a class evaluation, use the anonymous process in `TESTING.md`: explain the session, collect consent, let participants stop, and report observed data only. The current build uses on-screen English text and subtitles; recorded narration is not included.
