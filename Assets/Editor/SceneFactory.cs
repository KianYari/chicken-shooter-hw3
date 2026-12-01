using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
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

            BloomProfile();
            AssetDatabase.SaveAssets();
            string[] names = System.Array.ConvertAll(data.levels, level => level.sceneName);

            var scenes = new List<EditorBuildSettingsScene> { MainMenu(names[0]) };
            foreach (string name in names) scenes.Add(Gameplay(name));
            EditorBuildSettings.scenes = scenes.ToArray();
        }

        const string BloomProfilePath = "Assets/Settings/GameBloom.asset";

        // Only things brighter than white glow: lasers, energy feathers and fire.
        static void BloomProfile()
        {
            if (Load<VolumeProfile>(BloomProfilePath) != null) return;

            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(profile, BloomProfilePath);
            Bloom bloom = profile.Add<Bloom>(true);
            bloom.threshold.value = 1.05f;
            bloom.intensity.value = 1.4f;
            bloom.scatter.value = 0.65f;
            AssetDatabase.AddObjectToAsset(bloom, profile);
            EditorUtility.SetDirty(profile);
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
            camera.allowHDR = true;
            camera.GetUniversalAdditionalCameraData().renderPostProcessing = true;
            camera.gameObject.AddComponent<AudioListener>();
            camera.gameObject.AddComponent<CameraShake>();

            var volume = new GameObject("Post Processing").AddComponent<Volume>();
            volume.isGlobal = true;
            volume.priority = 1f;
            volume.sharedProfile = Load<VolumeProfile>(BloomProfilePath);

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

            Label(canvas, "Title", "CHICKEN SHOOTER", 110, new Vector2(0.5f, 0.5f), new Vector2(0f, 340f), new Vector2(1500f, 150f))
                .color = new Color(1f, 0.82f, 0.25f);
            string[] mascots = { "chicken_basic", "chicken_armored", "chicken_alien" };
            for (int i = 0; i < mascots.Length; i++)
                Icon(canvas, mascots[i], AssetUtil.Sprite(mascots[i]), new Vector2(0.5f, 0.5f),
                    new Vector2((i - 1) * 180f, 180f), new Vector2(130f, 122f));

            var menu = canvas.gameObject.AddComponent<MainMenuController>();
            AssetUtil.Set(menu, "continueButton", Button(canvas, "Continue", new Vector2(0f, 10f)));
            AssetUtil.Set(menu, "newGameButton", Button(canvas, "New Game", new Vector2(0f, -100f)));
            AssetUtil.Set(menu, "quitButton", Button(canvas, "Quit", new Vector2(0f, -210f)));
            AssetUtil.Set(menu, "musicSlider", Slider(canvas, "Music", new Vector2(0f, -310f)));
            AssetUtil.Set(menu, "effectsSlider", Slider(canvas, "Effects", new Vector2(0f, -370f)));
            AssetUtil.Set(menu, "music", AssetUtil.Audio("music_menu"));

            Label(canvas, "Controls", "Move: WASD / Arrows      Fire: Space      Missile: X      Pause: Esc / P", 32,
                new Vector2(0.5f, 0f), new Vector2(0f, 60f), new Vector2(1600f, 50f));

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
            AssetUtil.Set(rounds, "player", player.transform);

            HUD(rounds, player.GetComponent<PlayerInputReader>());
            return SaveScene(scene, level.sceneName);
        }

        static void HUD(RoundManager rounds, PlayerInputReader input)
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

            Text food = Label(canvas, "FoodText", "", 30, new Vector2(0.5f, 0f), new Vector2(0f, 78f), new Vector2(480f, 40f));
            AssetUtil.Set(hud, "foodText", food);
            AssetUtil.Set(hud, "foodFill", Bar(canvas, "FoodBar", new Vector2(0.5f, 0f), new Vector2(0f, 40f),
                new Vector2(480f, 26f), new Color(1f, 0.65f, 0.15f)));

            RectTransform boss = Rect(canvas, "BossPanel", new Vector2(0.5f, 1f), new Vector2(0f, -62f), new Vector2(900f, 100f));
            AssetUtil.Set(hud, "bossPanel", boss.gameObject);
            Text bossName = Label(boss, "BossName", "", 34, new Vector2(0.5f, 0.5f), new Vector2(0f, 24f), new Vector2(900f, 44f));
            AssetUtil.Set(hud, "bossNameText", bossName);
            AssetUtil.Set(hud, "bossFill", Bar(boss, "BossBar", new Vector2(0.5f, 0.5f), new Vector2(0f, -16f),
                new Vector2(900f, 30f), new Color(0.9f, 0.15f, 0.2f)));

            Text banner = Label(canvas, "Banner", "", 72, new Vector2(0.5f, 0.5f), new Vector2(0f, -60f), new Vector2(1500f, 220f));
            banner.enabled = false;
            AssetUtil.Set(hud, "bannerText", banner);

            Transform pausePanel = Panel(canvas, "PausePanel", "PAUSED", new Color(0.6f, 0.85f, 1f));
            var pause = canvas.gameObject.AddComponent<PauseController>();
            AssetUtil.Set(pause, "actions", Load<InputActionAsset>("Assets/Input/PlayerControls.inputactions"));
            AssetUtil.Set(pause, "rounds", rounds);
            AssetUtil.Set(pause, "player", input);
            AssetUtil.Set(pause, "panel", pausePanel.gameObject);
            AssetUtil.Set(pause, "resumeButton", Button(pausePanel, "Resume", new Vector2(0f, -20f)));
            AssetUtil.Set(pause, "menuButton", Button(pausePanel, "Exit To Menu", new Vector2(0f, -140f)));

            Transform over = Panel(canvas, "GameOverPanel", "GAME OVER", new Color(1f, 0.35f, 0.3f));
            AssetUtil.Set(hud, "gameOverPanel", over.gameObject);
            AssetUtil.Set(hud, "retryButton", Button(over, "Retry", new Vector2(0f, -20f)));
            AssetUtil.Set(hud, "menuButton", Button(over, "Main Menu", new Vector2(0f, -140f)));
            AssetUtil.Set(hud, "gameOverSound", AssetUtil.Audio("game_over"));

            Transform victory = Panel(canvas, "VictoryPanel", "VICTORY", new Color(1f, 0.82f, 0.25f));
            AssetUtil.Set(hud, "victoryPanel", victory.gameObject);
            Text final = Label(victory, "FinalScore", "", 52, new Vector2(0.5f, 0.5f), new Vector2(0f, 40f), new Vector2(1200f, 70f));
            AssetUtil.Set(hud, "victoryScoreText", final);
            AssetUtil.Set(hud, "victoryMenuButton", Button(victory, "Main Menu", new Vector2(0f, -100f)));
            AssetUtil.Set(hud, "victorySound", AssetUtil.Audio("victory"));
        }

        // A dimmed full screen panel with a large title.
        static Transform Panel(Transform canvas, string name, string title, Color color)
        {
            Image panel = Icon(canvas, name, null, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(4000f, 2400f));
            panel.color = new Color(0f, 0f, 0f, 0.75f);
            Label(panel.transform, "Title", title, 120, new Vector2(0.5f, 0.5f), new Vector2(0f, 180f), new Vector2(1200f, 160f))
                .color = color;
            return panel.transform;
        }

        // A progress bar. The returned fill grows with its anchorMax.x.
        static RectTransform Bar(Transform parent, string name, Vector2 anchor, Vector2 position, Vector2 size, Color color)
        {
            Image back = Icon(parent, name, null, anchor, position, size);
            back.color = new Color(0.08f, 0.08f, 0.12f, 0.85f);
            Image fill = Icon(back.transform, "Fill", null, Vector2.zero, Vector2.zero, Vector2.zero);
            fill.color = color;
            Stretch(fill.rectTransform, Vector2.zero, Vector2.one);
            return fill.rectTransform;
        }

        static void Stretch(RectTransform rect, Vector2 min, Vector2 max)
        {
            rect.anchorMin = min;
            rect.anchorMax = max;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
        }

        static Slider Slider(Transform parent, string title, Vector2 position)
        {
            RectTransform root = Rect(parent, $"{title} Slider", new Vector2(0.5f, 0.5f), position + new Vector2(90f, 0f),
                new Vector2(360f, 36f));
            Label(root, "Label", title, 34, new Vector2(0f, 0.5f), new Vector2(-110f, 0f), new Vector2(180f, 44f))
                .alignment = TextAnchor.MiddleRight;

            Image back = Icon(root, "Background", null, Vector2.zero, Vector2.zero, Vector2.zero);
            back.color = new Color(0.1f, 0.12f, 0.2f);
            Stretch(back.rectTransform, new Vector2(0f, 0.3f), new Vector2(1f, 0.7f));

            RectTransform fillArea = Rect(root, "Fill Area", Vector2.zero, Vector2.zero, Vector2.zero);
            Stretch(fillArea, new Vector2(0f, 0.3f), new Vector2(1f, 0.7f));
            Image fill = Icon(fillArea, "Fill", null, Vector2.zero, Vector2.zero, Vector2.zero);
            fill.color = new Color(1f, 0.75f, 0.2f);
            Stretch(fill.rectTransform, Vector2.zero, Vector2.one);

            RectTransform handleArea = Rect(root, "Handle Area", Vector2.zero, Vector2.zero, Vector2.zero);
            Stretch(handleArea, Vector2.zero, Vector2.one);
            Image handle = Icon(handleArea, "Handle", null, Vector2.zero, Vector2.zero, new Vector2(24f, 0f));

            var slider = root.gameObject.AddComponent<Slider>();
            slider.fillRect = fill.rectTransform;
            slider.handleRect = handle.rectTransform;
            slider.targetGraphic = handle;
            ColorBlock colors = slider.colors;
            colors.normalColor = Color.white;
            colors.selectedColor = new Color(0.4f, 0.7f, 1f);
            slider.colors = colors;
            slider.value = 0.7f;
            return slider;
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
