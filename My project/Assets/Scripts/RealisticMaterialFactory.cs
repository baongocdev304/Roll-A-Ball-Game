using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Bộ tạo Vật liệu & Texture 3D chân thực (Procedural PBR Textures):
/// Tạo vân bóng thật (bi-a, vân gỗ sồi, đá cẩm thạch, bóng đá khâu da, kim loại vàng) giúp nhìn rõ độ lăn vật lý,
/// cùng tường gạch nung có mạch vữa, đá tảng lâu đài, cỏ sân vườn, mặt băng nứt, dung nham núi lửa và cát sa mạc.
/// </summary>
public static class RealisticMaterialFactory
{
    private static readonly Dictionary<string, Material> matCache = new Dictionary<string, Material>();
    private static readonly Dictionary<string, Texture2D> texCache = new Dictionary<string, Texture2D>();

    public static void ClearCacheIfInvalid()
    {
        List<string> deadKeys = null;
        foreach (var kv in matCache)
        {
            if (kv.Value == null)
            {
                if (deadKeys == null) deadKeys = new List<string>();
                deadKeys.Add(kv.Key);
            }
        }
        if (deadKeys != null)
        {
            foreach (string k in deadKeys) matCache.Remove(k);
        }
    }

    private static Shader GetLitShader()
    {
        Shader s = Shader.Find("Universal Render Pipeline/Lit");
        if (s == null) s = Shader.Find("Standard");
        return s;
    }

    public static Material CreateSolidLit(string key, Color albedo, float smoothness, float metallic, Color emission = default)
    {
        ClearCacheIfInvalid();
        if (matCache.TryGetValue(key, out Material cached) && cached != null)
            return cached;

        Material mat = new Material(GetLitShader());
        mat.name = key;
        ApplyPBR(mat, null, Vector2.one, albedo, smoothness, metallic, emission);
        matCache[key] = mat;
        return mat;
    }

    private static void ApplyPBR(Material mat, Texture2D tex, Vector2 tiling, Color tint, float smoothness, float metallic, Color emission)
    {
        mat.color = tint;
        if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", tint);
        if (mat.HasProperty("_Color"))     mat.SetColor("_Color", tint);

        if (tex != null)
        {
            mat.mainTexture = tex;
            mat.mainTextureScale = tiling;
            if (mat.HasProperty("_BaseMap"))
            {
                mat.SetTexture("_BaseMap", tex);
                mat.SetTextureScale("_BaseMap", tiling);
            }
            if (mat.HasProperty("_BaseMap_ST"))
            {
                mat.SetVector("_BaseMap_ST", new Vector4(tiling.x, tiling.y, 0f, 0f));
            }
        }

        if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", smoothness);
        if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", smoothness);
        if (mat.HasProperty("_Metallic"))   mat.SetFloat("_Metallic", metallic);

        if (emission.maxColorComponent > 0.01f && mat.HasProperty("_EmissionColor"))
        {
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", emission);
        }
    }

    // =========================================================================
    // 1. CHẤT LIỆU QUẢ BÓNG CHÂN THỰC (NHÌN RÕ VÒNG LĂN VẬT LÝ)
    // =========================================================================

    public static Material GetBallMaterial(BallSkinDefinition skin)
    {
        if (skin == null) skin = GameDataCatalog.BallSkins[0];
        ClearCacheIfInvalid();
        string key = "BallSkin_" + skin.id;
        if (matCache.TryGetValue(key, out Material cached) && cached != null)
            return cached;

        Texture2D tex = GenerateBallTexture(skin);
        Material mat = new Material(GetLitShader());
        mat.name = key;
        ApplyPBR(mat, tex, Vector2.one, Color.white, skin.smoothness, skin.metallic, Color.black);
        matCache[key] = mat;
        return mat;
    }

    public static Texture2D GenerateBallTexture(BallSkinDefinition skin)
    {
        string tKey = "TexBall_" + skin.id;
        if (texCache.TryGetValue(tKey, out Texture2D existing) && existing != null)
            return existing;

        int w = 256;
        int h = 128;
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, true);
        tex.name = tKey;
        tex.wrapMode = TextureWrapMode.Repeat;
        tex.filterMode = FilterMode.Bilinear;
        tex.anisoLevel = 6;

        Color[] pixels = new Color[w * h];
        Color c1 = skin.primaryColor;
        Color c2 = skin.secondaryColor;

