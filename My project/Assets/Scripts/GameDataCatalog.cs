using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Định nghĩa Độ khó, Bản đồ, Skin Bóng, dữ liệu Cửa hàng và Bảng xếp hạng lưu trên máy (PlayerPrefs).
/// </summary>
public enum GameDifficulty
{
    Easy = 0,
    Normal = 1,
    Hard = 2
}

public enum ArenaMapType
{
    MeadowClassic = 0, // Đồng cỏ cổ điển (Tường gạch đỏ & ống xanh kiểu Flappy)
    FrozenIce     = 1, // Băng giá trơn trượt
    VolcanoFire   = 2, // Hỏa ngục dung nham (Hố lửa)
    SpikeFortress = 3, // Pháo đài bẫy gai (Gai trồi sụt)
    GoldenDesert  = 4  // Ốc đảo sa mạc (Cát lún & đền cổ)
}

[Serializable]
public class BallSkinDefinition
{
    public string id;
    public string displayName;
    public string shortDesc;
    public int priceCoins;
    public Color primaryColor;
    public Color secondaryColor;
    public int patternStyle; // 0: Stripe, 1: Marble, 2: Wood, 3: Soccer, 4: RacingDual, 5: Metallic
    public float smoothness;
    public float metallic;
}

[Serializable]
public class MapDefinition
{
    public ArenaMapType mapType;
    public string displayName;
    public string hazardTag;
    public string description;
    public Color badgeColor;
    public Color skyColor;
}

[Serializable]
public class DifficultyConfig
{
    public GameDifficulty difficulty;
    public string displayName;
    public string summary;
    public int startLives;
    public int pickupCount;
    public int bonusCoinSpawnCount;
    public float obstacleSpeedMultiplier;
    public int extraObstacles;
    public float shieldDuration;
    public float scoreMultiplier;
    public int coinsPerPickup;
    public int winBonusCoins;
    public Color badgeColor;
}

[Serializable]
public class LeaderboardEntry
{
    public string playerName;
    public int score;
    public string difficultyName;
    public string mapName;
    public string dateText;
}

[Serializable]
public class LeaderboardSaveWrapper
{
    public List<LeaderboardEntry> entries = new List<LeaderboardEntry>();
}

public static class GameDataCatalog
{
    private const string PREF_COINS         = "RAB_Coins_v2";
    private const string PREF_BEST_SCORE    = "RAB_BestScore_v2";
    private const string PREF_SELECTED_BALL = "RAB_SelectedBall_v2";
    private const string PREF_OWNED_BALLS   = "RAB_OwnedBalls_v2";
    private const string PREF_SELECTED_MAP  = "RAB_SelectedMap_v2";
    private const string PREF_DIFFICULTY    = "RAB_Difficulty_v2";
    private const string PREF_PLAYER_NAME   = "RAB_PlayerName_v2";
    private const string PREF_LEADERBOARD   = "RAB_Leaderboard_v2";
    private const string PREF_SFX_ENABLED   = "RAB_SfxEnabled_v2";
    private const string PREF_SFX_VOLUME    = "RAB_SfxVolume_v2";
    private const string PREF_SHOW_JOYSTICK = "RAB_ShowJoystick_v2";
    private const string PREF_CAM_SHAKE     = "RAB_CamShake_v2";

