# Yes / No for OptiKey Pro Classic + Tobii Eye Tracker 5

This layout is for the gaming **Tobii Eye Tracker 5**, on Windows, with **OptiKey Pro Classic 3.2.5**. No source build or additional plugin is needed.

## What the layout does

- Shows two large answer targets, with an inactive gap between them.
- After a dwell selection, speaks the answer and shows it full-screen (SÌ or NO) as an inactive display.
- Returns to the SÌ / NO page automatically after 3 seconds (`<Wait>3000</Wait>` in `YesNo.xml`). The answer is spoken once and is not repeated while gaze stays on the display.
- The answer pages have no buttons, so nothing can be selected during the 3 seconds.
- Includes a small **Menu** target at the bottom right of the SÌ / NO page. A caregiver can open settings with **Alt+M**.

This is a communication layout, not a question/answer logger. It does not interpret silence, looking away, or tracking loss as NO. A caregiver should verify which question each answer refers to.

## 1. Keep the files together

Keep these three files in the same permanent folder:

```text
YesNo.xml        <- start with this file
YesNo-Yes.xml
YesNo-No.xml
```

The prepared repository location is:

```text
C:\Users\cabra\Github\KIRO\OptiKey\custom-keyboards\YesNoClassic\YesNo.xml
```

You can instead use the extracted download folder anywhere you prefer. Do not select files inside the ZIP or move just one XML file: navigation uses relative file paths.

## 2. Install the correct OptiKey version