        for (int y = 0; y < h; y++)
        {
            float v = (y + 0.5f) / h;           // 0..1 từ cực Nam lên cực Bắc
            float lat = (v - 0.5f) * Mathf.PI;  // -pi/2 .. pi/2
            float cosLat = Mathf.Cos(lat);
            float sinLat = Mathf.Sin(lat);

            for (int x = 0; x < w; x++)
            {
                float u = (x + 0.5f) / w;
                float lon = u * Mathf.PI * 2f;
                Vector3 dir = new Vector3(cosLat * Mathf.Cos(lon), sinLat, cosLat * Mathf.Sin(lon));

                Color col = c1;
                float microGrain = (Mathf.PerlinNoise(u * 28f + 3.1f, v * 14f + 7.4f) - 0.5f) * 0.045f;

                switch (skin.patternStyle)
                {
                    case 0: // Bóng Bi-A cổ điển: Sọc trắng quanh xích đạo + chấm tròn hai bên
                    {
                        float band = Mathf.Abs(dir.y);
                        if (band < 0.24f)
                            col = c2;
                        else if (band < 0.27f)
                            col = Color.Lerp(c2, c1 * 0.65f, (band - 0.24f) / 0.03f);

                        // Chấm tròn biểu tượng bi-a trên bề mặt để thấy rõ trục xoay ngang
                        float spotDist1 = Vector3.Distance(dir, new Vector3(0f, 0.72f, 0.69f).normalized);
                        float spotDist2 = Vector3.Distance(dir, new Vector3(0f, -0.72f, -0.69f).normalized);
                        if (spotDist1 < 0.28f || spotDist2 < 0.28f)
                            col = c2;
                        else if (spotDist1 < 0.31f || spotDist2 < 0.31f)
                            col = c1 * 0.55f;
                        break;
                    }
                    case 1: // Đá Cẩm Thạch / Ngọc Bích (Vân đá xoáy tự nhiên 3D)
                    {
                        float n1 = SampleNoise3D(dir * 2.6f, 11.3f);
                        float n2 = SampleNoise3D(dir * 5.4f, 27.9f);
                        float vein = Mathf.Sin((dir.x * 3.5f + dir.y * 2.8f + n1 * 3.8f + n2 * 1.4f) * Mathf.PI);
                        float t = Mathf.Pow(Mathf.Abs(vein), 0.55f);
                        col = Color.Lerp(c2, c1, t);
                        // Khe vân đá mảnh sáng bóng
                        if (Mathf.Abs(vein) < 0.08f)
                            col = Color.Lerp(col, Color.white, 0.35f);
                        break;
                    }
                    case 2: // Gỗ Sồi Tự Nhiên (Vòng vân gỗ đồng tâm + thớ gỗ mịn)
                    {
                        float warp = SampleNoise3D(dir * 2.2f, 5.2f) * 0.45f;
                        float radial = Mathf.Sqrt(dir.x * dir.x + dir.z * dir.z * 0.7f) * 7.5f + dir.y * 2.2f + warp * 4f;
                        float ring = 0.5f + 0.5f * Mathf.Sin(radial * Mathf.PI * 2f);
                        float fiber = (SampleNoise3D(new Vector3(dir.x * 18f, dir.y * 4f, dir.z * 18f), 19.1f) - 0.5f) * 0.14f;
                        col = Color.Lerp(c2, c1, ring) + new Color(fiber, fiber * 0.8f, fiber * 0.5f, 0f);
                        break;
                    }
                    case 3: // Bóng Đá Sân Cỏ (Các mảng da đen - trắng + đường chỉ khâu)
                    {
                        Vector3[] blackCenters = GetSoccerPentagonDirs();
                        float minD = 9f;
                        float secondD = 9f;
                        for (int k = 0; k < blackCenters.Length; k++)
                        {
                            float d = Mathf.Acos(Mathf.Clamp(Vector3.Dot(dir, blackCenters[k]), -1f, 1f));
                            if (d < minD) { secondD = minD; minD = d; }
                            else if (d < secondD) { secondD = d; }
                        }

                        bool isBlackPanel = minD < 0.36f;
                        col = isBlackPanel ? c2 : c1;

                        // Đường khâu rãnh da giữa các múi bóng
                        float edgeSeam = Mathf.Abs(minD - 0.36f);
                        float hexSeam = Mathf.Abs(secondD - minD);
                        if (edgeSeam < 0.022f || (!isBlackPanel && hexSeam < 0.026f))
                        {
                            col *= 0.62f;
                        }
                        break;
                    }
                    case 4: // Sọc Thể Thao Đôi (Racing Stripes rõ nét khi lăn tốc độ cao)
                    {
                        float a1 = Mathf.Abs(dir.x);
                        float a2 = Mathf.Abs(dir.z);
                        if ((a1 > 0.06f && a1 < 0.22f) || (a2 < 0.09f && Mathf.Abs(dir.y) > 0.55f))
                            col = c2;
                        else if (Mathf.Abs(a1 - 0.22f) < 0.02f || Mathf.Abs(a1 - 0.06f) < 0.02f)
                            col = Color.Lerp(c1, Color.black, 0.35f);
                        break;
                    }
                    case 5: // Vàng Hoàng Kim Chạm Khắc
                    {
                        float brushed = (Mathf.PerlinNoise(u * 40f, v * 6f) - 0.5f) * 0.09f;
                        col = c1 + new Color(brushed, brushed * 0.9f, brushed * 0.5f, 0f);
                        float eq = Mathf.Abs(dir.y);
                        float mer = Mathf.Abs(dir.x);
                        if ((eq > 0.14f && eq < 0.21f) || (mer < 0.10f))
                            col = Color.Lerp(c2, c1, 0.25f);
                        break;
                    }
                }

                col.r = Mathf.Clamp01(col.r + microGrain);
                col.g = Mathf.Clamp01(col.g + microGrain);
                col.b = Mathf.Clamp01(col.b + microGrain);
                col.a = 1f;
                pixels[y * w + x] = col;
            }
        }

