# Testing checklist and undergraduate study plan

## Status

This is a planned checklist. No Android device measurements or undergraduate feedback have been collected yet. Record actual device models, Android versions, build identifiers, observed issues, and results when testing is performed.

## Developer smoke checklist

### Project and navigation

- [ ] Open with Unity 6000.3.26f1 and wait for a clean Console.
- [ ] Run **Git AR Learning → Build App Pages and Android Setup**.
- [ ] Confirm SplashScreen continues to MainMenu.
- [ ] Open each of the five modules from the selection page and use its five module tabs plus Previous/Next controls; confirm the active scene stays `ARLearning` while switching.
- [ ] Open Pre-Test, finish all 25 questions, confirm feedback and automatic advance, then confirm the total and per-module scores on Results.
- [ ] Repeat with Post-Test and confirm its question wording differs and the score is saved separately.
- [ ] Retry each test and verify that the results are replaced with the latest attempt.
- [ ] Change Settings volume, leave the page, return, and confirm it persists.
- [ ] Confirm About, Home, and Exit controls work (Exit only in a standalone build).

### Android AR

- [ ] Build a development APK for an ARCore-supported phone and record APK size.
- [ ] Install and launch; confirm the first camera permission prompt appears.
- [ ] Deny permission and confirm the app explains how to grant it; grant permission in Android settings and reopen.
- [ ] Scan a well-lit horizontal surface. Confirm detected plane visualization and placement reticle appear.
- [ ] Place the lesson object, tap model parts, reposition it, rotate and scale it with two fingers, and reset placement.
- [ ] Cover the camera or move quickly to cause tracking loss; confirm status guidance appears and tracking recovers after scanning again.
- [ ] Confirm navigation and lesson controls remain usable on a phone-sized screen and do not block AR placement gestures.
- [ ] Check each module displays its own concept model and commands.

### Performance and package size

Run a development build on the lowest-spec supported target phone and at least one typical student phone. In Unity Profiler, connect to the Android player and record median and 95th-percentile frame time over a two-minute scan/place interaction. Convert frame time to FPS as `1000 / milliseconds`. Record minimum/average/maximum observed FPS, device thermal state, resolution, and whether profiling was attached. Record final APK/AAB size from the actual build output. Repeat without the profiler if profiling materially changes performance. Report findings without rounding an unachieved target into a pass.

## Eight-undergraduate usability study plan

### Participants and setup

- Recruit at least eight undergraduate volunteers who are new to Git or have used Git only a little.
- Use ARCore-capable Android phones. Record each model and Android version; provide a shared test phone if a participant does not have a compatible phone.
- Explain the study, collect consent, and allow participants to stop at any time. Do not record names or other identifiers in the results sheet.
- Give each participant the same short task sheet and do not teach the answers during the test.

### Session tasks (about 20–25 minutes)

1. Complete the pre-test.
2. Open each module and follow the steps, using placement and at least one object interaction.
3. Complete the post-test.
4. Fill in the questionnaire and describe any confusing step or technical problem.

### Measures and analysis

- Record anonymous participant code, pre-test score out of 25, post-test score out of 25, completion time, module completion, and technical issues.
- Calculate each participant's score change (`post − pre`) and report the group median and range. Include the number of participants and missing sessions.
- Summarize questionnaire ratings and comments by theme. Do not claim statistical significance from this small exploratory group.
- Separate AR tracking or device compatibility problems from difficulties understanding Git.
- Keep only anonymous aggregated study notes in the project. Do not invent participant data or results.

## Build feedback record

| Build/device | Android version | APK/AAB size | Median FPS | 95th percentile FPS | Tracking issues | Notes |
| --- | --- | ---: | ---: | ---: | --- | --- |
| Not measured | — | — | — | — | — | No on-device test run yet |
