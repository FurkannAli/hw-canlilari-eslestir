using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public static class TutorialSceneGenerator
{
private const string ScenePath =
"Assets/Scenes/TutorialScene.unity";

[MenuItem("Tools/Canlilari Eslesitir/Create Tutorial Scene")]
public static void CreateTutorialScene()
{
bool confirm = EditorUtility.DisplayDialog(
"Create Tutorial Scene",
"This will create or overwrite TutorialScene.unity. Continue?",
"Create",
"Cancel"
);

if (!confirm)
return;

EnsureFolder("Assets/Scenes");

Scene scene = EditorSceneManager.NewScene(
NewSceneSetup.EmptyScene,
NewSceneMode.Single
);

// ==========================================
// CANVAS
// ==========================================

GameObject canvasObject = new GameObject(
"Canvas",
typeof(Canvas),
typeof(CanvasScaler),
typeof(GraphicRaycaster)
);

Canvas canvas = canvasObject.GetComponent<Canvas>();
canvas.renderMode = RenderMode.ScreenSpaceOverlay;

CanvasScaler scaler =
canvasObject.GetComponent<CanvasScaler>();

scaler.uiScaleMode =
CanvasScaler.ScaleMode.ScaleWithScreenSize;

scaler.referenceResolution = new Vector2(1920, 1080);
scaler.matchWidthOrHeight = 0.5f;

RectTransform canvasRect =
canvasObject.GetComponent<RectTransform>();

// ==========================================
// BACKGROUND
// ==========================================

Image background = CreateImage(
"Background",
canvasRect,
new Color(0.45f, 0.72f, 0.43f),
Vector2.zero,
Vector2.one
);

CreateLabel(
    background.gameObject,
    "CANLILARI EŞLEŞTİR",
    48,
    Color.white,
    TextAlignmentOptions.Center,
    new Vector2(-450, -45),
    new Vector2(450, 45),
    new Vector2(0.5f, 0.92f),
    new Vector2(0.5f, 0.92f)
);

// ==========================================
// MAIN PANEL
// ==========================================

Image panel = CreateImage(
"TutorialPanel",
canvasRect,
new Color(0.94f, 0.92f, 0.80f),
new Vector2(0.06f, 0.07f),
new Vector2(0.94f, 0.86f)
);

RectTransform panelRect = panel.rectTransform;

// ==========================================
// FOX MASCOT PLACEHOLDER
// ==========================================

Image fox = CreateImage(
"FoxMascot",
panelRect,
new Color(0.92f, 0.48f, 0.18f),
new Vector2(0.04f, 0.36f),
new Vector2(0.22f, 0.83f)
);

CreateLabel(
fox.gameObject,
"TİLKİ\n(Rehber)",
34,
Color.white,
TextAlignmentOptions.Center,
Vector2.zero,
Vector2.zero,
Vector2.one,
Vector2.zero
);

// ==========================================
// SPEECH BUBBLE
// ==========================================

Image speechBubble = CreateImage(
"SpeechBubble",
panelRect,
Color.white,
new Vector2(0.035f, 0.86f),
new Vector2(0.48f, 0.98f)
);

TMP_Text speechText = CreateLabel(
speechBubble.gameObject,
"Merhaba! Haydi eşleştirelim!",
30,
new Color(0.18f, 0.22f, 0.16f),
TextAlignmentOptions.Center,
Vector2.zero,
Vector2.zero,
Vector2.one,
Vector2.zero
);

// ==========================================
// DEMONSTRATION AREA
// ==========================================

Image demoArea = CreateImage(
"DemonstrationArea",
panelRect,
new Color(0.78f, 0.87f, 0.70f),
new Vector2(0.27f, 0.19f),
new Vector2(0.95f, 0.82f)
);

RectTransform demoRect = demoArea.rectTransform;

// ==========================================
// DOG IMAGE PLACEHOLDER
// ==========================================

Image dog = CreateImage(
"DogImage",
demoRect,
new Color(0.68f, 0.43f, 0.25f),
new Vector2(0.08f, 0.34f),
new Vector2(0.28f, 0.72f)
);

CreateLabel(
dog.gameObject,
"KÖPEK",
30,
Color.white,
TextAlignmentOptions.Center,
Vector2.zero,
Vector2.zero,
Vector2.one,
Vector2.zero
);

// ==========================================
// ANIMAL CATEGORY BOX
// ==========================================

Image category = CreateImage(
"AnimalCategoryBox",
demoRect,
new Color(0.36f, 0.64f, 0.38f),
new Vector2(0.65f, 0.26f),
new Vector2(0.93f, 0.76f)
);

CreateLabel(
category.gameObject,
"HAYVAN",
34,
Color.white,
TextAlignmentOptions.Center,
Vector2.zero,
Vector2.zero,
Vector2.one,
Vector2.zero
);

// ==========================================
// DRAG ARROW
// ==========================================

CreateLabel(
demoArea.gameObject,
"➜",
76,
new Color(0.18f, 0.30f, 0.20f),
TextAlignmentOptions.Center,
new Vector2(0.35f, 0.43f),
new Vector2(0.63f, 0.68f),
Vector2.zero,
Vector2.zero,
"DragArrow"
);

// ==========================================
// SUCCESS CHECKMARK
// ==========================================

Image checkmark = CreateImage(
"SuccessCheckmark",
demoRect,
new Color(0.20f, 0.65f, 0.28f),
new Vector2(0.72f, 0.78f),
new Vector2(0.86f, 0.96f)
);

CreateLabel(
checkmark.gameObject,
"✓",
60,
Color.white,
TextAlignmentOptions.Center,
Vector2.zero,
Vector2.zero,
Vector2.one,
Vector2.zero
);

checkmark.gameObject.SetActive(false);

// ==========================================
// INSTRUCTION PANEL
// ==========================================

Image instructionPanel = CreateImage(
"InstructionPanel",
panelRect,
new Color(0.25f, 0.42f, 0.27f),
new Vector2(0.27f, 0.045f),
new Vector2(0.95f, 0.16f)
);

TMP_Text instructionText = CreateLabel(
instructionPanel.gameObject,
"Önce nasıl oynandığını izleyelim.",
30,
Color.white,
TextAlignmentOptions.Center,
Vector2.zero,
Vector2.zero,
Vector2.one,
Vector2.zero
);

// ==========================================
// START GAME BUTTON
// ==========================================

Button startButton = CreateButton(
"StartGameButton",
panelRect,
"OYUNA BAŞLA",
new Vector2(0.70f, 0.015f),
new Vector2(0.95f, 0.12f)
);

startButton.gameObject.SetActive(false);

// ==========================================
// TUTORIAL MANAGER
// ==========================================

GameObject managerObject =
new GameObject("TutorialManager");

TutorialManager manager =
managerObject.AddComponent<TutorialManager>();

AudioSource audioSource =
managerObject.AddComponent<AudioSource>();

audioSource.playOnAwake = false;

// Automatically assign references
SerializedObject serializedManager =
new SerializedObject(manager);

serializedManager.FindProperty("speechText")
.objectReferenceValue = speechText;

serializedManager.FindProperty("instructionText")
.objectReferenceValue = instructionText;

serializedManager.FindProperty("dogImage")
.objectReferenceValue = dog.rectTransform;

serializedManager.FindProperty("animalCategoryBox")
.objectReferenceValue = category.rectTransform;

serializedManager.FindProperty("successCheckmark")
.objectReferenceValue = checkmark.gameObject;

serializedManager.FindProperty("startGameButton")
.objectReferenceValue = startButton.gameObject;

serializedManager.FindProperty("audioSource")
.objectReferenceValue = audioSource;

serializedManager.ApplyModifiedPropertiesWithoutUndo();

// Connect button to manager
startButton.onClick.AddListener(manager.StartGame);

// ==========================================
// EVENT SYSTEM
// ==========================================

if (Object.FindObjectOfType<EventSystem>() == null)
{
new GameObject(
"EventSystem",
typeof(EventSystem),
typeof(StandaloneInputModule)
);
}

// ==========================================
// SAVE SCENE
// ==========================================

EditorSceneManager.SaveScene(scene, ScenePath);

AddSceneToBuildSettings(ScenePath);

Selection.activeGameObject = managerObject;

EditorUtility.DisplayDialog(
"Tutorial Scene Created",
"TutorialScene was successfully created!\n\n" +
"Location: " + ScenePath,
"Great!"
);
}

// ==========================================
// HELPER METHODS
// ==========================================

private static Image CreateImage(
string name,
Transform parent,
Color color,
Vector2 anchorMin,
Vector2 anchorMax)
{
GameObject go = new GameObject(
name,
typeof(RectTransform),
typeof(CanvasRenderer),
typeof(Image)
);

go.transform.SetParent(parent, false);

RectTransform rect = go.GetComponent<RectTransform>();

rect.anchorMin = anchorMin;
rect.anchorMax = anchorMax;
rect.offsetMin = Vector2.zero;
rect.offsetMax = Vector2.zero;

Image image = go.GetComponent<Image>();
image.color = color;

return image;
}

private static TMP_Text CreateLabel(
GameObject parent,
string value,
int fontSize,
Color color,
TextAlignmentOptions alignment,
Vector2 offsetMin,
Vector2 offsetMax,
Vector2 anchorMax,
Vector2 anchorMin,
string objectName = "Text")
{
GameObject go = new GameObject(
objectName,
typeof(RectTransform),
typeof(CanvasRenderer),
typeof(TextMeshProUGUI)
);

go.transform.SetParent(parent.transform, false);

RectTransform rect = go.GetComponent<RectTransform>();

rect.anchorMin = anchorMin;
rect.anchorMax = anchorMax;
rect.offsetMin = offsetMin;
rect.offsetMax = offsetMax;

TMP_Text text = go.GetComponent<TMP_Text>();

text.text = value;
text.fontSize = fontSize;
text.color = color;
text.alignment = alignment;
text.enableWordWrapping = true;

return text;
}

private static Button CreateButton(
string name,
Transform parent,
string label,
Vector2 anchorMin,
Vector2 anchorMax)
{
Image image = CreateImage(
name,
parent,
new Color(0.20f, 0.52f, 0.27f),
anchorMin,
anchorMax
);

Button button = image.gameObject.AddComponent<Button>();
button.targetGraphic = image;

ColorBlock colors = button.colors;
colors.highlightedColor = new Color(0.27f, 0.63f, 0.34f);
colors.pressedColor = new Color(0.14f, 0.40f, 0.20f);
button.colors = colors;

CreateLabel(
image.gameObject,
label,
30,
Color.white,
TextAlignmentOptions.Center,
Vector2.zero,
Vector2.zero,
Vector2.one,
Vector2.zero
);

return button;
}

private static void EnsureFolder(string path)
{
if (AssetDatabase.IsValidFolder(path))
return;

string parent = Path.GetDirectoryName(path)
    .Replace("\\", "/");

string folder = Path.GetFileName(path);

if (!AssetDatabase.IsValidFolder(parent))
EnsureFolder(parent);

AssetDatabase.CreateFolder(parent, folder);
}

private static void AddSceneToBuildSettings(string scenePath)
{
List<EditorBuildSettingsScene> scenes =
new List<EditorBuildSettingsScene>(
EditorBuildSettings.scenes
);

for (int i = 0; i < scenes.Count; i++)
{
if (scenes[i].path == scenePath)
{
scenes[i] =
new EditorBuildSettingsScene(scenePath, true);

EditorBuildSettings.scenes = scenes.ToArray();
return;
}
}

scenes.Add(
new EditorBuildSettingsScene(scenePath, true)
);

EditorBuildSettings.scenes = scenes.ToArray();
}
}