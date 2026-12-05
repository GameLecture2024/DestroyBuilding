using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace BombWorld.Editor
{
    public sealed class TitleScreenEditor : EditorWindow
    {
        string mainTitle = "BOMB WORLD";
        string subTitle = "DEMOLITION YARD";
        string startButtonText = "철거 현장 진입";
        string targetSceneName = "DemolitionYard";
        TMP_FontAsset customFont;
        Color backgroundColor = new Color(0.11f, 0.12f, 0.14f, 1f);
        Color accentColor = new Color(0.95f, 0.45f, 0.15f, 1f);

        [MenuItem("BombWorld/Title Screen Builder")]
        public static void OpenWindow()
        {
            var window = GetWindow<TitleScreenEditor>("Title Builder");
            window.minSize = new Vector2(360, 340);
        }

        void OnEnable()
        {
            string[] guids = AssetDatabase.FindAssets("t:YardCatalog");
            if (guids.Length > 0)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[0]);
                var catalog = AssetDatabase.LoadAssetAtPath<YardCatalog>(path);
                if (catalog != null && catalog.lettering != null)
                    customFont = catalog.lettering;
            }
        }

        void OnGUI()
        {
            EditorGUILayout.Space(8);
            EditorGUILayout.LabelField("BombWorld 타이틀 화면 설정", EditorStyles.boldLabel);
            EditorGUILayout.Space(4);

            EditorGUILayout.BeginVertical("box");
            mainTitle = EditorGUILayout.TextField("메인 타이틀", mainTitle);
            subTitle = EditorGUILayout.TextField("서브 타이틀", subTitle);
            startButtonText = EditorGUILayout.TextField("시작 버튼 문구", startButtonText);
            targetSceneName = EditorGUILayout.TextField("진입 씬 이름", targetSceneName);
            customFont = (TMP_FontAsset)EditorGUILayout.ObjectField("TMP 폰트 에셋", customFont, typeof(TMP_FontAsset), false);
            EditorGUILayout.EndVertical();

            EditorGUILayout.Space(6);

            EditorGUILayout.BeginVertical("box");
            EditorGUILayout.LabelField("테마 색상", EditorStyles.miniBoldLabel);
            backgroundColor = EditorGUILayout.ColorField("배경 색상", backgroundColor);
            accentColor = EditorGUILayout.ColorField("강조(버튼) 색상", accentColor);
            EditorGUILayout.EndVertical();

            EditorGUILayout.Space(14);

            GUI.backgroundColor = new Color(0.3f, 0.8f, 0.4f);
            if (GUILayout.Button("현재 씬에 타이틀 UI 생성", GUILayout.Height(36)))
            {
                BuildTitleInCurrentScene();
            }

            EditorGUILayout.Space(4);

            GUI.backgroundColor = new Color(0.35f, 0.65f, 0.95f);
            if (GUILayout.Button("새 Title 씬 생성 및 자동 세팅", GUILayout.Height(36)))
            {
                CreateNewTitleScene();
            }
            GUI.backgroundColor = Color.white;
        }

        void CreateNewTitleScene()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            BuildTitleInCurrentScene();

            string folderPath = "Assets/Scenes";
            if (!AssetDatabase.IsValidFolder(folderPath))
                AssetDatabase.CreateFolder("Assets", "Scenes");

            string scenePath = $"{folderPath}/TitleScene.unity";
            EditorSceneManager.SaveScene(scene, scenePath);
            Debug.Log($"[BombWorld] 타이틀 씬 생성 완료: {scenePath}");
        }

        void BuildTitleInCurrentScene()
        {
            Camera cam = FindFirstObjectByType<Camera>();
            if (cam == null)
            {
                var camObj = new GameObject("Main Camera");
                camObj.tag = "MainCamera";
                cam = camObj.AddComponent<Camera>();
                camObj.AddComponent<AudioListener>();
            }
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = backgroundColor;

            var existingEventSystem = FindFirstObjectByType<EventSystem>();
            if (existingEventSystem != null) DestroyImmediate(existingEventSystem.gameObject);

            var eventObj = new GameObject("EventSystem");
            eventObj.AddComponent<EventSystem>();
            eventObj.AddComponent<InputSystemUIInputModule>();

            var canvasObj = new GameObject("TitleCanvas");
            var canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            var scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;

            canvasObj.AddComponent<GraphicRaycaster>();

            var controller = canvasObj.AddComponent<TitleScreen>();
            controller.targetScene = targetSceneName;

            var bgObj = CreateUIObject("Background", canvasObj.transform);
            var bgImage = bgObj.AddComponent<Image>();
            bgImage.color = backgroundColor;
            StretchFull(bgObj.GetComponent<RectTransform>());

            controller.titleText = CreateTMP("TitleText", bgObj.transform, mainTitle, 96, FontStyles.Bold, Color.white);
            SetAnchored(controller.titleText.rectTransform, new Vector2(0, 180), new Vector2(1200, 140));

            controller.subtitleText = CreateTMP("SubtitleText", bgObj.transform, subTitle, 32, FontStyles.Normal, accentColor);
            SetAnchored(controller.subtitleText.rectTransform, new Vector2(0, 95), new Vector2(800, 50));

            controller.promptText = CreateTMP("PromptText", bgObj.transform, "PRESS ENTER OR CLICK TO START", 22, FontStyles.Italic, new Color(0.8f, 0.8f, 0.8f));
            SetAnchored(controller.promptText.rectTransform, new Vector2(0, -10), new Vector2(800, 40));

            controller.startButton = CreateButton("StartButton", bgObj.transform, startButtonText, accentColor, Color.white, 30);
            SetAnchored(controller.startButton.GetComponent<RectTransform>(), new Vector2(0, -100), new Vector2(360, 72));

            controller.resetButton = CreateButton("ResetButton", bgObj.transform, "진행도 초기화", new Color(0.25f, 0.27f, 0.3f), Color.white, 22);
            SetAnchored(controller.resetButton.GetComponent<RectTransform>(), new Vector2(0, -190), new Vector2(360, 54));

            controller.quitButton = CreateButton("QuitButton", bgObj.transform, "게임 종료", new Color(0.2f, 0.21f, 0.24f), new Color(0.75f, 0.75f, 0.75f), 20);
            SetAnchored(controller.quitButton.GetComponent<RectTransform>(), new Vector2(0, -260), new Vector2(360, 48));

            Undo.RegisterCreatedObjectUndo(canvasObj, "Create Title UI");
            Selection.activeGameObject = canvasObj;
        }

        GameObject CreateUIObject(string name, Transform parent)
        {
            var obj = new GameObject(name, typeof(RectTransform));
            obj.transform.SetParent(parent, false);
            return obj;
        }

        TMP_Text CreateTMP(string name, Transform parent, string text, float fontSize, FontStyles style, Color color)
        {
            var obj = CreateUIObject(name, parent);
            var tmp = obj.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.fontStyle = style;
            tmp.color = color;
            tmp.alignment = TextAlignmentOptions.Center;
            if (customFont != null) tmp.font = customFont;
            return tmp;
        }

        Button CreateButton(string name, Transform parent, string label, Color bgColor, Color textColor, float fontSize)
        {
            var obj = CreateUIObject(name, parent);
            var img = obj.AddComponent<Image>();
            img.color = bgColor;

            var btn = obj.AddComponent<Button>();
            var colors = btn.colors;
            colors.highlightedColor = bgColor * 1.15f;
            colors.pressedColor = bgColor * 0.85f;
            btn.colors = colors;

            var tmp = CreateTMP("Label", obj.transform, label, fontSize, FontStyles.Bold, textColor);
            StretchFull(tmp.rectTransform);

            return btn;
        }

        void StretchFull(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        void SetAnchored(RectTransform rect, Vector2 pos, Vector2 size)
        {
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = pos;
            rect.sizeDelta = size;
        }
    }
}
