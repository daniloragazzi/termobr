using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using TMPro;
using RagazziStudios.Core.Domain;
using RagazziStudios.Core.Application;
using RagazziStudios.Termo.Application;

namespace RagazziStudios.Termo.Editor
{
    /// <summary>
    /// Cria as 4 cenas do Termo BR (Boot, MainMenu, ModeSelect, Game)
    /// com hierarquia completa de GameObjects e scripts.
    /// Menu: Build → Ragazzi Studios → 🎬 Create All Scenes
    /// </summary>
    public static class SceneCreator
    {
        private const string SCENES_PATH = "Assets/_Project/Scenes";

        // ── Fontes ──────────────────────────────────────────
        private static TMP_FontAsset _fontRegular;
        private static TMP_FontAsset _fontBold;

        // ── Sprites ─────────────────────────────────────────
        private static Sprite _btnPrimary;
        private static Sprite _btnCircle;
        private static Sprite _panelPopup;
        private static Sprite _cellBg;

        // ── Cores do tema ───────────────────────────────────
        private static Color _colorBackground;
        private static Color _colorPanel;
        private static Color _colorPrimary;
        private static Color _colorTextPrimary;
        private static Color _colorTextSecondary;
        private static Color _colorTextOnColor;
        private static Color _colorOverlay;
        private static Color _colorSuccess;
        private static Color _colorTransparent;
        private static Color _colorLetterCorrect;
        private static Color _colorLetterPresent;
        private static Color _colorLetterAbsent;
        private static Color _colorLetterUnused;

        // ════════════════════════════════════════════════════
        //  Entry Point
        // ════════════════════════════════════════════════════

        [MenuItem("Build/Ragazzi Studios/\U0001f3ac Create All Scenes", priority = 1)]
        public static void CreateAllScenes()
        {
            EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo();

            LoadThemeColors();
            LoadFonts();
            LoadSprites();

            CreateBootScene();
            CreateMainMenuScene();
            CreateModeSelectScene();
            CreateGameScene();

            BuildScript.ConfigureScenes();

            Debug.Log("════════════════════════════════════════════════");
            Debug.Log("[SceneCreator] \u2705 4 cenas criadas: Boot, MainMenu, ModeSelect, Game");
            Debug.Log("[SceneCreator] \u25b6\ufe0f  Abra Boot.unity e pressione Play");
            Debug.Log("════════════════════════════════════════════════");
        }

        // ════════════════════════════════════════════════════
        //  Asset Loaders
        // ════════════════════════════════════════════════════

        private static void LoadThemeColors()
        {
            var theme = AssetDatabase.LoadAssetAtPath<GameTheme>(
                "Assets/Resources/Themes/GameTheme_Light.asset");

            if (theme == null)
            {
                var guids = AssetDatabase.FindAssets("t:GameTheme");
                foreach (var guid in guids)
                {
                    var path = AssetDatabase.GUIDToAssetPath(guid);
                    var t = AssetDatabase.LoadAssetAtPath<GameTheme>(path);
                    if (t != null && !t.isDark) { theme = t; break; }
                }
                if (theme == null && guids.Length > 0)
                    theme = AssetDatabase.LoadAssetAtPath<GameTheme>(
                        AssetDatabase.GUIDToAssetPath(guids[0]));
            }

            if (theme != null)
            {
                _colorBackground = theme.background;
                _colorPanel = theme.primaryDark;
                _colorPrimary = theme.primary;
                _colorTextPrimary = theme.textPrimary;
                _colorTextSecondary = theme.textSecondary;
                _colorTextOnColor = theme.textOnColor;
                _colorOverlay = theme.overlay;
                _colorSuccess = theme.success;
                _colorTransparent = new Color(0f, 0f, 0f, 0.01f);
                _colorLetterCorrect = theme.letterCorrect;
                _colorLetterPresent = theme.letterPresent;
                _colorLetterAbsent = theme.letterAbsent;
                _colorLetterUnused = theme.letterUnused;
            }
            else
            {
                _colorBackground = new Color(0.97f, 0.97f, 0.97f);
                _colorPanel = new Color(0.13f, 0.13f, 0.13f);
                _colorPrimary = new Color(0.39f, 0.62f, 0.39f);
                _colorTextPrimary = new Color(0.1f, 0.1f, 0.1f);
                _colorTextSecondary = new Color(0.5f, 0.5f, 0.5f);
                _colorTextOnColor = Color.white;
                _colorOverlay = new Color(0f, 0f, 0f, 0.7f);
                _colorSuccess = new Color(0.4f, 0.8f, 0.4f);
                _colorTransparent = new Color(0f, 0f, 0f, 0.01f);
                _colorLetterCorrect = new Color(0.39f, 0.62f, 0.39f);
                _colorLetterPresent = new Color(0.75f, 0.63f, 0.23f);
                _colorLetterAbsent = new Color(0.47f, 0.47f, 0.47f);
                _colorLetterUnused = new Color(0.85f, 0.85f, 0.85f);
            }
        }