    public static readonly BallSkinDefinition[] BallSkins = new BallSkinDefinition[]
    {
        new BallSkinDefinition
        {
            id = "classic_red",
            displayName = "Bi-A Đỏ Cổ Điển",
            shortDesc = "Sơn bóng sọc trắng",
            priceCoins = 0,
            primaryColor = new Color(0.84f, 0.18f, 0.16f),
            secondaryColor = new Color(0.97f, 0.95f, 0.90f),
            patternStyle = 0,
            smoothness = 0.82f,
            metallic = 0.05f
        },
        new BallSkinDefinition
        {
            id = "ocean_marble",
            displayName = "Đá Cẩm Thạch Xanh",
            shortDesc = "Vân đá biển sâu",
            priceCoins = 25,
            primaryColor = new Color(0.11f, 0.48f, 0.78f),
            secondaryColor = new Color(0.72f, 0.92f, 0.98f),
            patternStyle = 1,
            smoothness = 0.85f,
            metallic = 0.08f
        },
        new BallSkinDefinition
        {
            id = "oak_wood",
            displayName = "Bóng Gỗ Sồi",
            shortDesc = "Vân gỗ tự nhiên",
            priceCoins = 45,
            primaryColor = new Color(0.64f, 0.40f, 0.20f),
            secondaryColor = new Color(0.38f, 0.22f, 0.10f),
            patternStyle = 2,
            smoothness = 0.52f,
            metallic = 0.0f
        },
        new BallSkinDefinition
        {
            id = "emerald_jade",
            displayName = "Ngọc Lục Bảo",
            shortDesc = "Đá ngọc xanh lá",
            priceCoins = 65,
            primaryColor = new Color(0.16f, 0.66f, 0.34f),
            secondaryColor = new Color(0.78f, 0.96f, 0.80f),
            patternStyle = 1,
            smoothness = 0.84f,
            metallic = 0.06f
        },
        new BallSkinDefinition
        {
            id = "soccer_pro",
            displayName = "Bóng Đá Sân Cỏ",
            shortDesc = "Da khâu đen trắng",
            priceCoins = 90,
            primaryColor = new Color(0.96f, 0.96f, 0.94f),
            secondaryColor = new Color(0.14f, 0.15f, 0.17f),
            patternStyle = 3,
            smoothness = 0.58f,
            metallic = 0.02f
        },
        new BallSkinDefinition
        {
            id = "tiger_orange",
            displayName = "Cam Hổ Lửa",
            shortDesc = "Sọc đôi thể thao",
            priceCoins = 120,
            primaryColor = new Color(0.93f, 0.45f, 0.10f),
            secondaryColor = new Color(0.20f, 0.13f, 0.10f),
            patternStyle = 4,
            smoothness = 0.78f,
            metallic = 0.10f
        },
        new BallSkinDefinition
        {
            id = "royal_amethyst",
            displayName = "Tím Hoàng Gia",
            shortDesc = "Thạch anh viền kem",
            priceCoins = 155,
            primaryColor = new Color(0.50f, 0.22f, 0.68f),
            secondaryColor = new Color(0.96f, 0.86f, 0.55f),
            patternStyle = 4,
            smoothness = 0.84f,
            metallic = 0.14f
        },
        new BallSkinDefinition
        {
            id = "gold_24k",
            displayName = "Vàng Hoàng Kim",
            shortDesc = "Kim loại mạ vàng",
            priceCoins = 200,
            primaryColor = new Color(0.95f, 0.76f, 0.20f),
            secondaryColor = new Color(0.45f, 0.28f, 0.06f),
            patternStyle = 5,
            smoothness = 0.90f,
            metallic = 0.82f
        }
    };

