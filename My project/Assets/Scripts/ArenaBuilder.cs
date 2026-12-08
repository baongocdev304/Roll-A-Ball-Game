using UnityEngine;

/// <summary>
/// Bộ dựng Đấu trường 3D chân thực cho 5 Bản đồ (Đồng cỏ cổ điển, Băng giá, Dung nham lửa, Pháo đài bẫy gai, Sa mạc)
/// và cấu hình số lượng Vật phẩm, Đồng xu vàng, Chướng ngại vật theo Độ khó (Dễ / Thường / Khó).
/// Hoạt động được cả trong lúc Chơi (Runtime) lẫn trong Unity Editor (Scene Builder).
/// </summary>
public static class ArenaBuilder
{
    public static void RebuildArena(ArenaMapType mapType, GameDifficulty difficulty, PlayerController player)
    {
        DestroyExistingByName("RollABall_Environment");
        DestroyExistingByName("Pickups_Container");
        DestroyExistingByName("Obstacles_Container");

        DifficultyConfig diffCfg = GameDataCatalog.GetDifficultyConfig(difficulty);
        MapDefinition mapDef = GameDataCatalog.GetMapDefinition(mapType);

        // 1. Thiết lập bầu trời, ánh sáng mặt trời và sương mù tự nhiên theo Bản đồ
        ConfigureAtmosphere(mapType, mapDef);

        // 2. Dựng Mặt sàn, Tường gạch/đá có viền, Ống trụ góc & Cảnh quan nền
        GameObject envRoot = new GameObject("RollABall_Environment");
        BuildGroundAndWalls(envRoot.transform, mapType);
        BuildOuterScenery(envRoot.transform, mapType);

        // 3. Dựng Bẫy đặc trưng của Bản đồ (Hố Lửa Dung Nham / Bàn Chông Gai Thép / Trụ Băng / Cột Đá)
        BuildMapSpecificHazards(envRoot.transform, mapType, difficulty);

        // 4. Dựng Vật phẩm mục tiêu + Đồng Xu Vàng 3D + Khiên Bảo Vệ
        BuildPickupsAndCoins(mapType, diffCfg);

        // 5. Dựng Chướng ngại vật tuần tra theo phong cách từng Map & tốc độ Độ khó
        BuildObstacles(mapType, diffCfg);

        // 6. Áp dụng độ ma sát lăn bóng (Băng trơn / Cát nặng / Cỏ chuẩn) & Skin bóng hiện tại
        if (player != null)
        {
            ApplyMapPhysicsToPlayer(player, mapType);
            player.shieldDuration = diffCfg.shieldDuration;
            player.ApplySelectedBallSkin();
            player.ResetBallToSpawn();
        }
    }

    private static void ConfigureAtmosphere(ArenaMapType mapType, MapDefinition mapDef)
    {
        RenderSettings.skybox = null;
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogColor = mapDef.skyColor;
        RenderSettings.fogStartDistance = 28f;
        RenderSettings.fogEndDistance = 68f;

        Camera cam = Camera.main;
        if (cam != null)
        {
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = mapDef.skyColor;
        }

        Light sun = Object.FindAnyObjectByType<Light>();
        if (sun == null)
        {
            GameObject lObj = new GameObject("Directional Light");
            sun = lObj.AddComponent<Light>();
            sun.type = LightType.Directional;
        }

        sun.shadows = LightShadows.Soft;

        switch (mapType)
        {
            case ArenaMapType.FrozenIce:
                RenderSettings.ambientLight = new Color(0.62f, 0.74f, 0.85f);
                sun.color = new Color(0.94f, 0.98f, 1.00f);
                sun.intensity = 1.20f;
                sun.transform.rotation = Quaternion.Euler(46f, -32f, 0f);
                break;
            case ArenaMapType.VolcanoFire:
                RenderSettings.ambientLight = new Color(0.42f, 0.25f, 0.20f);
                sun.color = new Color(1.00f, 0.72f, 0.46f);
                sun.intensity = 1.15f;
                sun.transform.rotation = Quaternion.Euler(42f, -40f, 0f);
                break;
            case ArenaMapType.SpikeFortress:
                RenderSettings.ambientLight = new Color(0.52f, 0.56f, 0.62f);
                sun.color = new Color(0.96f, 0.95f, 0.92f);
                sun.intensity = 1.15f;
                sun.transform.rotation = Quaternion.Euler(50f, -28f, 0f);
                break;
            case ArenaMapType.GoldenDesert:
                RenderSettings.ambientLight = new Color(0.68f, 0.58f, 0.42f);
                sun.color = new Color(1.00f, 0.92f, 0.74f);
                sun.intensity = 1.30f;
                sun.transform.rotation = Quaternion.Euler(54f, -35f, 0f);
                break;
            default: // Đồng Cỏ Cổ Điển tươi sáng kiểu Flappy Bird ban ngày
                RenderSettings.ambientLight = new Color(0.58f, 0.68f, 0.62f);
                sun.color = new Color(1.00f, 0.97f, 0.88f);
                sun.intensity = 1.25f;
                sun.transform.rotation = Quaternion.Euler(50f, -35f, 0f);
                break;
        }
    }

