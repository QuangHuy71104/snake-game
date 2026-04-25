using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Platformer2D
{
    internal static class RuntimePlatformerComposer
    {
        private const string RootName = "_AutoPlatformerRoot";
        private static TMP_FontAsset cachedFont;

        public static void BuildIfSceneNeedsGame()
        {
            if (Object.FindObjectOfType<PlayerController2D>() != null)
            {
                return;
            }

            if (Object.FindObjectOfType<GameManager>() != null)
            {
                return;
            }

            BuildPlayableLevel(RuntimeProgress.SelectedLevel);
        }

        private static void BuildPlayableLevel(int level)
        {
            Time.timeScale = 1f;

            GameObject root = new GameObject(RootName);

            GameManager manager = CreateGameManager(root.transform);
            PlayerLife playerLife = CreatePlayer(root.transform, out PlayerController2D controller, out Transform playerTransform);

            CreateBackground(root.transform, level);
            CreateGroundLayout(root.transform, level);
            CreateKillZone(root.transform);
            CreateMovingPlatform(root.transform, level);
            CreateCheckpoint(root.transform, GetCheckpointPosition(level));
            CreateEnemies(root.transform, level);
            CreateHazards(root.transform, level);
            CreateCoins(root.transform, level);
            CreateGoal(root.transform, GetGoalPosition(level));

            SetupCamera(playerTransform);
            CreateHUDAndMenu(root.transform, manager, playerLife, controller, level);

            manager.RecountCoinsInScene();
        }

        private static GameManager CreateGameManager(Transform parent)
        {
            GameObject managerObject = new GameObject("GameManager");
            managerObject.transform.SetParent(parent);
            return managerObject.AddComponent<GameManager>();
        }

        private static PlayerLife CreatePlayer(Transform parent, out PlayerController2D controller, out Transform playerTransform)
        {
            GameObject player = CreateSpriteBlock(
                "Player",
                parent,
                new Vector2(-13f, -2f),
                new Vector2(0.95f, 1.45f),
                new Color(0.18f, 0.68f, 1f),
                RuntimeSpriteLibrary.Square,
                6,
                addBoxCollider: false);

            CapsuleCollider2D playerCollider = player.AddComponent<CapsuleCollider2D>();
            playerCollider.size = new Vector2(0.86f, 1.34f);
            playerCollider.offset = new Vector2(0f, -0.02f);

            Rigidbody2D body = player.AddComponent<Rigidbody2D>();
            body.freezeRotation = true;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

            controller = player.AddComponent<PlayerController2D>();
            PlayerLife life = player.AddComponent<PlayerLife>();

            Transform groundCheck = new GameObject("GroundCheck").transform;
            groundCheck.SetParent(player.transform, false);
            groundCheck.localPosition = new Vector3(0f, -0.75f, 0f);

            controller.ConfigureGrounding(groundCheck, LayerMask.GetMask("Default"));

            SpriteMotionAnimator2D animator = player.AddComponent<SpriteMotionAnimator2D>();
            animator.SetPreset(SpriteMotionAnimator2D.MotionPreset.Player);

            playerTransform = player.transform;
            return life;
        }

        private static void CreateBackground(Transform parent, int level)
        {
            Color skyColor;
            Color cloudColor;

            switch (level)
            {
                case 2:
                    skyColor = new Color(0.38f, 0.67f, 1f);
                    cloudColor = new Color(0.92f, 0.95f, 1f, 0.52f);
                    break;
                case 3:
                    skyColor = new Color(0.2f, 0.48f, 0.9f);
                    cloudColor = new Color(0.85f, 0.9f, 1f, 0.45f);
                    break;
                default:
                    skyColor = new Color(0.45f, 0.75f, 1f);
                    cloudColor = new Color(0.9f, 0.95f, 1f, 0.45f);
                    break;
            }

            CreateSpriteBlock(
                "Sky",
                parent,
                new Vector2(23f, 6f),
                new Vector2(160f, 90f),
                skyColor,
                RuntimeSpriteLibrary.Square,
                -20,
                addBoxCollider: false);

            CreateSpriteBlock(
                "CloudBand",
                parent,
                new Vector2(20f, 8f),
                new Vector2(140f, 10f),
                cloudColor,
                RuntimeSpriteLibrary.Square,
                -19,
                addBoxCollider: false);

            CreateSpriteBlock(
                "FarGround",
                parent,
                new Vector2(22f, -5.6f),
                new Vector2(180f, 5f),
                new Color(0.12f, 0.2f, 0.28f),
                RuntimeSpriteLibrary.Square,
                -18,
                addBoxCollider: false);
        }

        private static void CreateGroundLayout(Transform parent, int level)
        {
            Color groundColor = new Color(0.22f, 0.23f, 0.26f);

            CreatePlatform(parent, "Ground_A", new Vector2(-10f, -4f), new Vector2(16f, 1f), groundColor);
            CreatePlatform(parent, "Ground_B", new Vector2(6f, -2.8f), new Vector2(10f, 1f), groundColor);
            CreatePlatform(parent, "Ground_C", new Vector2(19f, -1.6f), new Vector2(8f, 1f), groundColor);
            CreatePlatform(parent, "Ground_D", new Vector2(31f, -3.2f), new Vector2(12f, 1f), groundColor);
            CreatePlatform(parent, "Ground_E", new Vector2(45f, -2.2f), new Vector2(10f, 1f), groundColor);
            CreatePlatform(parent, "Ground_F", new Vector2(56f, -3.4f), new Vector2(12f, 1f), groundColor);

            CreatePlatform(parent, "Upper_1", new Vector2(12f, -0.4f), new Vector2(3.6f, 0.6f), groundColor);
            CreatePlatform(parent, "Upper_2", new Vector2(24f, 0.5f), new Vector2(3.8f, 0.6f), groundColor);
            CreatePlatform(parent, "Upper_3", new Vector2(50f, -0.8f), new Vector2(4f, 0.6f), groundColor);

            if (level >= 2)
            {
                CreatePlatform(parent, "Upper_4", new Vector2(39f, 1.2f), new Vector2(3.2f, 0.6f), groundColor);
                CreatePlatform(parent, "Upper_5", new Vector2(58.5f, -1.1f), new Vector2(3.2f, 0.6f), groundColor);
            }

            if (level >= 3)
            {
                CreatePlatform(parent, "Upper_6", new Vector2(17f, 2f), new Vector2(2.6f, 0.55f), groundColor);
                CreatePlatform(parent, "Upper_7", new Vector2(28f, 1.8f), new Vector2(2.4f, 0.55f), groundColor);
                CreatePlatform(parent, "Upper_8", new Vector2(54.8f, 0.9f), new Vector2(2.4f, 0.55f), groundColor);
            }

            CreateInvisibleWall(parent, "Wall_Left", new Vector2(-19f, 2f), new Vector2(1f, 40f));
            CreateInvisibleWall(parent, "Wall_Right", new Vector2(65f, 2f), new Vector2(1f, 40f));
        }

        private static void CreateMovingPlatform(Transform parent, int level)
        {
            GameObject platform = CreateSpriteBlock(
                "MovingPlatform",
                parent,
                new Vector2(41f, -0.7f),
                new Vector2(3f, 0.6f),
                new Color(0.25f, 0.5f, 0.85f),
                RuntimeSpriteLibrary.Square,
                3,
                addBoxCollider: true,
                colliderIsTrigger: false);

            Transform pointA = new GameObject("MovingPlatform_PointA").transform;
            pointA.position = new Vector3(39f, -1.2f, 0f);
            pointA.SetParent(parent);

            Transform pointB = new GameObject("MovingPlatform_PointB").transform;
            pointB.position = level >= 3 ? new Vector3(44.8f, 1.4f, 0f) : new Vector3(44f, 0.6f, 0f);
            pointB.SetParent(parent);

            float moveSpeed = 2.2f + (level - 1) * 0.5f;

            MovingPlatform2D mover = platform.AddComponent<MovingPlatform2D>();
            mover.ConfigurePath(pointA, pointB, moveSpeed, 0.2f);
        }

        private static void CreateEnemies(Transform parent, int level)
        {
            float baseSpeed = 1.8f + (level - 1) * 0.35f;

            CreateEnemy(parent, "Enemy_A", new Vector2(35f, -2.2f), new Vector2(34f, -2.2f), new Vector2(38f, -2.2f), baseSpeed);
            CreateEnemy(parent, "Enemy_B", new Vector2(53f, -2.4f), new Vector2(52f, -2.4f), new Vector2(56f, -2.4f), baseSpeed + 0.2f);

            if (level >= 2)
            {
                CreateEnemy(parent, "Enemy_C", new Vector2(22f, -0.6f), new Vector2(21f, -0.6f), new Vector2(26f, -0.6f), baseSpeed + 0.25f);
            }

            if (level >= 3)
            {
                CreateEnemy(parent, "Enemy_D", new Vector2(58f, -1.2f), new Vector2(57f, -1.2f), new Vector2(61f, -1.2f), baseSpeed + 0.4f);
            }
        }

        private static void CreateEnemy(
            Transform parent,
            string enemyName,
            Vector2 spawn,
            Vector2 patrolA,
            Vector2 patrolB,
            float patrolSpeed)
        {
            GameObject enemy = CreateSpriteBlock(
                enemyName,
                parent,
                spawn,
                new Vector2(0.95f, 1.1f),
                new Color(0.95f, 0.35f, 0.35f),
                RuntimeSpriteLibrary.Square,
                4,
                addBoxCollider: true,
                colliderIsTrigger: false);

            Transform pointA = new GameObject(enemyName + "_PointA").transform;
            pointA.position = patrolA;
            pointA.SetParent(parent);

            Transform pointB = new GameObject(enemyName + "_PointB").transform;
            pointB.position = patrolB;
            pointB.SetParent(parent);

            EnemyPatrol2D patrol = enemy.AddComponent<EnemyPatrol2D>();
            patrol.ConfigurePatrol(pointA, pointB, patrolSpeed, 0.2f);
            patrol.SetVisualRoot(enemy);

            SpriteMotionAnimator2D animator = enemy.AddComponent<SpriteMotionAnimator2D>();
            animator.SetPreset(SpriteMotionAnimator2D.MotionPreset.Enemy);
        }

        private static void CreateHazards(Transform parent, int level)
        {
            CreateHazard(parent, "Spike_A", new Vector2(27f, -2.7f), new Vector2(1.1f, 0.7f));
            CreateHazard(parent, "Spike_B", new Vector2(28.4f, -2.7f), new Vector2(1.1f, 0.7f));
            CreateHazard(parent, "Spike_C", new Vector2(47.5f, -1.6f), new Vector2(1.1f, 0.7f));

            if (level >= 2)
            {
                CreateHazard(parent, "Spike_D", new Vector2(14f, -0.05f), new Vector2(0.9f, 0.5f));
                CreateHazard(parent, "Spike_E", new Vector2(59.7f, -2.8f), new Vector2(0.9f, 0.6f));
            }

            if (level >= 3)
            {
                CreateHazard(parent, "Spike_F", new Vector2(18f, 2.3f), new Vector2(0.8f, 0.45f));
                CreateHazard(parent, "Spike_G", new Vector2(29.3f, 2.1f), new Vector2(0.8f, 0.45f));
            }
        }

        private static void CreateHazard(Transform parent, string hazardName, Vector2 position, Vector2 size)
        {
            GameObject hazard = CreateSpriteBlock(
                hazardName,
                parent,
                position,
                size,
                new Color(0.9f, 0.15f, 0.15f),
                RuntimeSpriteLibrary.Square,
                2,
                addBoxCollider: true,
                colliderIsTrigger: true);

            hazard.AddComponent<DamageZone>();
        }

        private static void CreateCoins(Transform parent, int level)
        {
            Vector2[] basePositions =
            {
                new Vector2(-8f, -2.2f),
                new Vector2(-5f, -2.2f),
                new Vector2(0f, -2.1f),
                new Vector2(8f, -1.7f),
                new Vector2(12f, 0.7f),
                new Vector2(20f, -0.5f),
                new Vector2(24f, 1.2f),
                new Vector2(32f, -2.3f),
                new Vector2(36f, -2.3f),
                new Vector2(42f, 1.3f),
                new Vector2(50f, 0f),
                new Vector2(56f, -2.4f)
            };

            int index = 0;
            for (int i = 0; i < basePositions.Length; i++)
            {
                CreateCoin(parent, "Coin_" + index, basePositions[i]);
                index++;
            }

            if (level >= 2)
            {
                CreateCoin(parent, "Coin_" + index++, new Vector2(39f, 1.9f));
                CreateCoin(parent, "Coin_" + index++, new Vector2(58.5f, -0.1f));
                CreateCoin(parent, "Coin_" + index++, new Vector2(14f, 0.9f));
            }

            if (level >= 3)
            {
                CreateCoin(parent, "Coin_" + index++, new Vector2(17f, 2.8f));
                CreateCoin(parent, "Coin_" + index++, new Vector2(28f, 2.6f));
                CreateCoin(parent, "Coin_" + index++, new Vector2(55f, 1.6f));
            }
        }

        private static void CreateCoin(Transform parent, string coinName, Vector2 position)
        {
            GameObject coin = CreateSpriteBlock(
                coinName,
                parent,
                position,
                new Vector2(0.45f, 0.45f),
                new Color(1f, 0.86f, 0.2f),
                RuntimeSpriteLibrary.Circle,
                8,
                addBoxCollider: false);

            CircleCollider2D collider = coin.AddComponent<CircleCollider2D>();
            collider.isTrigger = true;
            collider.radius = 0.48f;

            coin.AddComponent<CoinCollectible>();
            coin.AddComponent<CoinFloatAnimator2D>();
        }

        private static void CreateGoal(Transform parent, Vector2 position)
        {
            GameObject goal = CreateSpriteBlock(
                "Goal",
                parent,
                position,
                new Vector2(1f, 3.2f),
                new Color(0.2f, 0.95f, 0.45f),
                RuntimeSpriteLibrary.Square,
                3,
                addBoxCollider: true,
                colliderIsTrigger: true);

            LevelGoal levelGoal = goal.AddComponent<LevelGoal>();
            levelGoal.SetRequireAllCoins(true);
        }

        private static void CreateCheckpoint(Transform parent, Vector2 position)
        {
            GameObject checkpoint = new GameObject("Checkpoint");
            checkpoint.transform.SetParent(parent);
            checkpoint.transform.position = position;

            BoxCollider2D trigger = checkpoint.AddComponent<BoxCollider2D>();
            trigger.isTrigger = true;
            trigger.size = new Vector2(1.2f, 2.6f);

            GameObject flag = CreateSpriteBlock(
                "Flag",
                checkpoint.transform,
                new Vector2(0f, 0.8f),
                new Vector2(0.8f, 1.2f),
                Color.gray,
                RuntimeSpriteLibrary.Square,
                6,
                addBoxCollider: false);

            GameObject pole = CreateSpriteBlock(
                "Pole",
                checkpoint.transform,
                new Vector2(-0.45f, 0.1f),
                new Vector2(0.15f, 2.2f),
                new Color(0.35f, 0.35f, 0.35f),
                RuntimeSpriteLibrary.Square,
                5,
                addBoxCollider: false);

            checkpoint.AddComponent<Checkpoint>();

            flag.transform.localPosition = new Vector3(0f, 0.8f, 0f);
            pole.transform.localPosition = new Vector3(-0.45f, 0.1f, 0f);
        }

        private static void CreateKillZone(Transform parent)
        {
            GameObject zone = new GameObject("KillZone");
            zone.transform.SetParent(parent);
            zone.transform.position = new Vector3(22f, -12f, 0f);

            BoxCollider2D killCollider = zone.AddComponent<BoxCollider2D>();
            killCollider.isTrigger = true;
            killCollider.size = new Vector2(220f, 2f);

            zone.AddComponent<DamageZone>();
        }

        private static void SetupCamera(Transform player)
        {
            Camera camera = Camera.main;
            if (camera == null)
            {
                GameObject cameraObject = new GameObject("Main Camera");
                cameraObject.tag = "MainCamera";
                camera = cameraObject.AddComponent<Camera>();
                cameraObject.AddComponent<AudioListener>();
            }

            camera.orthographic = true;
            camera.orthographicSize = 5.6f;
            camera.backgroundColor = new Color(0.5f, 0.8f, 1f);
            camera.transform.position = new Vector3(-12f, 1f, -10f);

            CameraFollow2D follow = camera.GetComponent<CameraFollow2D>();
            if (follow == null)
            {
                follow = camera.gameObject.AddComponent<CameraFollow2D>();
            }

            follow.SetTarget(player);
        }

        private static void CreateHUDAndMenu(
            Transform parent,
            GameManager manager,
            PlayerLife life,
            PlayerController2D playerController,
            int level)
        {
            EnsureEventSystem(parent);

            GameObject canvasObject = new GameObject("HUDCanvas");
            canvasObject.transform.SetParent(parent);

            Canvas canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.pixelPerfect = true;

            CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            canvasObject.AddComponent<GraphicRaycaster>();

            TMP_FontAsset font = ResolveFont();

            TMP_Text coinsLabel = CreateTMPText(
                canvasObject.transform,
                "CoinsLabel",
                "Coins: 0/0",
                font,
                36,
                TextAlignmentOptions.Left,
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(30f, -30f),
                new Vector2(480f, 60f),
                Color.white);

            TMP_Text livesLabel = CreateTMPText(
                canvasObject.transform,
                "LivesLabel",
                "Lives: 0/0",
                font,
                36,
                TextAlignmentOptions.Left,
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(30f, -86f),
                new Vector2(480f, 60f),
                Color.white);

            TMP_Text timerLabel = CreateTMPText(
                canvasObject.transform,
                "TimerLabel",
                "Time: 00:00.00",
                font,
                36,
                TextAlignmentOptions.Left,
                new Vector2(1f, 1f),
                new Vector2(1f, 1f),
                new Vector2(-300f, -30f),
                new Vector2(280f, 60f),
                Color.white);

            TMP_Text bestLabel = CreateTMPText(
                canvasObject.transform,
                "BestLabel",
                "Best: --:--.--",
                font,
                34,
                TextAlignmentOptions.Left,
                new Vector2(1f, 1f),
                new Vector2(1f, 1f),
                new Vector2(-300f, -82f),
                new Vector2(320f, 56f),
                Color.white);

            TMP_Text hintLabel = CreateTMPText(
                canvasObject.transform,
                "HintLabel",
                "A/D or arrows to move, Space to jump, Esc for menu.",
                font,
                28,
                TextAlignmentOptions.Center,
                new Vector2(0.5f, 1f),
                new Vector2(0.5f, 1f),
                new Vector2(0f, -34f),
                new Vector2(1320f, 56f),
                Color.white);

            GameObject winPanel = CreatePanel(canvasObject.transform, "WinPanel", new Vector2(620f, 340f), new Color(0f, 0f, 0f, 0.76f));
            CreateTMPText(
                winPanel.transform,
                "WinTitle",
                "YOU WIN",
                font,
                56,
                TextAlignmentOptions.Center,
                new Vector2(0.5f, 0.72f),
                new Vector2(0.5f, 0.72f),
                Vector2.zero,
                new Vector2(500f, 80f),
                Color.white);

            Button nextButton = CreateButton(
                winPanel.transform,
                "NextButton",
                "Next Level",
                font,
                new Vector2(0.5f, 0.24f),
                new Vector2(0.5f, 0.24f),
                Vector2.zero,
                new Vector2(240f, 70f),
                new Color(0.22f, 0.72f, 0.32f),
                Color.white);

            GameObject losePanel = CreatePanel(canvasObject.transform, "LosePanel", new Vector2(620f, 340f), new Color(0f, 0f, 0f, 0.76f));
            CreateTMPText(
                losePanel.transform,
                "LoseTitle",
                "GAME OVER",
                font,
                56,
                TextAlignmentOptions.Center,
                new Vector2(0.5f, 0.72f),
                new Vector2(0.5f, 0.72f),
                Vector2.zero,
                new Vector2(500f, 80f),
                Color.white);

            Button restartButton = CreateButton(
                losePanel.transform,
                "RestartButton",
                "Try Again",
                font,
                new Vector2(0.5f, 0.24f),
                new Vector2(0.5f, 0.24f),
                Vector2.zero,
                new Vector2(240f, 70f),
                new Color(0.21f, 0.52f, 0.9f),
                Color.white);

            GameObject hudHost = new GameObject("HUDController");
            hudHost.transform.SetParent(canvasObject.transform);
            hudHost.SetActive(false);

            HUDController hud = hudHost.AddComponent<HUDController>();
            hud.Bind(manager, life, coinsLabel, livesLabel, hintLabel, timerLabel, bestLabel, winPanel, losePanel, restartButton, nextButton);

            hudHost.SetActive(true);

            GameObject menuPanel = CreatePanel(canvasObject.transform, "MainMenuPanel", new Vector2(760f, 470f), new Color(0f, 0f, 0f, 0.82f));
            CreateTMPText(
                menuPanel.transform,
                "MenuTitle",
                "PLATFORMER 2D",
                font,
                62,
                TextAlignmentOptions.Center,
                new Vector2(0.5f, 0.84f),
                new Vector2(0.5f, 0.84f),
                Vector2.zero,
                new Vector2(620f, 84f),
                Color.white);

            TMP_Text levelInfo = CreateTMPText(
                menuPanel.transform,
                "LevelInfo",
                "Selected Level: " + level,
                font,
                30,
                TextAlignmentOptions.Center,
                new Vector2(0.5f, 0.68f),
                new Vector2(0.5f, 0.68f),
                Vector2.zero,
                new Vector2(620f, 50f),
                Color.white);

            TMP_Text statusText = CreateTMPText(
                menuPanel.transform,
                "StatusText",
                string.Empty,
                font,
                26,
                TextAlignmentOptions.Center,
                new Vector2(0.5f, 0.58f),
                new Vector2(0.5f, 0.58f),
                Vector2.zero,
                new Vector2(620f, 44f),
                new Color(0.82f, 0.9f, 1f));

            Button startButton = CreateButton(
                menuPanel.transform,
                "StartButton",
                "Start",
                font,
                new Vector2(0.5f, 0.44f),
                new Vector2(0.5f, 0.44f),
                Vector2.zero,
                new Vector2(280f, 70f),
                new Color(0.2f, 0.66f, 0.33f),
                Color.white);

            Button level1Button = CreateButton(
                menuPanel.transform,
                "Level1Button",
                "Level 1",
                font,
                new Vector2(0.25f, 0.27f),
                new Vector2(0.25f, 0.27f),
                Vector2.zero,
                new Vector2(180f, 62f),
                new Color(0.24f, 0.45f, 0.84f),
                Color.white);

            Button level2Button = CreateButton(
                menuPanel.transform,
                "Level2Button",
                "Level 2",
                font,
                new Vector2(0.5f, 0.27f),
                new Vector2(0.5f, 0.27f),
                Vector2.zero,
                new Vector2(180f, 62f),
                new Color(0.24f, 0.45f, 0.84f),
                Color.white);

            Button level3Button = CreateButton(
                menuPanel.transform,
                "Level3Button",
                "Level 3",
                font,
                new Vector2(0.75f, 0.27f),
                new Vector2(0.75f, 0.27f),
                Vector2.zero,
                new Vector2(180f, 62f),
                new Color(0.24f, 0.45f, 0.84f),
                Color.white);

            Button resetProgressButton = CreateButton(
                menuPanel.transform,
                "ResetProgressButton",
                "Reset Progress",
                font,
                new Vector2(0.5f, 0.12f),
                new Vector2(0.5f, 0.12f),
                Vector2.zero,
                new Vector2(300f, 58f),
                new Color(0.72f, 0.26f, 0.26f),
                Color.white);

            RuntimeMainMenuOverlay menuOverlay = canvasObject.AddComponent<RuntimeMainMenuOverlay>();
            menuOverlay.Bind(
                menuPanel,
                levelInfo,
                statusText,
                startButton,
                level1Button,
                level2Button,
                level3Button,
                resetProgressButton,
                playerController,
                manager,
                showOnStart: true);
        }

        private static void EnsureEventSystem(Transform parent)
        {
            if (Object.FindObjectOfType<EventSystem>() != null)
            {
                return;
            }

            GameObject eventSystemObject = new GameObject("EventSystem");
            eventSystemObject.transform.SetParent(parent);
            eventSystemObject.AddComponent<EventSystem>();
            eventSystemObject.AddComponent<StandaloneInputModule>();
        }

        private static Vector2 GetCheckpointPosition(int level)
        {
            switch (level)
            {
                case 2:
                    return new Vector2(38f, -1.2f);
                case 3:
                    return new Vector2(45f, -1.2f);
                default:
                    return new Vector2(33f, -1.9f);
            }
        }

        private static Vector2 GetGoalPosition(int level)
        {
            switch (level)
            {
                case 2:
                    return new Vector2(60f, -1.2f);
                case 3:
                    return new Vector2(61f, -0.8f);
                default:
                    return new Vector2(60f, -1.8f);
            }
        }

        private static GameObject CreatePlatform(Transform parent, string name, Vector2 position, Vector2 size, Color color)
        {
            return CreateSpriteBlock(
                name,
                parent,
                position,
                size,
                color,
                RuntimeSpriteLibrary.Square,
                1,
                addBoxCollider: true,
                colliderIsTrigger: false);
        }

        private static void CreateInvisibleWall(Transform parent, string name, Vector2 position, Vector2 size)
        {
            GameObject wall = new GameObject(name);
            wall.transform.SetParent(parent);
            wall.transform.position = position;

            BoxCollider2D collider = wall.AddComponent<BoxCollider2D>();
            collider.size = size;
            collider.isTrigger = false;
        }

        private static GameObject CreateSpriteBlock(
            string name,
            Transform parent,
            Vector2 position,
            Vector2 size,
            Color color,
            Sprite sprite,
            int sortingOrder,
            bool addBoxCollider,
            bool colliderIsTrigger = false)
        {
            GameObject block = new GameObject(name);
            block.transform.SetParent(parent);
            block.transform.position = new Vector3(position.x, position.y, 0f);
            block.transform.localScale = new Vector3(size.x, size.y, 1f);

            SpriteRenderer renderer = block.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.color = color;
            renderer.sortingOrder = sortingOrder;

            if (addBoxCollider)
            {
                BoxCollider2D collider = block.AddComponent<BoxCollider2D>();
                collider.isTrigger = colliderIsTrigger;
            }

            return block;
        }

        private static GameObject CreatePanel(Transform parent, string name, Vector2 size, Color color)
        {
            GameObject panel = new GameObject(name);
            panel.transform.SetParent(parent);

            RectTransform rect = panel.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = size;

            Image image = panel.AddComponent<Image>();
            image.color = color;

            panel.SetActive(false);
            return panel;
        }

        private static TMP_Text CreateTMPText(
            Transform parent,
            string name,
            string content,
            TMP_FontAsset font,
            float fontSize,
            TextAlignmentOptions alignment,
            Vector2 anchorMin,
            Vector2 anchorMax,
            Vector2 anchoredPosition,
            Vector2 size,
            Color color)
        {
            GameObject textObject = new GameObject(name);
            textObject.transform.SetParent(parent);

            RectTransform rect = textObject.AddComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = size;

            TextMeshProUGUI text = textObject.AddComponent<TextMeshProUGUI>();

            if (font != null)
            {
                text.font = font;
            }

            text.text = content;
            text.fontSize = fontSize;
            text.alignment = alignment;
            text.color = color;
            text.enableWordWrapping = false;

            return text;
        }

        private static Button CreateButton(
            Transform parent,
            string name,
            string caption,
            TMP_FontAsset font,
            Vector2 anchorMin,
            Vector2 anchorMax,
            Vector2 anchoredPosition,
            Vector2 size,
            Color buttonColor,
            Color textColor)
        {
            GameObject buttonObject = new GameObject(name);
            buttonObject.transform.SetParent(parent);

            RectTransform rect = buttonObject.AddComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = size;

            Image image = buttonObject.AddComponent<Image>();
            image.color = buttonColor;

            Button button = buttonObject.AddComponent<Button>();
            ColorBlock colors = button.colors;
            colors.normalColor = buttonColor;
            colors.highlightedColor = buttonColor * 1.08f;
            colors.pressedColor = buttonColor * 0.92f;
            colors.selectedColor = buttonColor;
            colors.disabledColor = buttonColor * 0.55f;
            button.colors = colors;

            TMP_Text label = CreateTMPText(
                buttonObject.transform,
                "Label",
                caption,
                font,
                30f,
                TextAlignmentOptions.Center,
                new Vector2(0f, 0f),
                new Vector2(1f, 1f),
                Vector2.zero,
                Vector2.zero,
                textColor);

            label.raycastTarget = false;

            return button;
        }

        private static TMP_FontAsset ResolveFont()
        {
            if (cachedFont != null)
            {
                return cachedFont;
            }

            if (TMP_Settings.defaultFontAsset != null)
            {
                cachedFont = TMP_Settings.defaultFontAsset;
                return cachedFont;
            }

            Font builtInFont = Resources.GetBuiltinResource<Font>("Arial.ttf");
            if (builtInFont != null)
            {
                cachedFont = TMP_FontAsset.CreateFontAsset(builtInFont);
            }

            return cachedFont;
        }
    }
}