    public static readonly MapDefinition[] Maps = new MapDefinition[]
    {
        new MapDefinition
        {
            mapType = ArenaMapType.MeadowClassic,
            displayName = "Đồng Cỏ Cổ Điển",
            hazardTag = "Cân bằng • Ống xanh",
            description = "Sân cỏ xanh tươi, tường gạch nung & ống trụ xanh quen thuộc.",
            badgeColor = new Color(0.42f, 0.74f, 0.18f),
            skyColor = new Color(0.44f, 0.77f, 0.81f)
        },
        new MapDefinition
        {
            mapType = ArenaMapType.FrozenIce,
            displayName = "Sân Băng Bắc Cực",
            hazardTag = "Mặt băng trơn trượt",
            description = "Mặt băng trơn giảm ma sát, bóng trượt dài theo quán tính!",
            badgeColor = new Color(0.24f, 0.68f, 0.88f),
            skyColor = new Color(0.68f, 0.85f, 0.94f)
        },
        new MapDefinition
        {
            mapType = ArenaMapType.VolcanoFire,
            displayName = "Hỏa Ngục Dung Nham",
            hazardTag = "Hố lửa nóng chảy",
            description = "Đá núi lửa đen và các hồ dung nham sôi sục gây mất mạng!",
            badgeColor = new Color(0.88f, 0.34f, 0.12f),
            skyColor = new Color(0.24f, 0.13f, 0.11f)
        },
        new MapDefinition
        {
            mapType = ArenaMapType.SpikeFortress,
            displayName = "Pháo Đài Bẫy Gai",
            hazardTag = "Bẫy gai trồi sụt",
            description = "Sân đá cổ với các bàn chông gai thép nhô lên theo nhịp!",
            badgeColor = new Color(0.52f, 0.56f, 0.64f),
            skyColor = new Color(0.56f, 0.66f, 0.73f)
        },
        new MapDefinition
        {
            mapType = ArenaMapType.GoldenDesert,
            displayName = "Ốc Đảo Sa Mạc",
            hazardTag = "Cát nặng • Cột đá",
            description = "Cát vàng gợn sóng tạo lực cản lăn lớn và các trụ đá cổ đại.",
            badgeColor = new Color(0.85f, 0.65f, 0.20f),
            skyColor = new Color(0.86f, 0.74f, 0.52f)
        }
    };

    public static readonly DifficultyConfig[] Difficulties = new DifficultyConfig[]
    {
        new DifficultyConfig
        {
            difficulty = GameDifficulty.Easy,
            displayName = "DỄ",
            summary = "4 Mạng • 8 Vật phẩm • Quái chậm • Điểm x1.0",
            startLives = 4,
            pickupCount = 8,
            bonusCoinSpawnCount = 4,
            obstacleSpeedMultiplier = 0.72f,
            extraObstacles = 0,
            shieldDuration = 7.0f,
            scoreMultiplier = 1.0f,
            coinsPerPickup = 3,
            winBonusCoins = 20,
            badgeColor = new Color(0.42f, 0.75f, 0.18f)
        },
        new DifficultyConfig
        {
            difficulty = GameDifficulty.Normal,
            displayName = "THƯỜNG",
            summary = "3 Mạng • 10 Vật phẩm • Tốc độ chuẩn • Điểm x1.5",
            startLives = 3,
            pickupCount = 10,
            bonusCoinSpawnCount = 5,
            obstacleSpeedMultiplier = 1.0f,
            extraObstacles = 0,
            shieldDuration = 5.0f,
            scoreMultiplier = 1.5f,
            coinsPerPickup = 5,
            winBonusCoins = 35,
            badgeColor = new Color(0.90f, 0.58f, 0.12f)
        },
        new DifficultyConfig
        {
            difficulty = GameDifficulty.Hard,
            displayName = "KHÓ",
            summary = "2 Mạng • 14 Vật phẩm • Quái nhanh & Đông • Điểm x2.2",
            startLives = 2,
            pickupCount = 14,
            bonusCoinSpawnCount = 7,
            obstacleSpeedMultiplier = 1.42f,
            extraObstacles = 2,
            shieldDuration = 4.0f,
            scoreMultiplier = 2.2f,
            coinsPerPickup = 8,
            winBonusCoins = 60,
            badgeColor = new Color(0.86f, 0.24f, 0.18f)
        }
    };

    public static DifficultyConfig GetDifficultyConfig(GameDifficulty diff)
    {
        int idx = Mathf.Clamp((int)diff, 0, Difficulties.Length - 1);
        return Difficulties[idx];
    }

    public static MapDefinition GetMapDefinition(ArenaMapType map)
    {
        int idx = Mathf.Clamp((int)map, 0, Maps.Length - 1);
        return Maps[idx];
    }

    public static BallSkinDefinition GetBallSkin(string skinId)
    {
        for (int i = 0; i < BallSkins.Length; i++)
        {
            if (BallSkins[i].id == skinId) return BallSkins[i];
        }
        return BallSkins[0];
    }

    // ======================== LƯU TRỮ PLAYERPREFS ========================