    private static void BuildGroundAndWalls(Transform envRoot, ArenaMapType mapType)
    {
        Material floorMat = RealisticMaterialFactory.GetFloorMaterial(mapType);
        Material wallMat  = RealisticMaterialFactory.GetWallMaterial(mapType);

        // Mặt sàn chính 22x22
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
        ground.name = "Ground";
        ground.transform.SetParent(envRoot, false);
        ground.transform.position = new Vector3(0f, -0.5f, 0f);
        ground.transform.localScale = new Vector3(22f, 1f, 22f);
        ground.GetComponent<Renderer>().sharedMaterial = floorMat;
        ApplyGroundFriction(ground.GetComponent<Collider>(), mapType);

        // Bệ đá tròn đánh dấu điểm xuất phát ở trung tâm sân
        Material padStone = RealisticMaterialFactory.CreateSolidLit("SpawnStone_" + mapType, GetTrimColor(mapType), 0.35f, 0.05f);
        CreateDecor(PrimitiveType.Cylinder, "SpawnRing", new Vector3(0f, 0.01f, 0f), Quaternion.identity, new Vector3(2.1f, 0.015f, 2.1f), padStone, envRoot);

        // 4 Bức tường gạch/đá thực tế: xoay 90 độ cho tường Đông/Tây để vân gạch đồng đều không bị kéo giãn
        Material capMat = RealisticMaterialFactory.CreateSolidLit("WallCap_" + mapType, GetTrimColor(mapType), 0.30f, 0.05f);
        BuildDetailedWall("Wall_North", new Vector3(0f, 0.72f, 10.75f),  0f,  wallMat, capMat, mapType, envRoot);
        BuildDetailedWall("Wall_South", new Vector3(0f, 0.72f, -10.75f), 0f,  wallMat, capMat, mapType, envRoot);
        BuildDetailedWall("Wall_East",  new Vector3(10.75f, 0.72f, 0f),  90f, wallMat, capMat, mapType, envRoot);
        BuildDetailedWall("Wall_West",  new Vector3(-10.75f, 0.72f, 0f), 90f, wallMat, capMat, mapType, envRoot);

        // 4 Trụ góc theo chủ đề Bản đồ (Map Đồng cỏ dùng Ống Xanh cổ điển của Flappy Bird!)
        Vector3[] corners =
        {
            new Vector3( 10.75f, 0f,  10.75f),
            new Vector3(-10.75f, 0f,  10.75f),
            new Vector3( 10.75f, 0f, -10.75f),
            new Vector3(-10.75f, 0f, -10.75f)
        };

        for (int i = 0; i < corners.Length; i++)
        {
            BuildCornerPillar(envRoot, mapType, corners[i], i, wallMat, capMat);
        }
    }

    private static void BuildDetailedWall(string name, Vector3 pos, float rotY, Material wallMat, Material capMat, ArenaMapType mapType, Transform parent)
    {
        GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.name = name;
        wall.transform.SetParent(parent, false);
        wall.transform.position = pos;
        wall.transform.rotation = Quaternion.Euler(0f, rotY, 0f);
        wall.transform.localScale = new Vector3(21.5f, 1.44f, 0.62f);
        wall.GetComponent<Renderer>().sharedMaterial = wallMat;

        // Gờ đá vát nắp tường phía trên (Stone Coping / Tuyết phủ / Thành lâu đài)
        Vector3 capPos = pos + new Vector3(0f, 0.78f, 0f);
        CreateDecor(PrimitiveType.Cube, name + "_Coping", capPos, Quaternion.Euler(0f, rotY, 0f), new Vector3(21.6f, 0.14f, 0.76f), capMat, parent);

        // Chân tường (Base Plinth) tạo độ vững chãi thực tế
        Vector3 basePos = pos - new Vector3(0f, 0.64f, 0f);
        CreateDecor(PrimitiveType.Cube, name + "_Plinth", basePos, Quaternion.Euler(0f, rotY, 0f), new Vector3(21.6f, 0.16f, 0.72f), capMat, parent);

        // Nếu là Pháo đài Bẫy Gai -> Thêm các ụ răng cưa tường thành (Battlements)
        if (mapType == ArenaMapType.SpikeFortress)
        {
            for (int m = -4; m <= 4; m++)
            {
                Vector3 localOffset = Quaternion.Euler(0f, rotY, 0f) * new Vector3(m * 2.2f, 1.02f, 0f);
                CreateDecor(PrimitiveType.Cube, $"{name}_Merlon_{m}", pos + localOffset, Quaternion.Euler(0f, rotY, 0f), new Vector3(1.05f, 0.38f, 0.74f), wallMat, parent);
            }
        }
    }