        private static void LoadFonts()
        {
            _fontRegular = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(
                "Assets/_Project/Art/Fonts/Nunito-Regular SDF.asset");
            _fontBold = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(
                "Assets/_Project/Art/Fonts/Nunito-Bold SDF.asset");

            // Fallback: TMP default
            if (_fontRegular == null)
                _fontRegular = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(
                    "Packages/com.unity.textmeshpro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        }

        private static void LoadSprites()
        {
            _btnPrimary = Load<Sprite>("Assets/_Project/Art/UI/Buttons/btn_primary.png");
            _btnCircle = Load<Sprite>("Assets/_Project/Art/UI/Buttons/btn_circle.png");
            _panelPopup = Load<Sprite>("Assets/_Project/Art/UI/Panels/panel_popup.png");
            _cellBg = Load<Sprite>("Assets/_Project/Art/UI/Grid/cell_bg.png");
        }

        private static T Load<T>(string path) where T : Object
            => AssetDatabase.LoadAssetAtPath<T>(path);

        // ════════════════════════════════════════════════════
        //  Boot Scene
        // ════════════════════════════════════════════════════

        private static void CreateBootScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Camera
            var camGO = new GameObject("Main Camera");
            var cam = camGO.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 5;
            cam.backgroundColor = _colorBackground;
            cam.clearFlags = CameraClearFlags.SolidColor;
            camGO.tag = "MainCamera";
            camGO.AddComponent<AudioListener>();
            AddCameraThemeBinding(camGO, ThemeColorRole.Background);

            // GameManager (DontDestroyOnLoad)
            var gmGO = new GameObject("TermoGameManager");
            gmGO.SetActive(false);
            var gm = gmGO.AddComponent<TermoGameManager>();
            gmGO.SetActive(true);

            // ThemeManager (DontDestroyOnLoad)
            var themeGO = new GameObject("ThemeManager");
            themeGO.SetActive(false);
            themeGO.AddComponent<ThemeManager>();
            themeGO.SetActive(true);

            // MusicManager (DontDestroyOnLoad)
            var musicGO = new GameObject("MusicManager");
            musicGO.SetActive(false);
            var musicSrc = musicGO.AddComponent<AudioSource>();
            musicSrc.loop = true;
            musicSrc.playOnAwake = false;
            musicSrc.volume = 0.3f;
            var musicMgr = musicGO.AddComponent<MusicManager>();
            Wire(musicMgr, "_musicSource", musicSrc);
            musicGO.SetActive(true);

            // SceneTransition (DontDestroyOnLoad canvas)
            var transCanvasGO = new GameObject("TransitionCanvas");
            var transCanvas = transCanvasGO.AddComponent<Canvas>();
            transCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            transCanvas.sortingOrder = 99;
            transCanvasGO.AddComponent<CanvasScaler>();
            transCanvasGO.AddComponent<GraphicRaycaster>();

            var fadePanelGO = new GameObject("FadePanel");
            fadePanelGO.transform.SetParent(transCanvasGO.transform, false);
            var fadeImg = fadePanelGO.AddComponent<Image>();
            fadeImg.color = Color.black;
            var fadeRect = fadePanelGO.GetComponent<RectTransform>();
            fadeRect.anchorMin = Vector2.zero;
            fadeRect.anchorMax = Vector2.one;
            fadeRect.sizeDelta = Vector2.zero;

            var transGO = new GameObject("SceneTransition");
            transGO.SetActive(false);
            var trans = transGO.AddComponent<SceneTransition>();
            Wire(trans, "_fadeImage", fadeImg);
            transGO.SetActive(true);

            // Boot loading canvas
            var canvasGO = CreateCanvas("BootCanvas");

            var loadingGO = new GameObject("LoadingText");
            loadingGO.transform.SetParent(canvasGO.transform, false);
            var loadingTMP = loadingGO.AddComponent<TextMeshProUGUI>();
            loadingTMP.text = "Carregando...";
            loadingTMP.fontSize = 32;
            loadingTMP.alignment = TextAlignmentOptions.Center;
            loadingTMP.color = _colorTextPrimary;
            loadingTMP.raycastTarget = false;
            ApplyFont(loadingTMP, _fontBold);
            AddThemeBinding(loadingGO, ThemeColorRole.TextPrimary);
            var loadingRect = loadingGO.GetComponent<RectTransform>();
            loadingRect.anchorMin = new Vector2(0.1f, 0.45f);
            loadingRect.anchorMax = new Vector2(0.9f, 0.55f);
            loadingRect.sizeDelta = Vector2.zero;

            // Logo text
            var logoGO = new GameObject("LogoText");
            logoGO.transform.SetParent(canvasGO.transform, false);
            var logoTMP = logoGO.AddComponent<TextMeshProUGUI>();
            logoTMP.text = "TERMO BR";
            logoTMP.fontSize = 72;
            logoTMP.fontStyle = FontStyles.Bold;
            logoTMP.alignment = TextAlignmentOptions.Center;
            logoTMP.color = _colorPrimary;
            logoTMP.raycastTarget = false;
            ApplyFont(logoTMP, _fontBold);
            AddThemeBinding(logoGO, ThemeColorRole.Primary);
            var logoRect = logoGO.GetComponent<RectTransform>();
            logoRect.anchorMin = new Vector2(0.1f, 0.55f);
            logoRect.anchorMax = new Vector2(0.9f, 0.75f);
            logoRect.sizeDelta = Vector2.zero;

            ApplyFontsToScene();
            SaveScene(scene, "Boot");
        }

        // ════════════════════════════════════════════════════
        //  MainMenu Scene
        // ════════════════════════════════════════════════════

        private static void CreateMainMenuScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Camera
            var camGO = new GameObject("Main Camera");
            var cam = camGO.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 5;
            cam.backgroundColor = _colorBackground;
            cam.clearFlags = CameraClearFlags.SolidColor;
            camGO.tag = "MainCamera";
            camGO.AddComponent<AudioListener>();
            AddCameraThemeBinding(camGO, ThemeColorRole.Background);

            var canvasGO = CreateCanvas("UICanvas");

            // ── MainMenuScreen ─────────────────────────────
            var screenGO = CreateScreen(canvasGO.transform, "MainMenuScreen");
            var screenCG = screenGO.AddComponent<CanvasGroup>();

            // Layout container
            var layoutGO = new GameObject("MenuLayout");
            layoutGO.transform.SetParent(screenGO.transform, false);
            var layoutRect = layoutGO.AddComponent<RectTransform>();
            layoutRect.anchorMin = new Vector2(0.1f, 0.15f);
            layoutRect.anchorMax = new Vector2(0.9f, 0.85f);
            layoutRect.sizeDelta = Vector2.zero;
            var vLayout = layoutGO.AddComponent<VerticalLayoutGroup>();
            vLayout.childAlignment = TextAnchor.MiddleCenter;
            vLayout.spacing = 24;
            vLayout.childControlWidth = true;
            vLayout.childControlHeight = false;
            vLayout.childForceExpandWidth = true;
            vLayout.childForceExpandHeight = false;
            vLayout.padding = new RectOffset(32, 32, 0, 0);

            // Title: TERMO BR
            var titleGO = new GameObject("Title");
            titleGO.transform.SetParent(layoutGO.transform, false);
            var titleTMP = titleGO.AddComponent<TextMeshProUGUI>();
            titleTMP.text = "TERMO BR";
            titleTMP.fontSize = 64;
            titleTMP.fontStyle = FontStyles.Bold;
            titleTMP.alignment = TextAlignmentOptions.Center;
            titleTMP.color = _colorPrimary;
            titleTMP.raycastTarget = false;
            ApplyFont(titleTMP, _fontBold);
            AddThemeBinding(titleGO, ThemeColorRole.Primary);
            var titleLE = titleGO.AddComponent<LayoutElement>();
            titleLE.preferredHeight = 90;

            // Subtitle
            var subtitleGO = new GameObject("Subtitle");
            subtitleGO.transform.SetParent(layoutGO.transform, false);
            var subtitleTMP = subtitleGO.AddComponent<TextMeshProUGUI>();
            subtitleTMP.text = "Adivinhe a palavra de 5 letras";
            subtitleTMP.fontSize = 22;
            subtitleTMP.alignment = TextAlignmentOptions.Center;
            subtitleTMP.color = _colorTextSecondary;
            subtitleTMP.raycastTarget = false;
            ApplyFont(subtitleTMP, _fontRegular);
            AddThemeBinding(subtitleGO, ThemeColorRole.TextSecondary);
            var subtitleLE = subtitleGO.AddComponent<LayoutElement>();
            subtitleLE.preferredHeight = 36;

            // Spacer
            AddSpacer(layoutGO.transform, 40);

            // Play button
            var playBtnGO = CreateButton(layoutGO.transform, "PlayButton", "JOGAR", Vector2.zero);
            SetButtonLayoutElement(playBtnGO, 70);

            // How To Play button
            var howBtnGO = CreateButton(layoutGO.transform, "HowToPlayButton", "COMO JOGAR", Vector2.zero);
            SetButtonLayoutElement(howBtnGO, 70);

            // Stats button
            var statsBtnGO = CreateButton(layoutGO.transform, "StatsButton", "ESTATÍSTICAS", Vector2.zero);
            SetButtonLayoutElement(statsBtnGO, 70);

            // Settings button
            var settBtnGO = CreateButton(layoutGO.transform, "SettingsButton", "CONFIGURAÇÕES", Vector2.zero);
            SetButtonLayoutElement(settBtnGO, 70);

            // Version label (bottom of screen)
            var verGO = new GameObject("VersionText");
            verGO.transform.SetParent(screenGO.transform, false);
            var verTMP = verGO.AddComponent<TextMeshProUGUI>();
            verTMP.text = "v0.1.0";
            verTMP.fontSize = 16;
            verTMP.alignment = TextAlignmentOptions.Center;
            verTMP.color = _colorTextSecondary;
            verTMP.raycastTarget = false;
            ApplyFont(verTMP, _fontRegular);
            AddThemeBinding(verGO, ThemeColorRole.TextSecondary);
            var verRect = verGO.GetComponent<RectTransform>();
            verRect.anchorMin = new Vector2(0.2f, 0.02f);
            verRect.anchorMax = new Vector2(0.8f, 0.06f);
            verRect.sizeDelta = Vector2.zero;

            // ── HowToPlayPopup (hidden) ─────────────────────
            var howPopupGO = CreatePopupPanel(canvasGO.transform, "HowToPlayPopup",
                new Vector2(0.06f, 0.15f), new Vector2(0.94f, 0.85f));
            var howCG = howPopupGO.AddComponent<CanvasGroup>();
            howPopupGO.SetActive(false);

            var howTitleGO = CreateLabel(((RectTransform)howPopupGO.transform.Find("PopupPanel")).transform,
                "Title", "COMO JOGAR", 30, TextAlignmentOptions.Center);
            var howTitleRect = howTitleGO.GetComponent<RectTransform>();
            howTitleRect.anchorMin = new Vector2(0.05f, 0.80f);
            howTitleRect.anchorMax = new Vector2(0.95f, 0.94f);
            howTitleRect.sizeDelta = Vector2.zero;
            howTitleRect.anchoredPosition = Vector2.zero;
            howTitleGO.GetComponent<TMP_Text>().color = _colorTextPrimary;
            AddThemeBinding(howTitleGO, ThemeColorRole.TextPrimary);

            string[] howLines =
            {
                "1. Uma nova palavra por dia.",
                "2. Você tem 6 tentativas.",
                "3. Cada palpite deve ser uma\n    palavra válida de 5 letras.",
                "\U0001f7e9 Letra correta, posição correta",
                "\U0001f7e8 Letra correta, posição errada",
                "\u2b1b Letra não pertence à palavra"
            };
            float[] lineAnchorsY = { 0.69f, 0.60f, 0.44f, 0.32f, 0.22f, 0.12f };

            for (int i = 0; i < howLines.Length; i++)
            {
                var lineGO = CreateLabel(((RectTransform)howPopupGO.transform.Find("PopupPanel")).transform,
                    $"Line{i + 1}", howLines[i], 18, TextAlignmentOptions.Left);
                var lineRect = lineGO.GetComponent<RectTransform>();
                lineRect.anchorMin = new Vector2(0.06f, lineAnchorsY[i] - 0.07f);
                lineRect.anchorMax = new Vector2(0.94f, lineAnchorsY[i]);
                lineRect.sizeDelta = Vector2.zero;
                lineRect.anchoredPosition = Vector2.zero;
                lineGO.GetComponent<TMP_Text>().color = _colorTextPrimary;
                AddThemeBinding(lineGO, ThemeColorRole.TextPrimary);
            }

            var howCloseBtnGO = CreateButton(
                ((RectTransform)howPopupGO.transform.Find("PopupPanel")).transform,
                "CloseButton", "FECHAR", Vector2.zero);
            var howCloseRect = howCloseBtnGO.GetComponent<RectTransform>();
            howCloseRect.anchorMin = new Vector2(0.2f, 0.02f);
            howCloseRect.anchorMax = new Vector2(0.8f, 0.10f);
            howCloseRect.anchoredPosition = Vector2.zero;
            howCloseRect.sizeDelta = Vector2.zero;

            // ── StatsPopup (hidden) ─────────────────────────
            var statsPopupGO = CreatePopupPanel(canvasGO.transform, "StatsPopup",
                new Vector2(0.06f, 0.20f), new Vector2(0.94f, 0.80f));
            var statsCG = statsPopupGO.AddComponent<CanvasGroup>();
            statsPopupGO.SetActive(false);

            var statsTitleGO = CreateLabel(
                ((RectTransform)statsPopupGO.transform.Find("PopupPanel")).transform,
                "Title", "ESTATÍSTICAS", 30, TextAlignmentOptions.Center);
            statsTitleGO.GetComponent<TMP_Text>().color = _colorTextPrimary;
            AddThemeBinding(statsTitleGO, ThemeColorRole.TextPrimary);
            var statsTitleRect = statsTitleGO.GetComponent<RectTransform>();
            statsTitleRect.anchorMin = new Vector2(0.05f, 0.82f);
            statsTitleRect.anchorMax = new Vector2(0.95f, 0.96f);
            statsTitleRect.sizeDelta = Vector2.zero;
            statsTitleRect.anchoredPosition = Vector2.zero;

            string[] statsLabels = { "Jogos", "Vitórias", "Sequência", "Máx. Sequência" };
            string[] statsKeys = { "GamesPlayed", "GamesWon", "CurrentStreak", "MaxStreak" };
            for (int i = 0; i < statsLabels.Length; i++)
            {
                float xMin = 0.04f + i * 0.24f;
                float xMax = xMin + 0.22f;
                var numGO = CreateLabel(
                    ((RectTransform)statsPopupGO.transform.Find("PopupPanel")).transform,
                    $"Stat{statsKeys[i]}Value", "0", 36, TextAlignmentOptions.Center);
                numGO.GetComponent<TMP_Text>().color = _colorTextPrimary;
                AddThemeBinding(numGO, ThemeColorRole.TextPrimary);
                var numRect = numGO.GetComponent<RectTransform>();
                numRect.anchorMin = new Vector2(xMin, 0.60f); numRect.anchorMax = new Vector2(xMax, 0.76f);
                numRect.sizeDelta = Vector2.zero; numRect.anchoredPosition = Vector2.zero;

                var lblGO = CreateLabel(
                    ((RectTransform)statsPopupGO.transform.Find("PopupPanel")).transform,
                    $"Stat{statsKeys[i]}Label", statsLabels[i], 14, TextAlignmentOptions.Center);
                lblGO.GetComponent<TMP_Text>().color = _colorTextSecondary;
                AddThemeBinding(lblGO, ThemeColorRole.TextSecondary);
                var lblRect = lblGO.GetComponent<RectTransform>();
                lblRect.anchorMin = new Vector2(xMin, 0.50f); lblRect.anchorMax = new Vector2(xMax, 0.60f);
                lblRect.sizeDelta = Vector2.zero; lblRect.anchoredPosition = Vector2.zero;
            }

            var statsCloseBtnGO = CreateButton(
                ((RectTransform)statsPopupGO.transform.Find("PopupPanel")).transform,
                "CloseButton", "FECHAR", Vector2.zero);
            var statsCloseRect = statsCloseBtnGO.GetComponent<RectTransform>();
            statsCloseRect.anchorMin = new Vector2(0.2f, 0.04f);
            statsCloseRect.anchorMax = new Vector2(0.8f, 0.14f);
            statsCloseRect.anchoredPosition = Vector2.zero;
            statsCloseRect.sizeDelta = Vector2.zero;

            // ── Navigation Controller placeholder ──────────
            var navGO = new GameObject("NavigationController");
            navGO.transform.SetParent(canvasGO.transform, false);

            ApplyFontsToScene();
            SaveScene(scene, "MainMenu");
        }

