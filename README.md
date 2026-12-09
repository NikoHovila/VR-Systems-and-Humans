# StoryBookVR

StoryBookVR is a complete, narrated Snow White adventure for Android phones and Google Cardboard viewers. Choose English or Finnish, meet Snow White in the castle courtyard, and follow the story through the forests, the dwarfs’ cottage, the mine, and the chambers beneath the castle. Some places change when the story brings you back. Cardboard sign characters move as they speak, and an apple-shaped pointer shows what you can interact with.

![The illustrated opening book with Finnish selected](Docs/StoryBookStart.png)

## How to play

1. **Open the book.** Follow the two ruler calibration screens. In the opening book, look at **English** or **Suomi** until the gold line fills, then select **Start the game** or **Aloita peli** the same way. The book remembers your language for the next launch.
2. **Move and talk.** In the courtyard, look at a spot on the walkable ground and press the grey button on the top right of your viewer. To talk to Snow White, aim the apple pointer at her and press the same button. The animated hint shows where to press.
3. **Pick a flower.** In the Flower Forest, aim at a flower and tilt your head sideways while keeping it in view. The leaf on the apple pointer turns with you. Bring your head upright before picking another flower.

Listen to the narration for your next objective. When a quest marker appears, the leaf on the idle pointer points toward it.

## Build and run on Android

The project uses **Unity 6000.2.9f1** and targets **Android 8.0 (API 26) or later**. You’ll need an Android phone that supports Cardboard head tracking and a viewer with a working trigger button.

1. In Unity Hub, install the project’s Editor version with **Android Build Support**, including the Android SDK, NDK, and OpenJDK. Have Git available so Unity can fetch the Cardboard calibration package on first open.
2. Open the repository root in Unity. In **File → Build Profiles**, select **Android** and switch to that platform if needed.
3. Connect the phone with USB debugging enabled, accept the debugging prompt, select the phone as the run device, and choose **Build And Run**.

Keep the two calibration scenes at build indices 0 and 1 and the opening book at index 2. To preview just the opening menu in the Editor, open the [StoryBookStart scene](Assets/GameScenes/StoryBookStart.unity), enter Play Mode, and use the mouse.

## Working on the game

| To change | Where to edit |
| --- | --- |
| Opening book | In **StoryBookStart**, expand **Opening spread**. The **Story Start Menu** component controls gaze dwell time and the destination. Each **Story Menu Choice** controls a button’s appearance. |
| Story progression | Each location in [GameScenes](Assets/GameScenes) has a **Scene Manager**. Its visit settings connect narration, interactive objects, quest markers, and the next scene. |
| In-game instructions | The [courtyard button hint](Assets/Scripts/Gameplay/CourtyardButtonHint.cs) and [flower twist hint](Assets/Scripts/Gameplay/FlowerTwisterHint.cs) drive the two animated tutorials. Their text comes from the language assets. |
| Labels and menu text | Edit the [English](Assets/Resources/StoryBookLanguages/English.asset) and [Finnish](Assets/Resources/StoryBookLanguages/Finnish.asset) entries. **Object Name** supplies gaze labels, and **Localized Text** applies a key to TextMesh Pro text. |
| Narration and speakers | Scene Managers pair the [English recordings](Assets/Voices) with [Finnish takes](Assets/Äänet). For a recording with multiple speakers, **Speaker Cues** identify which **Voice Reactive Sign** should move at each timestamp. |

To add a language, duplicate a [language asset](Assets/Resources/StoryBookLanguages), give it a unique code and native name, and translate its entries. Keep placeholders such as `{0}` intact. The opening book discovers the language automatically, and missing translations fall back to English. For dubbed audio, add an override on the relevant Scene Manager with the new language code, original clip, and translated clip. Supply cue times in seconds when speaker changes follow a different rhythm in the dub.
