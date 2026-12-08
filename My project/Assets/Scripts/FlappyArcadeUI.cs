using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif

/// <summary>
/// Giao diện phong cách Flappy Bird gọn gàng, tối ưu bố cục trung tâm:
/// - Tên trò chơi nổi 3D tự nhiên giữa trời (không đóng khung hộp).
/// - Menu Chính đặt ngay chính giữa màn hình theo cột dọc từ trên xuống dưới:
///   [▶ CHƠI GAME] -> [🗺 CHỌN MAP] -> [🛍 SHOP] -> [🏆 XẾP HẠNG] (mỗi nút có Icon Vector riêng nằm bên trái).
/// - Nút Icon Cài Đặt (⚙) ở góc trên: bấm vào mở Bảng Cài Đặt (Độ khó, Tên người chơi, Âm thanh, Cần gạt, Rung camera).
/// </summary>
public class FlappyArcadeUIRefs
{
    public GameObject canvasRoot;

    // 1. Menu Chính (Gọn gàng ở chính giữa)
    public GameObject mainMenuPanel;
    public RectTransform floatingTitleGroup;
    public Text menuCoinsText;
    public Text menuSubStatusText;
    public Button settingsIconButton;
    public Button playNowButton;
    public Button openMapButton;
    public Button openShopButton;
    public Button openLeaderboardButton;

    // 2. Bảng Cài Đặt (Mở khi bấm Icon Bánh răng Cài đặt)
    public GameObject settingsModal;
    public Button settingsCloseButton;
    public Button settingsDoneButton;
    public InputField playerNameInput;
    public Button[] difficultyButtons;
    public UIShapeGraphic[] difficultyButtonBgs;
    public Text[] difficultyButtonLabels;
    public Text difficultySummaryText;
    public Button sfxToggleButton;
    public UIShapeGraphic sfxToggleBg;
    public Text sfxToggleLabel;
    public Button sfxVolMinusButton;
    public Button sfxVolPlusButton;
    public Text sfxVolumeText;
    public Button joystickToggleButton;
    public UIShapeGraphic joystickToggleBg;
    public Text joystickToggleLabel;
    public Button shakeToggleButton;
    public UIShapeGraphic shakeToggleBg;
    public Text shakeToggleLabel;
    public Button resetDataButton;
    public UIShapeGraphic resetDataBg;
    public Text resetDataLabel;

    // 3. HUD trong trận chơi
    public GameObject gameplayHudPanel;
    public Text hudBigScoreText;
    public Text hudSubProgressText;
    public UIShapeGraphic[] hudHeartIcons;
    public Text hudCoinsText;
    public RectTransform hudCoinBadgeRect;
    public GameObject hudShieldBox;
    public Text hudShieldTimerText;
    public RectTransform hudShieldFillRect;
    public float hudShieldMaxWidth = 148f;
    public Text hudTimerText;
    public Button hudSettingsButton;
    public Button hudPauseButton;
    public Button hudHomeButton;
    public GameObject virtualJoystickRoot;

    // 4. Thông báo nổi & Nháy màn hình
    public CanvasGroup toastGroup;
    public RectTransform toastRect;
    public Text toastText;
    public UIShapeGraphic toastBg;
    public Image screenFlashImage;

    // 5. Cửa hàng mua Bóng (Shop)
    public GameObject shopModal;
    public Text shopCoinsText;
    public Button shopCloseButton;
    public UIShapeGraphic[] shopCardBgs;
    public Button[] shopActionButtons;
    public UIShapeGraphic[] shopActionButtonBgs;
    public Text[] shopActionButtonLabels;

    // 6. Chọn Bản đồ (Map Select)
    public GameObject mapModal;
    public Button mapCloseButton;
    public Button mapPlayNowButton;
    public UIShapeGraphic[] mapCardBgs;
    public Button[] mapSelectButtons;
    public UIShapeGraphic[] mapSelectButtonBgs;
    public Text[] mapSelectButtonLabels;

    // 7. Bảng Xếp Hạng (Leaderboard)
    public GameObject leaderboardModal;
    public Text leaderboardBestText;
    public Button leaderboardCloseButton;
    public Button leaderboardFooterCloseButton;
    public Button leaderboardClearButton;
    public UIShapeGraphic[] lbRowBgs;
    public Text[] lbRankTexts;
    public Text[] lbNameTexts;
    public Text[] lbMetaTexts;
    public Text[] lbDateTexts;
    public Text[] lbScoreTexts;

    // 8. Bảng Tổng kết Huy Chương kiểu Flappy Bird (Win / Lose / Pause)
    public GameObject scoreboardModal;
    public UIShapeGraphic scoreboardHeaderBg;
    public Text scoreboardHeaderText;
    public UIShapeGraphic medalCircleBg;
    public UIShapeGraphic medalIcon;
    public Text medalNameText;
    public Text sbScoreValueText;
    public GameObject sbNewRecordBadge;
    public Text sbBestValueText;
    public Text sbCoinsEarnedText;
    public Text sbBreakdownText;
    public Button sbResumeButton;
    public Button sbRestartButton;
    public Button sbLeaderboardButton;
    public Button sbMenuButton;
}

public static class FlappyArcadeUIBuilder
{
    // Bảng màu ấm áp cổ điển kiểu Flappy Bird
    public static readonly Color OutlineDark     = new Color(0.31f, 0.20f, 0.26f, 1f); // #4F3342
    public static readonly Color BoardTanTop     = new Color(0.89f, 0.86f, 0.62f, 1f); // #E3DC9E
    public static readonly Color BoardTanBottom  = new Color(0.83f, 0.78f, 0.50f, 1f); // #D4C780
    public static readonly Color SlotInsetCol    = new Color(0.77f, 0.72f, 0.44f, 1f); // #C4B870
    public static readonly Color CardCreamCol    = new Color(0.95f, 0.92f, 0.74f, 1f); // #F2EBC0

    public static readonly Color FlappyGreen     = new Color(0.45f, 0.75f, 0.18f, 1f); // #73BF2E
    public static readonly Color FlappyGreenLip  = new Color(0.30f, 0.55f, 0.10f, 1f);
    public static readonly Color FlappyOrange    = new Color(0.91f, 0.43f, 0.10f, 1f); // #E86E1A
    public static readonly Color FlappyOrangeLip = new Color(0.66f, 0.27f, 0.05f, 1f);
    public static readonly Color FlappySkyBlue   = new Color(0.24f, 0.70f, 0.78f, 1f); // #3DB3C7
    public static readonly Color FlappySkyLip    = new Color(0.14f, 0.48f, 0.56f, 1f);
    public static readonly Color FlappyGold      = new Color(0.94f, 0.70f, 0.16f, 1f); // #F0B329
    public static readonly Color FlappyGoldLip   = new Color(0.68f, 0.47f, 0.06f, 1f);
    public static readonly Color FlappyRed       = new Color(0.86f, 0.26f, 0.20f, 1f);
    public static readonly Color FlappySlate     = new Color(0.44f, 0.49f, 0.58f, 1f);
    public static readonly Color FlappySlateLip  = new Color(0.29f, 0.33f, 0.40f, 1f);
    public static readonly Color MutedTabCol     = new Color(0.72f, 0.67f, 0.46f, 1f);

    public const string UI_SIGNATURE_OBJECT = "FlappyArcade_UI_v3";

    public static FlappyArcadeUIRefs BuildCompleteUI()
    {
        EnsureEventSystem();
        DestroyOldCanvases();

        Font font = LoadSafeFont();
        FlappyArcadeUIRefs refs = new FlappyArcadeUIRefs();

        GameObject canvasObj = new GameObject("GameCanvas");
        refs.canvasRoot = canvasObj;

        GameObject sig = new GameObject(UI_SIGNATURE_OBJECT);
        sig.transform.SetParent(canvasObj.transform, false);

        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 10;

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280f, 720f);
        scaler.matchWidthOrHeight = 0.5f;

        canvasObj.AddComponent<GraphicRaycaster>();

        // Lớp nháy phản hồi toàn màn hình
        GameObject flashObj = new GameObject("ScreenFlash");
        flashObj.transform.SetParent(canvasObj.transform, false);
        Image flashImg = flashObj.AddComponent<Image>();
        flashImg.color = Color.clear;
        flashImg.raycastTarget = false;
        StretchFull(flashObj.GetComponent<RectTransform>());
        refs.screenFlashImage = flashImg;