        tex.SetPixels(pixels);
        tex.Apply(true);
        texCache[tKey] = tex;
        return tex;
    }

    /// <summary>
    /// Tạo Icon ảnh quả bóng 3D tròn có đổ bóng sáng thực tế (96x96 nền trong suốt) để trưng bày trong Cửa hàng (Shop).
    /// </summary>
    public static Texture2D GetBallShopPreviewIcon(BallSkinDefinition skin)
    {
        if (skin == null) skin = GameDataCatalog.BallSkins[0];
        string iconKey = "ShopBallIcon_" + skin.id;
        if (texCache.TryGetValue(iconKey, out Texture2D cached) && cached != null)
            return cached;

        Texture2D equirect = GenerateBallTexture(skin);
        int size = 96;
        Texture2D icon = new Texture2D(size, size, TextureFormat.RGBA32, false);
        icon.wrapMode = TextureWrapMode.Clamp;
        icon.filterMode = FilterMode.Bilinear;

        Color[] px = new Color[size * size];
        Vector3 lightDir = new Vector3(-0.42f, 0.58f, -0.70f).normalized;
        Vector3 viewDir  = new Vector3(0f, 0f, -1f);
        Vector3 halfVec  = (lightDir + viewDir).normalized;
        Quaternion tilt  = Quaternion.Euler(18f, -28f, 12f);

        for (int y = 0; y < size; y++)
        {
            float ny = ((y + 0.5f) / size) * 2f - 1f;
            for (int x = 0; x < size; x++)
            {
                float nx = ((x + 0.5f) / size) * 2f - 1f;
                float r2 = nx * nx + ny * ny;

                if (r2 > 0.92f)
                {
                    px[y * size + x] = Color.clear;
                    continue;
                }

                float radiusNorm = Mathf.Sqrt(r2 / 0.92f);
                // Viền tối sắc nét kiểu Flappy Arcade bên ngoài quả cầu
                if (radiusNorm > 0.93f)
                {
                    float aa = Mathf.Clamp01((1f - radiusNorm) / 0.04f);
                    px[y * size + x] = new Color(0.22f, 0.15f, 0.18f, aa);
                    continue;
                }

                float sx = nx / 0.90f;
                float sy = ny / 0.90f;
                float sz = -Mathf.Sqrt(Mathf.Max(0f, 1f - sx * sx - sy * sy));
                Vector3 normal = new Vector3(sx, sy, sz).normalized;
                Vector3 sampleDir = tilt * normal;

                float u = Mathf.Atan2(sampleDir.z, sampleDir.x) / (Mathf.PI * 2f) + 0.5f;
                float v = Mathf.Asin(Mathf.Clamp(sampleDir.y, -1f, 1f)) / Mathf.PI + 0.5f;
                Color baseCol = equirect.GetPixelBilinear(u, v);

                float ndotl = Mathf.Max(0f, Vector3.Dot(normal, lightDir));
                float diffuse = 0.36f + 0.68f * ndotl;
                float specPower = Mathf.Lerp(12f, 64f, skin.smoothness);
                float spec = Mathf.Pow(Mathf.Max(0f, Vector3.Dot(normal, halfVec)), specPower) * (0.25f + skin.smoothness * 0.55f);

                Color lit = baseCol * diffuse + Color.white * spec;
                lit.a = 1f;
                px[y * size + x] = lit;
            }
        }

        icon.SetPixels(px);
        icon.Apply(false);
        texCache[iconKey] = icon;
        return icon;
    }

    public static Texture2D GetFloorPreviewTexture(ArenaMapType map)
    {
        GetFloorMaterial(map);
        string key = "TexFloor_" + map;
        texCache.TryGetValue(key, out Texture2D tex);
        return tex;
    }

    private static Vector3[] cachedSoccerDirs;
    private static Vector3[] GetSoccerPentagonDirs()
    {
        if (cachedSoccerDirs != null) return cachedSoccerDirs;
        float phi = (1f + Mathf.Sqrt(5f)) * 0.5f;
        Vector3[] raw = new Vector3[]
        {
            new Vector3(0, 1, phi), new Vector3(0, -1, phi), new Vector3(0, 1, -phi), new Vector3(0, -1, -phi),
            new Vector3(1, phi, 0), new Vector3(-1, phi, 0), new Vector3(1, -phi, 0), new Vector3(-1, -phi, 0),
            new Vector3(phi, 0, 1), new Vector3(-phi, 0, 1), new Vector3(phi, 0, -1), new Vector3(-phi, 0, -1)
        };
        for (int i = 0; i < raw.Length; i++) raw[i] = raw[i].normalized;
        cachedSoccerDirs = raw;
        return cachedSoccerDirs;
    }

    private static float SampleNoise3D(Vector3 p, float seed)
    {
        float xy = Mathf.PerlinNoise(p.x + seed, p.y + seed);
        float yz = Mathf.PerlinNoise(p.y + seed * 1.7f, p.z + seed * 0.6f);
        float xz = Mathf.PerlinNoise(p.x + seed * 0.4f, p.z + seed * 2.1f);
        return (xy + yz + xz) / 3f;
    }

    // =========================================================================
    // 2. CHẤT LIỆU TƯỜNG GẠCH, ĐÁ TẢNG, MẶT SÀN THEO TỪNG BẢN ĐỒ
    // =========================================================================

    public static Material GetWallMaterial(ArenaMapType map)
    {
        ClearCacheIfInvalid();
        string key = "ArenaWall_" + map;
        if (matCache.TryGetValue(key, out Material cached) && cached != null)
            return cached;

        Color brickBase, brickVar, mortar;
        float smoothness = 0.22f;

        switch (map)
        {
            case ArenaMapType.FrozenIce:
                brickBase = new Color(0.62f, 0.78f, 0.90f);
                brickVar  = new Color(0.48f, 0.66f, 0.82f);
                mortar    = new Color(0.88f, 0.95f, 0.99f);
                smoothness = 0.68f;
                break;
            case ArenaMapType.VolcanoFire:
                brickBase = new Color(0.24f, 0.20f, 0.19f);
                brickVar  = new Color(0.16f, 0.13f, 0.13f);
                mortar    = new Color(0.75f, 0.26f, 0.08f); // Mạch đá ánh hồng than nóng
                smoothness = 0.28f;
                break;
            case ArenaMapType.SpikeFortress:
                brickBase = new Color(0.50f, 0.52f, 0.55f);
                brickVar  = new Color(0.38f, 0.40f, 0.44f);
                mortar    = new Color(0.26f, 0.28f, 0.30f);
                smoothness = 0.25f;
                break;
            case ArenaMapType.GoldenDesert:
                brickBase = new Color(0.80f, 0.64f, 0.40f);
                brickVar  = new Color(0.70f, 0.53f, 0.31f);
                mortar    = new Color(0.56f, 0.42f, 0.24f);
                smoothness = 0.18f;
                break;
            default: // Đồng Cỏ Cổ Điển: Tường gạch đất nung đỏ cam ấm áp + vữa xi măng sáng
                brickBase = new Color(0.74f, 0.33f, 0.22f);
                brickVar  = new Color(0.60f, 0.25f, 0.16f);
                mortar    = new Color(0.83f, 0.80f, 0.73f);
                smoothness = 0.20f;
                break;
        }

        Texture2D tex = GenerateBrickWallTexture("TexWall_" + map, brickBase, brickVar, mortar);
        Material mat = new Material(GetLitShader());
        mat.name = key;
        ApplyPBR(mat, tex, new Vector2(11f, 1.35f), Color.white, smoothness, 0.04f, Color.black);
        matCache[key] = mat;
        return mat;
    }

    private static Texture2D GenerateBrickWallTexture(string key, Color baseA, Color baseB, Color mortarCol)
    {
        if (texCache.TryGetValue(key, out Texture2D cached) && cached != null)
            return cached;

        int w = 256;
        int h = 256;
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, true);
        tex.wrapMode = TextureWrapMode.Repeat;
        tex.filterMode = FilterMode.Bilinear;
        tex.anisoLevel = 8;

        Color[] pixels = new Color[w * h];
        int rows = 4;
        int cols = 2;

        for (int y = 0; y < h; y++)
        {
            float v = (float)y / h;
            float rowF = v * rows;
            int rowIdx = Mathf.FloorToInt(rowF);
            float inRowY = rowF - rowIdx;

            for (int x = 0; x < w; x++)
            {
                float u = (float)x / w;
                float shift = (rowIdx % 2 == 1) ? 0.5f : 0f;
                float colF = (u * cols + shift);
                int colIdx = Mathf.FloorToInt(colF);
                float inBrickX = colF - colIdx;

                // Độ dày mạch vữa chân thực + hơi sần tự nhiên
                float wobble = (Mathf.PerlinNoise(u * 18f, v * 18f) - 0.5f) * 0.018f;
                bool isMortarY = (inRowY + wobble < 0.085f) || (inRowY + wobble > 0.945f);
                bool isMortarX = (inBrickX + wobble < 0.045f) || (inBrickX + wobble > 0.975f);

                Color c;
                if (isMortarX || isMortarY)
                {
                    float mNoise = (Mathf.PerlinNoise(u * 42f + 4f, v * 42f + 9f) - 0.5f) * 0.08f;
                    c = mortarCol + new Color(mNoise, mNoise, mNoise, 0f);
                }
                else
                {
                    // Mỗi viên gạch có sắc độ riêng + độ vát mép (bevel shading) tạo khối 3D nổi
                    float brickHash = Mathf.Abs(Mathf.Sin((rowIdx * 17 + colIdx * 31) * 12.9898f) * 43758.5453f);
                    brickHash -= Mathf.Floor(brickHash);
                    c = Color.Lerp(baseA, baseB, brickHash);

                    float grain = (Mathf.PerlinNoise(u * 32f + rowIdx * 3f, v * 32f + colIdx * 5f) - 0.5f) * 0.11f;
                    c += new Color(grain, grain * 0.85f, grain * 0.7f, 0f);

                    // Cạnh trên sáng nhẹ, cạnh dưới đổ bóng nhẹ giúp viên gạch có chiều sâu thực tế
                    if (inRowY > 0.84f) c = Color.Lerp(c, Color.white, 0.12f);
                    else if (inRowY < 0.18f) c *= 0.82f;

                    if (inBrickX < 0.10f || inBrickX > 0.92f) c *= 0.88f;
                }

                c.a = 1f;
                pixels[y * w + x] = c;
            }
        }

        tex.SetPixels(pixels);
        tex.Apply(true);
        texCache[key] = tex;
        return tex;
    }

    public static Material GetFloorMaterial(ArenaMapType map)
    {
        ClearCacheIfInvalid();
        string key = "ArenaFloor_" + map;
        if (matCache.TryGetValue(key, out Material cached) && cached != null)
            return cached;

        Texture2D tex = GenerateFloorTexture(map);
        float smoothness = 0.20f;
        Vector2 tiling = new Vector2(8f, 8f);

        switch (map)
        {
            case ArenaMapType.MeadowClassic:
                smoothness = 0.16f;
                tiling = new Vector2(7f, 7f);
                break;
            case ArenaMapType.FrozenIce:
                smoothness = 0.88f;
                tiling = new Vector2(6f, 6f);
                break;
            case ArenaMapType.VolcanoFire:
                smoothness = 0.24f;
                tiling = new Vector2(7f, 7f);
                break;
            case ArenaMapType.SpikeFortress:
                smoothness = 0.30f;
                tiling = new Vector2(9f, 9f);
                break;
            case ArenaMapType.GoldenDesert:
                smoothness = 0.12f;
                tiling = new Vector2(7f, 7f);
                break;
        }

        Material mat = new Material(GetLitShader());
        mat.name = key;
        ApplyPBR(mat, tex, tiling, Color.white, smoothness, 0.02f, Color.black);
        matCache[key] = mat;
        return mat;
    }

    private static Texture2D GenerateFloorTexture(ArenaMapType map)
    {
        string key = "TexFloor_" + map;
        if (texCache.TryGetValue(key, out Texture2D cached) && cached != null)
            return cached;

        int w = 256;
        int h = 256;
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, true);
        tex.wrapMode = TextureWrapMode.Repeat;
        tex.filterMode = FilterMode.Bilinear;
        tex.anisoLevel = 8;

        Color[] pixels = new Color[w * h];

        for (int y = 0; y < h; y++)
        {
            float v = (float)y / h;
            for (int x = 0; x < w; x++)
            {
                float u = (float)x / w;
                Color c;

                switch (map)
                {
                    case ArenaMapType.FrozenIce:
                    {
                        float n1 = Mathf.PerlinNoise(u * 5f + 2.1f, v * 5f + 8.3f);
                        float n2 = Mathf.PerlinNoise(u * 16f + 11f, v * 16f + 3f);
                        c = Color.Lerp(new Color(0.56f, 0.80f, 0.93f), new Color(0.82f, 0.94f, 0.99f), n1 * 0.7f + n2 * 0.3f);

                        // Vết nứt băng tinh tế (ridged noise)
                        float crack = Mathf.Abs(Mathf.PerlinNoise(u * 9f + 4.4f, v * 9f + 1.9f) - 0.5f);
                        if (crack < 0.025f)
                            c = Color.Lerp(c, Color.white, 0.65f);
                        break;
                    }
                    case ArenaMapType.VolcanoFire:
                    {
                        float rock = Mathf.PerlinNoise(u * 8f + 3f, v * 8f + 5f);
                        float detail = Mathf.PerlinNoise(u * 26f, v * 26f);
                        c = Color.Lerp(new Color(0.13f, 0.11f, 0.12f), new Color(0.24f, 0.20f, 0.19f), rock * 0.7f + detail * 0.3f);

                        // Khe nứt dung nham đỏ cam âm ỉ dưới nền đá bazan
                        float vein = Mathf.Abs(Mathf.PerlinNoise(u * 6f + 14f, v * 6f + 9f) - 0.5f);
                        if (vein < 0.032f)
                        {
                            float heat = 1f - (vein / 0.032f);
                            c = Color.Lerp(c, new Color(1.0f, 0.38f, 0.06f), heat * 0.85f);
                        }
                        break;
                    }
                    case ArenaMapType.SpikeFortress:
                    {
                        // Nền đá lát sân pháo đài (Cobblestone)
                        float gx = u * 4f;
                        float gy = v * 4f;
                        int iy = Mathf.FloorToInt(gy);
                        if (iy % 2 == 1) gx += 0.5f;
                        int ix = Mathf.FloorToInt(gx);
                        float fx = gx - ix;
                        float fy = gy - iy;

                        float edge = Mathf.Min(Mathf.Min(fx, 1f - fx), Mathf.Min(fy, 1f - fy));
                        if (edge < 0.07f)
                        {
                            c = new Color(0.22f, 0.24f, 0.26f);
                        }
                        else
                        {
                            float hVal = Mathf.Abs(Mathf.Sin((ix * 23 + iy * 41) * 9.13f));
                            hVal -= Mathf.Floor(hVal);
                            c = Color.Lerp(new Color(0.42f, 0.45f, 0.49f), new Color(0.55f, 0.57f, 0.60f), hVal);
                            float grit = (Mathf.PerlinNoise(u * 35f, v * 35f) - 0.5f) * 0.08f;
                            c += new Color(grit, grit, grit, 0f);
                        }
                        break;
                    }
                    case ArenaMapType.GoldenDesert:
                    {
                        // Sóng cát vàng tự nhiên theo chiều gió
                        float wave = Mathf.Sin((v * 8f + Mathf.PerlinNoise(u * 3f, v * 3f) * 0.9f) * Mathf.PI * 2f);
                        float sandGrain = (Mathf.PerlinNoise(u * 45f, v * 45f) - 0.5f) * 0.07f;
                        c = Color.Lerp(new Color(0.80f, 0.64f, 0.36f), new Color(0.91f, 0.77f, 0.48f), 0.5f + 0.5f * wave);
                        c += new Color(sandGrain, sandGrain * 0.9f, sandGrain * 0.6f, 0f);
                        break;
                    }
                    default: // Đồng Cỏ Cổ Điển (Cỏ cắt ô bàn cờ nhẹ tự nhiên kiểu sân vườn / Flappy)
                    {
                        bool lightTile = ((u < 0.5f) ^ (v < 0.5f));
                        Color grassA = lightTile ? new Color(0.39f, 0.69f, 0.24f) : new Color(0.34f, 0.63f, 0.21f);
                        float blade = Mathf.PerlinNoise(u * 38f + 1.2f, v * 38f + 6.7f);
                        float patch = Mathf.PerlinNoise(u * 8f + 5f, v * 8f + 2f);
                        c = Color.Lerp(grassA * 0.90f, grassA * 1.10f, blade * 0.65f + patch * 0.35f);
                        break;
                    }
                }

                c.a = 1f;
                pixels[y * w + x] = c;
            }
        }

        tex.SetPixels(pixels);
        tex.Apply(true);
        texCache[key] = tex;
        return tex;
    }

    public static Material GetWoodCrateMaterial()
    {
        ClearCacheIfInvalid();
        const string key = "Mat_WoodCrate";
        if (matCache.TryGetValue(key, out Material cached) && cached != null)
            return cached;

        int w = 128, h = 128;
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, true);
        tex.wrapMode = TextureWrapMode.Repeat;
        tex.filterMode = FilterMode.Bilinear;

        Color[] px = new Color[w * h];
        Color woodLight = new Color(0.68f, 0.44f, 0.22f);
        Color woodDark  = new Color(0.46f, 0.28f, 0.13f);

        for (int y = 0; y < h; y++)
        {
            float v = (float)y / h;
            float plankGap = Mathf.Abs((v * 3f) - Mathf.Round(v * 3f));
            for (int x = 0; x < w; x++)
            {
                float u = (float)x / w;
                float grain = Mathf.PerlinNoise(u * 6f, v * 36f);
                Color c = Color.Lerp(woodDark, woodLight, grain);
                if (plankGap < 0.045f) c *= 0.52f;
                c.a = 1f;
                px[y * w + x] = c;
            }
        }
        tex.SetPixels(px);
        tex.Apply(true);

        Material mat = new Material(GetLitShader());
        mat.name = key;
        ApplyPBR(mat, tex, Vector2.one, Color.white, 0.32f, 0.0f, Color.black);
        matCache[key] = mat;
        return mat;
    }

    public static Material GetLavaPoolMaterial()
    {
        ClearCacheIfInvalid();
        const string key = "Mat_MoltenLava";
        if (matCache.TryGetValue(key, out Material cached) && cached != null)
            return cached;

        int w = 128, h = 128;
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, true);
        tex.wrapMode = TextureWrapMode.Repeat;
        tex.filterMode = FilterMode.Bilinear;

        Color[] px = new Color[w * h];
        for (int y = 0; y < h; y++)
        {
            float v = (float)y / h;
            for (int x = 0; x < w; x++)
            {
                float u = (float)x / w;
                float n = Mathf.PerlinNoise(u * 6f + 2.5f, v * 6f + 7.1f);
                float n2 = Mathf.PerlinNoise(u * 14f, v * 14f);
                float heat = Mathf.Clamp01(n * 0.75f + n2 * 0.35f);
                Color c = Color.Lerp(new Color(0.65f, 0.12f, 0.02f), new Color(1.0f, 0.78f, 0.12f), heat);
                c.a = 1f;
                px[y * w + x] = c;
            }
        }
        tex.SetPixels(px);
        tex.Apply(true);

        Material mat = new Material(GetLitShader());
        mat.name = key;
        ApplyPBR(mat, tex, new Vector2(2f, 2f), Color.white, 0.55f, 0.0f, new Color(0.85f, 0.30f, 0.04f));
        matCache[key] = mat;
        return mat;
    }
}
