using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Điều phối trung tâm toàn bộ trò chơi:
/// - Menu Chính xếp dọc ở giữa màn hình (Chơi game, Chọn Map, Shop, Xếp hạng) kèm tên game nổi không đóng khung.
/// - Bảng Cài Đặt mở ra khi bấm Icon Bánh răng (Độ khó, Tên người chơi, Âm thanh, Cần gạt, Rung camera, Đặt lại dữ liệu).
/// - Cửa hàng Bóng 3D, 5 Bản đồ tương tác và Bảng xếp hạng lưu điểm trên máy.
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Trạng thái Trận đấu")]
    public int totalPickups = 10;
    public int currentPickups = 0;
    public int score = 0;
    public int lives = 3;
    public int maxLives = 3;
    public bool isPlayingMatch = false;
    public bool isGameOver = false;
    public bool isPaused = false;

    [Header("Tham chiếu Tương thích Scene Cũ")]
    public Text scoreText;
    public Text livesText;
    public Text shieldText;
    public GameObject resultPanel;
    public Text resultTitleText;
    public Button restartButton;

    private FlappyArcadeUIRefs ui;
    private PlayerController player;

    private GameDifficulty currentDifficulty;
    private ArenaMapType currentMap;
    private float matchElapsedSeconds = 0f;
    private int matchCoinsEarned = 0;
    private float currentShieldMax = 5f;
    private bool shieldActiveState = false;
    private float shieldRemainingState = 0f;
    private int latestLeaderboardRank = -1;

    private bool pausedBySettingsModal = false;
    private bool pendingResetConfirm = false;
    private float toastHoldTimer = 0f;
    private Color flashColor = Color.clear;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {
        Time.timeScale = 1f;

        currentDifficulty = GameDataCatalog.GetSelectedDifficulty();
        currentMap = GameDataCatalog.GetSelectedMap();

        EnsurePlayerExists();

        ui = FlappyArcadeUIBuilder.BuildCompleteUI();
        BindUIEvents();
        ApplyJoystickVisibility();

        OpenMainMenu(rebuild3DArena: true);
    }

    void Update()
    {
        float unscaledDt = Time.unscaledDeltaTime;

        if (isPlayingMatch && !isGameOver && WasEscapePressed())
        {
            if (ui != null && ui.settingsModal != null && ui.settingsModal.activeSelf)
            {
                CloseSettingsModal();
            }
            else
            {
                TogglePause();
            }
        }

        if (isPlayingMatch && !isGameOver && !isPaused)
        {
            matchElapsedSeconds += Time.deltaTime;
            UpdateTimerText();
        }

        AnimateUIEffects(unscaledDt);
    }

    private void EnsurePlayerExists()
    {
        player = FindAnyObjectByType<PlayerController>();
        if (player != null) return;

        GameObject pObj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        pObj.name = "Player";
        pObj.transform.position = new Vector3(0f, 0.5f, 0f);
        Rigidbody rb = pObj.AddComponent<Rigidbody>();
        rb.mass = 1.0f;
        player = pObj.AddComponent<PlayerController>();

        Camera cam = Camera.main;
        if (cam != null)
        {
            CameraController cc = cam.GetComponent<CameraController>();
            if (cc == null) cc = cam.gameObject.AddComponent<CameraController>();
            cc.target = player.transform;
        }
    }

    // =========================================================================
    // KẾT NỐI SỰ KIỆN NÚT BẤM GIAO DIỆN
    // =========================================================================

    private void BindUIEvents()
    {
        // 4 Nút chính xếp dọc ở giữa Menu Chính
        ui.playNowButton.onClick.AddListener(() => { ArcadeSoundFX.PlayClick(); StartNewMatch(); });
        ui.openMapButton.onClick.AddListener(() => { ArcadeSoundFX.PlayClick(); OpenMapModal(); });
        ui.openShopButton.onClick.AddListener(() => { ArcadeSoundFX.PlayClick(); OpenShopModal(); });
        ui.openLeaderboardButton.onClick.AddListener(() => { ArcadeSoundFX.PlayClick(); OpenLeaderboardModal(-1); });

        // Nút Icon Bánh răng Cài đặt (ở Menu Chính & trong HUD)
        ui.settingsIconButton.onClick.AddListener(() => { ArcadeSoundFX.PlayClick(); OpenSettingsModal(); });
        ui.hudSettingsButton.onClick.AddListener(() => { ArcadeSoundFX.PlayClick(); OpenSettingsModal(); });

        // Sự kiện bên trong Bảng Cài Đặt
        ui.settingsCloseButton.onClick.AddListener(() => { ArcadeSoundFX.PlayClick(); CloseSettingsModal(); });
        ui.settingsDoneButton.onClick.AddListener(() => { ArcadeSoundFX.PlayClick(); CloseSettingsModal(); });

        if (ui.playerNameInput != null)
        {
            ui.playerNameInput.onEndEdit.AddListener(val =>
            {
                GameDataCatalog.SetPlayerName(val);
                ui.playerNameInput.text = GameDataCatalog.GetPlayerName();
            });
        }

        for (int i = 0; i < ui.difficultyButtons.Length; i++)
        {
            int idx = i;
            ui.difficultyButtons[i].onClick.AddListener(() =>
            {
                ArcadeSoundFX.PlayClick();
                SelectDifficulty((GameDifficulty)idx);
            });
        }

        ui.sfxToggleButton.onClick.AddListener(() =>
        {
            bool next = !GameDataCatalog.GetSfxEnabled();
            GameDataCatalog.SetSfxEnabled(next);
            if (next) ArcadeSoundFX.PlayClick();
            RefreshSettingsModal();
        });

        ui.sfxVolMinusButton.onClick.AddListener(() =>
        {
            float v = Mathf.Clamp01(Mathf.Round((GameDataCatalog.GetSfxVolume() - 0.20f) * 10f) / 10f);
            GameDataCatalog.SetSfxVolume(v);
            ArcadeSoundFX.PlayClick();
            RefreshSettingsModal();
        });

        ui.sfxVolPlusButton.onClick.AddListener(() =>
        {
            float v = Mathf.Clamp01(Mathf.Round((GameDataCatalog.GetSfxVolume() + 0.20f) * 10f) / 10f);
            GameDataCatalog.SetSfxVolume(v);
            ArcadeSoundFX.PlayClick();
            RefreshSettingsModal();
        });

        ui.joystickToggleButton.onClick.AddListener(() =>
        {
            GameDataCatalog.SetShowJoystick(!GameDataCatalog.GetShowJoystick());
            ArcadeSoundFX.PlayClick();
            ApplyJoystickVisibility();
            RefreshSettingsModal();
        });

        ui.shakeToggleButton.onClick.AddListener(() =>
        {
            GameDataCatalog.SetCameraShakeEnabled(!GameDataCatalog.GetCameraShakeEnabled());
            ArcadeSoundFX.PlayClick();
            RefreshSettingsModal();
        });

        ui.resetDataButton.onClick.AddListener(OnResetAllDataClicked);

        // HUD trong trận
        ui.hudPauseButton.onClick.AddListener(() => { ArcadeSoundFX.PlayClick(); TogglePause(); });
        ui.hudHomeButton.onClick.AddListener(() => { ArcadeSoundFX.PlayClick(); OpenMainMenu(rebuild3DArena: true); });

        // Shop Bóng
        ui.shopCloseButton.onClick.AddListener(() => { ArcadeSoundFX.PlayClick(); ui.shopModal.SetActive(false); });
        for (int i = 0; i < ui.shopActionButtons.Length; i++)
        {
            int skinIdx = i;
            ui.shopActionButtons[i].onClick.AddListener(() => OnShopBallButtonClicked(skinIdx));
        }

        // Chọn Bản đồ
        ui.mapCloseButton.onClick.AddListener(() => { ArcadeSoundFX.PlayClick(); ui.mapModal.SetActive(false); });
        ui.mapPlayNowButton.onClick.AddListener(() =>
        {
            ArcadeSoundFX.PlayClick();
            ui.mapModal.SetActive(false);
            StartNewMatch();
        });
        for (int i = 0; i < ui.mapSelectButtons.Length; i++)
        {
            int mapIdx = i;
            ui.mapSelectButtons[i].onClick.AddListener(() =>
            {
                ArcadeSoundFX.PlayClick();
                SelectArenaMap((ArenaMapType)mapIdx);
            });
        }

        // Bảng xếp hạng
        ui.leaderboardCloseButton.onClick.AddListener(() => { ArcadeSoundFX.PlayClick(); ui.leaderboardModal.SetActive(false); });
        ui.leaderboardFooterCloseButton.onClick.AddListener(() => { ArcadeSoundFX.PlayClick(); ui.leaderboardModal.SetActive(false); });
        ui.leaderboardClearButton.onClick.AddListener(() =>
        {
            ArcadeSoundFX.PlayClick();
            GameDataCatalog.ClearLeaderboard();
            latestLeaderboardRank = -1;
            RefreshLeaderboardView();
            ShowToast("Đã xóa lịch sử Bảng xếp hạng trên máy!");
        });

        // Bảng Kết quả Scoreboard
        ui.sbResumeButton.onClick.AddListener(() => { ArcadeSoundFX.PlayClick(); TogglePause(); });
        ui.sbRestartButton.onClick.AddListener(() => { ArcadeSoundFX.PlayClick(); StartNewMatch(); });
        ui.sbLeaderboardButton.onClick.AddListener(() => { ArcadeSoundFX.PlayClick(); OpenLeaderboardModal(latestLeaderboardRank); });
        ui.sbMenuButton.onClick.AddListener(() => { ArcadeSoundFX.PlayClick(); OpenMainMenu(rebuild3DArena: true); });
    }

    // =========================================================================
    // MENU CHÍNH & BẢNG CÀI ĐẶT
    // =========================================================================

    public void OpenMainMenu(bool rebuild3DArena)
    {
        Time.timeScale = 1f;
        isPlayingMatch = false;
        isGameOver = false;
        isPaused = false;
        pausedBySettingsModal = false;

        if (rebuild3DArena)
        {
            ArenaBuilder.RebuildArena(currentMap, currentDifficulty, player);
        }
        else if (player != null)
        {
            player.ApplySelectedBallSkin();
            player.ResetBallToSpawn();
        }

        ui.mainMenuPanel.SetActive(true);
        ui.gameplayHudPanel.SetActive(false);
        ui.shopModal.SetActive(false);
        ui.mapModal.SetActive(false);
        ui.leaderboardModal.SetActive(false);
        ui.scoreboardModal.SetActive(false);
        ui.settingsModal.SetActive(false);

        RefreshMainMenuDisplay();
    }

    private void RefreshMainMenuDisplay()
    {
        if (ui == null) return;

        ui.menuCoinsText.text = $"{GameDataCatalog.GetCoins()} XU";

        MapDefinition mapDef = GameDataCatalog.GetMapDefinition(currentMap);
        DifficultyConfig diffCfg = GameDataCatalog.GetDifficultyConfig(currentDifficulty);
        if (ui.menuSubStatusText != null)
        {
            ui.menuSubStatusText.text = $"{mapDef.displayName}   •   Độ khó: {diffCfg.displayName}";
        }
    }

    private void OpenSettingsModal()
    {
        pendingResetConfirm = false;

        // Nếu mở Cài đặt khi đang chơi dở trận -> tạm dừng vật lý game cho tới khi đóng Cài đặt
        if (isPlayingMatch && !isGameOver && !isPaused)
        {
            isPaused = true;
            pausedBySettingsModal = true;
            Time.timeScale = 0f;
        }

        RefreshSettingsModal();
        ui.settingsModal.SetActive(true);
    }

    private void CloseSettingsModal()
    {
        if (ui.playerNameInput != null)
        {
            GameDataCatalog.SetPlayerName(ui.playerNameInput.text);
        }

        ui.settingsModal.SetActive(false);
        pendingResetConfirm = false;

        if (pausedBySettingsModal)
        {
            pausedBySettingsModal = false;
            isPaused = false;
            Time.timeScale = 1f;
        }

        RefreshMainMenuDisplay();
    }

    private void RefreshSettingsModal()
    {
        if (ui == null) return;

        if (ui.playerNameInput != null)
        {
            ui.playerNameInput.text = GameDataCatalog.GetPlayerName();
        }

        // Độ khó
        DifficultyConfig diffCfg = GameDataCatalog.GetDifficultyConfig(currentDifficulty);
        ui.difficultySummaryText.text = $"{diffCfg.summary} • +{diffCfg.coinsPerPickup} Xu/ngọc";

        for (int i = 0; i < ui.difficultyButtons.Length; i++)
        {
            bool active = (i == (int)currentDifficulty);
            DifficultyConfig dc = GameDataCatalog.Difficulties[i];
            Color c = active ? dc.badgeColor : FlappyArcadeUIBuilder.MutedTabCol;
            ApplyButtonBgColor(ui.difficultyButtonBgs[i], c, active);
            ui.difficultyButtonLabels[i].text = active ? $"✓ {dc.displayName}" : dc.displayName;
        }

        // Âm thanh
        bool sfxOn = GameDataCatalog.GetSfxEnabled();
        ApplyButtonBgColor(ui.sfxToggleBg, sfxOn ? FlappyArcadeUIBuilder.FlappyGreen : FlappyArcadeUIBuilder.MutedTabCol, sfxOn);
        ui.sfxToggleLabel.text = sfxOn ? "✓ ĐANG BẬT" : "ĐÃ TẮT";
        ui.sfxVolumeText.text = $"{Mathf.RoundToInt(GameDataCatalog.GetSfxVolume() * 100f)}%";

        // Cần gạt cảm ứng
        bool joyOn = GameDataCatalog.GetShowJoystick();
        ApplyButtonBgColor(ui.joystickToggleBg, joyOn ? FlappyArcadeUIBuilder.FlappyGreen : FlappyArcadeUIBuilder.MutedTabCol, joyOn);
        ui.joystickToggleLabel.text = joyOn ? "✓ ĐANG HIỆN" : "ĐANG ẨN";

        // Rung Camera
        bool shakeOn = GameDataCatalog.GetCameraShakeEnabled();
        ApplyButtonBgColor(ui.shakeToggleBg, shakeOn ? FlappyArcadeUIBuilder.FlappyGreen : FlappyArcadeUIBuilder.MutedTabCol, shakeOn);
        ui.shakeToggleLabel.text = shakeOn ? "✓ ĐANG BẬT" : "ĐÃ TẮT";

        // Nút Đặt lại dữ liệu
        ApplyButtonBgColor(ui.resetDataBg, pendingResetConfirm ? FlappyArcadeUIBuilder.FlappyRed : FlappyArcadeUIBuilder.MutedTabCol, pendingResetConfirm);
        ui.resetDataLabel.text = pendingResetConfirm ? "BẤM LẦN NỮA ĐỂ XÓA" : "ĐẶT LẠI DỮ LIỆU";
    }

    private static void ApplyButtonBgColor(UIShapeGraphic bg, Color baseCol, bool highlighted)
    {
        if (bg == null) return;
        bg.color = Color.Lerp(baseCol, Color.white, highlighted ? 0.12f : 0f);
        bg.bottomColor = baseCol;
        bg.SetVerticesDirty();
    }

    private void ApplyJoystickVisibility()
    {
        if (ui != null && ui.virtualJoystickRoot != null)
        {
            ui.virtualJoystickRoot.SetActive(GameDataCatalog.GetShowJoystick());
        }
    }

    private void OnResetAllDataClicked()
    {
        ArcadeSoundFX.PlayClick();
        if (!pendingResetConfirm)
        {
            pendingResetConfirm = true;
            RefreshSettingsModal();
            return;
        }

        pendingResetConfirm = false;
        GameDataCatalog.ResetAllDataKeepName();
        if (player != null) player.ApplySelectedBallSkin();
        RefreshSettingsModal();
        RefreshMainMenuDisplay();
        if (isPlayingMatch) RefreshGameplayHUD();
        ShowToast("Đã đặt lại Xu, Bóng trong Shop và Bảng xếp hạng!");
    }

    private void SelectDifficulty(GameDifficulty diff)
    {
        currentDifficulty = diff;
        GameDataCatalog.SetSelectedDifficulty(diff);
        if (!isPlayingMatch)
        {
            ArenaBuilder.RebuildArena(currentMap, currentDifficulty, player);
        }
        RefreshSettingsModal();
        RefreshMainMenuDisplay();
        ShowToast($"Đã chọn mức độ khó: {GameDataCatalog.GetDifficultyConfig(diff).displayName} (áp dụng cho ván chơi)");
    }

    public void StartNewMatch()
    {
        Time.timeScale = 1f;
        DifficultyConfig diffCfg = GameDataCatalog.GetDifficultyConfig(currentDifficulty);

        ArenaBuilder.RebuildArena(currentMap, currentDifficulty, player);

        totalPickups = diffCfg.pickupCount;
        currentPickups = 0;
        score = 0;
        lives = diffCfg.startLives;
        maxLives = diffCfg.startLives;
        matchElapsedSeconds = 0f;
        matchCoinsEarned = 0;
        currentShieldMax = diffCfg.shieldDuration;
        shieldActiveState = false;
        shieldRemainingState = 0f;

        isPlayingMatch = true;
        isGameOver = false;
        isPaused = false;
        pausedBySettingsModal = false;

        ui.mainMenuPanel.SetActive(false);
        ui.shopModal.SetActive(false);
        ui.mapModal.SetActive(false);
        ui.leaderboardModal.SetActive(false);
        ui.scoreboardModal.SetActive(false);
        ui.settingsModal.SetActive(false);
        ui.gameplayHudPanel.SetActive(true);
        ApplyJoystickVisibility();

        RefreshGameplayHUD();
        MapDefinition mapDef = GameDataCatalog.GetMapDefinition(currentMap);
        ShowToast($"{mapDef.displayName} ({diffCfg.displayName}) — Thu thập đủ {totalPickups} Ngọc!");
    }

    // ======================== CỬA HÀNG MUA BÓNG ========================

    private void OpenShopModal()
    {
        RefreshShopModal();
        ui.shopModal.SetActive(true);
    }

    private void RefreshShopModal()
    {
        int coins = GameDataCatalog.GetCoins();
        ui.shopCoinsText.text = $"{coins} XU";
        string equippedId = GameDataCatalog.GetSelectedBallId();

        for (int i = 0; i < GameDataCatalog.BallSkins.Length; i++)
        {
            BallSkinDefinition skin = GameDataCatalog.BallSkins[i];
            bool owned = GameDataCatalog.IsBallOwned(skin.id);
            bool equipped = (skin.id == equippedId);

            ui.shopCardBgs[i].borderColor = equipped
                ? FlappyArcadeUIBuilder.FlappyGreen
                : FlappyArcadeUIBuilder.OutlineDark;
            ui.shopCardBgs[i].borderThickness = equipped ? 4.5f : 3f;
            ui.shopCardBgs[i].SetVerticesDirty();

            Color btnCol;
            if (equipped)
            {
                btnCol = FlappyArcadeUIBuilder.FlappyGreen;
                ui.shopActionButtonLabels[i].text = "✓ ĐANG DÙNG";
            }
            else if (owned)
            {
                btnCol = FlappyArcadeUIBuilder.FlappySkyBlue;
                ui.shopActionButtonLabels[i].text = "TRANG BỊ";
            }
            else
            {
                btnCol = (coins >= skin.priceCoins)
                    ? FlappyArcadeUIBuilder.FlappyOrange
                    : FlappyArcadeUIBuilder.MutedTabCol;
                ui.shopActionButtonLabels[i].text = $"MUA • {skin.priceCoins} XU";
            }

            ApplyButtonBgColor(ui.shopActionButtonBgs[i], btnCol, true);
        }
    }

    private void OnShopBallButtonClicked(int index)
    {
        if (index < 0 || index >= GameDataCatalog.BallSkins.Length) return;
        BallSkinDefinition skin = GameDataCatalog.BallSkins[index];

        if (GameDataCatalog.IsBallOwned(skin.id))
        {
            ArcadeSoundFX.PlayClick();
            GameDataCatalog.SetSelectedBallId(skin.id);
            if (player != null) player.ApplySelectedBallSkin();
            RefreshShopModal();
            RefreshMainMenuDisplay();
            ShowToast($"Đã chọn {skin.displayName}!");
            return;
        }

        if (GameDataCatalog.TrySpendCoins(skin.priceCoins))
        {
            ArcadeSoundFX.PlayCoin();
            GameDataCatalog.UnlockBall(skin.id);
            GameDataCatalog.SetSelectedBallId(skin.id);
            if (player != null) player.ApplySelectedBallSkin();
            RefreshShopModal();
            RefreshMainMenuDisplay();
            ShowToast($"Mua thành công {skin.displayName}!");
        }
        else
        {
            ArcadeSoundFX.PlayHit();
            int missing = skin.priceCoins - GameDataCatalog.GetCoins();
            ShowToast($"Chưa đủ Xu! Cần thêm {missing} Xu nữa (hãy chơi ăn Ngọc & Xu).");
        }
    }

    // ======================== CHỌN BẢN ĐỒ ========================

    private void OpenMapModal()
    {
        RefreshMapModal();
        ui.mapModal.SetActive(true);
    }

    private void SelectArenaMap(ArenaMapType map)
    {
        currentMap = map;
        GameDataCatalog.SetSelectedMap(map);
        ArenaBuilder.RebuildArena(currentMap, currentDifficulty, player);
        RefreshMapModal();
        RefreshMainMenuDisplay();
        ShowToast($"Đã chọn bản đồ: {GameDataCatalog.GetMapDefinition(map).displayName}");
    }

    private void RefreshMapModal()
    {
        for (int i = 0; i < GameDataCatalog.Maps.Length; i++)
        {
            bool selected = (i == (int)currentMap);
            ui.mapCardBgs[i].borderColor = selected
                ? FlappyArcadeUIBuilder.FlappyGreen
                : FlappyArcadeUIBuilder.OutlineDark;
            ui.mapCardBgs[i].borderThickness = selected ? 4.5f : 3f;
            ui.mapCardBgs[i].SetVerticesDirty();

            Color btnCol = selected ? FlappyArcadeUIBuilder.FlappyGreen : FlappyArcadeUIBuilder.FlappyOrange;
            ApplyButtonBgColor(ui.mapSelectButtonBgs[i], btnCol, true);
            ui.mapSelectButtonLabels[i].text = selected ? "✓ ĐANG CHỌN" : "CHỌN MAP";
        }
    }

    // ======================== BẢNG XẾP HẠNG TRÊN MÁY ========================

    private void OpenLeaderboardModal(int highlightRank)
    {
        latestLeaderboardRank = highlightRank;
        RefreshLeaderboardView();
        ui.leaderboardModal.SetActive(true);
    }

    private void RefreshLeaderboardView()
    {
        ui.leaderboardBestText.text = $"KỶ LỤC MÁY: {GameDataCatalog.GetBestScore()}";
        List<LeaderboardEntry> entries = GameDataCatalog.GetLeaderboard();

        for (int i = 0; i < ui.lbRowBgs.Length; i++)
        {
            bool hasData = i < entries.Count;
            bool isHighlighted = (hasData && i == latestLeaderboardRank);

            Color rowTop = isHighlighted
                ? new Color(1.00f, 0.94f, 0.62f, 1f)
                : FlappyArcadeUIBuilder.CardCreamCol;
            ui.lbRowBgs[i].color = rowTop;
            ui.lbRowBgs[i].bottomColor = rowTop * 0.94f;
            ui.lbRowBgs[i].borderColor = isHighlighted
                ? FlappyArcadeUIBuilder.FlappyOrange
                : FlappyArcadeUIBuilder.OutlineDark;
            ui.lbRowBgs[i].SetVerticesDirty();

            Color rankCol = (i == 0) ? new Color(1f, 0.84f, 0.22f)
                          : (i == 1) ? new Color(0.88f, 0.92f, 0.96f)
                          : (i == 2) ? new Color(0.92f, 0.62f, 0.34f)
                          : Color.white;
            ui.lbRankTexts[i].color = rankCol;
            ui.lbRankTexts[i].text = $"#{i + 1}";

            if (hasData)
            {
                LeaderboardEntry e = entries[i];
                ui.lbNameTexts[i].text  = e.playerName;
                ui.lbMetaTexts[i].text  = $"{e.mapName} • {e.difficultyName}";
                ui.lbDateTexts[i].text  = e.dateText;
                ui.lbScoreTexts[i].text = $"{e.score} Đ";
            }
            else
            {
                ui.lbNameTexts[i].text  = "Chưa có kỷ lục";
                ui.lbMetaTexts[i].text  = "---";
                ui.lbDateTexts[i].text  = "--/--";
                ui.lbScoreTexts[i].text = "-";
            }
        }
    }

    // =========================================================================
    // XỬ LÝ SỰ KIỆN TRONG TRẬN CHƠI (ĂN NGỌC, ĂN XU, KHIÊN, MẤT MẠNG, THẮNG/THUA)
    // =========================================================================

    public void CollectPickup(int basePoints = 10)
    {
        DifficultyConfig cfg = GameDataCatalog.GetDifficultyConfig(currentDifficulty);
        CollectPickup(basePoints, cfg.coinsPerPickup);
    }

    public void CollectPickup(int basePoints, int coinReward)
    {
        if (!isPlayingMatch || isGameOver) return;

        ArcadeSoundFX.PlayPickup();
        DifficultyConfig cfg = GameDataCatalog.GetDifficultyConfig(currentDifficulty);
        int gainedScore = Mathf.RoundToInt(basePoints * cfg.scoreMultiplier);

        score += gainedScore;
        currentPickups++;

        if (coinReward > 0)
        {
            matchCoinsEarned += coinReward;
            GameDataCatalog.AddCoins(coinReward);
            PulseCoinBadge();
        }

        if (ui.hudBigScoreText != null)
        {
            ui.hudBigScoreText.rectTransform.localScale = new Vector3(1.25f, 1.25f, 1f);
        }

        RefreshGameplayHUD();

        if (currentPickups >= totalPickups)
        {
            FinishMatch(isWin: true);
        }
        else
        {
            ShowToast($"+{gainedScore} ĐIỂM   •   +{coinReward} XU  ({currentPickups}/{totalPickups})");
        }
    }

    public void CollectBonusCoin(int coinAmount)
    {
        if (!isPlayingMatch || isGameOver) return;

        ArcadeSoundFX.PlayCoin();
        DifficultyConfig cfg = GameDataCatalog.GetDifficultyConfig(currentDifficulty);
        int bonusPoints = Mathf.RoundToInt(5f * cfg.scoreMultiplier);

        score += bonusPoints;
        matchCoinsEarned += coinAmount;
        GameDataCatalog.AddCoins(coinAmount);
        PulseCoinBadge();
        RefreshGameplayHUD();

        ShowToast($"ĐỒNG XU VÀNG!  +{coinAmount} XU  +{bonusPoints} ĐIỂM");
    }

    public void NotifyShieldActivated(float duration)
    {
        ArcadeSoundFX.PlayShield();
        currentShieldMax = Mathf.Max(1f, duration);
        UpdateUI(true, duration);
        TriggerFlash(new Color(0.25f, 0.78f, 1.00f, 0.20f));
        ShowToast("BẬT KHIÊN BẢO VỆ! Miễn nhiễm lửa, gai & húc vỡ vật cản!");
    }

    public void NotifyShieldBlockedHazard(string message)
    {
        if (!isPlayingMatch || isGameOver) return;
        ArcadeSoundFX.PlayPickup();
        score += 15;
        RefreshGameplayHUD();
        ShowToast(message);
    }

    public void LoseLife()
    {
        LoseLife("Va chạm chướng ngại! Mất 1 mạng");
    }

    public void LoseLife(string reason)
    {
        if (!isPlayingMatch || isGameOver) return;

        ArcadeSoundFX.PlayHit();
        lives--;
        TriggerFlash(new Color(0.95f, 0.22f, 0.16f, 0.30f));
        RefreshGameplayHUD();

        if (lives <= 0)
        {
            FinishMatch(isWin: false);
        }
        else
        {
            ShowToast($"{reason}  (Còn {lives} mạng)");
        }
    }

    public void UpdateUI(bool shieldActive, float shieldRemainingTime)
    {
        shieldActiveState = shieldActive;
        shieldRemainingState = Mathf.Max(0f, shieldRemainingTime);
        RefreshGameplayHUD();
    }

    private void RefreshGameplayHUD()
    {
        if (ui == null) return;

        ui.hudBigScoreText.text = score.ToString();

        MapDefinition mapDef = GameDataCatalog.GetMapDefinition(currentMap);
        DifficultyConfig diffCfg = GameDataCatalog.GetDifficultyConfig(currentDifficulty);
        ui.hudSubProgressText.text = $"Ngọc: {currentPickups}/{totalPickups}  •  {mapDef.displayName} ({diffCfg.displayName})";

        ui.hudCoinsText.text = $"{GameDataCatalog.GetCoins()} XU";

        for (int i = 0; i < ui.hudHeartIcons.Length; i++)
        {
            bool visibleForDiff = i < maxLives;
            ui.hudHeartIcons[i].gameObject.SetActive(visibleForDiff);
            if (visibleForDiff)
            {
                bool alive = i < lives;
                ui.hudHeartIcons[i].color = alive
                    ? FlappyArcadeUIBuilder.FlappyRed
                    : new Color(0.45f, 0.38f, 0.36f, 0.35f);
                ui.hudHeartIcons[i].SetVerticesDirty();
            }
        }

        if (ui.hudShieldBox != null)
        {
            ui.hudShieldBox.SetActive(shieldActiveState);
            if (shieldActiveState)
            {
                ui.hudShieldTimerText.text = $"KHIÊN: {shieldRemainingState:F1}s";
                float ratio = Mathf.Clamp01(shieldRemainingState / Mathf.Max(0.1f, currentShieldMax));
                ui.hudShieldFillRect.sizeDelta = new Vector2(ratio * ui.hudShieldMaxWidth, ui.hudShieldFillRect.sizeDelta.y);
            }
        }

        UpdateTimerText();
    }

    private void UpdateTimerText()
    {
        if (ui == null || ui.hudTimerText == null) return;
        int sec = Mathf.FloorToInt(matchElapsedSeconds);
        ui.hudTimerText.text = $"{(sec / 60):00}:{(sec % 60):00}";
    }

    public void TogglePause()
    {
        if (!isPlayingMatch || isGameOver) return;

        pausedBySettingsModal = false;
        ui.settingsModal.SetActive(false);

        isPaused = !isPaused;
        Time.timeScale = isPaused ? 0f : 1f;

        if (isPaused)
        {
            ShowScoreboardModal(
                headerTitle: "TẠM DỪNG",
                headerColor: FlappyArcadeUIBuilder.FlappySkyBlue,
                isPauseView: true,
                isNewBest: false,
                breakdown: $"Đang chơi: {GameDataCatalog.GetMapDefinition(currentMap).displayName} • Bấm Tiếp tục để lăn bóng!"
            );
        }
        else
        {
            ui.scoreboardModal.SetActive(false);
        }
    }

    private void FinishMatch(bool isWin)
    {
        isGameOver = true;
        isPaused = false;
        pausedBySettingsModal = false;
        Time.timeScale = 0f;

        DifficultyConfig diffCfg = GameDataCatalog.GetDifficultyConfig(currentDifficulty);
        int lifeBonus = 0;
        int speedBonus = 0;

        if (isWin)
        {
            ArcadeSoundFX.PlayWin();
            lifeBonus = Mathf.RoundToInt(Mathf.Max(0, lives) * 20f * diffCfg.scoreMultiplier);
            speedBonus = Mathf.RoundToInt(Mathf.Max(0f, 60f - matchElapsedSeconds) * 1.2f * diffCfg.scoreMultiplier);
            score += lifeBonus + speedBonus;

            matchCoinsEarned += diffCfg.winBonusCoins;
            GameDataCatalog.AddCoins(diffCfg.winBonusCoins);
            TriggerFlash(new Color(0.45f, 0.90f, 0.25f, 0.26f));
        }

        RefreshGameplayHUD();

        bool isNewBest = GameDataCatalog.RecordLeaderboardScore(score, currentDifficulty, currentMap, out latestLeaderboardRank);

        string summary = isWin
            ? $"Thưởng mạng & tốc độ: +{lifeBonus + speedBonus} Đ • Thưởng thắng: +{diffCfg.winBonusCoins} Xu • Đã lưu điểm!"
            : $"Thu thập {currentPickups}/{totalPickups} Ngọc • Đã lưu điểm vào Bảng xếp hạng trên máy!";

        ShowScoreboardModal(
            headerTitle: isWin ? "CHIẾN THẮNG!" : "KẾT THÚC!",
            headerColor: isWin ? FlappyArcadeUIBuilder.FlappyGreen : FlappyArcadeUIBuilder.FlappyOrange,
            isPauseView: false,
            isNewBest: isNewBest,
            breakdown: summary
        );
    }

    private void ShowScoreboardModal(string headerTitle, Color headerColor, bool isPauseView, bool isNewBest, string breakdown)
    {
        ui.scoreboardModal.SetActive(true);

        ui.scoreboardHeaderBg.color = Color.Lerp(headerColor, Color.white, 0.1f);
        ui.scoreboardHeaderBg.bottomColor = headerColor;
        ui.scoreboardHeaderBg.SetVerticesDirty();
        ui.scoreboardHeaderText.text = headerTitle;

        ui.sbScoreValueText.text = score.ToString();
        ui.sbBestValueText.text = GameDataCatalog.GetBestScore().ToString();
        ui.sbCoinsEarnedText.text = $"+{matchCoinsEarned} XU";
        ui.sbNewRecordBadge.SetActive(isNewBest && !isPauseView);
        ui.sbBreakdownText.text = breakdown;

        ConfigureMedalForScore(score, !isPauseView && lives > 0 && currentPickups >= totalPickups);

        ui.sbResumeButton.gameObject.SetActive(isPauseView);
        ui.sbLeaderboardButton.gameObject.SetActive(!isPauseView);
    }

    private void ConfigureMedalForScore(int finalScore, bool wonMatch)
    {
        Color medalCol;
        string medalTitle;
        UIShapeGraphic.ShapeType iconShape = UIShapeGraphic.ShapeType.StarIcon;

        if (finalScore >= 320 || (wonMatch && currentDifficulty == GameDifficulty.Hard))
        {
            medalCol = new Color(0.72f, 0.94f, 1.00f);
            medalTitle = "BẠCH KIM";
            iconShape = UIShapeGraphic.ShapeType.CrownIcon;
        }
        else if (finalScore >= 180 || wonMatch)
        {
            medalCol = new Color(0.98f, 0.76f, 0.16f);
            medalTitle = "HUY CHƯƠNG VÀNG";
            iconShape = UIShapeGraphic.ShapeType.CrownIcon;
        }
        else if (finalScore >= 90)
        {
            medalCol = new Color(0.84f, 0.87f, 0.90f);
            medalTitle = "HUY CHƯƠNG BẠC";
        }
        else if (finalScore >= 30)
        {
            medalCol = new Color(0.82f, 0.50f, 0.24f);
            medalTitle = "HUY CHƯƠNG ĐỒNG";
        }
        else
        {
            medalCol = new Color(0.64f, 0.60f, 0.44f);
            medalTitle = "KHỞI ĐẦU";
        }

        ui.medalCircleBg.color = medalCol;
        ui.medalCircleBg.SetVerticesDirty();
        ui.medalIcon.shapeType = iconShape;
        ui.medalIcon.SetVerticesDirty();
        ui.medalNameText.text = medalTitle;
    }

    public void RestartGame()
    {
        StartNewMatch();
    }

    // =========================================================================
    // HIỆU ỨNG NHẤP NHÔ LOGO TÊN GAME KHÔNG KHUNG & CHUYỂN ĐỘNG UI
    // =========================================================================

    private void PulseCoinBadge()
    {
        if (ui != null && ui.hudCoinBadgeRect != null)
        {
            ui.hudCoinBadgeRect.localScale = new Vector3(1.16f, 1.16f, 1f);
        }
    }

    public void ShowToast(string message)
    {
        if (ui == null || ui.toastGroup == null) return;
        ui.toastText.text = message;
        ui.toastGroup.alpha = 1f;
        toastHoldTimer = 1.9f;
        ui.toastRect.localScale = new Vector3(0.92f, 0.92f, 1f);
    }

    private void TriggerFlash(Color col)
    {
        if (ui == null || ui.screenFlashImage == null) return;
        flashColor = col;
        ui.screenFlashImage.color = flashColor;
    }

    private void AnimateUIEffects(float dt)
    {
        if (ui == null) return;

        // Hiệu ứng nhấp nhô nhẹ chữ Tên Trò Chơi giữa không trung (giống logo Flappy Bird)
        if (!isPlayingMatch && ui.floatingTitleGroup != null)
        {
            float bobY = 198f + Mathf.Sin(Time.unscaledTime * 2.4f) * 4.5f;
            ui.floatingTitleGroup.anchoredPosition = new Vector2(0f, bobY);
        }

        if (ui.hudBigScoreText != null && (ui.hudBigScoreText.rectTransform.localScale - Vector3.one).sqrMagnitude > 0.0005f)
        {
            ui.hudBigScoreText.rectTransform.localScale = Vector3.Lerp(ui.hudBigScoreText.rectTransform.localScale, Vector3.one, dt * 14f);
        }

        if (ui.hudCoinBadgeRect != null && (ui.hudCoinBadgeRect.localScale - Vector3.one).sqrMagnitude > 0.0005f)
        {
            ui.hudCoinBadgeRect.localScale = Vector3.Lerp(ui.hudCoinBadgeRect.localScale, Vector3.one, dt * 14f);
        }

        if (ui.toastGroup != null && ui.toastGroup.alpha > 0.001f)
        {
            ui.toastRect.localScale = Vector3.Lerp(ui.toastRect.localScale, Vector3.one, dt * 16f);
            if (toastHoldTimer > 0f) toastHoldTimer -= dt;
            else ui.toastGroup.alpha = Mathf.MoveTowards(ui.toastGroup.alpha, 0f, dt * 2.5f);
        }

        if (ui.screenFlashImage != null && flashColor.a > 0.002f)
        {
            flashColor.a = Mathf.MoveTowards(flashColor.a, 0f, dt * 1.2f);
            ui.screenFlashImage.color = flashColor;
        }
    }

    private static bool WasEscapePressed()
    {
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            return true;
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
        if (Input.GetKeyDown(KeyCode.Escape))
            return true;
#endif
        return false;
    }
}