    private static void BuildCornerPillar(Transform parent, ArenaMapType mapType, Vector3 cornerBase, int idx, Material wallMat, Material capMat)
    {
        if (mapType == ArenaMapType.MeadowClassic)
        {
            // Ống Trụ Xanh Lá Bóng Mượt lấy cảm hứng từ Flappy Bird!
            BuildFlappyPipe(parent, $"CornerFlappyPipe_{idx}", cornerBase, 2.05f, 1.25f);
        }
        else if (mapType == ArenaMapType.FrozenIce)
        {
            Material iceCrystal = RealisticMaterialFactory.CreateSolidLit("Mat_IcePillar", new Color(0.72f, 0.90f, 1.0f), 0.90f, 0.08f);
            CreateSolidObstacleBlock($"IceCorner_{idx}", cornerBase + new Vector3(0f, 1.15f, 0f), new Vector3(1.25f, 2.3f, 1.25f), iceCrystal, parent);
            CreateDecor(PrimitiveType.Cube, $"IceCap_{idx}", cornerBase + new Vector3(0f, 2.45f, 0f), Quaternion.Euler(0f, 45f, 0f), new Vector3(0.85f, 0.5f, 0.85f), capMat, parent);
        }
        else if (mapType == ArenaMapType.VolcanoFire)
        {
            CreateSolidObstacleBlock($"LavaTower_{idx}", cornerBase + new Vector3(0f, 1.1f, 0f), new Vector3(1.3f, 2.2f, 1.3f), wallMat, parent);
            Material ember = RealisticMaterialFactory.GetLavaPoolMaterial();
            CreateDecor(PrimitiveType.Sphere, $"BrazierFire_{idx}", cornerBase + new Vector3(0f, 2.35f, 0f), Quaternion.identity, new Vector3(0.85f, 0.55f, 0.85f), ember, parent);
        }
        else if (mapType == ArenaMapType.GoldenDesert)
        {
            CreateSolidObstacleBlock($"SandPillar_{idx}", cornerBase + new Vector3(0f, 1.05f, 0f), new Vector3(1.4f, 2.1f, 1.4f), wallMat, parent);
            CreateDecor(PrimitiveType.Cube, $"SandStep_{idx}", cornerBase + new Vector3(0f, 2.25f, 0f), Quaternion.identity, new Vector3(0.95f, 0.35f, 0.95f), capMat, parent);
        }
        else
        {
            CreateSolidObstacleBlock($"CastleTower_{idx}", cornerBase + new Vector3(0f, 1.25f, 0f), new Vector3(1.45f, 2.5f, 1.45f), wallMat, parent);
            CreateDecor(PrimitiveType.Cube, $"TowerTop_{idx}", cornerBase + new Vector3(0f, 2.6f, 0f), Quaternion.identity, new Vector3(1.65f, 0.25f, 1.65f), capMat, parent);
        }
    }

    private static void BuildFlappyPipe(Transform parent, string name, Vector3 basePos, float height, float diameter)
    {
        Material pipeGreen = RealisticMaterialFactory.CreateSolidLit("Mat_FlappyPipeGreen", new Color(0.36f, 0.74f, 0.18f), 0.65f, 0.05f);
        Material pipeRim   = RealisticMaterialFactory.CreateSolidLit("Mat_FlappyPipeRim",   new Color(0.42f, 0.80f, 0.21f), 0.68f, 0.05f);
        Material pipeDark  = RealisticMaterialFactory.CreateSolidLit("Mat_FlappyPipeHole",  new Color(0.11f, 0.26f, 0.07f), 0.15f, 0.0f);

        GameObject pipeBody = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        pipeBody.name = name;
        pipeBody.transform.SetParent(parent, false);
        pipeBody.transform.position = basePos + new Vector3(0f, height * 0.5f, 0f);
        pipeBody.transform.localScale = new Vector3(diameter, height * 0.5f, diameter);
        pipeBody.GetComponent<Renderer>().sharedMaterial = pipeGreen;

        // Vành miệng ống rộng hơn đặc trưng của ống nước Flappy Bird
        CreateDecor(PrimitiveType.Cylinder, name + "_Rim", basePos + new Vector3(0f, height - 0.18f, 0f), Quaternion.identity,
            new Vector3(diameter * 1.16f, 0.22f, diameter * 1.16f), pipeRim, parent);
        CreateDecor(PrimitiveType.Cylinder, name + "_Inner", basePos + new Vector3(0f, height + 0.045f, 0f), Quaternion.identity,
            new Vector3(diameter * 0.86f, 0.02f, diameter * 0.86f), pipeDark, parent);
    }

    private static void BuildOuterScenery(Transform envRoot, ArenaMapType mapType)
    {
        Transform scenery = new GameObject("Outer_Scenery").transform;
        scenery.SetParent(envRoot, false);

        if (mapType == ArenaMapType.MeadowClassic)
        {
            // Đồi cỏ thấp & vài ống xanh trang trí phía xa tạo chiều sâu sinh động
            Material hillMat = RealisticMaterialFactory.CreateSolidLit("Mat_MeadowHill", new Color(0.32f, 0.64f, 0.22f), 0.12f, 0f);
            Vector3[] hillPos = { new Vector3(-16f, -1.2f, 15f), new Vector3(16f, -1.0f, 16f), new Vector3(0f, -1.4f, 18f) };
            for (int i = 0; i < hillPos.Length; i++)
            {
                CreateDecor(PrimitiveType.Sphere, $"DistantHill_{i}", hillPos[i], Quaternion.identity, new Vector3(9f, 5.5f, 7f), hillMat, scenery);
            }
            BuildFlappyPipe(scenery, "BgPipe_L", new Vector3(-14.5f, -1f, 8f), 3.4f, 1.5f);
            BuildFlappyPipe(scenery, "BgPipe_R", new Vector3( 14.5f, -1f, 6f), 2.8f, 1.5f);
        }
        else if (mapType == ArenaMapType.GoldenDesert)
        {
            Material pyramidMat = RealisticMaterialFactory.CreateSolidLit("Mat_DesertPyramid", new Color(0.82f, 0.66f, 0.38f), 0.15f, 0f);
            GameObject pyr = new GameObject("DistantPyramid");
            pyr.transform.SetParent(scenery, false);
            pyr.transform.position = new Vector3(16f, -0.8f, 17f);
            pyr.transform.localScale = new Vector3(9f, 6.5f, 9f);
            pyr.AddComponent<MeshFilter>().sharedMesh = MapHazard.GetSharpSpikeMesh();
            pyr.AddComponent<MeshRenderer>().sharedMaterial = pyramidMat;
        }
    }

