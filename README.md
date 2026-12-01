# StoryBookVR

StoryBookVR opens an illustrated book after the two Cardboard calibration rulers. Choose **Suomi** or **English**, then select **Astu linnanpihalle** or **Enter the courtyard**. A first-time player chooses a language before entering. On a later launch, the book remembers the last choice and lets the player change it.

![The StoryBookVR opening book in Unity with Finnish selected](Docs/StoryBookStart.png)

## Edit the opening book

Open `Assets/GameScenes/StoryBookStart.unity` in Unity 6000.2.9f1. Expand **Opening spread** in the Hierarchy.

| What you want to change | Where to edit |
| --- | --- |
| Book size, position, page colors, borders | The Rect Transforms and Images under **Opening spread** |
| Castle illustration | The Texture on **Moonlit castle illustration** (Raw Image) |
| Title, typeface, font size, or button layout | **Title page** and its named children. The choice buttons take their hit area from their Rect Transform when the scene starts. |
| Button colors, selected tab, or gaze progress line | Each button's **Story Menu Choice** component and its children |
| Gaze dwell time or destination | **Story Start Menu** on **Opening spread** |
| Night sky | The scene's skybox material in Lighting settings |

Use the mouse in the Editor. On Cardboard, look at a button until the gold line fills. Looking away cancels the dwell. The two calibration scenes must keep build indices 0 and 1 because the installed calibration package uses those indices to control XR. **StoryBookStart** follows at index 2.

## Edit words and add languages

Open `Assets/Resources/StoryBookLanguages` and select **English** or **Finnish**. Each asset has a language code, its name as speakers write it, and a list of keys with translated text. For example, edit the Finnish text for `Curtain` to change every curtain label. The old serialized key `Caudron` displays as **Cauldron** in English and **Pata** in Finnish.

1. To add a language, duplicate **English** in the same folder. Set a unique code such as `SV` and a native name such as **Svenska**.
2. Keep the keys and translate their text. Preserve format placeholders such as `{0}` and `{1:F1}`. Use a TextMesh Pro font with the characters your translation needs.
3. Enter Play Mode again. The opening book discovers the asset automatically. **More languages** cycles through pages when the languages outnumber the visible slots. A missing or blank translation falls back to English.

For a new gaze label, add **Object Name** to the object or a parent of its collider. Set **Display Name** to its English label and add that key to the language assets. You can also set a separate **Localization Key** to keep a stable identifier while changing the wording. If neither language asset has the key, the game displays the object's **Display Name**. To localize other TextMesh Pro text, attach **Localized Text** to the same GameObject and enter its key.

## Assign narration later

Both languages initially play the existing scene recordings. To use a Finnish take, select the scene's **Scene Manager** component and add a row under **Optional translated narration**. Enter `FI`, drag the scene's original clip into **Original Clip**, and drag the Finnish take into **Translated Clip**. The project already contains Finnish recordings under `Assets/Äänet` for you to audition. If character signs should change speaker at different moments, fill in that row's **Speaker Cues** using seconds from the start of the translated recording. Other clips continue to use their scene assignments.

## Check on the target device

- Build a fresh Android player and complete the two rulers. Check that the open book is centered and readable in your viewer.
- Choose **Suomi**, enter the courtyard, and look at the well (**Kaivo**). Try the same route in English (**Well**). A curtain in the cottage reads **Verho** or **Curtain**.
- Relaunch and check the highlighted language. Try changing it before entering. Confirm that the gold progress line resets when you look away.
- Listen to a narrated sequence and complete its interaction. Repeat this check if you assign a translated recording with different speaker timings.