    public static int GetCoins()
    {
        return PlayerPrefs.GetInt(PREF_COINS, 0);
    }

    public static void AddCoins(int amount)
    {
        if (amount == 0) return;
        int next = Mathf.Max(0, GetCoins() + amount);
        PlayerPrefs.SetInt(PREF_COINS, next);
        PlayerPrefs.Save();
    }

    public static bool TrySpendCoins(int cost)
    {
        int current = GetCoins();
        if (current < cost) return false;
        PlayerPrefs.SetInt(PREF_COINS, current - cost);
        PlayerPrefs.Save();
        return true;
    }

    public static bool IsBallOwned(string skinId)
    {
        if (string.IsNullOrEmpty(skinId) || skinId == BallSkins[0].id)
            return true;

        string raw = PlayerPrefs.GetString(PREF_OWNED_BALLS, BallSkins[0].id);
        string[] parts = raw.Split('|');
        for (int i = 0; i < parts.Length; i++)
        {
            if (parts[i] == skinId) return true;
        }
        return false;
    }

    public static void UnlockBall(string skinId)
    {
        if (IsBallOwned(skinId)) return;
        string raw = PlayerPrefs.GetString(PREF_OWNED_BALLS, BallSkins[0].id);
        raw = raw + "|" + skinId;
        PlayerPrefs.SetString(PREF_OWNED_BALLS, raw);
        PlayerPrefs.Save();
    }

    public static string GetSelectedBallId()
    {
        string id = PlayerPrefs.GetString(PREF_SELECTED_BALL, BallSkins[0].id);
        return IsBallOwned(id) ? id : BallSkins[0].id;
    }

    public static void SetSelectedBallId(string skinId)
    {
        PlayerPrefs.SetString(PREF_SELECTED_BALL, skinId);
        PlayerPrefs.Save();
    }

    public static ArenaMapType GetSelectedMap()
    {
        int val = PlayerPrefs.GetInt(PREF_SELECTED_MAP, 0);
        return (ArenaMapType)Mathf.Clamp(val, 0, Maps.Length - 1);
    }

    public static void SetSelectedMap(ArenaMapType map)
    {
        PlayerPrefs.SetInt(PREF_SELECTED_MAP, (int)map);
        PlayerPrefs.Save();
    }

    public static GameDifficulty GetSelectedDifficulty()
    {
        int val = PlayerPrefs.GetInt(PREF_DIFFICULTY, (int)GameDifficulty.Normal);
        return (GameDifficulty)Mathf.Clamp(val, 0, Difficulties.Length - 1);
    }

    public static void SetSelectedDifficulty(GameDifficulty diff)
    {
        PlayerPrefs.SetInt(PREF_DIFFICULTY, (int)diff);
        PlayerPrefs.Save();
    }

    public static string GetPlayerName()
    {
        string name = PlayerPrefs.GetString(PREF_PLAYER_NAME, "Người chơi");
        return string.IsNullOrWhiteSpace(name) ? "Người chơi" : name.Trim();
    }

    public static void SetPlayerName(string name)
    {
        string cleaned = string.IsNullOrWhiteSpace(name) ? "Người chơi" : name.Trim();
        if (cleaned.Length > 16) cleaned = cleaned.Substring(0, 16);
        PlayerPrefs.SetString(PREF_PLAYER_NAME, cleaned);
        PlayerPrefs.Save();
    }

    public static int GetBestScore()
    {
        return PlayerPrefs.GetInt(PREF_BEST_SCORE, 0);
    }

    public static List<LeaderboardEntry> GetLeaderboard()
    {
        string json = PlayerPrefs.GetString(PREF_LEADERBOARD, "");
        if (string.IsNullOrEmpty(json))
            return new List<LeaderboardEntry>();

        try
        {
            LeaderboardSaveWrapper wrapper = JsonUtility.FromJson<LeaderboardSaveWrapper>(json);
            return (wrapper != null && wrapper.entries != null) ? wrapper.entries : new List<LeaderboardEntry>();
        }
        catch
        {
            return new List<LeaderboardEntry>();
        }
    }

