using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using System.IO;

/// <summary>
/// Builds all ArExperience scenes from the Unity menu.
/// Menu: ArExperience → Build All Scenes
/// </summary>
public static class SceneBuilder
{
    const string SCENES_PATH = "Assets/Scenes";

    [MenuItem("ArExperience/Build All Scenes")]
    public static void BuildAllScenes()
    {
        if (!Directory.Exists(SCENES_PATH))
            Directory.CreateDirectory(SCENES_PATH);

        BuildBootstrapScene();
        BuildLoginScene();
        BuildMainMenuScene();
        BuildARScene();

        UpdateBuildSettings();

        AssetDatabase.Refresh();
        Debug.Log("✅ All ArExperience scenes created successfully!");
        EditorUtility.DisplayDialog("Done!", "All 4 scenes created in Assets/Scenes/\n\nBootstrapScene\nLoginScene\nMainMenuScene\nARScene", "OK");
    }

    // ─────────────────────────────────────────────────────────────────────────
    // BOOTSTRAP SCENE
    // ─────────────────────────────────────────────────────────────────────────
    static void BuildBootstrapScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // Loading label
        var canvasGO = CreateCanvas("LoadingCanvas");
        var bg = AddPanel(canvasGO, "Background", new Color(0.1f, 0.1f, 0.15f));
        var label = CreateTMPText(bg, "LoadingText", "Iniciando...", 36, TextAnchor.MiddleCenter);
        StretchFull(label.GetComponent<RectTransform>());

        // Manager GameObject — holds all singleton managers
        var managers = new GameObject("AppManagers");

        AddComponent<ArExperience.Firebase.FirebaseManager>(managers);
        AddComponent<ArExperience.Firebase.FirestoreService>(managers);
        AddComponent<ArExperience.Auth.SessionManager>(managers);
        AddComponent<ArExperience.Auth.LoginManager>(managers);
        AddComponent<ArExperience.Auth.RegisterManager>(managers);
        AddComponent<ArExperience.Experiences.ExperienceManager>(managers);
        AddComponent<ArExperience.Experiences.AddressableDownloader>(managers);
        AddComponent<ArExperience.Experiences.ExperienceLoader>(managers);
        AddComponent<ArExperience.AppBootstrapper>(managers);

