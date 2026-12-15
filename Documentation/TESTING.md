# Validation and user study plan

No device performance measurements or participant results have been collected. Use this checklist to record real outcomes; do not mark an item complete until it has been observed.

## Unity editor and app flow

- [ ] Open with Unity `6000.3.26f1`; allow packages to import and address Console compile errors.
- [ ] Run **Git AR Learning → Create Fresh Single-Scene App**.
- [ ] Confirm Build Settings contains only `Assets/Scenes/ARLearning.unity`.
- [ ] Press Play and confirm the top viewport renders the scene and the menu buttons can be tapped/clicked.
- [ ] Open all five modules and confirm module changes happen without leaving `ARLearning`.
- [ ] For each module, use Back and Next through four steps; check the command and model match the text.
- [ ] Confirm each model is visible in Editor preview and in the scene viewport on a phone.
- [ ] Complete the pre-quiz and post-quiz, check 25 questions in each, and confirm each score persists separately after restarting the app.
- [ ] Try model selection, plane placement, one-finger repositioning, two-finger scaling, and rotation.
- [ ] Verify the final APK on target phones. Record any narration, accessibility, or UI issues.

## Android AR checks

- [ ] Switch Build Profiles to Android; verify ARCore is enabled in XR Plug-in Management.
- [ ] Build and install on an ARCore-supported device. Record device model, Android version, Unity version, build ID and APK size.
- [ ] Confirm camera permission is requested and AR tracking starts after permission is granted.
- [ ] Scan a well-lit flat surface, place a model, and move the device to check tracking stability.
- [ ] Test tracking loss and recovery by briefly covering the camera and scanning again.
- [ ] Check all menu buttons and lesson controls on a phone-sized screen; ensure controls are large enough and AR view remains visible.

## Performance targets from the assignment

Profile a lower-spec supported phone and a representative student phone. Record median and 95th-percentile frame time during a two-minute scan and placement session; calculate FPS as `1000 / milliseconds`. Record thermal state, resolution, profiler attachment, launch time, scene transition time and APK/AAB size. The assignment targets stable 30 FPS or higher, app size of 150 MB or less (200 MB maximum), and no crash in a 30-minute session. These are targets, not current results.

## Undergraduate usability study

- Recruit at least eight undergraduate volunteers who are new to Git or have limited experience.
- Explain the activity, obtain consent, let anyone stop at any time, and avoid collecting names or other direct identifiers.
- Use the same tasks for each participant: pre-quiz, five modules, post-quiz and the SUS questionnaire.
- Store only anonymous participant codes, pre/post scores, completion time, module completion, device details and observed technical issues.
- Report number of participants, missing sessions, score changes, SUS score, and themes from comments. Do not claim statistical significance from this small exploratory group.
- Keep actual results separate from targets. Do not invent observations or participant data.

## Session record template

| Code | Phone / Android | Pre / 25 | Post / 25 | Change | SUS / 100 | Time | Issues |
|---|---|---:|---:|---:|---:|---|---|
| | | | | | | | |