    /// <summary>
    /// Lưu kết quả vào Bảng xếp hạng trên máy và trả về true nếu phá kỷ lục cao nhất.
    /// </summary>
    public static bool RecordLeaderboardScore(int finalScore, GameDifficulty diff, ArenaMapType map, out int rankIndex)
    {
        rankIndex = -1;
        bool isNewBest = false;
        int prevBest = GetBestScore();
        if (finalScore > prevBest)
        {
            PlayerPrefs.SetInt(PREF_BEST_SCORE, finalScore);
            isNewBest = true;
        }

        if (finalScore <= 0)
        {
            PlayerPrefs.Save();
            return isNewBest;
        }

        List<LeaderboardEntry> list = GetLeaderboard();
        LeaderboardEntry added = new LeaderboardEntry
        {
            playerName = GetPlayerName(),
            score = finalScore,
            difficultyName = GetDifficultyConfig(diff).displayName,
            mapName = GetMapDefinition(map).displayName,
            dateText = DateTime.Now.ToString("dd/MM HH:mm")
        };

        list.Add(added);
        list.Sort((a, b) => b.score.CompareTo(a.score));

        rankIndex = list.IndexOf(added);
        if (list.Count > 10)
        {
            list.RemoveRange(10, list.Count - 10);
            if (rankIndex >= 10) rankIndex = -1;
        }

        LeaderboardSaveWrapper wrapper = new LeaderboardSaveWrapper { entries = list };
        PlayerPrefs.SetString(PREF_LEADERBOARD, JsonUtility.ToJson(wrapper));
        PlayerPrefs.Save();
        return isNewBest;
    }

    public static void ClearLeaderboard()
    {
        PlayerPrefs.DeleteKey(PREF_LEADERBOARD);
        PlayerPrefs.DeleteKey(PREF_BEST_SCORE);
        PlayerPrefs.Save();
    }

    // ======================== CÀI ĐẶT TRÒ CHƠI (SETTINGS) ========================

    public static bool GetSfxEnabled()
    {
        return PlayerPrefs.GetInt(PREF_SFX_ENABLED, 1) == 1;
    }

    public static void SetSfxEnabled(bool enabled)
    {
        PlayerPrefs.SetInt(PREF_SFX_ENABLED, enabled ? 1 : 0);
        PlayerPrefs.Save();
    }

    public static float GetSfxVolume()
    {
        return Mathf.Clamp01(PlayerPrefs.GetFloat(PREF_SFX_VOLUME, 0.75f));
    }

    public static void SetSfxVolume(float volume)
    {
        PlayerPrefs.SetFloat(PREF_SFX_VOLUME, Mathf.Clamp01(volume));
        PlayerPrefs.Save();
    }

    public static bool GetShowJoystick()
    {
        return PlayerPrefs.GetInt(PREF_SHOW_JOYSTICK, 1) == 1;
    }

    public static void SetShowJoystick(bool show)
    {
        PlayerPrefs.SetInt(PREF_SHOW_JOYSTICK, show ? 1 : 0);
        PlayerPrefs.Save();
    }

    public static bool GetCameraShakeEnabled()
    {
        return PlayerPrefs.GetInt(PREF_CAM_SHAKE, 1) == 1;
    }

    public static void SetCameraShakeEnabled(bool enabled)
    {
        PlayerPrefs.SetInt(PREF_CAM_SHAKE, enabled ? 1 : 0);
        PlayerPrefs.Save();
    }

    public static void ResetAllDataKeepName()
    {
        string savedName = GetPlayerName();
        PlayerPrefs.DeleteKey(PREF_COINS);
        PlayerPrefs.DeleteKey(PREF_BEST_SCORE);
        PlayerPrefs.DeleteKey(PREF_SELECTED_BALL);
        PlayerPrefs.DeleteKey(PREF_OWNED_BALLS);
        PlayerPrefs.DeleteKey(PREF_LEADERBOARD);
        SetPlayerName(savedName);
        PlayerPrefs.Save();
    }
}