    // =========================================================================
    // BẪY ĐẶC TRƯNG TỪNG MAP (LỬA DUNG NHAM / GAI NHỌN / TẢNG BĂNG / TRỤ ĐÁ)
    // =========================================================================

    private static void BuildMapSpecificHazards(Transform envRoot, ArenaMapType mapType, GameDifficulty difficulty)
    {
        Transform hazardRoot = new GameObject("Map_Hazards").transform;
        hazardRoot.SetParent(envRoot, false);

        if (mapType == ArenaMapType.VolcanoFire)
        {
            // 4 Hố Lửa Dung Nham sôi sục (chế độ Khó thêm 2 hố lửa phụ)
            Vector3[] lavaCoords = (difficulty == GameDifficulty.Hard)
                ? new Vector3[]
                {
                    new Vector3(-4.2f, 0.02f,  4.2f), new Vector3( 4.2f, 0.02f,  4.2f),
                    new Vector3(-4.2f, 0.02f, -4.2f), new Vector3( 4.2f, 0.02f, -4.2f),
                    new Vector3( 0.0f, 0.02f,  6.2f), new Vector3( 0.0f, 0.02f, -6.2f)
                }
                : new Vector3[]
                {
                    new Vector3(-4.3f, 0.02f,  4.3f), new Vector3( 4.3f, 0.02f,  4.3f),
                    new Vector3(-4.3f, 0.02f, -4.3f), new Vector3( 4.3f, 0.02f, -4.3f)
                };

            Material lavaMat = RealisticMaterialFactory.GetLavaPoolMaterial();
            Material rimRock = RealisticMaterialFactory.CreateSolidLit("Mat_LavaRim", new Color(0.18f, 0.15f, 0.15f), 0.2f, 0.05f);
            float poolSize = (difficulty == GameDifficulty.Easy) ? 2.1f : 2.55f;

            for (int i = 0; i < lavaCoords.Length; i++)
            {
                // Vành đá núi lửa bao quanh hố dung nham
                CreateDecor(PrimitiveType.Cylinder, $"LavaRim_{i}", lavaCoords[i], Quaternion.identity, new Vector3(poolSize + 0.35f, 0.04f, poolSize + 0.35f), rimRock, hazardRoot);

                GameObject pool = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                pool.name = $"LavaPool_{i + 1}";
                pool.transform.SetParent(hazardRoot, false);
                pool.transform.position = lavaCoords[i] + new Vector3(0f, 0.025f, 0f);
                pool.transform.localScale = new Vector3(poolSize, 0.04f, poolSize);

                Renderer rend = pool.GetComponent<Renderer>();
                rend.sharedMaterial = lavaMat;

                Collider col = pool.GetComponent<Collider>();
                col.isTrigger = true;

                MapHazard hz = pool.AddComponent<MapHazard>();
                hz.hazardKind = MapHazard.HazardKind.LavaPool;
                hz.lavaSurfaceRenderer = rend;
            }
        }
        else if (mapType == ArenaMapType.SpikeFortress)
        {
            // Bàn chông gai thép 3D trồi sụt theo nhịp!
            Vector3[] spikePositions = (difficulty == GameDifficulty.Hard)
                ? new Vector3[]
                {
                    new Vector3(-3.8f, 0f,  3.8f), new Vector3( 3.8f, 0f,  3.8f),
                    new Vector3(-3.8f, 0f, -3.8f), new Vector3( 3.8f, 0f, -3.8f),
                    new Vector3( 0.0f, 0f,  4.8f), new Vector3( 0.0f, 0f, -4.8f)
                }
                : new Vector3[]
                {
                    new Vector3(-3.8f, 0f,  3.8f), new Vector3( 3.8f, 0f,  3.8f),
                    new Vector3(-3.8f, 0f, -3.8f), new Vector3( 3.8f, 0f, -3.8f)
                };

            for (int i = 0; i < spikePositions.Length; i++)
            {
                BuildSteelSpikePad(hazardRoot, $"SpikeTrap_{i + 1}", spikePositions[i], (i % 2) * 1.8f);
            }
        }
        else if (mapType == ArenaMapType.FrozenIce)
        {
            // 4 Cột băng trơn phản chiếu ở 4 góc trong sân khiến bóng bật nảy thú vị
            Material iceBlockMat = RealisticMaterialFactory.CreateSolidLit("Mat_InnerIce", new Color(0.68f, 0.88f, 0.98f), 0.92f, 0.05f);
            Vector3[] pillars =
            {
                new Vector3(-3.6f, 0.55f,  3.6f), new Vector3( 3.6f, 0.55f,  3.6f),
                new Vector3(-3.6f, 0.55f, -3.6f), new Vector3( 3.6f, 0.55f, -3.6f)
            };
            for (int i = 0; i < pillars.Length; i++)
            {
                GameObject ice = CreateSolidObstacleBlock($"IceBumper_{i + 1}", pillars[i], new Vector3(1.25f, 1.1f, 1.25f), iceBlockMat, hazardRoot);
                ice.transform.rotation = Quaternion.Euler(0f, 45f, 0f);
            }
        }
        else if (mapType == ArenaMapType.GoldenDesert)
        {
            // 4 Cột trụ đá sa thạch đền cổ
            Material sandstone = RealisticMaterialFactory.GetWallMaterial(ArenaMapType.GoldenDesert);
            Material goldCap = RealisticMaterialFactory.CreateSolidLit("Mat_DesertGoldCap", new Color(0.92f, 0.74f, 0.25f), 0.65f, 0.45f);
            Vector3[] ruins =
            {
                new Vector3(-3.8f, 0.75f,  3.8f), new Vector3( 3.8f, 0.75f,  3.8f),
                new Vector3(-3.8f, 0.75f, -3.8f), new Vector3( 3.8f, 0.75f, -3.8f)
            };
            for (int i = 0; i < ruins.Length; i++)
            {
                CreateSolidObstacleBlock($"SandObelisk_{i + 1}", ruins[i], new Vector3(1.1f, 1.5f, 1.1f), sandstone, hazardRoot);
                CreateDecor(PrimitiveType.Cube, $"ObeliskCap_{i + 1}", ruins[i] + new Vector3(0f, 0.85f, 0f), Quaternion.Euler(0f, 45f, 0f), new Vector3(0.8f, 0.22f, 0.8f), goldCap, hazardRoot);
            }
        }
    }