        // ════════════════════════════════════════════════════
        //  ModeSelect Scene
        // ════════════════════════════════════════════════════

        private static void CreateModeSelectScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Camera
            var camGO = new GameObject("Main Camera");
            var cam = camGO.AddComponent<Camera>();
            cam.orthographic = true; cam.orthographicSize = 5;
            cam.backgroundColor = _colorBackground;
            cam.clearFlags = CameraClearFlags.SolidColor;
            camGO.tag = "MainCamera";
            camGO.AddComponent<AudioListener>();
            AddCameraThemeBinding(camGO, ThemeColorRole.Background);

            var canvasGO = CreateCanvas("UICanvas");
            var screenGO = CreateScreen(canvasGO.transform, "ModeSelectScreen");

            // Header
            var headerGO = new GameObject("Header");
            headerGO.transform.SetParent(screenGO.transform, false);
            var headerRect = headerGO.AddComponent<RectTransform>();
            headerRect.anchorMin = new Vector2(0, 0.88f);
            headerRect.anchorMax = Vector2.one;
            headerRect.sizeDelta = Vector2.zero;

            var headerTitleGO = new GameObject("Title");
            headerTitleGO.transform.SetParent(headerGO.transform, false);
            var headerTitleTMP = headerTitleGO.AddComponent<TextMeshProUGUI>();
            headerTitleTMP.text = "ESCOLHA O MODO";
            headerTitleTMP.fontSize = 32;
            headerTitleTMP.fontStyle = FontStyles.Bold;
            headerTitleTMP.alignment = TextAlignmentOptions.Center;
            headerTitleTMP.color = _colorTextPrimary;
            headerTitleTMP.raycastTarget = false;
            ApplyFont(headerTitleTMP, _fontBold);
            AddThemeBinding(headerTitleGO, ThemeColorRole.TextPrimary);
            var htRect = headerTitleGO.GetComponent<RectTransform>();
            htRect.anchorMin = Vector2.zero; htRect.anchorMax = Vector2.one;
            htRect.sizeDelta = Vector2.zero;

