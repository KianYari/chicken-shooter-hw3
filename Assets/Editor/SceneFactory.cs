using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace ChickenShooter.EditorTools
{
    // Builds MainMenu and the three level scenes and registers them in the Build Settings.
    static class SceneFactory
    {
        static Font font;

        // Opening a new scene unloads unused assets, so assets are loaded again after each NewScene.
        static T Load<T>(string path) where T : Object => AssetDatabase.LoadAssetAtPath<T>(path);

        static LevelDataSO LoadLevel(string scene) => Load<LevelDataSO>($"Assets/Data/Levels/{scene}.asset");

        public static void Build(GameData data)
        {
            AssetUtil.Folder("Assets/Scenes");
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            foreach (string prefabPath in new[] { "Assets/Prefabs/GameManager.prefab", "Assets/Prefabs/Player.prefab" })
            {
                GameObject root = PrefabUtility.LoadPrefabContents(prefabPath);
                if (root.TryGetComponent(out GameManager manager)) AssetUtil.Set(manager, "levels", data.levels);
                if (root.TryGetComponent(out PlayerWeapon weapon)) AssetUtil.Set(weapon, "powerLevels", data.weapons);
                PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
                PrefabUtility.UnloadPrefabContents(root);
            }

            AssetDatabase.SaveAssets();
            string[] names = System.Array.ConvertAll(data.levels, level => level.sceneName);

            var scenes = new List<EditorBuildSettingsScene> { MainMenu(names[0]) };
            foreach (string name in names) scenes.Add(Gameplay(name));
            EditorBuildSettings.scenes = scenes.ToArray();
        }

        static void Common(string themeScene)
        {
            LevelDataSO theme = LoadLevel(themeScene);
            var camera = new GameObject("Main Camera").AddComponent<Camera>();
            camera.tag = "MainCamera";
            camera.orthographic = true;
            camera.orthographicSize = 6f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = theme.backgroundColor;
            camera.transform.position = new Vector3(0f, 0f, -10f);
            camera.gameObject.AddComponent<AudioListener>();

            var light = new GameObject("Global Light 2D").AddComponent<Light2D>();
            light.lightType = Light2D.LightType.Global;

            PrefabUtility.InstantiatePrefab(Load<GameObject>("Assets/Prefabs/GameManager.prefab"));

            var background = new GameObject("Background").AddComponent<ScrollingBackground>();
            AssetUtil.Set(background, "level", theme);
            AssetUtil.Set(background, "starSprite", AssetUtil.Sprite("star"));

            var events = new GameObject("EventSystem");
            events.AddComponent<EventSystem>();
            events.AddComponent<InputSystemUIInputModule>();
            events.AddComponent<DefaultUIInput>();
        }

        static EditorBuildSettingsScene MainMenu(string themeScene)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Common(themeScene);
            Transform canvas = Canvas();

            Label(canvas, "Title", "CHICKEN SHOOTER", 110, new Vector2(0.5f, 0.5f), new Vector2(0f, 300f), new Vector2(1500f, 150f))
                .color = new Color(1f, 0.82f, 0.25f);
            string[] mascots = { "chicken_basic", "chicken_armored", "chicken_alien" };
            for (int i = 0; i < mascots.Length; i++)
                Icon(canvas, mascots[i], AssetUtil.Sprite(mascots[i]), new Vector2(0.5f, 0.5f),
                    new Vector2((i - 1) * 180f, 150f), new Vector2(130f, 122f));

            var menu = canvas.gameObject.AddComponent<MainMenuController>();
            AssetUtil.Set(menu, "newGameButton", Button(canvas, "New Game", new Vector2(0f, -30f)));
            AssetUtil.Set(menu, "quitButton", Button(canvas, "Quit", new Vector2(0f, -150f)));

            Label(canvas, "Controls", "Move: WASD / Arrows      Fire: Space      Missile: X", 36,
                new Vector2(0.5f, 0f), new Vector2(0f, 90f), new Vector2(1500f, 60f));

            return SaveScene(scene, "MainMenu");
        }

        static EditorBuildSettingsScene Gameplay(string name)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Common(name);
            LevelDataSO level = LoadLevel(name);

            new GameObject("Pool").AddComponent<PoolManager>();

            var player = (GameObject)PrefabUtility.InstantiatePrefab(Load<GameObject>("Assets/Prefabs/Player.prefab"));
            player.transform.position = new Vector3(0f, -4.2f, 0f);

            var formation = new GameObject("Formation").AddComponent<FormationController>();
            AssetUtil.Set(formation, "player", player.transform);

            var rounds = new GameObject("RoundManager").AddComponent<RoundManager>();
            AssetUtil.Set(rounds, "level", level);
            AssetUtil.Set(rounds, "formation", formation);

            HUD(rounds);
            return SaveScene(scene, level.sceneName);
        }

        static void HUD(RoundManager rounds)
        {
            Transform canvas = Canvas();
            var hud = canvas.gameObject.AddComponent<HUDController>();
            AssetUtil.Set(hud, "rounds", rounds);

            Text round = Label(canvas, "Round", "", 40, new Vector2(0f, 1f), new Vector2(330f, -50f), new Vector2(600f, 60f));
            round.alignment = TextAnchor.MiddleLeft;
            AssetUtil.Set(hud, "roundText", round);

            Text score = Label(canvas, "Score", "", 40, new Vector2(1f, 1f), new Vector2(-330f, -50f), new Vector2(600f, 60f));
            score.alignment = TextAnchor.MiddleRight;
            AssetUtil.Set(hud, "scoreText", score);

            Text missiles = Label(canvas, "Missiles", "", 36, new Vector2(1f, 0f), new Vector2(-230f, 95f), new Vector2(400f, 50f));
            missiles.alignment = TextAnchor.MiddleRight;
            AssetUtil.Set(hud, "missileText", missiles);

            Text power = Label(canvas, "Power", "", 36, new Vector2(1f, 0f), new Vector2(-230f, 45f), new Vector2(400f, 50f));
            power.alignment = TextAnchor.MiddleRight;
            AssetUtil.Set(hud, "powerText", power);

            Sprite ship = AssetUtil.Sprite("ship");
            var lives = new Object[PlayerStats.StartLives];
            for (int i = 0; i < lives.Length; i++)
                lives[i] = Icon(canvas, $"Life{i + 1}", ship, new Vector2(0f, 0f), new Vector2(60f + i * 70f, 60f), new Vector2(60f, 66f));
            AssetUtil.Set(hud, "lifeIcons", lives);

            Text banner = Label(canvas, "Banner", "", 72, new Vector2(0.5f, 0.5f), new Vector2(0f, -60f), new Vector2(1500f, 220f));
            banner.enabled = false;
            AssetUtil.Set(hud, "bannerText", banner);

            Image panel = Icon(canvas, "GameOverPanel", null, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(4000f, 2400f));
            panel.color = new Color(0f, 0f, 0f, 0.75f);
            Label(panel.transform, "Title", "GAME OVER", 120, new Vector2(0.5f, 0.5f), new Vector2(0f, 180f), new Vector2(1200f, 160f))
                .color = new Color(1f, 0.35f, 0.3f);
            AssetUtil.Set(hud, "gameOverPanel", panel.gameObject);
            AssetUtil.Set(hud, "retryButton", Button(panel.transform, "Retry", new Vector2(0f, -20f)));
            AssetUtil.Set(hud, "menuButton", Button(panel.transform, "Main Menu", new Vector2(0f, -140f)));
        }

        static Transform Canvas()
        {
            var go = new GameObject("Canvas");
            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            go.AddComponent<GraphicRaycaster>();
            return go.transform;
        }

        static RectTransform Rect(Transform parent, string name, Vector2 anchor, Vector2 position, Vector2 size)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = anchor;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            return rect;
        }

        static Text Label(Transform parent, string name, string content, int fontSize, Vector2 anchor, Vector2 position, Vector2 size)
        {
            var text = Rect(parent, name, anchor, position, size).gameObject.AddComponent<Text>();
            text.font = font;
            text.text = content;
            text.fontSize = fontSize;
            text.fontStyle = FontStyle.Bold;
            text.alignment = TextAnchor.MiddleCenter;
            text.raycastTarget = false;
            var shadow = text.gameObject.AddComponent<Shadow>();
            shadow.effectDistance = new Vector2(3f, -3f);
            return text;
        }

        static Image Icon(Transform parent, string name, Sprite sprite, Vector2 anchor, Vector2 position, Vector2 size)
        {
            var image = Rect(parent, name, anchor, position, size).gameObject.AddComponent<Image>();
            image.sprite = sprite;
            return image;
        }

        static Button Button(Transform parent, string title, Vector2 position)
        {
            Image image = Icon(parent, title, null, new Vector2(0.5f, 0.5f), position, new Vector2(420f, 96f));
            var button = image.gameObject.AddComponent<Button>();
            button.targetGraphic = image;

            ColorBlock colors = button.colors;
            colors.normalColor = new Color(0.16f, 0.25f, 0.45f);
            colors.highlightedColor = new Color(0.25f, 0.45f, 0.8f);
            colors.selectedColor = new Color(0.25f, 0.45f, 0.8f);
            colors.pressedColor = new Color(0.9f, 0.6f, 0.15f);
            button.colors = colors;

            Label(image.transform, "Text", title, 46, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(420f, 96f));
            return button;
        }

        static EditorBuildSettingsScene SaveScene(UnityEngine.SceneManagement.Scene scene, string name)
        {
            string path = $"Assets/Scenes/{name}.unity";
            EditorSceneManager.SaveScene(scene, path);
            return new EditorBuildSettingsScene(path, true);
        }
    }
}