    private static void BuildSteelSpikePad(Transform parent, string name, Vector3 pos, float cycleOffset)
    {
        Material ironPlateMat = RealisticMaterialFactory.CreateSolidLit("Mat_IronPlate", new Color(0.24f, 0.26f, 0.29f), 0.45f, 0.65f);
        Material warningTrim  = RealisticMaterialFactory.CreateSolidLit("Mat_WarnTrim",  new Color(0.82f, 0.56f, 0.14f), 0.35f, 0.20f);
        Material steelSpike   = RealisticMaterialFactory.CreateSolidLit("Mat_SteelSpike", new Color(0.80f, 0.84f, 0.88f), 0.82f, 0.85f);

        GameObject padObj = new GameObject(name);
        padObj.transform.SetParent(parent, false);
        padObj.transform.position = pos;

        // Đế sắt đặt sát sàn
        CreateDecor(PrimitiveType.Cube, "WarnBorder", pos + new Vector3(0f, 0.02f, 0f), Quaternion.identity, new Vector3(1.96f, 0.04f, 1.96f), warningTrim, padObj.transform);
        CreateDecor(PrimitiveType.Cube, "IronPlate",  pos + new Vector3(0f, 0.045f, 0f), Quaternion.identity, new Vector3(1.76f, 0.05f, 1.76f), ironPlateMat, padObj.transform);

        // Cụm 9 mũi chông thép 3D hình chóp nhọn (3x3)
        GameObject spikesHolder = new GameObject("MovingSpikes");
        spikesHolder.transform.SetParent(padObj.transform, false);
        spikesHolder.transform.localPosition = Vector3.zero;

        Mesh spikeMesh = MapHazard.GetSharpSpikeMesh();
        for (int gx = -1; gx <= 1; gx++)
        {
            for (int gz = -1; gz <= 1; gz++)
            {
                GameObject sp = new GameObject($"SteelSpike_{gx}_{gz}");
                sp.transform.SetParent(spikesHolder.transform, false);
                sp.transform.localPosition = new Vector3(gx * 0.50f, 0.05f, gz * 0.50f);
                sp.transform.localScale = new Vector3(0.32f, 0.56f, 0.32f);
                sp.AddComponent<MeshFilter>().sharedMesh = spikeMesh;
                sp.AddComponent<MeshRenderer>().sharedMaterial = steelSpike;
            }
        }

        BoxCollider trigger = padObj.AddComponent<BoxCollider>();
        trigger.isTrigger = true;
        trigger.center = new Vector3(0f, 0.35f, 0f);
        trigger.size = new Vector3(1.68f, 0.65f, 1.68f);

        MapHazard hz = padObj.AddComponent<MapHazard>();
        hz.hazardKind = MapHazard.HazardKind.SpikeTrap;
        hz.animatedCycle = true;
        hz.movingSpikesRoot = spikesHolder.transform;
        hz.cycleOffset = cycleOffset;
        hz.upHeight = 0f;
        hz.retractedHeight = -0.56f;
    }

    // =========================================================================
    // VẬT PHẨM MỤC TIÊU + ĐỒNG XU VÀNG 3D + KHIÊN BẢO VỆ
    // =========================================================================