            // Back button
            var backBtnGO = CreateButton(headerGO.transform, "BackButton", "<", Vector2.zero);
            ApplySprite(backBtnGO.GetComponent<Image>(), _btnCircle);
            SetButtonSize(backBtnGO, new Vector2(80, 80));
            var backRect = backBtnGO.GetComponent<RectTransform>();
            backRect.anchorMin = new Vector2(0, 1);
            backRect.anchorMax = new Vector2(0, 1);
            backRect.pivot = new Vector2(0, 1);
            backRect.anchoredPosition = new Vector2(20, -10);
            backRect.sizeDelta = new Vector2(80, 80);

            // Mode buttons layout
            var layoutGO = new GameObject("ModeLayout");
            layoutGO.transform.SetParent(screenGO.transform, false);
            var layoutRect = layoutGO.AddComponent<RectTransform>();
            layoutRect.anchorMin = new Vector2(0.08f, 0.15f);
            layoutRect.anchorMax = new Vector2(0.92f, 0.85f);
            layoutRect.sizeDelta = Vector2.zero;
            var vLayout = layoutGO.AddComponent<VerticalLayoutGroup>();
            vLayout.childAlignment = TextAnchor.MiddleCenter;
            vLayout.spacing = 32;
            vLayout.childControlWidth = true;
            vLayout.childControlHeight = false;
            vLayout.childForceExpandWidth = true;
            vLayout.childForceExpandHeight = false;

            // Modo Termo (1 palavra)
            CreateModeCard(layoutGO.transform, "TermoMode",
                "TERMO",
                "1 palavra • 6 tentativas",
                "\U0001f7e9 O modo clássico");

            // Modo Dueto (2 palavras)
            CreateModeCard(layoutGO.transform, "DuetoMode",
                "DUETO",
                "2 palavras simultâneas • 7 tentativas",
                "\U0001f7e8 Desafio duplo");

            // Modo Quartixo (4 palavras)
            CreateModeCard(layoutGO.transform, "QuartixoMode",
                "QUARTIXO",
                "4 palavras simultâneas • 9 tentativas",
                "\U0001f7e6 Para os corajosos");

            ApplyFontsToScene();
            SaveScene(scene, "ModeSelect");
        }

        /// <summary>Cria um cartão de modo de jogo com título, descrição e emoji tag.</summary>
        private static GameObject CreateModeCard(Transform parent, string name,
            string title, string description, string tag)
        {
            var cardGO = new GameObject(name);
            cardGO.transform.SetParent(parent, false);

            var cardImg = cardGO.AddComponent<Image>();
            cardImg.color = _colorPanel;
            ApplySprite(cardImg, _panelPopup);
            AddThemeBinding(cardGO, ThemeColorRole.PrimaryDark);

            var cardBtn = cardGO.AddComponent<Button>();
            cardBtn.targetGraphic = cardImg;

            var cardLE = cardGO.AddComponent<LayoutElement>();
            cardLE.preferredHeight = 160;
            cardLE.flexibleWidth = 1;

            var titleGO = new GameObject("Title");
            titleGO.transform.SetParent(cardGO.transform, false);
            var titleTMP = titleGO.AddComponent<TextMeshProUGUI>();
            titleTMP.text = title;
            titleTMP.fontSize = 40;
            titleTMP.fontStyle = FontStyles.Bold;
            titleTMP.alignment = TextAlignmentOptions.Left;
            titleTMP.color = _colorTextOnColor;
            titleTMP.raycastTarget = false;
            ApplyFont(titleTMP, _fontBold);
            AddThemeBinding(titleGO, ThemeColorRole.TextOnColor);
            var titleRect = titleGO.GetComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0.05f, 0.55f);
            titleRect.anchorMax = new Vector2(0.75f, 0.90f);
            titleRect.sizeDelta = Vector2.zero;