        EditorSceneManager.SaveScene(scene, $"{SCENES_PATH}/BootstrapScene.unity");
        Debug.Log("  BootstrapScene created.");
    }

    // ─────────────────────────────────────────────────────────────────────────
    // LOGIN SCENE
    // ─────────────────────────────────────────────────────────────────────────
    static void BuildLoginScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        CreateEventSystem();

        // Camera
        var cam = new GameObject("UICamera");
        var c = cam.AddComponent<Camera>();
        c.clearFlags = CameraClearFlags.SolidColor;
        c.backgroundColor = new Color(0.05f, 0.05f, 0.05f);
        cam.tag = "MainCamera";

        // SceneBootstrap
        new GameObject("SceneBootstrap").AddComponent<ArExperience.SceneBootstrap>();

        var canvasGO = CreateCanvas("UICanvas");

        // ── Login Panel ────────────────────────────────────────────────────
        var bgColor   = new Color(0.05f, 0.05f, 0.05f);
        var cardColor = new Color(0.1f, 0.1f, 0.1f);
        var cyan      = new Color(0f, 0.85f, 0.85f);

        var loginPanel = AddPanel(canvasGO, "LoginPanel", bgColor);

        // Logo / Title
        var logo = CreateTMPText(loginPanel, "Title", "AR EXPERIENCE", 48, TextAnchor.UpperCenter);
        logo.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 340);
        logo.GetComponent<RectTransform>().sizeDelta = new Vector2(900, 70);
        logo.GetComponent<TMP_Text>().fontStyle = FontStyles.Bold;
        logo.GetComponent<TMP_Text>().color = cyan;

        var subtitle = CreateTMPText(loginPanel, "Subtitle", "Inicia sesion para continuar", 22, TextAnchor.UpperCenter);
        subtitle.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 275);
        subtitle.GetComponent<RectTransform>().sizeDelta = new Vector2(900, 40);
        subtitle.GetComponent<TMP_Text>().color = new Color(0.5f, 0.5f, 0.5f);

        // Divider
        var div = CreateUIElement(loginPanel, "Divider", new Vector2(0, 240), new Vector2(900, 2));
        div.AddComponent<Image>().color = cyan;

        // Card
        var card = CreateUIElement(loginPanel, "Card", new Vector2(0, 60), new Vector2(900, 400));
        card.AddComponent<Image>().color = cardColor;

        var emailLabel = CreateTMPText(card, "EmailLabel", "CORREO ELECTRONICO", 16, TextAnchor.UpperLeft);
        emailLabel.GetComponent<RectTransform>().anchoredPosition = new Vector2(-380, 170);
        emailLabel.GetComponent<RectTransform>().sizeDelta = new Vector2(700, 30);
        emailLabel.GetComponent<TMP_Text>().color = cyan;

        var emailInput = CreateInputField(card, "EmailInput", "ejemplo@correo.com", new Vector2(0, 110));

        var passLabel = CreateTMPText(card, "PassLabel", "CONTRASENA", 16, TextAnchor.UpperLeft);
        passLabel.GetComponent<RectTransform>().anchoredPosition = new Vector2(-380, 40);
        passLabel.GetComponent<RectTransform>().sizeDelta = new Vector2(700, 30);
        passLabel.GetComponent<TMP_Text>().color = cyan;

        var passInput = CreateInputField(card, "PasswordInput", "••••••••", new Vector2(0, -20));

        var feedback = CreateTMPText(card, "FeedbackText", "", 18, TextAnchor.MiddleCenter);
        feedback.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -110);
        feedback.GetComponent<TMP_Text>().color = new Color(1f, 0.3f, 0.3f);

        var loading = CreateLoadingIndicator(card, new Vector2(0, -150));

        // Buttons
        var loginBtn    = CreateStyledButton(loginPanel, "LoginButton",    "Iniciar Sesion",          "", new Vector2(0, -200), cyan, true);
        var registerBtn = CreateStyledButton(loginPanel, "RegisterButton", "Crear cuenta nueva",      "", new Vector2(0, -320), cardColor, false);

        var forgotBtn = CreateUIElement(loginPanel, "ForgotButton", new Vector2(0, -415), new Vector2(700, 50));
        forgotBtn.AddComponent<Image>().color = new Color(0, 0, 0, 0);
        forgotBtn.AddComponent<Button>();
        var forgotTxt = CreateTMPText(forgotBtn, "Text", "Olvide mi contrasena", 20, TextAnchor.MiddleCenter);
        StretchFull(forgotTxt.GetComponent<RectTransform>());
        forgotTxt.GetComponent<TMP_Text>().color = new Color(0.5f, 0.5f, 0.5f);

        var loginView = loginPanel.AddComponent<ArExperience.UI.LoginView>();
        AssignPrivateField(loginView, "emailInput",           emailInput.GetComponent<TMP_InputField>());
        AssignPrivateField(loginView, "passwordInput",        passInput.GetComponent<TMP_InputField>());
        AssignPrivateField(loginView, "loginButton",          loginBtn.GetComponent<Button>());
        AssignPrivateField(loginView, "registerButton",       registerBtn.GetComponent<Button>());
        AssignPrivateField(loginView, "forgotPasswordButton", forgotBtn.GetComponent<Button>());
        AssignPrivateField(loginView, "feedbackText",         feedback.GetComponent<TMP_Text>());
        AssignPrivateField(loginView, "loadingIndicator",     loading);

        // ── Register Panel ─────────────────────────────────────────────────
        var registerPanel = AddPanel(canvasGO, "RegisterPanel", new Color(0.12f, 0.12f, 0.18f));
        registerPanel.SetActive(false);

        CreateTMPText(registerPanel, "Title", "Crear Cuenta", 40, TextAnchor.UpperCenter)
            .GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 180);

        var regEmail    = CreateInputField(registerPanel, "EmailInput",           "Correo electrónico", new Vector2(0, 80));
        var regPass     = CreateInputField(registerPanel, "PasswordInput",        "Contraseña",          new Vector2(0, 20));
        var regConfirm  = CreateInputField(registerPanel, "ConfirmPasswordInput", "Confirmar contraseña",new Vector2(0, -40));

        var regBtn      = CreateButton(registerPanel, "RegisterButton", "Crear Cuenta", new Vector2(0, -110), new Color(0.2f, 0.6f, 1f));
        var backBtn     = CreateButton(registerPanel, "BackButton",     "← Volver",     new Vector2(0, -170), new Color(0.3f, 0.3f, 0.3f));

        var regFeedback = CreateTMPText(registerPanel, "FeedbackText", "", 18, TextAnchor.MiddleCenter);
        regFeedback.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -220);
        regFeedback.GetComponent<TMP_Text>().color = Color.red;

        var regLoading  = CreateLoadingIndicator(registerPanel, new Vector2(0, -260));

        var registerView = registerPanel.AddComponent<ArExperience.UI.RegisterView>();
        AssignPrivateField(registerView, "emailInput",           regEmail.GetComponent<TMP_InputField>());
        AssignPrivateField(registerView, "passwordInput",        regPass.GetComponent<TMP_InputField>());
        AssignPrivateField(registerView, "confirmPasswordInput", regConfirm.GetComponent<TMP_InputField>());
        AssignPrivateField(registerView, "registerButton",       regBtn.GetComponent<Button>());
        AssignPrivateField(registerView, "backButton",           backBtn.GetComponent<Button>());
        AssignPrivateField(registerView, "feedbackText",         regFeedback.GetComponent<TMP_Text>());
        AssignPrivateField(registerView, "loadingIndicator",     regLoading);
        AssignPrivateField(registerView, "loginPanel",           loginPanel);

        AssignPrivateField(loginView, "loginPanel",   loginPanel);
        AssignPrivateField(loginView, "registerView", registerView);

        EditorSceneManager.SaveScene(scene, $"{SCENES_PATH}/LoginScene.unity");
        Debug.Log("  LoginScene created.");
    }

    // ─────────────────────────────────────────────────────────────────────────
    // MAIN MENU SCENE
    // ─────────────────────────────────────────────────────────────────────────
    static void BuildMainMenuScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // Camera
        var cam = new GameObject("UICamera");
        var c = cam.AddComponent<Camera>();
        c.clearFlags = CameraClearFlags.SolidColor;
        c.backgroundColor = new Color(0.07f, 0.07f, 0.12f);
        cam.tag = "MainCamera";

        CreateEventSystem();
        var canvasGO = CreateCanvas("UICanvas");

        // SceneBootstrap — initializes managers when entering this scene directly in Editor
        var bootstrapGO = new GameObject("SceneBootstrap");
        bootstrapGO.AddComponent<ArExperience.SceneBootstrap>();

        // Colors — Minimalist dark theme
        var bgColor      = new Color(0.05f, 0.05f, 0.05f);   // near black
        var cardColor    = new Color(0.1f,  0.1f,  0.1f);    // dark gray card
        var accentCyan   = new Color(0f,    0.85f, 0.85f);   // cyan accent
        var accentWhite  = Color.white;
        var dimGray      = new Color(0.35f, 0.35f, 0.35f);

        // ── Main Menu Panel ────────────────────────────────────────────────
        var menuPanel = AddPanel(canvasGO, "MainMenuPanel", bgColor);

        // Top title
        var appTitle = CreateTMPText(menuPanel, "AppTitle", "AR EXPERIENCE", 44, TextAnchor.UpperCenter);
        var atrt = appTitle.GetComponent<RectTransform>();
        atrt.anchoredPosition = new Vector2(0, 380);
        atrt.sizeDelta = new Vector2(900, 70);
        appTitle.GetComponent<TMP_Text>().fontStyle = FontStyles.Bold;
        appTitle.GetComponent<TMP_Text>().color = accentCyan;

        // Divider line
        var divider = CreateUIElement(menuPanel, "Divider", new Vector2(0, 320), new Vector2(900, 2));
        divider.AddComponent<Image>().color = accentCyan;

        // User card
        var userCard = CreateUIElement(menuPanel, "UserCard", new Vector2(0, 215), new Vector2(900, 120));
        userCard.AddComponent<Image>().color = cardColor;

        var welcome = CreateTMPText(userCard, "WelcomeText", "Bienvenido", 28, TextAnchor.MiddleLeft);
        var wrt = welcome.GetComponent<RectTransform>();
        wrt.anchorMin = new Vector2(0, 0.5f); wrt.anchorMax = Vector2.one;
        wrt.offsetMin = new Vector2(25, 0); wrt.offsetMax = new Vector2(-20, 0);
        welcome.GetComponent<TMP_Text>().fontStyle = FontStyles.Bold;
        welcome.GetComponent<TMP_Text>().color = accentWhite;

        var count = CreateTMPText(userCard, "UnlockedCountText", "0 experiencias desbloqueadas", 20, TextAnchor.MiddleLeft);
        var crt = count.GetComponent<RectTransform>();
        crt.anchorMin = Vector2.zero; crt.anchorMax = new Vector2(1, 0.5f);
        crt.offsetMin = new Vector2(25, 0); crt.offsetMax = new Vector2(-20, 0);
        count.GetComponent<TMP_Text>().color = accentCyan;

        // Buttons
        var expBtn    = CreateStyledButton(menuPanel, "MyExperiencesButton", "Mis Experiencias",
                        "Accede a tus experiencias AR desbloqueadas",
                        new Vector2(0, 50), accentCyan, true);

        var redeemBtn = CreateStyledButton(menuPanel, "RedeemCodeButton", "Canjear Codigo",
                        "Ingresa un codigo para desbloquear nueva experiencia",
                        new Vector2(0, -90), cardColor, false);

        var signOutBtn = CreateStyledButton(menuPanel, "SignOutButton", "Cerrar Sesion",
                        "", new Vector2(0, -230), new Color(0.15f, 0.05f, 0.05f), false);
        signOutBtn.GetComponentInChildren<TMP_Text>().color = new Color(1f, 0.35f, 0.35f);

        // ── Redeem Code Panel ──────────────────────────────────────────────
        var redeemPanel = AddPanel(canvasGO, "RedeemCodePanel", bgColor);
        redeemPanel.SetActive(false);

        var redeemTitleGO = CreateTMPText(redeemPanel, "Title", "CANJEAR CODIGO", 40, TextAnchor.UpperCenter);
        redeemTitleGO.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 380);
        redeemTitleGO.GetComponent<RectTransform>().sizeDelta = new Vector2(900, 60);
        redeemTitleGO.GetComponent<TMP_Text>().fontStyle = FontStyles.Bold;
        redeemTitleGO.GetComponent<TMP_Text>().color = accentCyan;

        var divider2 = CreateUIElement(redeemPanel, "Divider", new Vector2(0, 325), new Vector2(900, 2));
        divider2.AddComponent<Image>().color = accentCyan;

        var codeCard = CreateUIElement(redeemPanel, "CodeCard", new Vector2(0, 150), new Vector2(900, 260));
        codeCard.AddComponent<Image>().color = cardColor;

        var codeHint = CreateTMPText(codeCard, "Hint", "Ingresa el codigo que recibiste", 20, TextAnchor.MiddleCenter);
        codeHint.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 85);
        codeHint.GetComponent<TMP_Text>().color = dimGray;

        var codeInput = CreateInputField(codeCard, "CodeInput", "Ej: EARTH2026", new Vector2(0, 10));

        var redeemFb = CreateTMPText(codeCard, "FeedbackText", "", 20, TextAnchor.MiddleCenter);
        redeemFb.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -90);

        var redeemLoad = CreateLoadingIndicator(codeCard, new Vector2(0, -90));

        var confirmBtn = CreateStyledButton(redeemPanel, "RedeemButton", "Canjear",
                        "", new Vector2(0, -110), accentCyan, true);

        var redeemBack = CreateStyledButton(redeemPanel, "BackButton", "Volver",
                        "", new Vector2(0, -235), cardColor, false);

        var redeemView = redeemPanel.AddComponent<ArExperience.UI.RedeemCodeView>();
        AssignPrivateField(redeemView, "codeInput",        codeInput.GetComponent<TMP_InputField>());
        AssignPrivateField(redeemView, "redeemButton",     confirmBtn.GetComponent<Button>());
        AssignPrivateField(redeemView, "backButton",       redeemBack.GetComponent<Button>());
        AssignPrivateField(redeemView, "feedbackText",     redeemFb.GetComponent<TMP_Text>());
        AssignPrivateField(redeemView, "loadingIndicator", redeemLoad);
        AssignPrivateField(redeemView, "mainMenuPanel",    menuPanel);

        // ── Experience Library Panel ───────────────────────────────────────
        var libraryPanel = AddPanel(canvasGO, "ExperienceLibraryPanel", bgColor);
        libraryPanel.SetActive(false);

        var libTitleGO = CreateTMPText(libraryPanel, "Title", "MIS EXPERIENCIAS", 40, TextAnchor.UpperCenter);
        libTitleGO.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 380);
        libTitleGO.GetComponent<RectTransform>().sizeDelta = new Vector2(900, 60);
        libTitleGO.GetComponent<TMP_Text>().fontStyle = FontStyles.Bold;
        libTitleGO.GetComponent<TMP_Text>().color = accentCyan;

        var divider3 = CreateUIElement(libraryPanel, "Divider", new Vector2(0, 325), new Vector2(900, 2));
        divider3.AddComponent<Image>().color = accentCyan;

        var emptyLbl = CreateTMPText(libraryPanel, "EmptyLabel",
            "No tienes experiencias desbloqueadas.\nCanjea un codigo para comenzar.", 22, TextAnchor.MiddleCenter);
        emptyLbl.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 80);
        emptyLbl.GetComponent<TMP_Text>().color = dimGray;

        var scroll  = CreateScrollView(libraryPanel, "ExperienceScrollView");
        var content = scroll.transform.Find("Viewport/Content").gameObject;

        var libBack = CreateStyledButton(libraryPanel, "BackButton", "Volver",
                      "", new Vector2(0, -390), cardColor, false);

        var libView = libraryPanel.AddComponent<ArExperience.UI.ExperienceLibraryView>();
        AssignPrivateField(libView, "contentContainer", content.transform);
        AssignPrivateField(libView, "backButton",       libBack.GetComponent<Button>());
        AssignPrivateField(libView, "mainMenuPanel",    menuPanel);
        AssignPrivateField(libView, "emptyStateLabel",  emptyLbl);

        // Wire up MainMenuView
        var menuView = menuPanel.AddComponent<ArExperience.UI.MainMenuView>();
        AssignPrivateField(menuView, "welcomeText",            welcome.GetComponent<TMP_Text>());
        AssignPrivateField(menuView, "unlockedCountText",      count.GetComponent<TMP_Text>());
        AssignPrivateField(menuView, "myExperiencesButton",    expBtn.GetComponent<Button>());
        AssignPrivateField(menuView, "redeemCodeButton",       redeemBtn.GetComponent<Button>());
        AssignPrivateField(menuView, "signOutButton",          signOutBtn.GetComponent<Button>());
        AssignPrivateField(menuView, "redeemCodePanel",        redeemPanel);
        AssignPrivateField(menuView, "experienceLibraryPanel", libraryPanel);

        EditorSceneManager.SaveScene(scene, $"{SCENES_PATH}/MainMenuScene.unity");
        Debug.Log("  MainMenuScene created.");
    }

    // ─────────────────────────────────────────────────────────────────────────
    // AR SCENE
    // ─────────────────────────────────────────────────────────────────────────
    static void BuildARScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        CreateEventSystem();
        new GameObject("SceneBootstrap").AddComponent<ArExperience.SceneBootstrap>();

        // AR Managers
        var arRoot = new GameObject("ARRoot");
        AddComponent<ArExperience.AR.VuforiaManager>(arRoot);
        AddComponent<ArExperience.AR.TrackingManager>(arRoot);

        // AR Camera
        var arCam = new GameObject("ARCamera");
        arCam.AddComponent<Camera>();
        arCam.tag = "MainCamera";

        // Image Target placeholder
        var imageTarget = new GameObject("ImageTarget");
        imageTarget.AddComponent<ArExperience.AR.TargetHandler>();

        // UI
        var canvasGO = CreateCanvas("ARCanvas");
        var expName  = CreateTMPText(canvasGO, "ExperienceNameText", "Experiencia AR", 28, TextAnchor.UpperCenter);
        expName.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 220);

        var backBtn  = CreateButton(canvasGO, "BackButton", "← Salir", new Vector2(0, -270), new Color(0.8f, 0.2f, 0.2f));

        var scanLabel = CreateTMPText(canvasGO, "ScanLabel", "Apunta la cámara al marcador para ver la experiencia AR", 20, TextAnchor.MiddleCenter);
        scanLabel.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -180);
        scanLabel.GetComponent<TMP_Text>().color = new Color(1f, 1f, 1f, 0.8f);

        // ARSceneController
        var controller = arRoot.AddComponent<ArExperience.ARSceneController>();
        AssignPrivateField(controller, "backButton",          backBtn.GetComponent<Button>());
        AssignPrivateField(controller, "experienceNameText",  expName.GetComponent<TMP_Text>());

        EditorSceneManager.SaveScene(scene, $"{SCENES_PATH}/ARScene.unity");
        Debug.Log("  ARScene created.");
    }

    // ─────────────────────────────────────────────────────────────────────────
    // BUILD SETTINGS
    // ─────────────────────────────────────────────────────────────────────────
    static void UpdateBuildSettings()
    {
        var scenes = new[]
        {
            new EditorBuildSettingsScene($"{SCENES_PATH}/BootstrapScene.unity", true),
            new EditorBuildSettingsScene($"{SCENES_PATH}/LoginScene.unity",     true),
            new EditorBuildSettingsScene($"{SCENES_PATH}/MainMenuScene.unity",  true),
            new EditorBuildSettingsScene($"{SCENES_PATH}/ARScene.unity",        true),
        };
        EditorBuildSettings.scenes = scenes;
        Debug.Log("  Build Settings updated with all 4 scenes.");
    }

    // ─────────────────────────────────────────────────────────────────────────
    // HELPERS
    // ─────────────────────────────────────────────────────────────────────────

    static GameObject CreateCanvas(string name)
    {
        var go = new GameObject(name);
        var canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        go.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        go.GetComponent<CanvasScaler>().referenceResolution = new Vector2(1080, 1920);
        go.AddComponent<GraphicRaycaster>();
        return go;
    }

    static GameObject AddPanel(GameObject parent, string name, Color bgColor)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent.transform, false);
        var img = go.AddComponent<Image>();
        img.color = bgColor;
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        return go;
    }

    static GameObject CreateTMPText(GameObject parent, string name, string text, int fontSize, TextAnchor anchor)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent.transform, false);
        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;
        var rt = go.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(900, 60);
        return go;
    }

    static GameObject CreateInputField(GameObject parent, string name, string placeholder, Vector2 pos)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent.transform, false);
        var img = go.AddComponent<Image>();
        img.color = new Color(0.2f, 0.2f, 0.25f);
        var field = go.AddComponent<TMP_InputField>();

        var placeholderGO = new GameObject("Placeholder");
        placeholderGO.transform.SetParent(go.transform, false);
        var ph = placeholderGO.AddComponent<TextMeshProUGUI>();
        ph.text = placeholder;
        ph.color = new Color(0.6f, 0.6f, 0.6f);
        ph.fontSize = 22;
        ph.alignment = TextAlignmentOptions.MidlineLeft;
        StretchFull(ph.GetComponent<RectTransform>(), 10);

        var textGO = new GameObject("Text");
        textGO.transform.SetParent(go.transform, false);
        var txt = textGO.AddComponent<TextMeshProUGUI>();
        txt.color = Color.white;
        txt.fontSize = 22;
        txt.alignment = TextAlignmentOptions.MidlineLeft;
        StretchFull(txt.GetComponent<RectTransform>(), 10);

        field.textComponent = txt;
        field.placeholder = ph;

        var rt = go.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(800, 70);
        rt.anchoredPosition = pos;
        return go;
    }

    static GameObject CreateButton(GameObject parent, string name, string label, Vector2 pos, Color color)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent.transform, false);
        var img = go.AddComponent<Image>();
        img.color = color;
        var btn = go.AddComponent<Button>();
        btn.targetGraphic = img;

        var textGO = new GameObject("Text");
        textGO.transform.SetParent(go.transform, false);
        var tmp = textGO.AddComponent<TextMeshProUGUI>();
        tmp.text = label;
        tmp.fontSize = 24;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;
        StretchFull(tmp.GetComponent<RectTransform>());

        var rt = go.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(600, 70);
        rt.anchoredPosition = pos;
        return go;
    }

    static GameObject CreateLoadingIndicator(GameObject parent, Vector2 pos)
    {
        var go = new GameObject("LoadingIndicator");
        go.transform.SetParent(parent.transform, false);
        var txt = go.AddComponent<TextMeshProUGUI>();
        txt.text = "Cargando...";
        txt.fontSize = 22;
        txt.alignment = TextAlignmentOptions.Center;
        txt.color = new Color(0.8f, 0.8f, 0.8f);
        var rt = go.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(400, 50);
        rt.anchoredPosition = pos;
        go.SetActive(false);
        return go;
    }

    static GameObject CreateScrollView(GameObject parent, string name)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent.transform, false);
        // Add Image first so Unity auto-creates RectTransform, then configure it
        var img = go.AddComponent<Image>();
        img.color = new Color(0, 0, 0, 0.1f);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.05f, 0.1f);
        rt.anchorMax = new Vector2(0.95f, 0.85f);
        rt.offsetMin = rt.offsetMax = Vector2.zero;

        var scrollRect = go.AddComponent<ScrollRect>();

        var viewport = new GameObject("Viewport");
        viewport.transform.SetParent(go.transform, false);
        viewport.AddComponent<RectMask2D>();
        var vpRt = viewport.GetComponent<RectTransform>();
        vpRt.anchorMin = Vector2.zero; vpRt.anchorMax = Vector2.one;
        vpRt.offsetMin = vpRt.offsetMax = Vector2.zero;

        var content = new GameObject("Content");
        content.transform.SetParent(viewport.transform, false);
        var contentRt = content.AddComponent<RectTransform>();
        contentRt.anchorMin = new Vector2(0, 1);
        contentRt.anchorMax = new Vector2(1, 1);
        contentRt.pivot = new Vector2(0.5f, 1);
        contentRt.offsetMin = contentRt.offsetMax = Vector2.zero;
        var vlg = content.AddComponent<VerticalLayoutGroup>();
        vlg.spacing = 20;
        vlg.padding = new RectOffset(20, 20, 20, 20);
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = false;
        content.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        scrollRect.content = contentRt;
        scrollRect.viewport = vpRt;
        scrollRect.horizontal = false;
        scrollRect.vertical = true;

        return go;
    }

    static void StretchFull(RectTransform rt, float padding = 0)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(padding, padding);
        rt.offsetMax = new Vector2(-padding, -padding);
    }

    static GameObject CreateUIElement(GameObject parent, string name, Vector2 pos, Vector2 size)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent.transform, false);
        var rt = go.AddComponent<RectTransform>();
        rt.sizeDelta = size;
        rt.anchoredPosition = pos;
        return go;
    }

    static GameObject CreateStyledButton(GameObject parent, string name, string label, string subtitle, Vector2 pos, Color color, bool darkText)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent.transform, false);
        var img = go.AddComponent<Image>();
        img.color = color;
        var btn = go.AddComponent<Button>();
        btn.targetGraphic = img;

        var rt = go.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(900, 110);
        rt.anchoredPosition = pos;

        Color textColor = darkText ? new Color(0.05f, 0.05f, 0.05f) : Color.white;

        var labelGO = new GameObject("Label");
        labelGO.transform.SetParent(go.transform, false);
        var tmp = labelGO.AddComponent<TextMeshProUGUI>();
        tmp.text = label;
        tmp.fontSize = string.IsNullOrEmpty(subtitle) ? 28 : 26;
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = string.IsNullOrEmpty(subtitle) ? TextAlignmentOptions.Center : TextAlignmentOptions.MidlineLeft;
        tmp.color = textColor;
        var lrt = labelGO.GetComponent<RectTransform>();
        if (string.IsNullOrEmpty(subtitle))
            StretchFull(lrt);
        else
        {
            lrt.anchorMin = new Vector2(0, 0.5f); lrt.anchorMax = Vector2.one;
            lrt.offsetMin = new Vector2(30, 0); lrt.offsetMax = new Vector2(-20, 0);
        }

        if (!string.IsNullOrEmpty(subtitle))
        {
            var subGO = new GameObject("Subtitle");
            subGO.transform.SetParent(go.transform, false);
            var sub = subGO.AddComponent<TextMeshProUGUI>();
            sub.text = subtitle;
            sub.fontSize = 18;
            sub.color = darkText ? new Color(0.1f, 0.1f, 0.1f, 0.75f) : new Color(1f, 1f, 1f, 0.55f);
            sub.alignment = TextAlignmentOptions.MidlineLeft;
            var srt = subGO.GetComponent<RectTransform>();
            srt.anchorMin = Vector2.zero; srt.anchorMax = new Vector2(1, 0.5f);
            srt.offsetMin = new Vector2(30, 0); srt.offsetMax = new Vector2(-20, 0);
        }

        return go;
    }

    static void AddRoundedCorners(GameObject go) { /* placeholder — Unity UI doesn't support rounded corners natively without shader */ }

    static void CreateEventSystem()
    {
        var go = new GameObject("EventSystem");
        go.AddComponent<EventSystem>();
        // Use InputSystemUIInputModule (New Input System) instead of StandaloneInputModule
        var type = System.Type.GetType("UnityEngine.InputSystem.UI.InputSystemUIInputModule, Unity.InputSystem");
        if (type != null)
            go.AddComponent(type);
        else
            go.AddComponent<StandaloneInputModule>(); // fallback
    }

    static T AddComponent<T>(GameObject go) where T : Component => go.AddComponent<T>();

    static void AssignPrivateField(object target, string fieldName, object value)
    {
        var field = target.GetType().GetField(fieldName,
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        if (field != null)
            field.SetValue(target, value);
        else
            Debug.LogWarning($"[SceneBuilder] Field '{fieldName}' not found on {target.GetType().Name}");
    }
}