    private static void BuildPickupsAndCoins(ArenaMapType mapType, DifficultyConfig diffCfg)
    {
        GameObject pickupsRoot = new GameObject("Pickups_Container");

        Material starGemMat = RealisticMaterialFactory.CreateSolidLit(
            "Mat_GoalStarGem", new Color(0.20f, 0.82f, 0.42f), 0.88f, 0.15f, new Color(0.05f, 0.22f, 0.08f));
        Material goldCoinMat = RealisticMaterialFactory.CreateSolidLit(
            "Mat_RealGoldCoin", new Color(1.00f, 0.80f, 0.16f), 0.88f, 0.80f, new Color(0.22f, 0.15f, 0.02f));
        Material goldInnerMat = RealisticMaterialFactory.CreateSolidLit(
            "Mat_GoldCoinCore", new Color(0.92f, 0.64f, 0.08f), 0.75f, 0.75f);
        Material shieldOrbMat = RealisticMaterialFactory.CreateSolidLit(
            "Mat_ShieldBuckler", new Color(0.20f, 0.66f, 0.96f), 0.88f, 0.25f, new Color(0.05f, 0.18f, 0.30f));

        // 1. Vòng Vật phẩm Ngọc Lục Bảo mục tiêu để qua màn (ăn cũng thưởng Xu!)
        int totalPickups = diffCfg.pickupCount;
        float outerRadius = 7.8f;
        for (int i = 0; i < totalPickups; i++)
        {
            float angle = i * Mathf.PI * 2f / totalPickups;
            Vector3 pos = new Vector3(Mathf.Cos(angle) * outerRadius, 0.62f, Mathf.Sin(angle) * outerRadius);

            GameObject pickup = GameObject.CreatePrimitive(PrimitiveType.Cube);
            pickup.name = $"Goal_Pickup_{i + 1}";
            pickup.transform.SetParent(pickupsRoot.transform, false);
            pickup.transform.position = pos;
            pickup.transform.localScale = new Vector3(0.52f, 0.52f, 0.52f);
            pickup.transform.rotation = Quaternion.Euler(45f, 45f, 45f);
            pickup.GetComponent<Renderer>().sharedMaterial = starGemMat;

            // Khối đan chéo tạo hình viên ngọc đa diện
            GameObject facet = CreateDecor(PrimitiveType.Cube, "GemFacet", pos, Quaternion.Euler(0f, 45f, 0f), new Vector3(0.42f, 0.42f, 0.42f), starGemMat, pickup.transform);
            facet.transform.localPosition = Vector3.zero;
            facet.transform.localScale = new Vector3(0.84f, 0.84f, 0.84f);

            BoxCollider col = pickup.GetComponent<BoxCollider>();
            col.isTrigger = true;
            col.size = new Vector3(1.3f, 1.3f, 1.3f);

            Rotator rot = pickup.AddComponent<Rotator>();
            rot.itemType = Rotator.ItemType.CrystalPickup;
            rot.coinReward = diffCfg.coinsPerPickup;
            rot.rotationSpeed = new Vector3(22f, 55f, 25f);
        }

        // 2. Đồng Xu Vàng 3D dập nổi xoay tròn (nhận nhiều Xu mua Bóng!)
        int coinCount = diffCfg.bonusCoinSpawnCount;
        float coinRadius = 2.65f;
        for (int i = 0; i < coinCount; i++)
        {
            float angle = (i * Mathf.PI * 2f / coinCount) + 0.35f;
            Vector3 pos = new Vector3(Mathf.Cos(angle) * coinRadius, 0.60f, Mathf.Sin(angle) * coinRadius);
            Build3DGoldCoin(pickupsRoot.transform, $"Gold_Coin_{i + 1}", pos, goldCoinMat, goldInnerMat, diffCfg.coinsPerPickup + 3);
        }

        // 3. Hai Khiên Bảo Vệ ở hai cánh trái/phải
        Vector3[] shieldPositions =
        {
            new Vector3(-5.8f, 0.65f, 0f),
            new Vector3( 5.8f, 0.65f, 0f)
        };
        for (int i = 0; i < shieldPositions.Length; i++)
        {
            GameObject sh = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            sh.name = $"Shield_PowerUp_{i + 1}";
            sh.transform.SetParent(pickupsRoot.transform, false);
            sh.transform.position = shieldPositions[i];
            sh.transform.localScale = new Vector3(0.58f, 0.58f, 0.58f);
            sh.GetComponent<Renderer>().sharedMaterial = shieldOrbMat;

            GameObject ring = CreateDecor(PrimitiveType.Cylinder, "ShieldRing", shieldPositions[i], Quaternion.Euler(90f, 0f, 0f), Vector3.one, goldCoinMat, sh.transform);
            ring.transform.localPosition = Vector3.zero;
            ring.transform.localScale = new Vector3(1.42f, 0.08f, 1.42f);

            SphereCollider sc = sh.GetComponent<SphereCollider>();
            sc.isTrigger = true;
            sc.radius = 0.78f;

            Rotator sRot = sh.AddComponent<Rotator>();
            sRot.itemType = Rotator.ItemType.ShieldPowerUp;
            sRot.rotationSpeed = new Vector3(0f, 95f, 0f);
        }
    }

    private static void Build3DGoldCoin(Transform parent, string name, Vector3 pos, Material rimMat, Material coreMat, int coinValue)
    {
        GameObject coinHolder = new GameObject(name);
        coinHolder.transform.SetParent(parent, false);
        coinHolder.transform.position = pos;

        // Thân đồng xu dạng đĩa tròn dựng đứng
        GameObject disc = CreateDecor(PrimitiveType.Cylinder, "CoinDisc", pos, Quaternion.Euler(90f, 0f, 0f), new Vector3(0.64f, 0.07f, 0.64f), rimMat, coinHolder.transform);
        disc.transform.localPosition = Vector3.zero;

        // Ký hiệu dập nổi ở hai mặt đồng xu
        GameObject stamp = CreateDecor(PrimitiveType.Cube, "CoinEmboss", pos, Quaternion.identity, new Vector3(0.14f, 0.32f, 0.17f), coreMat, coinHolder.transform);
        stamp.transform.localPosition = Vector3.zero;

        SphereCollider trigger = coinHolder.AddComponent<SphereCollider>();
        trigger.isTrigger = true;
        trigger.radius = 0.55f;

        Rotator rot = coinHolder.AddComponent<Rotator>();
        rot.itemType = Rotator.ItemType.GoldCoin;
        rot.coinReward = coinValue;
        rot.rotationSpeed = new Vector3(0f, 130f, 0f);
    }