            var descGO = new GameObject("Description");
            descGO.transform.SetParent(cardGO.transform, false);
            var descTMP = descGO.AddComponent<TextMeshProUGUI>();
            descTMP.text = description;
            descTMP.fontSize = 18;
            descTMP.alignment = TextAlignmentOptions.Left;
            descTMP.color = _colorTextSecondary;
            descTMP.raycastTarget = false;
            ApplyFont(descTMP, _fontRegular);
            AddThemeBinding(descGO, ThemeColorRole.TextSecondary);
            var descRect = descGO.GetComponent<RectTransform>();
            descRect.anchorMin = new Vector2(0.05f, 0.32f);
            descRect.anchorMax = new Vector2(0.95f, 0.54f);
            descRect.sizeDelta = Vector2.zero;

            var tagGO = new GameObject("Tag");
            tagGO.transform.SetParent(cardGO.transform, false);
            var tagTMP = tagGO.AddComponent<TextMeshProUGUI>();
            tagTMP.text = tag;
            tagTMP.fontSize = 16;
            tagTMP.alignment = TextAlignmentOptions.Left;
            tagTMP.color = _colorTextSecondary;
            tagTMP.raycastTarget = false;
            ApplyFont(tagTMP, _fontRegular);
            AddThemeBinding(tagGO, ThemeColorRole.TextSecondary);
            var tagRect = tagGO.GetComponent<RectTransform>();
            tagRect.anchorMin = new Vector2(0.05f, 0.08f);
            tagRect.anchorMax = new Vector2(0.95f, 0.30f);
            tagRect.sizeDelta = Vector2.zero;

            // Arrow ›
            var arrowGO = new GameObject("Arrow");
            arrowGO.transform.SetParent(cardGO.transform, false);
            var arrowTMP = arrowGO.AddComponent<TextMeshProUGUI>();
            arrowTMP.text = "›";
            arrowTMP.fontSize = 60;
            arrowTMP.alignment = TextAlignmentOptions.Right;
            arrowTMP.color = _colorTextOnColor;
            arrowTMP.raycastTarget = false;
            ApplyFont(arrowTMP, _fontBold);
            AddThemeBinding(arrowGO, ThemeColorRole.TextOnColor);
            var arrowRect = arrowGO.GetComponent<RectTransform>();
            arrowRect.anchorMin = new Vector2(0.78f, 0.15f);
            arrowRect.anchorMax = new Vector2(0.95f, 0.85f);
            arrowRect.sizeDelta = Vector2.zero;