        // Dựng toàn bộ các lớp màn hình
        BuildGameplayHUD(canvasObj.transform, font, refs);
        BuildCenteredMainMenu(canvasObj.transform, font, refs);
        BuildToastBanner(canvasObj.transform, font, refs);
        BuildShopModal(canvasObj.transform, font, refs);
        BuildMapModal(canvasObj.transform, font, refs);
        BuildLeaderboardModal(canvasObj.transform, font, refs);
        BuildScoreboardModal(canvasObj.transform, font, refs);
        BuildSettingsModal(canvasObj.transform, font, refs);

        refs.shopModal.SetActive(false);
        refs.mapModal.SetActive(false);
        refs.leaderboardModal.SetActive(false);
        refs.scoreboardModal.SetActive(false);
        refs.settingsModal.SetActive(false);

        return refs;
    }

    // =========================================================================
    // 1. MENU CHÍNH GỌN GÀNG Ở GIỮA MÀN HÌNH (TÊN KHÔNG KHUNG + 4 NÚT XẾP DỌC CÓ ICON TRÁI)
    // =========================================================================

    private static void BuildCenteredMainMenu(Transform canvasParent, Font font, FlappyArcadeUIRefs refs)
    {
        GameObject menuRoot = new GameObject("MainMenuPanel");
        menuRoot.transform.SetParent(canvasParent, false);
        StretchFull(menuRoot.AddComponent<RectTransform>());
        refs.mainMenuPanel = menuRoot;

        // Góc trên trái: Ví Xu nhỏ gọn tinh tế
        UIShapeGraphic walletPill = CreatePlaque(
            "MenuCoinPill", menuRoot.transform,
            new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(22f, -18f), new Vector2(166f, 46f),
            CardCreamCol, BoardTanBottom, 12f, 3f
        );
        AddHardDropShadow(walletPill.gameObject, new Vector2(0f, -3f));

        UIShapeGraphic coinIcon = CreateIcon("CoinIcon", walletPill.transform, UIShapeGraphic.ShapeType.CoinIcon, new Vector2(26f, 26f), FlappyGold);
        SetAnchor(coinIcon.rectTransform, new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(24f, 0f));

        refs.menuCoinsText = CreateOutlinedText("MenuCoinsText", walletPill.transform, font, "0 XU", 19, TextAnchor.MiddleRight,
            Color.white, OutlineDark, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-14f, 0f), new Vector2(114f, 34f), true);

        // Góc trên phải: Nút Icon Cài Đặt (Bánh răng ⚙) — bấm vào mở Bảng Cài Đặt
        refs.settingsIconButton = CreateIconOnlyArcadeButton(
            "SettingsGearButton", menuRoot.transform, UIShapeGraphic.ShapeType.GearIcon,
            new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-22f, -18f),
            new Vector2(52f, 52f), new Vector2(28f, 28f),
            CardCreamCol, BoardTanBottom, OutlineDark
        );

        // PHẦN TÊN TRÒ CHƠI: Thiết kế chữ nổi 3D tự do trên bầu trời kiểu Flappy Bird (KHÔNG ĐÓNG KHUNG!)
        GameObject titleHolder = new GameObject("UnframedGameTitle");
        titleHolder.transform.SetParent(menuRoot.transform, false);
        RectTransform titleRect = titleHolder.AddComponent<RectTransform>();
        SetAnchor(titleRect, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 198f));
        titleRect.sizeDelta = new Vector2(680f, 120f);
        refs.floatingTitleGroup = titleRect;

        // Dòng phụ nhỏ phía trên tên chính (không khung)
        Text eyebrow = CreateOutlinedText(
            "TitleEyebrow", titleHolder.transform, font, "★   PHIÊU LƯU ĐẤU TRƯỜNG   ★", 15, TextAnchor.MiddleCenter,
            new Color(1f, 0.92f, 0.46f), OutlineDark,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 44f), new Vector2(460f, 26f), true
        );
        eyebrow.raycastTarget = false;

        // Lớp bóng chữ dày 3D phía sau tạo chiều sâu khối chữ cổ điển mà không cần hộp viền
        Text titleExtrude = CreateOutlinedText(
            "Title3DShadow", titleHolder.transform, font, "LĂN BÓNG 3D", 58, TextAnchor.MiddleCenter,
            new Color(0.20f, 0.12f, 0.16f, 0.95f), Color.clear,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -6f), new Vector2(660f, 76f), false
        );
        titleExtrude.raycastTarget = false;

        // Chữ tiêu đề chính phối 2 tông Trắng Kem & Vàng Cam kiểu logo Flappy Bird
        Text mainTitle = CreateOutlinedText(
            "TitleFrontText", titleHolder.transform, font, "LĂN <color=#FFD54F>BÓNG</color> 3D", 58, TextAnchor.MiddleCenter,
            new Color(1f, 0.99f, 0.93f), OutlineDark,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 0f), new Vector2(660f, 76f), true
        );
        mainTitle.supportRichText = true;
        mainTitle.raycastTarget = false;
        Outline mainTitleOutline = mainTitle.GetComponent<Outline>();
        if (mainTitleOutline != null) mainTitleOutline.effectDistance = new Vector2(2.6f, -2.6f);

        // Dòng trạng thái mảnh nằm thoáng dưới chữ tiêu đề (không khung)
        refs.menuSubStatusText = CreateOutlinedText(
            "TitleSubStatus", titleHolder.transform, font, "Đồng Cỏ Cổ Điển  •  Chế độ: Thường", 15, TextAnchor.MiddleCenter,
            new Color(0.98f, 0.96f, 0.84f), OutlineDark,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -48f), new Vector2(520f, 26f), true
        );
        refs.menuSubStatusText.raycastTarget = false;

        // CỘT MENU CHÍNH Ở GIỮA MÀN HÌNH: Xếp dọc lần lượt từ trên xuống dưới kèm Icon bên trái
        // 1. CHƠI GAME
        // 2. CHỌN MAP
        // 3. SHOP
        // 4. XẾP HẠNG
        GameObject stackObj = new GameObject("CenterVerticalMenuStack");
        stackObj.transform.SetParent(menuRoot.transform, false);
        RectTransform stackRect = stackObj.AddComponent<RectTransform>();
        SetAnchor(stackRect, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -42f));
        stackRect.sizeDelta = new Vector2(292f, 278f);

        VerticalLayoutGroup vlg = stackObj.AddComponent<VerticalLayoutGroup>();
        vlg.childAlignment = TextAnchor.MiddleCenter;
        vlg.spacing = 14f;
        vlg.childControlWidth = false;
        vlg.childControlHeight = false;
        vlg.childForceExpandWidth = false;
        vlg.childForceExpandHeight = false;

        Vector2 menuBtnSize = new Vector2(288f, 58f);

        refs.playNowButton = CreateMenuButtonWithLeftIcon(
            "Btn_1_PlayGame", stackObj.transform, font,
            "CHƠI GAME", UIShapeGraphic.ShapeType.PlayTriangleIcon,
            menuBtnSize, FlappyGreen, FlappyGreenLip
        );

        refs.openMapButton = CreateMenuButtonWithLeftIcon(
            "Btn_2_SelectMap", stackObj.transform, font,
            "CHỌN MAP", UIShapeGraphic.ShapeType.MapFoldIcon,
            menuBtnSize, FlappySkyBlue, FlappySkyLip
        );

        refs.openShopButton = CreateMenuButtonWithLeftIcon(
            "Btn_3_Shop", stackObj.transform, font,
            "SHOP", UIShapeGraphic.ShapeType.ShopBagIcon,
            menuBtnSize, FlappyOrange, FlappyOrangeLip
        );

        refs.openLeaderboardButton = CreateMenuButtonWithLeftIcon(
            "Btn_4_Leaderboard", stackObj.transform, font,
            "XẾP HẠNG", UIShapeGraphic.ShapeType.TrophyIcon,
            menuBtnSize, FlappyGold, FlappyGoldLip
        );
    }

    /// <summary>
    /// Tạo nút Menu chuẩn có ô Icon Vector riêng nằm bên trái và chữ căn thẳng cột bên phải.
    /// </summary>
    private static Button CreateMenuButtonWithLeftIcon(
        string name, Transform parent, Font font,
        string label, UIShapeGraphic.ShapeType leftIconShape,
        Vector2 size, Color fillCol, Color darkerTone)
    {
        UIShapeGraphic bg = CreatePlaque(
            name, parent,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, size,
            Color.Lerp(fillCol, Color.white, 0.10f), fillCol, 13f, 3.2f
        );

        Shadow lip = bg.gameObject.AddComponent<Shadow>();
        lip.effectColor = OutlineDark;
        lip.effectDistance = new Vector2(0f, -4.5f);

        Button btn = bg.gameObject.AddComponent<Button>();
        btn.targetGraphic = bg;
        ApplyButtonColorTransition(btn);

        // Ô huy hiệu bên trái chứa Icon của mục Menu
        UIShapeGraphic iconSlot = CreatePlaque(
            "LeftIconBadge", bg.transform,
            new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(10f, 0f), new Vector2(40f, 40f),
            darkerTone, darkerTone * 0.90f, 9f, 2f
        );
        iconSlot.raycastTarget = false;

        UIShapeGraphic icon = CreateIcon("MenuIcon", iconSlot.transform, leftIconShape, new Vector2(22f, 22f), Color.white);
        Shadow iconShadow = icon.gameObject.AddComponent<Shadow>();
        iconShadow.effectColor = new Color(0.12f, 0.08f, 0.10f, 0.65f);
        iconShadow.effectDistance = new Vector2(0f, -1.5f);

        // Chữ tiêu đề nút căn thẳng hàng dọc bên phải Icon
        Text txt = CreateOutlinedText(
            "MenuLabel", bg.transform, font, label, 21, TextAnchor.MiddleLeft,
            Color.white, OutlineDark,
            new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(64f, 1f), new Vector2(size.x - 76f, 44f), true
        );
        txt.raycastTarget = false;

        return btn;
    }

    private static Button CreateIconOnlyArcadeButton(
        string name, Transform parent, UIShapeGraphic.ShapeType iconType,
        Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 btnSize, Vector2 iconSize,
        Color topCol, Color bottomCol, Color iconCol)
    {
        UIShapeGraphic bg = CreatePlaque(name, parent, anchor, pivot, pos, btnSize, topCol, bottomCol, 12f, 3f);
        Shadow lip = bg.gameObject.AddComponent<Shadow>();
        lip.effectColor = OutlineDark;
        lip.effectDistance = new Vector2(0f, -4f);

        Button btn = bg.gameObject.AddComponent<Button>();
        btn.targetGraphic = bg;
        ApplyButtonColorTransition(btn);

        UIShapeGraphic icon = CreateIcon("Icon", bg.transform, iconType, iconSize, iconCol);
        return btn;
    }

    // =========================================================================
    // 2. BẢNG CÀI ĐẶT (MỞ RA KHI BẤM ICON CÀI ĐẶT ⚙)
    // =========================================================================

    private static void BuildSettingsModal(Transform canvasParent, Font font, FlappyArcadeUIRefs refs)
    {
        GameObject modal = CreateModalBackdrop("SettingsModal", canvasParent);
        refs.settingsModal = modal;

        UIShapeGraphic board = CreatePlaque(
            "SettingsBoard", modal.transform,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(640f, 504f),
            BoardTanTop, BoardTanBottom, 18f, 4f
        );
        AddHardDropShadow(board.gameObject, new Vector2(0f, -8f));

        // Thanh tiêu đề Cài đặt kèm Icon Bánh răng bên trái
        UIShapeGraphic header = CreatePlaque(
            "SettingsHeader", board.transform,
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -14f), new Vector2(600f, 54f),
            FlappySlate, FlappySlateLip, 12f, 3f
        );

        UIShapeGraphic hGear = CreateIcon("HeaderGear", header.transform, UIShapeGraphic.ShapeType.GearIcon, new Vector2(26f, 26f), Color.white);
        SetAnchor(hGear.rectTransform, new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(30f, 0f));

        CreateOutlinedText("SettingsTitle", header.transform, font, "CÀI ĐẶT", 24, TextAnchor.MiddleLeft,
            Color.white, OutlineDark, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(54f, 0f), new Vector2(280f, 40f), true);

        refs.settingsCloseButton = CreateArcadeButton(
            "CloseSettingsBtn", header.transform, font, "✕", 18,
            new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-12f, 0f), new Vector2(46f, 38f),
            FlappyRed, new Color(0.58f, 0.14f, 0.10f), out _, out _
        );

        // Mục 1: Tên người chơi (dùng cho Bảng xếp hạng)
        UIShapeGraphic rowName = CreatePlaque(
            "Row_PlayerName", board.transform,
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -80f), new Vector2(596f, 56f),
            CardCreamCol, BoardTanBottom, 11f, 2.5f
        );
        CreateOutlinedText("Lbl", rowName.transform, font, "TÊN NGƯỜI CHƠI", 15, TextAnchor.MiddleLeft,
            OutlineDark, Color.clear, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(18f, 0f), new Vector2(210f, 36f), false);

        UIShapeGraphic inputSlot = CreatePlaque(
            "NameInputBox", rowName.transform,
            new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-14f, 0f), new Vector2(310f, 38f),
            Color.white, new Color(0.95f, 0.94f, 0.88f), 8f, 2f
        );
        InputField input = inputSlot.gameObject.AddComponent<InputField>();
        Text inputText = CreateOutlinedText("Text", inputSlot.transform, font, GameDataCatalog.GetPlayerName(), 15, TextAnchor.MiddleLeft,
            OutlineDark, Color.clear, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(284f, 30f), false);
        Text placeholder = CreateOutlinedText("Placeholder", inputSlot.transform, font, "Nhập tên lưu điểm...", 14, TextAnchor.MiddleLeft,
            new Color(0.55f, 0.48f, 0.45f, 0.75f), Color.clear, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(284f, 30f), false);
        input.textComponent = inputText;
        input.placeholder = placeholder;
        input.characterLimit = 16;
        input.text = GameDataCatalog.GetPlayerName();
        refs.playerNameInput = input;

        // Mục 2: Chế độ Độ khó (Dễ / Thường / Khó)
        UIShapeGraphic rowDiff = CreatePlaque(
            "Row_Difficulty", board.transform,
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -146f), new Vector2(596f, 84f),
            CardCreamCol, BoardTanBottom, 11f, 2.5f
        );
        CreateOutlinedText("Lbl", rowDiff.transform, font, "MỨC ĐỘ KHÓ", 15, TextAnchor.MiddleLeft,
            OutlineDark, Color.clear, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(18f, -14f), new Vector2(190f, 32f), false);

        refs.difficultyButtons = new Button[3];
        refs.difficultyButtonBgs = new UIShapeGraphic[3];
        refs.difficultyButtonLabels = new Text[3];
        string[] diffTitles = { "DỄ", "THƯỜNG", "KHÓ" };
        float[] diffRightOffsets = { -230f, -122f, -14f };

        for (int i = 0; i < 3; i++)
        {
            refs.difficultyButtons[i] = CreateArcadeButton(
                $"SettingsDiffBtn_{i}", rowDiff.transform, font, diffTitles[i], 14,
                new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(diffRightOffsets[i], -10f), new Vector2(100f, 36f),
                MutedTabCol, OutlineDark,
                out refs.difficultyButtonBgs[i], out refs.difficultyButtonLabels[i]
            );
        }

        refs.difficultySummaryText = CreateOutlinedText("DiffDetail", rowDiff.transform, font,
            "3 Mạng • 10 Ngọc • Tốc độ chuẩn • Điểm x1.5", 12, TextAnchor.MiddleLeft,
            new Color(0.42f, 0.29f, 0.31f), Color.clear,
            new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(18f, 8f), new Vector2(560f, 22f), false);

        // Mục 3: Âm thanh hiệu ứng & Âm lượng
        UIShapeGraphic rowAudio = CreatePlaque(
            "Row_Audio", board.transform,
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -240f), new Vector2(596f, 56f),
            CardCreamCol, BoardTanBottom, 11f, 2.5f
        );
        CreateOutlinedText("Lbl", rowAudio.transform, font, "ÂM THANH HIỆU ỨNG", 15, TextAnchor.MiddleLeft,
            OutlineDark, Color.clear, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(18f, 0f), new Vector2(220f, 36f), false);

        refs.sfxToggleButton = CreateArcadeButton(
            "SfxToggleBtn", rowAudio.transform, font, "ĐANG BẬT", 14,
            new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-182f, 0f), new Vector2(132f, 36f),
            FlappyGreen, FlappyGreenLip, out refs.sfxToggleBg, out refs.sfxToggleLabel
        );

        refs.sfxVolMinusButton = CreateArcadeButton(
            "VolMinusBtn", rowAudio.transform, font, "−", 18,
            new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-126f, 0f), new Vector2(42f, 36f),
            FlappyOrange, FlappyOrangeLip, out _, out _
        );

        refs.sfxVolumeText = CreateOutlinedText("VolPct", rowAudio.transform, font, "75%", 15, TextAnchor.MiddleCenter,
            OutlineDark, Color.clear, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-60f, 0f), new Vector2(62f, 34f), false);

        refs.sfxVolPlusButton = CreateArcadeButton(
            "VolPlusBtn", rowAudio.transform, font, "+", 18,
            new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-14f, 0f), new Vector2(42f, 36f),
            FlappyOrange, FlappyOrangeLip, out _, out _
        );

        // Mục 4: Cần gạt cảm ứng trên màn hình
        UIShapeGraphic rowJoy = CreatePlaque(
            "Row_Joystick", board.transform,
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -306f), new Vector2(596f, 54f),
            CardCreamCol, BoardTanBottom, 11f, 2.5f
        );
        CreateOutlinedText("Lbl", rowJoy.transform, font, "CẦN GẠT CẢM ỨNG (JOYSTICK)", 15, TextAnchor.MiddleLeft,
            OutlineDark, Color.clear, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(18f, 0f), new Vector2(310f, 36f), false);

        refs.joystickToggleButton = CreateArcadeButton(
            "JoystickToggleBtn", rowJoy.transform, font, "ĐANG HIỆN", 14,
            new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-14f, 0f), new Vector2(154f, 36f),
            FlappyGreen, FlappyGreenLip, out refs.joystickToggleBg, out refs.joystickToggleLabel
        );

        // Mục 5: Rung Camera khi va chạm
        UIShapeGraphic rowShake = CreatePlaque(
            "Row_CamShake", board.transform,
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -370f), new Vector2(596f, 54f),
            CardCreamCol, BoardTanBottom, 11f, 2.5f
        );
        CreateOutlinedText("Lbl", rowShake.transform, font, "RUNG CAMERA KHI VA CHẠM", 15, TextAnchor.MiddleLeft,
            OutlineDark, Color.clear, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(18f, 0f), new Vector2(310f, 36f), false);

        refs.shakeToggleButton = CreateArcadeButton(
            "ShakeToggleBtn", rowShake.transform, font, "ĐANG BẬT", 14,
            new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-14f, 0f), new Vector2(154f, 36f),
            FlappyGreen, FlappyGreenLip, out refs.shakeToggleBg, out refs.shakeToggleLabel
        );

        // Chân bảng Cài đặt: Đặt lại dữ liệu & Nút LƯU / XONG
        refs.resetDataButton = CreateArcadeButton(
            "ResetAllDataBtn", board.transform, font, "ĐẶT LẠI DỮ LIỆU", 13,
            new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(22f, 16f), new Vector2(188f, 46f),
            MutedTabCol, OutlineDark, out refs.resetDataBg, out refs.resetDataLabel
        );

        refs.settingsDoneButton = CreateArcadeButton(
            "SettingsDoneBtn", board.transform, font, "✓   LƯU & ĐÓNG", 17,
            new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-22f, 16f), new Vector2(210f, 46f),
            FlappyGreen, FlappyGreenLip, out _, out _
        );
    }

    // =========================================================================
    // 3. HUD TRONG TRẬN CHƠI (ĐIỂM SỐ LỚN KIỂU FLAPPY BIRD, TIM, XU, KHIÊN, CẦN GẠT)
    // =========================================================================

    private static void BuildGameplayHUD(Transform canvasParent, Font font, FlappyArcadeUIRefs refs)
    {
        GameObject hudRoot = new GameObject("GameplayHUDPanel");
        hudRoot.transform.SetParent(canvasParent, false);
        StretchFull(hudRoot.AddComponent<RectTransform>());
        refs.gameplayHudPanel = hudRoot;

        refs.hudBigScoreText = CreateOutlinedText(
            "BigFlappyScoreText", hudRoot.transform, font, "0", 48, TextAnchor.MiddleCenter,
            Color.white, OutlineDark,
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -8f), new Vector2(280f, 58f), true
        );

        UIShapeGraphic subPill = CreatePlaque(
            "ProgressSubPill", hudRoot.transform,
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -68f), new Vector2(300f, 32f),
            CardCreamCol, BoardTanBottom, 10f, 2.5f
        );
        refs.hudSubProgressText = CreateOutlinedText(
            "SubProgressText", subPill.transform, font, "Ngọc: 0/10  •  Đồng Cỏ", 13, TextAnchor.MiddleCenter,
            OutlineDark, Color.clear, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(284f, 26f), false
        );

        // Góc trên trái: Thanh Trái tim mạng sống + Ví Xu + Thanh Khiên
        UIShapeGraphic heartsBox = CreatePlaque(
            "HUD_HeartsPlaque", hudRoot.transform,
            new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(20f, -16f), new Vector2(180f, 46f),
            CardCreamCol, BoardTanBottom, 11f, 3f
        );

        refs.hudHeartIcons = new UIShapeGraphic[4];
        for (int i = 0; i < 4; i++)
        {
            UIShapeGraphic heart = CreateIcon($"Heart_{i + 1}", heartsBox.transform, UIShapeGraphic.ShapeType.HeartIcon, new Vector2(30f, 30f), FlappyRed);
            heart.borderThickness = 2f;
            heart.borderColor = OutlineDark;
            SetAnchor(heart.rectTransform, new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(28f + i * 41f, 0f));
            refs.hudHeartIcons[i] = heart;
        }

        UIShapeGraphic coinBox = CreatePlaque(
            "HUD_CoinsPlaque", hudRoot.transform,
            new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(20f, -68f), new Vector2(180f, 42f),
            CardCreamCol, BoardTanBottom, 11f, 3f
        );
        refs.hudCoinBadgeRect = coinBox.rectTransform;

        UIShapeGraphic cIcon = CreateIcon("CoinIcon", coinBox.transform, UIShapeGraphic.ShapeType.CoinIcon, new Vector2(24f, 24f), FlappyGold);
        SetAnchor(cIcon.rectTransform, new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(24f, 0f));

        refs.hudCoinsText = CreateOutlinedText(
            "HUDCoinsText", coinBox.transform, font, "0 XU", 18, TextAnchor.MiddleRight,
            Color.white, OutlineDark, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-14f, 0f), new Vector2(126f, 32f), true
        );

        UIShapeGraphic shieldBox = CreatePlaque(
            "HUD_ShieldPlaque", hudRoot.transform,
            new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(20f, -116f), new Vector2(210f, 48f),
            new Color(0.84f, 0.95f, 1.00f), new Color(0.68f, 0.88f, 0.98f), 11f, 3f
        );
        refs.hudShieldBox = shieldBox.gameObject;

        UIShapeGraphic sIcon = CreateIcon("ShieldIcon", shieldBox.transform, UIShapeGraphic.ShapeType.ShieldIcon, new Vector2(24f, 26f), FlappySkyBlue);
        sIcon.borderColor = OutlineDark;
        SetAnchor(sIcon.rectTransform, new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(22f, 0f));

        refs.hudShieldTimerText = CreateOutlinedText(
            "ShieldTimerText", shieldBox.transform, font, "KHIÊN: 5.0s", 13, TextAnchor.MiddleLeft,
            OutlineDark, Color.clear, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(44f, -6f), new Vector2(150f, 20f), false
        );

        UIShapeGraphic sTrack = CreatePlaque(
            "ShieldTrack", shieldBox.transform,
            new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(44f, 8f), new Vector2(refs.hudShieldMaxWidth, 10f),
            new Color(0.2f, 0.3f, 0.4f, 0.25f), new Color(0.2f, 0.3f, 0.4f, 0.25f), 5f, 0f
        );
        UIShapeGraphic sFill = CreatePlaque(
            "ShieldFill", sTrack.transform,
            new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), Vector2.zero, new Vector2(refs.hudShieldMaxWidth, 10f),
            FlappySkyBlue, FlappySkyLip, 5f, 0f
        );
        refs.hudShieldFillRect = sFill.rectTransform;
        refs.hudShieldBox.SetActive(false);

        // Góc trên phải: Đồng hồ + Icon Cài Đặt + Tạm dừng + Về Menu
        UIShapeGraphic timerBox = CreatePlaque(
            "HUD_TimerPlaque", hudRoot.transform,
            new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-204f, -16f), new Vector2(102f, 46f),
            CardCreamCol, BoardTanBottom, 11f, 3f
        );
        refs.hudTimerText = CreateOutlinedText(
            "TimerText", timerBox.transform, font, "00:00", 18, TextAnchor.MiddleCenter,
            Color.white, OutlineDark, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(92f, 34f), true
        );

        refs.hudSettingsButton = CreateIconOnlyArcadeButton(
            "HUDSettingsGearBtn", hudRoot.transform, UIShapeGraphic.ShapeType.GearIcon,
            new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-146f, -16f),
            new Vector2(50f, 46f), new Vector2(24f, 24f),
            CardCreamCol, BoardTanBottom, OutlineDark
        );

        refs.hudPauseButton = CreateArcadeButton(
            "PauseButton", hudRoot.transform, font, "❚❚", 16,
            new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-88f, -16f), new Vector2(50f, 46f),
            FlappyGold, FlappyGoldLip, out _, out _
        );

        refs.hudHomeButton = CreateArcadeButton(
            "HomeMenuButton", hudRoot.transform, font, "MENU", 13,
            new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-20f, -16f), new Vector2(60f, 46f),
            FlappyOrange, FlappyOrangeLip, out _, out _
        );

        BuildTactileJoystick(hudRoot.transform, refs);

        UIShapeGraphic hintBox = CreatePlaque(
            "ControlsHint", hudRoot.transform,
            new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-18f, 14f), new Vector2(360f, 30f),
            new Color(0.92f, 0.89f, 0.68f, 0.82f), new Color(0.84f, 0.79f, 0.54f, 0.82f), 8f, 2f
        );
        hintBox.raycastTarget = false;
        Text hintTxt = CreateOutlinedText(
            "HintText", hintBox.transform, font, "WASD / Phím mũi tên / Cần gạt  •  ESC: Tạm dừng", 12, TextAnchor.MiddleCenter,
            OutlineDark, Color.clear, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(344f, 24f), false
        );
        hintTxt.raycastTarget = false;
    }

    private static void BuildTactileJoystick(Transform parent, FlappyArcadeUIRefs refs)
    {
        GameObject joyObj = new GameObject("Mobile_VirtualJoystick");
        joyObj.transform.SetParent(parent, false);
        refs.virtualJoystickRoot = joyObj;

        UIShapeGraphic pad = joyObj.AddComponent<UIShapeGraphic>();
        pad.shapeType = UIShapeGraphic.ShapeType.Circle;
        pad.color = new Color(0.92f, 0.88f, 0.66f, 0.62f);
        pad.borderThickness = 4f;
        pad.borderColor = new Color(0.33f, 0.22f, 0.28f, 0.75f);

        RectTransform padRect = pad.rectTransform;
        padRect.anchorMin = Vector2.zero;
        padRect.anchorMax = Vector2.zero;
        padRect.pivot = new Vector2(0.5f, 0.5f);
        padRect.anchoredPosition = new Vector2(126f, 126f);
        padRect.sizeDelta = new Vector2(166f, 166f);

        UIShapeGraphic innerRing = new GameObject("InnerGuide").AddComponent<UIShapeGraphic>();
        innerRing.transform.SetParent(joyObj.transform, false);
        innerRing.shapeType = UIShapeGraphic.ShapeType.Ring;
        innerRing.borderThickness = 2f;
        innerRing.color = new Color(0.33f, 0.22f, 0.28f, 0.22f);
        innerRing.raycastTarget = false;
        SetAnchor(innerRing.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero);
        innerRing.rectTransform.sizeDelta = new Vector2(92f, 92f);

        GameObject handleObj = new GameObject("JoystickHandle");
        handleObj.transform.SetParent(joyObj.transform, false);
        UIShapeGraphic knob = handleObj.AddComponent<UIShapeGraphic>();
        knob.shapeType = UIShapeGraphic.ShapeType.Circle;
        knob.useGradient = true;
        knob.color = FlappyOrange;
        knob.bottomColor = FlappyOrangeLip;
        knob.borderThickness = 3.5f;
        knob.borderColor = OutlineDark;
        knob.raycastTarget = false;

        RectTransform knobRect = knob.rectTransform;
        SetAnchor(knobRect, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero);
        knobRect.sizeDelta = new Vector2(68f, 68f);

        VirtualJoystick vj = joyObj.AddComponent<VirtualJoystick>();
        vj.backgroundRect = padRect;
        vj.handleRect = knobRect;
        vj.handleRange = 52f;
    }

    private static void BuildToastBanner(Transform canvasParent, Font font, FlappyArcadeUIRefs refs)
    {
        UIShapeGraphic toast = CreatePlaque(
            "ArcadeToastBanner", canvasParent,
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -108f), new Vector2(416f, 38f),
            CardCreamCol, BoardTanBottom, 12f, 3f
        );
        toast.raycastTarget = false;
        CanvasGroup cg = toast.gameObject.AddComponent<CanvasGroup>();
        cg.alpha = 0f;
        cg.interactable = false;
        cg.blocksRaycasts = false;

        Text txt = CreateOutlinedText(
            "ToastText", toast.transform, font, "", 15, TextAnchor.MiddleCenter,
            Color.white, OutlineDark, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(396f, 32f), true
        );
        txt.raycastTarget = false;

        refs.toastGroup = cg;
        refs.toastRect = toast.rectTransform;
        refs.toastBg = toast;
        refs.toastText = txt;
    }

    // =========================================================================
    // 4. CỬA HÀNG MUA BÓNG 3D BẰNG XU (SHOP MODAL - 8 LOẠI BÓNG)
    // =========================================================================

    private static void BuildShopModal(Transform canvasParent, Font font, FlappyArcadeUIRefs refs)
    {
        GameObject modal = CreateModalBackdrop("ShopModal", canvasParent);
        refs.shopModal = modal;

        UIShapeGraphic board = CreatePlaque(
            "ShopBoard", modal.transform,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(884f, 566f),
            BoardTanTop, BoardTanBottom, 18f, 4f
        );
        AddHardDropShadow(board.gameObject, new Vector2(0f, -8f));

        UIShapeGraphic header = CreatePlaque(
            "ShopHeader", board.transform,
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -14f), new Vector2(844f, 56f),
            FlappyOrange, FlappyOrangeLip, 12f, 3f
        );
        UIShapeGraphic hBag = CreateIcon("HeaderShopIcon", header.transform, UIShapeGraphic.ShapeType.ShopBagIcon, new Vector2(26f, 26f), Color.white);
        SetAnchor(hBag.rectTransform, new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(30f, 0f));

        CreateOutlinedText("ShopTitle", header.transform, font, "SHOP BÓNG 3D", 24, TextAnchor.MiddleLeft,
            Color.white, OutlineDark, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(54f, 0f), new Vector2(340f, 42f), true);

        UIShapeGraphic coinPill = CreatePlaque(
            "ShopCoinPill", header.transform,
            new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-128f, 0f), new Vector2(174f, 38f),
            CardCreamCol, BoardTanBottom, 10f, 2.5f
        );
        UIShapeGraphic cIcon = CreateIcon("CoinIcon", coinPill.transform, UIShapeGraphic.ShapeType.CoinIcon, new Vector2(22f, 22f), FlappyGold);
        SetAnchor(cIcon.rectTransform, new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(20f, 0f));

        refs.shopCoinsText = CreateOutlinedText("ShopCoinsValue", coinPill.transform, font, "0 XU", 17, TextAnchor.MiddleRight,
            Color.white, OutlineDark, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-12f, 0f), new Vector2(124f, 30f), true);

        refs.shopCloseButton = CreateArcadeButton(
            "CloseShopBtn", header.transform, font, "ĐÓNG ✕", 15,
            new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-14f, 0f), new Vector2(100f, 38f),
            FlappyRed, new Color(0.58f, 0.14f, 0.10f), out _, out _
        );

        int count = GameDataCatalog.BallSkins.Length;
        refs.shopCardBgs = new UIShapeGraphic[count];
        refs.shopActionButtons = new Button[count];
        refs.shopActionButtonBgs = new UIShapeGraphic[count];
        refs.shopActionButtonLabels = new Text[count];

        float[] colX = { -318f, -106f, 106f, 318f };
        float[] rowY = { 54f, -162f };

        for (int i = 0; i < count; i++)
        {
            BallSkinDefinition skin = GameDataCatalog.BallSkins[i];
            int col = i % 4;
            int row = i / 4;

            UIShapeGraphic card = CreatePlaque(
                $"BallCard_{skin.id}", board.transform,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(colX[col], rowY[row]), new Vector2(198f, 202f),
                CardCreamCol, BoardTanBottom, 14f, 3f
            );
            refs.shopCardBgs[i] = card;

            GameObject previewObj = new GameObject("Ball3DPreview");
            previewObj.transform.SetParent(card.transform, false);
            RawImage raw = previewObj.AddComponent<RawImage>();
            raw.texture = RealisticMaterialFactory.GetBallShopPreviewIcon(skin);
            raw.raycastTarget = false;
            RectTransform pr = raw.rectTransform;
            SetAnchor(pr, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -10f));
            pr.sizeDelta = new Vector2(76f, 76f);

            CreateOutlinedText("BallName", card.transform, font, skin.displayName, 15, TextAnchor.MiddleCenter,
                OutlineDark, Color.clear, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -92f), new Vector2(184f, 24f), false);

            CreateOutlinedText("BallDesc", card.transform, font, skin.shortDesc, 12, TextAnchor.MiddleCenter,
                new Color(0.45f, 0.34f, 0.32f), Color.clear, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -114f), new Vector2(184f, 20f), false);

            refs.shopActionButtons[i] = CreateArcadeButton(
                "BallActionBtn", card.transform, font, "CHỌN", 15,
                new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 14f), new Vector2(170f, 40f),
                FlappyGreen, FlappyGreenLip,
                out refs.shopActionButtonBgs[i], out refs.shopActionButtonLabels[i]
            );
        }
    }

    // =========================================================================
    // 5. CHỌN BẢN ĐỒ (5 LOẠI MAP: ĐỒNG CỎ, BĂNG, LỬA, BẪY GAI, SA MẠC)
    // =========================================================================

    private static void BuildMapModal(Transform canvasParent, Font font, FlappyArcadeUIRefs refs)
    {
        GameObject modal = CreateModalBackdrop("MapSelectModal", canvasParent);
        refs.mapModal = modal;

        UIShapeGraphic board = CreatePlaque(
            "MapBoard", modal.transform,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(928f, 504f),
            BoardTanTop, BoardTanBottom, 18f, 4f
        );
        AddHardDropShadow(board.gameObject, new Vector2(0f, -8f));

        UIShapeGraphic header = CreatePlaque(
            "MapHeader", board.transform,
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -14f), new Vector2(888f, 54f),
            FlappySkyBlue, FlappySkyLip, 12f, 3f
        );
        UIShapeGraphic hMap = CreateIcon("HeaderMapIcon", header.transform, UIShapeGraphic.ShapeType.MapFoldIcon, new Vector2(26f, 24f), Color.white);
        SetAnchor(hMap.rectTransform, new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(30f, 0f));

        CreateOutlinedText("MapTitle", header.transform, font, "CHỌN BẢN ĐỒ ĐẤU TRƯỜNG", 24, TextAnchor.MiddleLeft,
            Color.white, OutlineDark, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(54f, 0f), new Vector2(460f, 40f), true);

        refs.mapCloseButton = CreateArcadeButton(
            "CloseMapBtn", header.transform, font, "ĐÓNG ✕", 15,
            new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-14f, 0f), new Vector2(104f, 38f),
            FlappyRed, new Color(0.58f, 0.14f, 0.10f), out _, out _
        );

        int count = GameDataCatalog.Maps.Length;
        refs.mapCardBgs = new UIShapeGraphic[count];
        refs.mapSelectButtons = new Button[count];
        refs.mapSelectButtonBgs = new UIShapeGraphic[count];
        refs.mapSelectButtonLabels = new Text[count];

        float[] cardXs = { -356f, -178f, 0f, 178f, 356f };
        for (int i = 0; i < count; i++)
        {
            MapDefinition m = GameDataCatalog.Maps[i];

            UIShapeGraphic card = CreatePlaque(
                $"MapCard_{m.mapType}", board.transform,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(cardXs[i], -6f), new Vector2(168f, 316f),
                CardCreamCol, BoardTanBottom, 14f, 3f
            );
            refs.mapCardBgs[i] = card;

            UIShapeGraphic thumbFrame = CreatePlaque(
                "ThumbFrame", card.transform,
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -10f), new Vector2(146f, 84f),
                OutlineDark, OutlineDark, 8f, 0f
            );

            GameObject rawObj = new GameObject("MapFloorPreview");
            rawObj.transform.SetParent(thumbFrame.transform, false);
            RawImage raw = rawObj.AddComponent<RawImage>();
            raw.texture = RealisticMaterialFactory.GetFloorPreviewTexture(m.mapType);
            raw.uvRect = new Rect(0f, 0f, 2f, 1.2f);
            raw.raycastTarget = false;
            RectTransform rr = raw.rectTransform;
            SetAnchor(rr, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero);
            rr.sizeDelta = new Vector2(138f, 76f);

            CreateOutlinedText("MapName", card.transform, font, m.displayName, 14, TextAnchor.MiddleCenter,
                OutlineDark, Color.clear, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -100f), new Vector2(154f, 24f), false);

            UIShapeGraphic tagPill = CreatePlaque(
                "HazardTag", card.transform,
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -128f), new Vector2(148f, 24f),
                m.badgeColor, m.badgeColor * 0.85f, 7f, 2f
            );
            CreateOutlinedText("TagText", tagPill.transform, font, m.hazardTag, 11, TextAnchor.MiddleCenter,
                Color.white, OutlineDark, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(142f, 22f), true);

            Text desc = CreateOutlinedText("MapDesc", card.transform, font, m.description, 12, TextAnchor.UpperCenter,
                new Color(0.35f, 0.24f, 0.25f), Color.clear, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -160f), new Vector2(146f, 86f), false);
            desc.horizontalOverflow = HorizontalWrapMode.Wrap;
            desc.verticalOverflow = VerticalWrapMode.Overflow;

            refs.mapSelectButtons[i] = CreateArcadeButton(
                "SelectMapBtn", card.transform, font, "CHỌN MAP", 14,
                new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 13f), new Vector2(146f, 38f),
                FlappyOrange, FlappyOrangeLip,
                out refs.mapSelectButtonBgs[i], out refs.mapSelectButtonLabels[i]
            );
        }

        refs.mapPlayNowButton = CreateArcadeButton(
            "PlaySelectedMapBtn", board.transform, font, "▶   CHƠI NGAY BẢN ĐỒ NÀY", 19,
            new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 16f), new Vector2(330f, 50f),
            FlappyGreen, FlappyGreenLip, out _, out _
        );
    }

    // =========================================================================
    // 6. BẢNG XẾP HẠNG LƯU ĐIỂM TRÊN MÁY (LEADERBOARD MODAL)
    // =========================================================================

    private static void BuildLeaderboardModal(Transform canvasParent, Font font, FlappyArcadeUIRefs refs)
    {
        GameObject modal = CreateModalBackdrop("LeaderboardModal", canvasParent);
        refs.leaderboardModal = modal;

        UIShapeGraphic board = CreatePlaque(
            "LeaderboardBoard", modal.transform,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(790f, 544f),
            BoardTanTop, BoardTanBottom, 18f, 4f
        );
        AddHardDropShadow(board.gameObject, new Vector2(0f, -8f));

        UIShapeGraphic header = CreatePlaque(
            "LBHeader", board.transform,
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -14f), new Vector2(750f, 54f),
            FlappyGold, FlappyGoldLip, 12f, 3f
        );
        UIShapeGraphic hCup = CreateIcon("HeaderCupIcon", header.transform, UIShapeGraphic.ShapeType.TrophyIcon, new Vector2(26f, 26f), Color.white);
        SetAnchor(hCup.rectTransform, new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(28f, 0f));

        CreateOutlinedText("LBTitle", header.transform, font, "BẢNG XẾP HẠNG", 23, TextAnchor.MiddleLeft,
            Color.white, OutlineDark, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(52f, 0f), new Vector2(330f, 40f), true);

        refs.leaderboardBestText = CreateOutlinedText("LBBestText", header.transform, font, "KỶ LỤC: 0", 17, TextAnchor.MiddleRight,
            Color.white, OutlineDark, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-130f, 0f), new Vector2(220f, 34f), true);

        refs.leaderboardCloseButton = CreateArcadeButton(
            "CloseLBBtn", header.transform, font, "ĐÓNG ✕", 15,
            new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-14f, 0f), new Vector2(102f, 38f),
            FlappyRed, new Color(0.58f, 0.14f, 0.10f), out _, out _
        );

        UIShapeGraphic colBar = CreatePlaque(
            "ColumnsHeader", board.transform,
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -78f), new Vector2(746f, 32f),
            SlotInsetCol, SlotInsetCol, 8f, 2f
        );
        CreateOutlinedText("C1", colBar.transform, font, "HẠNG", 13, TextAnchor.MiddleCenter, OutlineDark, Color.clear, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(10f, 0f), new Vector2(64f, 26f), false);
        CreateOutlinedText("C2", colBar.transform, font, "NGƯỜI CHƠI", 13, TextAnchor.MiddleLeft, OutlineDark, Color.clear, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(88f, 0f), new Vector2(180f, 26f), false);
        CreateOutlinedText("C3", colBar.transform, font, "BẢN ĐỒ & ĐỘ KHÓ", 13, TextAnchor.MiddleLeft, OutlineDark, Color.clear, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(280f, 0f), new Vector2(220f, 26f), false);
        CreateOutlinedText("C4", colBar.transform, font, "THỜI GIAN", 13, TextAnchor.MiddleCenter, OutlineDark, Color.clear, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(510f, 0f), new Vector2(105f, 26f), false);
        CreateOutlinedText("C5", colBar.transform, font, "ĐIỂM SỐ", 13, TextAnchor.MiddleRight, OutlineDark, Color.clear, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-16f, 0f), new Vector2(115f, 26f), false);

        int rows = 8;
        refs.lbRowBgs = new UIShapeGraphic[rows];
        refs.lbRankTexts = new Text[rows];
        refs.lbNameTexts = new Text[rows];
        refs.lbMetaTexts = new Text[rows];
        refs.lbDateTexts = new Text[rows];
        refs.lbScoreTexts = new Text[rows];

        for (int i = 0; i < rows; i++)
        {
            float y = -118f - i * 44f;
            UIShapeGraphic rowBg = CreatePlaque(
                $"LBRow_{i + 1}", board.transform,
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, y), new Vector2(746f, 38f),
                CardCreamCol, BoardTanBottom, 8f, 2f
            );
            refs.lbRowBgs[i] = rowBg;

            refs.lbRankTexts[i] = CreateOutlinedText("Rank", rowBg.transform, font, $"#{i + 1}", 16, TextAnchor.MiddleCenter,
                Color.white, OutlineDark, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(10f, 0f), new Vector2(64f, 30f), true);

            refs.lbNameTexts[i] = CreateOutlinedText("Player", rowBg.transform, font, "---", 15, TextAnchor.MiddleLeft,
                OutlineDark, Color.clear, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(88f, 0f), new Vector2(185f, 30f), false);

            refs.lbMetaTexts[i] = CreateOutlinedText("Meta", rowBg.transform, font, "---", 13, TextAnchor.MiddleLeft,
                new Color(0.42f, 0.30f, 0.30f), Color.clear, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(280f, 0f), new Vector2(225f, 30f), false);

            refs.lbDateTexts[i] = CreateOutlinedText("Date", rowBg.transform, font, "", 12, TextAnchor.MiddleCenter,
                new Color(0.48f, 0.38f, 0.34f), Color.clear, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(510f, 0f), new Vector2(105f, 30f), false);

            refs.lbScoreTexts[i] = CreateOutlinedText("Score", rowBg.transform, font, "-", 18, TextAnchor.MiddleRight,
                Color.white, OutlineDark, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-16f, 0f), new Vector2(115f, 30f), true);
        }

        refs.leaderboardClearButton = CreateArcadeButton(
            "ClearLBBtn", board.transform, font, "XÓA LỊCH SỬ ĐIỂM", 14,
            new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(22f, 16f), new Vector2(190f, 44f),
            MutedTabCol, OutlineDark, out _, out _
        );

        refs.leaderboardFooterCloseButton = CreateArcadeButton(
            "DoneLBBtn", board.transform, font, "XONG", 17,
            new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-22f, 16f), new Vector2(160f, 44f),
            FlappyGreen, FlappyGreenLip, out _, out _
        );
    }

    // =========================================================================
    // 7. BẢNG KẾT QUẢ & HUY CHƯƠNG MẪU FLAPPY BIRD (SCOREBOARD MODAL)
    // =========================================================================

    private static void BuildScoreboardModal(Transform canvasParent, Font font, FlappyArcadeUIRefs refs)
    {
        GameObject modal = CreateModalBackdrop("ScoreboardModal", canvasParent);
        refs.scoreboardModal = modal;

        UIShapeGraphic board = CreatePlaque(
            "FlappyScoreboardCard", modal.transform,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(540f, 396f),
            BoardTanTop, BoardTanBottom, 18f, 4f
        );
        AddHardDropShadow(board.gameObject, new Vector2(0f, -8f));

        UIShapeGraphic header = CreatePlaque(
            "SBHeader", board.transform,
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -16f), new Vector2(492f, 58f),
            FlappyGreen, FlappyGreenLip, 13f, 3.5f
        );
        refs.scoreboardHeaderBg = header;
        refs.scoreboardHeaderText = CreateOutlinedText(
            "SBHeaderText", header.transform, font, "CHIẾN THẮNG!", 30, TextAnchor.MiddleCenter,
            Color.white, OutlineDark, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(460f, 46f), true
        );

        UIShapeGraphic insetBox = CreatePlaque(
            "SBInsetBox", board.transform,
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -86f), new Vector2(492f, 186f),
            SlotInsetCol, new Color(0.73f, 0.68f, 0.40f), 14f, 3f
        );

        CreateOutlinedText("MedalLabel", insetBox.transform, font, "HUY CHƯƠNG", 13, TextAnchor.MiddleCenter,
            OutlineDark, Color.clear, new Vector2(0f, 1f), new Vector2(0.5f, 1f), new Vector2(105f, -14f), new Vector2(160f, 22f), false);

        UIShapeGraphic medalBg = new GameObject("MedalCircle").AddComponent<UIShapeGraphic>();
        medalBg.transform.SetParent(insetBox.transform, false);
        medalBg.shapeType = UIShapeGraphic.ShapeType.Circle;
        medalBg.color = FlappyGold;
        medalBg.borderThickness = 4f;
        medalBg.borderColor = OutlineDark;
        SetAnchor(medalBg.rectTransform, new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(105f, -2f));
        medalBg.rectTransform.sizeDelta = new Vector2(92f, 92f);
        refs.medalCircleBg = medalBg;

        UIShapeGraphic mIcon = CreateIcon("MedalStar", medalBg.transform, UIShapeGraphic.ShapeType.StarIcon, new Vector2(46f, 46f), new Color(1f, 0.96f, 0.72f));
        mIcon.borderThickness = 2f;
        mIcon.borderColor = OutlineDark;
        refs.medalIcon = mIcon;

        refs.medalNameText = CreateOutlinedText("MedalRankName", insetBox.transform, font, "HUY CHƯƠNG VÀNG", 13, TextAnchor.MiddleCenter,
            Color.white, OutlineDark, new Vector2(0f, 0f), new Vector2(0.5f, 0f), new Vector2(105f, 12f), new Vector2(175f, 22f), true);

        CreateOutlinedText("ScoreCaption", insetBox.transform, font, "ĐIỂM SỐ:", 14, TextAnchor.MiddleLeft,
            OutlineDark, Color.clear, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(218f, -18f), new Vector2(120f, 26f), false);

        refs.sbScoreValueText = CreateOutlinedText("ScoreVal", insetBox.transform, font, "0", 28, TextAnchor.MiddleRight,
            Color.white, OutlineDark, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-22f, -13f), new Vector2(150f, 36f), true);

        UIShapeGraphic newBadge = CreatePlaque(
            "NewRecordStamp", insetBox.transform,
            new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(298f, -20f), new Vector2(56f, 22f),
            FlappyRed, FlappyRed, 5f, 1.5f
        );
        CreateOutlinedText("NewTxt", newBadge.transform, font, "MỚI!", 11, TextAnchor.MiddleCenter,
            Color.white, OutlineDark, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(52f, 20f), true);
        refs.sbNewRecordBadge = newBadge.gameObject;

        CreateOutlinedText("BestCaption", insetBox.transform, font, "KỶ LỤC MÁY:", 14, TextAnchor.MiddleLeft,
            OutlineDark, Color.clear, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(218f, -74f), new Vector2(130f, 26f), false);

        refs.sbBestValueText = CreateOutlinedText("BestVal", insetBox.transform, font, "0", 24, TextAnchor.MiddleRight,
            Color.white, OutlineDark, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-22f, -70f), new Vector2(150f, 32f), true);

        CreateOutlinedText("CoinCaption", insetBox.transform, font, "XU NHẬN:", 14, TextAnchor.MiddleLeft,
            OutlineDark, Color.clear, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(218f, -130f), new Vector2(120f, 26f), false);

        refs.sbCoinsEarnedText = CreateOutlinedText("CoinsEarnedVal", insetBox.transform, font, "+0 XU", 22, TextAnchor.MiddleRight,
            new Color(1f, 0.90f, 0.30f), OutlineDark, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-22f, -126f), new Vector2(160f, 32f), true);

        refs.sbBreakdownText = CreateOutlinedText(
            "BreakdownText", board.transform, font, "Đã lưu kết quả vào Bảng xếp hạng trên máy!", 13, TextAnchor.MiddleCenter,
            OutlineDark, Color.clear, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -282f), new Vector2(490f, 24f), false
        );

        GameObject rowObj = new GameObject("ScoreboardButtons");
        rowObj.transform.SetParent(board.transform, false);
        RectTransform rowRect = rowObj.AddComponent<RectTransform>();
        SetAnchor(rowRect, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 18f));
        rowRect.sizeDelta = new Vector2(496f, 52f);

        HorizontalLayoutGroup hlg = rowObj.AddComponent<HorizontalLayoutGroup>();
        hlg.childAlignment = TextAnchor.MiddleCenter;
        hlg.spacing = 12f;
        hlg.childControlWidth = false;
        hlg.childControlHeight = false;
        hlg.childForceExpandWidth = false;
        hlg.childForceExpandHeight = false;

        refs.sbResumeButton = CreateArcadeButton(
            "ResumeBtn", rowObj.transform, font, "▶ TIẾP TỤC", 16,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(154f, 48f),
            FlappyGreen, FlappyGreenLip, out _, out _
        );

        refs.sbRestartButton = CreateArcadeButton(
            "RestartBtn", rowObj.transform, font, "↻ CHƠI LẠI", 16,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(154f, 48f),
            FlappyGreen, FlappyGreenLip, out _, out _
        );

        refs.sbLeaderboardButton = CreateArcadeButton(
            "OpenLBFromResultBtn", rowObj.transform, font, "XẾP HẠNG", 16,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(150f, 48f),
            FlappyGold, FlappyGoldLip, out _, out _
        );

        refs.sbMenuButton = CreateArcadeButton(
            "BackMenuBtn", rowObj.transform, font, "MENU", 16,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(138f, 48f),
            FlappySkyBlue, FlappySkyLip, out _, out _
        );
    }

    // =========================================================================
    // CÁC HÀM TIỆN ÍCH VẼ KHUNG & NÚT BẤM NỔI 3D KIỂU FLAPPY ARCADE
    // =========================================================================

    private static void ApplyButtonColorTransition(Button btn)
    {
        ColorBlock cb = btn.colors;
        cb.normalColor = Color.white;
        cb.highlightedColor = new Color(1.07f, 1.07f, 1.04f, 1f);
        cb.pressedColor = new Color(0.84f, 0.84f, 0.80f, 1f);
        cb.selectedColor = Color.white;
        cb.fadeDuration = 0.06f;
        btn.colors = cb;
    }

    private static GameObject CreateModalBackdrop(string name, Transform parent)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        Image img = obj.AddComponent<Image>();
        img.color = new Color(0.10f, 0.08f, 0.10f, 0.62f);
        StretchFull(obj.GetComponent<RectTransform>());
        return obj;
    }

    private static UIShapeGraphic CreatePlaque(
        string name, Transform parent,
        Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size,
        Color topCol, Color bottomCol, float radius, float border)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        UIShapeGraphic g = obj.AddComponent<UIShapeGraphic>();
        g.shapeType = UIShapeGraphic.ShapeType.RoundedRect;
        g.useGradient = true;
        g.color = topCol;
        g.bottomColor = bottomCol;
        g.cornerRadius = radius;
        g.borderThickness = border;
        g.borderColor = OutlineDark;

        RectTransform rt = g.rectTransform;
        SetAnchor(rt, anchor, pivot, pos);
        rt.sizeDelta = size;
        return g;
    }

    private static Button CreateArcadeButton(
        string name, Transform parent, Font font, string label, int fontSize,
        Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size,
        Color fillCol, Color lipShadowCol,
        out UIShapeGraphic bgGraphic, out Text labelText)
    {
        bgGraphic = CreatePlaque(name, parent, anchor, pivot, pos, size,
            Color.Lerp(fillCol, Color.white, 0.10f), fillCol, 11f, 3f);

        Shadow lip = bgGraphic.gameObject.AddComponent<Shadow>();
        lip.effectColor = OutlineDark;
        lip.effectDistance = new Vector2(0f, -4f);

        Button btn = bgGraphic.gameObject.AddComponent<Button>();
        btn.targetGraphic = bgGraphic;
        ApplyButtonColorTransition(btn);

        labelText = CreateOutlinedText("Label", bgGraphic.transform, font, label, fontSize, TextAnchor.MiddleCenter,
            Color.white, OutlineDark, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 1f), size - new Vector2(10f, 4f), true);
        labelText.raycastTarget = false;
        return btn;
    }

    private static UIShapeGraphic CreateIcon(string name, Transform parent, UIShapeGraphic.ShapeType type, Vector2 size, Color col)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        UIShapeGraphic g = obj.AddComponent<UIShapeGraphic>();
        g.shapeType = type;
        g.color = col;
        g.borderThickness = 0f;
        g.raycastTarget = false;
        SetAnchor(g.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero);
        g.rectTransform.sizeDelta = size;
        return g;
    }

    private static Text CreateOutlinedText(
        string name, Transform parent, Font font, string content, int fontSize, TextAnchor align,
        Color textColor, Color outlineColor,
        Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size, bool addOutline)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        Text txt = obj.AddComponent<Text>();
        txt.font = font;
        txt.text = content;
        txt.fontSize = fontSize;
        txt.fontStyle = FontStyle.Bold;
        txt.alignment = align;
        txt.color = textColor;
        txt.horizontalOverflow = HorizontalWrapMode.Overflow;
        txt.verticalOverflow = VerticalWrapMode.Overflow;

        if (addOutline && outlineColor.a > 0.01f)
        {
            Outline ol = obj.AddComponent<Outline>();
            ol.effectColor = outlineColor;
            ol.effectDistance = new Vector2(1.6f, -1.6f);

            Shadow sh = obj.AddComponent<Shadow>();
            sh.effectColor = new Color(0.15f, 0.09f, 0.12f, 0.85f);
            sh.effectDistance = new Vector2(0f, -2.2f);
        }

        RectTransform rt = obj.GetComponent<RectTransform>();
        SetAnchor(rt, anchor, pivot, pos);
        rt.sizeDelta = size;
        return txt;
    }

    private static void AddHardDropShadow(GameObject go, Vector2 offset)
    {
        Shadow sh = go.AddComponent<Shadow>();
        sh.effectColor = new Color(0.14f, 0.09f, 0.12f, 0.55f);
        sh.effectDistance = offset;
    }

    private static void SetAnchor(RectTransform rt, Vector2 anchor, Vector2 pivot, Vector2 pos)
    {
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.pivot = pivot;
        rt.anchoredPosition = pos;
    }

    private static void StretchFull(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    private static Font LoadSafeFont()
    {
        Font f = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (f == null) f = Resources.GetBuiltinResource<Font>("Arial.ttf");
        if (f == null) f = Font.CreateDynamicFontFromOSFont("Arial", 20);
        return f;
    }

    private static void EnsureEventSystem()
    {
        EventSystem es = Object.FindAnyObjectByType<EventSystem>();
        if (es != null) return;

        GameObject esObj = new GameObject("EventSystem");
        esObj.AddComponent<EventSystem>();
#if ENABLE_INPUT_SYSTEM
        esObj.AddComponent<InputSystemUIInputModule>();
#else
        esObj.AddComponent<StandaloneInputModule>();
#endif
    }

    private static void DestroyOldCanvases()
    {
        GameObject old = GameObject.Find("GameCanvas");
        int guard = 0;
        while (old != null && guard < 10)
        {
            guard++;
            if (Application.isPlaying)
            {
                old.name = "__Destroying_OldCanvas_" + guard;
                old.SetActive(false);
                Object.Destroy(old);
            }
            else
            {
                Object.DestroyImmediate(old);
            }
            old = GameObject.Find("GameCanvas");
        }
    }
}