    // =========================================================================
    // CHƯỚNG NGẠI VẬT TUẦN TRA CHÂN THỰC THEO CHỦ ĐỀ BẢN ĐỒ
    // =========================================================================

    private static void BuildObstacles(ArenaMapType mapType, DifficultyConfig diffCfg)
    {
        GameObject obstaclesRoot = new GameObject("Obstacles_Container");
        float mult = diffCfg.obstacleSpeedMultiplier;

        Material bodyMat;
        Material trimMat;

        switch (mapType)
        {
            case ArenaMapType.FrozenIce:
                bodyMat = RealisticMaterialFactory.CreateSolidLit("Obs_IceSlider", new Color(0.32f, 0.64f, 0.86f), 0.85f, 0.1f);
                trimMat = RealisticMaterialFactory.CreateSolidLit("Obs_SnowBand",  new Color(0.92f, 0.96f, 1.00f), 0.35f, 0.0f);
                break;
            case ArenaMapType.VolcanoFire:
                bodyMat = RealisticMaterialFactory.CreateSolidLit("Obs_MagmaRock", new Color(0.22f, 0.14f, 0.13f), 0.30f, 0.1f);
                trimMat = RealisticMaterialFactory.GetLavaPoolMaterial();
                break;
            case ArenaMapType.SpikeFortress:
                bodyMat = RealisticMaterialFactory.CreateSolidLit("Obs_IronRam",   new Color(0.32f, 0.35f, 0.40f), 0.65f, 0.75f);
                trimMat = RealisticMaterialFactory.CreateSolidLit("Obs_HazardRed", new Color(0.78f, 0.22f, 0.18f), 0.45f, 0.15f);
                break;
            case ArenaMapType.GoldenDesert:
                bodyMat = RealisticMaterialFactory.GetWallMaterial(ArenaMapType.GoldenDesert);
                trimMat = RealisticMaterialFactory.CreateSolidLit("Obs_BronzeBand", new Color(0.62f, 0.42f, 0.16f), 0.60f, 0.55f);
                break;
            default: // Đồng cỏ: Thanh chắn thùng gỗ sồi nẹp đai sắt chân thực!
                bodyMat = RealisticMaterialFactory.GetWoodCrateMaterial();
                trimMat = RealisticMaterialFactory.CreateSolidLit("Obs_IronStrap", new Color(0.22f, 0.23f, 0.25f), 0.50f, 0.70f);
                break;
        }

        CreateThemedObstacle("Obstacle_North", new Vector3(-5.2f, 0.5f,  5.6f), new Vector3( 5.2f, 0.5f,  5.6f), new Vector3(2.0f, 0.95f, 0.72f), 3.4f * mult, bodyMat, trimMat, obstaclesRoot.transform);
        CreateThemedObstacle("Obstacle_South", new Vector3( 5.2f, 0.5f, -5.6f), new Vector3(-5.2f, 0.5f, -5.6f), new Vector3(2.0f, 0.95f, 0.72f), 4.2f * mult, bodyMat, trimMat, obstaclesRoot.transform);
        CreateThemedObstacle("Obstacle_West",  new Vector3(-5.6f, 0.5f, -5.0f), new Vector3(-5.6f, 0.5f,  5.0f), new Vector3(0.72f, 0.95f, 2.0f), 3.0f * mult, bodyMat, trimMat, obstaclesRoot.transform);
        CreateThemedObstacle("Obstacle_East",  new Vector3( 5.6f, 0.5f,  5.0f), new Vector3( 5.6f, 0.5f, -5.0f), new Vector3(0.72f, 0.95f, 2.0f), 4.6f * mult, bodyMat, trimMat, obstaclesRoot.transform);

        // Chế độ KHÓ: Tăng thêm 2 thanh chắn tuần tra đường giữa
        if (diffCfg.extraObstacles > 0)
        {
            CreateThemedObstacle("Obstacle_InnerA", new Vector3(-3.2f, 0.5f,  1.8f), new Vector3( 3.2f, 0.5f,  1.8f), new Vector3(1.6f, 0.95f, 0.65f), 4.8f * mult, bodyMat, trimMat, obstaclesRoot.transform);
            CreateThemedObstacle("Obstacle_InnerB", new Vector3( 3.2f, 0.5f, -1.8f), new Vector3(-3.2f, 0.5f, -1.8f), new Vector3(1.6f, 0.95f, 0.65f), 4.8f * mult, bodyMat, trimMat, obstaclesRoot.transform);
        }
    }