            return cardGO;
        }

        // ════════════════════════════════════════════════════
        //  Game Scene
        // ════════════════════════════════════════════════════

        private static void CreateGameScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Camera
            var camGO = new GameObject("Main Camera");
            var cam = camGO.AddComponent<Camera>();
            cam.orthographic = true; cam.orthographicSize = 5;
            cam.backgroundColor = _colorBackground;
            cam.clearFlags = CameraClearFlags.SolidColor;
            camGO.tag = "MainCamera";
            camGO.AddComponent<AudioListener>();
            AddCameraThemeBinding(camGO, ThemeColorRole.Background);

            var canvasGO = CreateCanvas("GameCanvas");

            // ── Header ──────────────────────────────────────
            var headerGO = new GameObject("Header");
            headerGO.transform.SetParent(canvasGO.transform, false);
            var headerRect = headerGO.AddComponent<RectTransform>();
            headerRect.anchorMin = new Vector2(0, 0.90f);
            headerRect.anchorMax = Vector2.one;
            headerRect.sizeDelta = Vector2.zero;

            var menuBtnGO = CreateButton(headerGO.transform, "MenuButton", "<", Vector2.zero);
            SetButtonSize(menuBtnGO, new Vector2(72, 72));
            ApplySprite(menuBtnGO.GetComponent<Image>(), _btnCircle);
            var menuBtnRect = menuBtnGO.GetComponent<RectTransform>();
            menuBtnRect.anchorMin = new Vector2(0, 1); menuBtnRect.anchorMax = new Vector2(0, 1);
            menuBtnRect.pivot = new Vector2(0, 1);
            menuBtnRect.anchoredPosition = new Vector2(20, -14);
            menuBtnRect.sizeDelta = new Vector2(72, 72);

            var titleGO = new GameObject("Title");
            titleGO.transform.SetParent(headerGO.transform, false);
            var titleTMP = titleGO.AddComponent<TextMeshProUGUI>();
            titleTMP.text = "TERMO";
            titleTMP.fontSize = 36;
            titleTMP.fontStyle = FontStyles.Bold;
            titleTMP.alignment = TextAlignmentOptions.Center;
            titleTMP.color = _colorTextPrimary;
            titleTMP.raycastTarget = false;
            ApplyFont(titleTMP, _fontBold);
            AddThemeBinding(titleGO, ThemeColorRole.TextPrimary);
            var titleRect = titleGO.GetComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0.2f, 0.2f);
            titleRect.anchorMax = new Vector2(0.8f, 0.9f);
            titleRect.sizeDelta = Vector2.zero;

            var helpBtnGO = CreateButton(headerGO.transform, "HelpButton", "?", Vector2.zero);
            SetButtonSize(helpBtnGO, new Vector2(72, 72));
            ApplySprite(helpBtnGO.GetComponent<Image>(), _btnCircle);
            var helpBtnRect = helpBtnGO.GetComponent<RectTransform>();
            helpBtnRect.anchorMin = new Vector2(1, 1); helpBtnRect.anchorMax = new Vector2(1, 1);
            helpBtnRect.pivot = new Vector2(1, 1);
            helpBtnRect.anchoredPosition = new Vector2(-20, -14);
            helpBtnRect.sizeDelta = new Vector2(72, 72);

            // Separator line
            var sepGO = new GameObject("Separator");
            sepGO.transform.SetParent(canvasGO.transform, false);
            var sepImg = sepGO.AddComponent<Image>();
            sepImg.color = _colorLetterAbsent;
            AddThemeBinding(sepGO, ThemeColorRole.LetterAbsent);
            var sepRect = sepGO.GetComponent<RectTransform>();
            sepRect.anchorMin = new Vector2(0, 0.895f);
            sepRect.anchorMax = new Vector2(1, 0.9f);
            sepRect.sizeDelta = Vector2.zero;

            // ── GuessBoard (6 rows × 5 cols) ────────────────
            var boardGO = new GameObject("GuessBoard");
            boardGO.transform.SetParent(canvasGO.transform, false);
            var boardRect = boardGO.GetComponent<RectTransform>() ?? boardGO.AddComponent<RectTransform>();
            boardRect.anchorMin = new Vector2(0.05f, 0.42f);
            boardRect.anchorMax = new Vector2(0.95f, 0.88f);
            boardRect.sizeDelta = Vector2.zero;

            var boardGrid = boardGO.AddComponent<GridLayoutGroup>();
            boardGrid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            boardGrid.constraintCount = 5;
            boardGrid.spacing = new Vector2(8, 8);
            boardGrid.childAlignment = TextAnchor.MiddleCenter;
            boardGrid.cellSize = new Vector2(100, 100);

            // 6 × 5 letter cells
            for (int row = 0; row < 6; row++)
            {
                for (int col = 0; col < 5; col++)
                {
                    var cellGO = new GameObject($"Cell_{row}_{col}");
                    cellGO.transform.SetParent(boardGO.transform, false);
                    var cellImg = cellGO.AddComponent<Image>();
                    cellImg.color = _colorLetterUnused;
                    ApplySprite(cellImg, _cellBg);
                    AddThemeBinding(cellGO, ThemeColorRole.LetterUnused);

                    var letterGO = new GameObject("Letter");
                    letterGO.transform.SetParent(cellGO.transform, false);
                    var letterTMP = letterGO.AddComponent<TextMeshProUGUI>();
                    letterTMP.text = "";
                    letterTMP.fontSize = 48;
                    letterTMP.fontStyle = FontStyles.Bold;
                    letterTMP.alignment = TextAlignmentOptions.Center;
                    letterTMP.color = _colorTextPrimary;
                    letterTMP.raycastTarget = false;
                    ApplyFont(letterTMP, _fontBold);
                    AddThemeBinding(letterGO, ThemeColorRole.TextPrimary);
                    var letterRect = letterGO.GetComponent<RectTransform>();
                    letterRect.anchorMin = Vector2.zero;
                    letterRect.anchorMax = Vector2.one;
                    letterRect.sizeDelta = Vector2.zero;
                }
            }

            // ── Current input display ────────────────────────
            var inputDisplayGO = new GameObject("InputDisplay");
            inputDisplayGO.transform.SetParent(canvasGO.transform, false);
            var inputRect = inputDisplayGO.AddComponent<RectTransform>();
            inputRect.anchorMin = new Vector2(0.05f, 0.37f);
            inputRect.anchorMax = new Vector2(0.95f, 0.41f);
            inputRect.sizeDelta = Vector2.zero;
            var inputHLayout = inputDisplayGO.AddComponent<HorizontalLayoutGroup>();
            inputHLayout.spacing = 4;
            inputHLayout.childAlignment = TextAnchor.MiddleCenter;
            inputHLayout.childControlWidth = false;
            inputHLayout.childControlHeight = false;
            inputHLayout.childForceExpandWidth = false;
            inputHLayout.childForceExpandHeight = false;

            var inputLabelGO = new GameObject("Label");
            inputLabelGO.transform.SetParent(inputDisplayGO.transform, false);
            var inputLabelTMP = inputLabelGO.AddComponent<TextMeshProUGUI>();
            inputLabelTMP.text = "Digite: _____";
            inputLabelTMP.fontSize = 22;
            inputLabelTMP.alignment = TextAlignmentOptions.Center;
            inputLabelTMP.color = _colorTextSecondary;
            inputLabelTMP.raycastTarget = false;
            ApplyFont(inputLabelTMP, _fontRegular);
            AddThemeBinding(inputLabelGO, ThemeColorRole.TextSecondary);
            var inputLabelRect = inputLabelGO.GetComponent<RectTransform>();
            inputLabelRect.sizeDelta = new Vector2(600, 40);

            // ── Keyboard ─────────────────────────────────────
            var keyboardGO = new GameObject("Keyboard");
            keyboardGO.transform.SetParent(canvasGO.transform, false);
            var kbRect = keyboardGO.GetComponent<RectTransform>() ?? keyboardGO.AddComponent<RectTransform>();
            kbRect.anchorMin = new Vector2(0.01f, 0.01f);
            kbRect.anchorMax = new Vector2(0.99f, 0.36f);
            kbRect.sizeDelta = Vector2.zero;

            var kbLayout = keyboardGO.AddComponent<VerticalLayoutGroup>();
            kbLayout.spacing = 6;
            kbLayout.childAlignment = TextAnchor.MiddleCenter;
            kbLayout.childControlWidth = false;
            kbLayout.childControlHeight = false;
            kbLayout.childForceExpandWidth = false;
            kbLayout.childForceExpandHeight = false;
            kbLayout.padding = new RectOffset(4, 4, 4, 4);

            // Row 0: Q W E R T Y U I O P
            string[] row0 = { "Q", "W", "E", "R", "T", "Y", "U", "I", "O", "P" };
            // Row 1: A S D F G H J K L
            string[] row1 = { "A", "S", "D", "F", "G", "H", "J", "K", "L" };
            // Row 2: ENTER Z X C V B N M ⌫
            string[] row2 = { "ENTER", "Z", "X", "C", "V", "B", "N", "M", "\u232b" };

            string[][] rows = { row0, row1, row2 };
            for (int r = 0; r < rows.Length; r++)
            {
                var rowGO = new GameObject($"Row{r}");
                rowGO.transform.SetParent(keyboardGO.transform, false);
                var rowHLayout = rowGO.AddComponent<HorizontalLayoutGroup>();
                rowHLayout.spacing = 5;
                rowHLayout.childAlignment = TextAnchor.MiddleCenter;
                rowHLayout.childControlWidth = false;
                rowHLayout.childControlHeight = false;
                rowHLayout.childForceExpandWidth = false;
                rowHLayout.childForceExpandHeight = false;
                var rowRect = rowGO.GetComponent<RectTransform>();
                rowRect.sizeDelta = new Vector2(1050, 90);

                foreach (var key in rows[r])
                {
                    bool isWide = (key == "ENTER" || key == "\u232b");
                    var keyGO = new GameObject($"Key_{key}");
                    keyGO.transform.SetParent(rowGO.transform, false);
                    var keyImg = keyGO.AddComponent<Image>();
                    keyImg.color = _colorLetterUnused;
                    ApplySprite(keyImg, _cellBg);
                    AddThemeBinding(keyGO, ThemeColorRole.LetterUnused);
                    var keyBtn = keyGO.AddComponent<Button>();
                    keyBtn.targetGraphic = keyImg;
                    var keyRect = keyGO.GetComponent<RectTransform>();
                    keyRect.sizeDelta = isWide ? new Vector2(150, 86) : new Vector2(96, 86);

                    var keyLabelGO = new GameObject("Label");
                    keyLabelGO.transform.SetParent(keyGO.transform, false);
                    var keyLabelTMP = keyLabelGO.AddComponent<TextMeshProUGUI>();
                    keyLabelTMP.text = key;
                    keyLabelTMP.fontSize = isWide ? 18 : 28;
                    keyLabelTMP.fontStyle = FontStyles.Bold;
                    keyLabelTMP.alignment = TextAlignmentOptions.Center;
                    keyLabelTMP.color = _colorTextPrimary;
                    keyLabelTMP.raycastTarget = false;
                    ApplyFont(keyLabelTMP, _fontBold);
                    AddThemeBinding(keyLabelGO, ThemeColorRole.TextPrimary);
                    var klRect = keyLabelGO.GetComponent<RectTransform>();
                    klRect.anchorMin = Vector2.zero; klRect.anchorMax = Vector2.one;
                    klRect.sizeDelta = Vector2.zero;
                }
            }

            // ── WinPopup (hidden) ───────────────────────────
            var winPopupGO = CreatePopupPanel(canvasGO.transform, "WinPopup",
                new Vector2(0.07f, 0.25f), new Vector2(0.93f, 0.78f));
            winPopupGO.SetActive(false);
            var winPanelTf = (RectTransform)winPopupGO.transform.Find("PopupPanel");

            var winTitleGO = CreateLabel(winPanelTf, "Title", "\U0001f38a Parabéns!", 38, TextAlignmentOptions.Center);
            winTitleGO.GetComponent<TMP_Text>().color = _colorTextPrimary;
            AddThemeBinding(winTitleGO, ThemeColorRole.TextPrimary);
            SetAnchorStretch(winTitleGO, new Vector2(0.05f, 0.74f), new Vector2(0.95f, 0.96f));

            var winWordGO = CreateLabel(winPanelTf, "Word", "TERRA", 52, TextAlignmentOptions.Center);
            winWordGO.GetComponent<TMP_Text>().fontStyle = FontStyles.Bold;
            winWordGO.GetComponent<TMP_Text>().color = _colorLetterCorrect;
            SetAnchorStretch(winWordGO, new Vector2(0.1f, 0.54f), new Vector2(0.9f, 0.74f));

            var winMsgGO = CreateLabel(winPanelTf, "Message", "Em 4 tentativas!", 22, TextAlignmentOptions.Center);
            winMsgGO.GetComponent<TMP_Text>().color = _colorTextSecondary;
            AddThemeBinding(winMsgGO, ThemeColorRole.TextSecondary);
            SetAnchorStretch(winMsgGO, new Vector2(0.1f, 0.42f), new Vector2(0.9f, 0.54f));

            var winShareBtnGO = CreateButton(winPanelTf, "ShareButton", "COMPARTILHAR", Vector2.zero);
            SetAnchorStretch(winShareBtnGO, new Vector2(0.1f, 0.24f), new Vector2(0.9f, 0.38f));

            var winMenuBtnGO = CreateButton(winPanelTf, "MenuButton", "MENU PRINCIPAL", Vector2.zero);
            ApplySecondaryButtonStyle(winMenuBtnGO);
            SetAnchorStretch(winMenuBtnGO, new Vector2(0.1f, 0.06f), new Vector2(0.9f, 0.20f));

            // ── LosePopup (hidden) ──────────────────────────
            var losePopupGO = CreatePopupPanel(canvasGO.transform, "LosePopup",
                new Vector2(0.07f, 0.25f), new Vector2(0.93f, 0.78f));
            losePopupGO.SetActive(false);
            var losePanelTf = (RectTransform)losePopupGO.transform.Find("PopupPanel");

            var loseTitleGO = CreateLabel(losePanelTf, "Title", "Que pena...", 38, TextAlignmentOptions.Center);
            loseTitleGO.GetComponent<TMP_Text>().color = _colorTextPrimary;
            AddThemeBinding(loseTitleGO, ThemeColorRole.TextPrimary);
            SetAnchorStretch(loseTitleGO, new Vector2(0.05f, 0.74f), new Vector2(0.95f, 0.96f));

            var loseWordGO = CreateLabel(losePanelTf, "Word", "TERRA", 52, TextAlignmentOptions.Center);
            loseWordGO.GetComponent<TMP_Text>().fontStyle = FontStyles.Bold;
            loseWordGO.GetComponent<TMP_Text>().color = _colorLetterAbsent;
            SetAnchorStretch(loseWordGO, new Vector2(0.1f, 0.54f), new Vector2(0.9f, 0.74f));

            var loseMsgGO = CreateLabel(losePanelTf, "Message", "A palavra era:", 22, TextAlignmentOptions.Center);
            loseMsgGO.GetComponent<TMP_Text>().color = _colorTextSecondary;
            AddThemeBinding(loseMsgGO, ThemeColorRole.TextSecondary);
            SetAnchorStretch(loseMsgGO, new Vector2(0.1f, 0.42f), new Vector2(0.9f, 0.54f));

            var loseShareBtnGO = CreateButton(losePanelTf, "ShareButton", "COMPARTILHAR", Vector2.zero);
            SetAnchorStretch(loseShareBtnGO, new Vector2(0.1f, 0.24f), new Vector2(0.9f, 0.38f));

            var loseMenuBtnGO = CreateButton(losePanelTf, "MenuButton", "MENU PRINCIPAL", Vector2.zero);
            ApplySecondaryButtonStyle(loseMenuBtnGO);
            SetAnchorStretch(loseMenuBtnGO, new Vector2(0.1f, 0.06f), new Vector2(0.9f, 0.20f));

            // ── GameplayController placeholder ──────────────
            var gpGO = new GameObject("GameplayController");
            gpGO.transform.SetParent(canvasGO.transform, false);

            ApplyFontsToScene();
            SaveScene(scene, "Game");
        }

        // ════════════════════════════════════════════════════
        //  UI Factory Helpers
        // ════════════════════════════════════════════════════

        private static GameObject CreateCanvas(string name)
        {
            var go = new GameObject(name);
            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 0;

            var scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920);
            scaler.matchWidthOrHeight = 0.5f;

            go.AddComponent<GraphicRaycaster>();

            if (Object.FindAnyObjectByType<EventSystem>() == null)
            {
                var esGO = new GameObject("EventSystem");
                esGO.AddComponent<EventSystem>();
                esGO.AddComponent<InputSystemUIInputModule>();
            }

            return go;
        }

        private static GameObject CreateScreen(Transform parent, string name)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>();
            img.color = _colorBackground;
            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.sizeDelta = Vector2.zero;
            AddThemeBinding(go, ThemeColorRole.Background);
            return go;
        }

        /// <summary>
        /// Cria um overlay escuro de popup com um PopupPanel filho centralizado.
        /// </summary>
        private static GameObject CreatePopupPanel(Transform parent, string name,
            Vector2 panelAnchorMin, Vector2 panelAnchorMax)
        {
            var overlayGO = new GameObject(name);
            overlayGO.transform.SetParent(parent, false);
            var overlayImg = overlayGO.AddComponent<Image>();
            overlayImg.color = _colorOverlay;
            AddThemeBinding(overlayGO, ThemeColorRole.Overlay);
            var overlayRect = overlayGO.GetComponent<RectTransform>();
            overlayRect.anchorMin = Vector2.zero;
            overlayRect.anchorMax = Vector2.one;
            overlayRect.sizeDelta = Vector2.zero;

            var panelGO = new GameObject("PopupPanel");
            panelGO.transform.SetParent(overlayGO.transform, false);
            var panelImg = panelGO.AddComponent<Image>();
            panelImg.color = _colorBackground;
            ApplySprite(panelImg, _panelPopup);
            AddThemeBinding(panelGO, ThemeColorRole.Background);
            var panelRect = panelGO.AddComponent<RectTransform>();
            panelRect.anchorMin = panelAnchorMin;
            panelRect.anchorMax = panelAnchorMax;
            panelRect.sizeDelta = Vector2.zero;
            panelRect.anchoredPosition = Vector2.zero;

            return overlayGO;
        }

        private static GameObject CreateButton(Transform parent, string labelText,
            string text, Vector2 position) => CreateButton(parent, labelText, text, position, true);

        private static GameObject CreateButton(Transform parent, string name,
            string text, Vector2 position, bool _ = true)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>();
            img.color = _colorPrimary;
            ApplySprite(img, _btnPrimary);
            AddThemeBinding(go, ThemeColorRole.Primary);
            var btn = go.AddComponent<Button>();
            btn.targetGraphic = img;
            var rect = go.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(400, 70);
            rect.anchoredPosition = position;

            var labelGO = new GameObject("Label");
            labelGO.transform.SetParent(go.transform, false);
            var labelTMP = labelGO.AddComponent<TextMeshProUGUI>();
            labelTMP.text = text;
            labelTMP.fontSize = 26;
            labelTMP.fontStyle = FontStyles.Bold;
            labelTMP.alignment = TextAlignmentOptions.Center;
            labelTMP.color = _colorTextOnColor;
            labelTMP.raycastTarget = false;
            ApplyFont(labelTMP, _fontBold);
            AddThemeBinding(labelGO, ThemeColorRole.TextOnColor);
            var lRect = labelGO.GetComponent<RectTransform>();
            lRect.anchorMin = Vector2.zero; lRect.anchorMax = Vector2.one;
            lRect.sizeDelta = Vector2.zero;

            return go;
        }

        private static void ApplySecondaryButtonStyle(GameObject btnGO)
        {
            var img = btnGO.GetComponent<Image>();
            if (img != null)
            {
                img.color = _colorLetterAbsent;
                var binding = btnGO.GetComponent<ThemeColorBinding>();
                if (binding != null) binding.role = ThemeColorRole.LetterAbsent;
            }
        }

        private static GameObject CreateLabel(Transform parent, string name,
            string text, int fontSize, TextAlignmentOptions alignment)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var tmp = go.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.alignment = alignment;
            tmp.color = _colorTextPrimary;
            tmp.raycastTarget = false;
            ApplyFont(tmp, _fontRegular);
            go.AddComponent<RectTransform>();
            return go;
        }

        private static void SetButtonSize(GameObject btnGO, Vector2 size)
        {
            var rect = btnGO.GetComponent<RectTransform>();
            if (rect != null) rect.sizeDelta = size;
        }

        private static void SetButtonLayoutElement(GameObject btnGO, float height)
        {
            var rect = btnGO.GetComponent<RectTransform>();
            if (rect != null) rect.sizeDelta = new Vector2(0, height);
            var le = btnGO.AddComponent<LayoutElement>();
            le.preferredHeight = height;
            le.flexibleWidth = 1;
        }

        private static void SetAnchorStretch(GameObject go, Vector2 anchorMin, Vector2 anchorMax)
        {
            var rect = go.GetComponent<RectTransform>();
            if (rect == null) return;
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = Vector2.zero;
        }

        private static void AddSpacer(Transform parent, float height)
        {
            var go = new GameObject("Spacer");
            go.transform.SetParent(parent, false);
            go.AddComponent<RectTransform>();
            var le = go.AddComponent<LayoutElement>();
            le.preferredHeight = height;
        }

        private static void ApplySprite(Image img, Sprite sprite)
        {
            if (img == null || sprite == null) return;
            img.sprite = sprite;
            img.type = Image.Type.Sliced;
        }

        private static void ApplyFont(TMP_Text tmp, TMP_FontAsset font)
        {
            if (tmp != null && font != null) tmp.font = font;
        }

        private static void ApplyFontsToScene()
        {
            if (_fontRegular == null) return;
            var allTexts = Object.FindObjectsByType<TMP_Text>(FindObjectsSortMode.None);
            foreach (var t in allTexts)
            {
                if (t.font == null) t.font = _fontRegular;
            }
        }

        // ── Theme Bindings ──────────────────────────────────

        private static void AddThemeBinding(GameObject go, ThemeColorRole role)
        {
            var binding = go.AddComponent<ThemeColorBinding>();
            binding.role = role;
            binding.keepThemeAlpha = true;
        }

        private static void AddCameraThemeBinding(GameObject camGO, ThemeColorRole role)
        {
            var binding = camGO.AddComponent<CameraThemeBinding>();
            binding.role = role;
        }

        // ── Save ────────────────────────────────────────────

        private static void SaveScene(UnityEngine.SceneManagement.Scene scene, string sceneName)
        {
            if (!AssetDatabase.IsValidFolder(SCENES_PATH))
                System.IO.Directory.CreateDirectory(SCENES_PATH);
            AssetDatabase.Refresh();

            string path = $"{SCENES_PATH}/{sceneName}.unity";
            EditorSceneManager.SaveScene(scene, path);
            Debug.Log($"[SceneCreator] Cena salva: {path}");
        }

        // ── Reflection Wire ─────────────────────────────────

        private static void Wire(object target, string fieldName, object value)
        {
            if (target == null) return;
            var type = target.GetType();
            var field = type.GetField(fieldName,
                BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance);
            while (field == null && type.BaseType != null)
            {
                type = type.BaseType;
                field = type.GetField(fieldName,
                    BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance);
            }
            if (field != null)
                field.SetValue(target, value);
            else
                Debug.LogWarning($"[SceneCreator] Campo '{fieldName}' não encontrado em {target.GetType().Name}");
        }
    }
}