On the [official OptiKey version page](https://optikey.org/help/versions), select **Download Optikey Pro Classic (v3.2.5)**. Install and launch **Pro Classic**.

The supplied source checkout was on a v4 development revision when inspected. Building that checkout as-is does not produce Classic with built-in ET5 support. The layout does not require changing its branch or building it. The files were checked against the checkout's **v3.2.5 tag**.

If the pointing-device list has no **Tobii Eye Tracker 5**, check the installed OptiKey version first. Do not choose PCEye 5; that is a different product.

## 3. Test the board with a mouse first

Do this before asking her to use it, so layout or sound issues do not complicate the first trial.

1. With OptiKey active, press **Alt+M** to open its Management Console. Alternatively, right-click the OptiKey window and open the Management Console.
2. Under **Pointing & Selecting**, choose **Mouse position** as the pointing source and **Fixations (dwell)** for key selection. Save/apply changes and restart if requested.
3. Under **Visuals**, set **Startup keyboard** to **Dynamic keyboard file**. Use **Find** beside the file location to select **YesNo.xml** from the folder above. Keep window opacity at 100% for legibility. Save/apply, then restart OptiKey.
4. Hover the mouse over YES, without clicking, for about 1.2 seconds. It should speak YES and show the answer page. Leave the pointer there: it should not repeat, and after about 3 seconds the SÌ / NO page returns.
5. Then test NO in the same way.
6. If speech is silent, check the selected voice and speech volume in OptiKey's **Sounds** settings and Windows audio output. Change the sound settings deliberately; the layout does not change system volume.

If you prefer opening the board from OptiKey's keyboard menu, **Visuals > Folder containing dynamic keyboards** can point at this folder. That changes which other custom boards the chooser shows, so selecting the startup file alone is the simpler setup.

## 4. Set up and calibrate the Tobii

1. Connect the tracker to the Windows PC and install the official **Tobii Experience** software/driver using [Tobii's setup instructions](https://help.tobii.com/hc/en-us/articles/360009325857-Installation-or-setup-issues-for-Tobii-Eye-Tracker-5).
2. Mount it centrally below the display and perform Tobii's display setup. Start with one display to avoid selecting the wrong screen.
3. Position the display and tracker so they can see her eyes in her comfortable, supported communication position. Use Tobii Experience's positioning feedback.
4. Create/calibrate **her** user profile. Calibrate in the position in which she will use the board. A profile calibrated to someone else's eyes is not a substitute.
5. Check the calibration feedback for both large target areas. If detection or calibration is difficult, resolve that before trying to make dwell times faster.

Use **Tobii Experience**, not Windows' built-in Eye Control. The old ET5 Windows Eye Control beta was [discontinued by Tobii](https://help.tobii.com/hc/en-us/articles/360017126618-Windows-Eye-Control-beta-has-been-discontinued).

## 5. Switch OptiKey to her gaze

1. Open **Alt+M > Pointing & Selecting**.
2. Change the pointing source from **Mouse position** to **Tobii Eye Tracker 5**.
3. Leave key selection on **Fixations (dwell)**. She does not need to press a key, move her head, or deliberately blink to select.
4. Enable **Resuming an incomplete key fixation requires a new lock on**. The layout also sets a short expiry for incomplete dwell after a detected move to another area.
5. Save/apply and restart if requested. Confirm that her gaze, rather than your mouse, now drives the selection indicator.

The main board opens at startup. Say one question at a time and allow time for her to look between targets or rest in the gap. The page returns on its own after each answer, so the caregiver can read the result and ask the next question.

## 6. First-use checks and breaks

- Verify SÌ and NO, including the automatic return, in a short session. Include a few clear questions with known answers and opportunities to make no selection. Do not treat this as a clinical assessment.
- Check that resting in the centre gap does not select anything, and that gaze held on an answer page does not repeat the answer.
- Check partial dwell, looking away, and loss/recovery of tracking before relying on selections.
- For a break, a caregiver can open the Management Console or close OptiKey. With this startup setting, reopening starts at YesNo.xml. Physical mouse clicks are not a guaranteed way to operate the board while its input is set to the eye tracker; temporarily select Mouse position if needed.

**Tracking-loss limitation:** Classic 3.2.5's key-fixation source explicitly filters stale tracking samples without resetting current fixation progress. XML alone cannot guarantee that tracker loss cancels a partially completed selection. The short expiry in this board applies when a move to a different area is detected. If tracking is lost, pause the exchange and restart the trial; treat any unexpected selection on recovery as unconfirmed. This layout does not modify the eye-tracking engine.

If targeting is difficult, revisit mounting, calibration, target placement and dwell time with an AAC specialist. Do not infer inability to communicate from a failed setup. Keep her established backup communication method available.

## Adjusting speed and language

The layout has **per-key timing overrides**, so changing OptiKey's global dwell time alone does not change these keys. Close OptiKey, edit the XML in a text editor, save, and reopen:

| Target | LockOnTime | CompletionTimes | Approximate total |
|---|---:|---:|---:|
| YES / NO in YesNo.xml | 200 ms | 1000 ms | 1.2 seconds |
| Time the answer stays on screen | <Wait>3000</Wait> in YesNo.xml (both answer keys) | | 3 seconds |
| Menu in YesNo.xml | 300 ms | 1800 ms | 2.1 seconds |

For example, change both answer keys' `CompletionTimes="1000"` to `CompletionTimes="1500"` to make selection slower. These are starting settings, not a prescribed dwell time. Adjust according to her comfort and observed errors. `LockDownAttemptTimeout="100"` is the incomplete-dwell expiry after a detected move away; it is not the dwell duration.

YES/NO labels and speech use OptiKey's built-in localized resources and yes/no speech actions. Choose an appropriate OptiKey language and installed speech voice. The other short labels in these XML files are English and can be edited. The layout does not type answer text into other applications or invoke external programs.

## Troubleshooting

| Symptom | Check |
|---|---|
| ET5 is absent from the source list | Use Pro **Classic 3.2.5**, not the v4 checkout/build. |
| No gaze in OptiKey | Confirm the tracker works in Tobii Experience, the correct profile is active, and the source is **Tobii Eye Tracker 5**. |
| Keyboard fails to load or cannot show the answer | Keep all three XML files together; point startup at **YesNo.xml**. |
| Mouse testing works but gaze does not | Check Tobii calibration and input source before changing layout code. |
| Answer appears but no speech | Check OptiKey Sounds/voice/volume and Windows output device. |
| Selections are too easy or tiring | Adjust both answer timings; check mounting and usable eye movement range. |
| Need to return to the ordinary keyboard | Use the small Menu target, or change Startup keyboard in Alt+M > Visuals. |

## Validation and sources

All three files passed XML deserialization using the **unmodified v3.2.5 XML model classes** (with a logging stub), plus checks for unsupported fields, valid action names, existing navigation targets, colours, grid bounds and overlapping keys. Both answer flows were checked for matching labels/speech, and an inactive result display. The automatic return (`Wait` then `ChangeKeyboard`) was checked in the v3.2.5 source but not run. These checks ran in a .NET 8 harness; they are **not a full Classic runtime test or a hardware test**. Finish the mouse and ET5 checks above on the actual PC.

- [Official Classic downloads and hardware/version distinction](https://optikey.org/help/versions)
- [OptiKey custom keyboard documentation](https://github.com/OptiKey/OptiKey/wiki/Creating-and-Using-Dynamic-Keyboards)
- [Classic v3.2.5 source](https://github.com/OptiKey/OptiKey/tree/v3.2.5)
- [Classic yes/no speech and navigation handlers](https://github.com/OptiKey/OptiKey/blob/v3.2.5/src/JuliusSweetland.OptiKey.Core/UI/ViewModels/MainViewModel.ServiceEventHandlers.cs)
- [Classic fixation processing and tracking-loss behaviour](https://github.com/OptiKey/OptiKey/blob/v3.2.5/src/JuliusSweetland.OptiKey.Core/Observables/TriggerSources/KeyFixationSource.cs)