    private static void CreateThemedObstacle(string name, Vector3 ptA, Vector3 ptB, Vector3 scale, float speed, Material bodyMat, Material trimMat, Transform parent)
    {
        GameObject obs = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obs.name = name;
        obs.transform.SetParent(parent, false);
        obs.transform.position = ptA;
        obs.transform.localScale = scale;
        obs.GetComponent<Renderer>().sharedMaterial = bodyMat;

        // Nẹp đai kim loại / viền hai đầu tạo chi tiết cơ khí thực tế
        bool alongX = scale.x >= scale.z;
        Vector3 bandScale = alongX ? new Vector3(0.14f, 1.06f, 1.08f) : new Vector3(1.08f, 1.06f, 0.14f);
        Vector3 bandOffset = alongX ? new Vector3(0.38f, 0f, 0f) : new Vector3(0f, 0f, 0.38f);

        GameObject b1 = CreateDecor(PrimitiveType.Cube, "Band_A", ptA, Quaternion.identity, Vector3.one, trimMat, obs.transform);
        b1.transform.localPosition = bandOffset;
        b1.transform.localScale = bandScale;

        GameObject b2 = CreateDecor(PrimitiveType.Cube, "Band_B", ptA, Quaternion.identity, Vector3.one, trimMat, obs.transform);
        b2.transform.localPosition = -bandOffset;
        b2.transform.localScale = bandScale;

        ObstaclePatrol patrol = obs.AddComponent<ObstaclePatrol>();
        patrol.pointA = ptA;
        patrol.pointB = ptB;
        patrol.speed = speed;
    }

    // =========================================================================
    // VẬT LÝ MA SÁT SÀN & TIỆN ÍCH
    // =========================================================================

    private static void ApplyGroundFriction(Collider groundCollider, ArenaMapType mapType)
    {
        if (groundCollider == null) return;

        float friction = 0.55f;
        float bounciness = 0.10f;

        if (mapType == ArenaMapType.FrozenIce)
        {
            friction = 0.03f; // Trơn trượt trên băng
            bounciness = 0.22f;
        }
        else if (mapType == ArenaMapType.GoldenDesert)
        {
            friction = 0.88f; // Ma sát cao trên cát
            bounciness = 0.02f;
        }

#if UNITY_6000_0_OR_NEWER
        PhysicsMaterial pMat = new PhysicsMaterial("GroundPhys_" + mapType)
        {
            dynamicFriction = friction,
            staticFriction = friction,
            bounciness = bounciness,
            frictionCombine = (mapType == ArenaMapType.FrozenIce) ? PhysicsMaterialCombine.Minimum : PhysicsMaterialCombine.Average
        };
        groundCollider.sharedMaterial = pMat;
#else
        PhysicMaterial pMat = new PhysicMaterial("GroundPhys_" + mapType)
        {
            dynamicFriction = friction,
            staticFriction = friction,
            bounciness = bounciness,
            frictionCombine = (mapType == ArenaMapType.FrozenIce) ? PhysicMaterialCombine.Minimum : PhysicMaterialCombine.Average
        };
        groundCollider.sharedMaterial = pMat;
#endif
    }

    private static void ApplyMapPhysicsToPlayer(PlayerController player, ArenaMapType mapType)
    {
        Rigidbody rb = player.GetComponent<Rigidbody>();
        if (rb == null) return;

        float damping = 0.48f;
        float speed = 13.5f;

        if (mapType == ArenaMapType.FrozenIce)
        {
            damping = 0.12f; // Bóng giữ quán tính trượt dài trên mặt băng
            speed = 11.5f;
        }
        else if (mapType == ArenaMapType.GoldenDesert)
        {
            damping = 0.88f; // Cát lún cản nhẹ, cần lực đẩy đầm hơn
            speed = 16.0f;
        }

        player.moveSpeed = speed;
#if UNITY_6000_0_OR_NEWER
        rb.linearDamping = damping;
        rb.angularDamping = damping * 0.85f;
#else
        rb.drag = damping;
        rb.angularDrag = damping * 0.85f;
#endif
    }

    private static Color GetTrimColor(ArenaMapType map)
    {
        switch (map)
        {
            case ArenaMapType.FrozenIce:     return new Color(0.92f, 0.97f, 1.00f);
            case ArenaMapType.VolcanoFire:   return new Color(0.28f, 0.22f, 0.20f);
            case ArenaMapType.SpikeFortress: return new Color(0.62f, 0.64f, 0.67f);
            case ArenaMapType.GoldenDesert:  return new Color(0.88f, 0.74f, 0.48f);
            default:                         return new Color(0.86f, 0.83f, 0.74f);
        }
    }

    private static GameObject CreateSolidObstacleBlock(string name, Vector3 pos, Vector3 scale, Material mat, Transform parent)
    {
        GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obj.name = name;
        obj.transform.SetParent(parent, false);
        obj.transform.position = pos;
        obj.transform.localScale = scale;
        obj.GetComponent<Renderer>().sharedMaterial = mat;
        return obj;
    }

    private static GameObject CreateDecor(PrimitiveType type, string name, Vector3 pos, Quaternion rot, Vector3 scale, Material mat, Transform parent)
    {
        GameObject obj = GameObject.CreatePrimitive(type);
        obj.name = name;
        obj.transform.SetParent(parent, false);
        obj.transform.position = pos;
        obj.transform.rotation = rot;
        obj.transform.localScale = scale;
        obj.GetComponent<Renderer>().sharedMaterial = mat;

        Collider col = obj.GetComponent<Collider>();
        if (col != null)
        {
            if (Application.isPlaying) Object.Destroy(col);
            else Object.DestroyImmediate(col);
        }
        return obj;
    }

    private static void DestroyExistingByName(string name)
    {
        GameObject found = GameObject.Find(name);
        int guard = 0;
        while (found != null && guard < 12)
        {
            guard++;
            if (Application.isPlaying)
            {
                found.name = "__Destroying_" + name + "_" + guard;
                found.SetActive(false);
                Object.Destroy(found);
            }
            else
            {
                Object.DestroyImmediate(found);
            }
            found = GameObject.Find(name);
        }
    }
}
