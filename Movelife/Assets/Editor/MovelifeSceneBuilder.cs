using System.IO;
using Movelife.Core;
using Movelife.Gameplay;
using Movelife.Motion;
using Movelife.Player;
using Movelife.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Movelife.EditorTools
{
    public static class MovelifeSceneBuilder
    {
        private const string ScenePath = "Assets/Scenes/Movelife.unity";
        private const string MaterialFolder = "Assets/Art/Materials";
        private const string PrefabFolder = "Assets/Prefabs";

        [MenuItem("Movelife/Criar cena jogavel")]
        public static void CreatePlayableScene()
        {
            EnsureFolders();
            EnsureTag("Obstacle");
            EnsureTag("Collectible");

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.skybox = null;
            RenderSettings.ambientLight = new Color(0.7f, 0.78f, 0.86f);

            Material groundMaterial = CreateMaterial("Ground_Mat", new Color(0.22f, 0.42f, 0.34f));
            Material laneMaterial = CreateMaterial("Lane_Mat", new Color(0.8f, 0.82f, 0.76f));
            Material avatarMaterial = CreateMaterial("Avatar_Mat", new Color(0.12f, 0.48f, 0.82f));
            Material obstacleMaterial = CreateMaterial("Obstacle_Mat", new Color(0.86f, 0.2f, 0.18f));
            Material collectibleMaterial = CreateMaterial("Collectible_Mat", new Color(1f, 0.78f, 0.18f));

            GameObject gameManagerObject = new GameObject("GameManager");
            GameManager gameManager = gameManagerObject.AddComponent<GameManager>();

            GameObject avatar = CreateAvatar(avatarMaterial);
            WebcamMotionDetector motionDetector = CreateCameraAndUi(gameManager, avatar.transform);

            AvatarMovementController movement = avatar.GetComponent<AvatarMovementController>();
            SetSerializedReference(movement, "motionDetector", motionDetector);

            CreateTrack(groundMaterial, laneMaterial, avatar.transform);
            CreateLighting();
            CreateGameplaySpawner(avatar.transform, obstacleMaterial, collectibleMaterial);
            CreateFollowCamera(avatar.transform);

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            EditorUtility.DisplayDialog("Movelife", "Cena criada em Assets/Scenes/Movelife.unity", "OK");
        }

        private static void EnsureFolders()
        {
            Directory.CreateDirectory("Assets/Scenes");
            Directory.CreateDirectory(MaterialFolder);
            Directory.CreateDirectory(PrefabFolder);
        }

        private static void EnsureTag(string tagName)
        {
            SerializedObject tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            SerializedProperty tags = tagManager.FindProperty("tags");

            for (int i = 0; i < tags.arraySize; i++)
            {
                if (tags.GetArrayElementAtIndex(i).stringValue == tagName)
                {
                    return;
                }
            }

            tags.InsertArrayElementAtIndex(tags.arraySize);
            tags.GetArrayElementAtIndex(tags.arraySize - 1).stringValue = tagName;
            tagManager.ApplyModifiedProperties();
        }

        private static Material CreateMaterial(string name, Color color)
        {
            string path = $"{MaterialFolder}/{name}.mat";
            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
                AssetDatabase.CreateAsset(material, path);
            }

            material.color = color;
            EditorUtility.SetDirty(material);
            return material;
        }

        private static GameObject CreateAvatar(Material material)
        {
            GameObject avatar = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            avatar.name = "Avatar";
            avatar.transform.position = new Vector3(0f, 1f, 0f);
            avatar.GetComponent<Renderer>().sharedMaterial = material;

            Rigidbody body = avatar.AddComponent<Rigidbody>();
            body.mass = 1f;
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode.Continuous;

            avatar.AddComponent<AvatarMovementController>();
            avatar.AddComponent<AvatarCollisionHandler>();

            GameObject groundCheck = new GameObject("GroundCheck");
            groundCheck.transform.SetParent(avatar.transform);
            groundCheck.transform.localPosition = new Vector3(0f, -0.95f, 0f);
            SetSerializedReference(avatar.GetComponent<AvatarMovementController>(), "groundCheck", groundCheck.transform);

            return avatar;
        }

        private static void CreateTrack(Material groundMaterial, Material laneMaterial, Transform player)
        {
            GameObject trackRoot = new GameObject("Track");
            TrackRecycler recycler = trackRoot.AddComponent<TrackRecycler>();
            SetSerializedReference(recycler, "player", player);

            for (int i = 0; i < 4; i++)
            {
                GameObject segment = GameObject.CreatePrimitive(PrimitiveType.Cube);
                segment.name = $"TrackSegment_{i + 1}";
                segment.transform.SetParent(trackRoot.transform);
                segment.transform.position = new Vector3(0f, -0.08f, i * 24f + 8f);
                segment.transform.localScale = new Vector3(8f, 0.12f, 24f);
                segment.GetComponent<Renderer>().sharedMaterial = groundMaterial;
            }

            for (int lane = -1; lane <= 1; lane++)
            {
                GameObject laneMarker = GameObject.CreatePrimitive(PrimitiveType.Cube);
                laneMarker.name = $"Faixa_{lane + 2}";
                laneMarker.transform.position = new Vector3(lane * 2.3f, 0.01f, 32f);
                laneMarker.transform.localScale = new Vector3(0.08f, 0.04f, 96f);
                laneMarker.GetComponent<Renderer>().sharedMaterial = laneMaterial;
            }
        }

        private static void CreateLighting()
        {
            GameObject lightObject = new GameObject("Directional Light");
            Light light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.2f;
            lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
        }

        private static void CreateFollowCamera(Transform avatar)
        {
            GameObject cameraObject = new GameObject("Main Camera");
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.tag = "MainCamera";
            camera.fieldOfView = 62f;
            cameraObject.transform.position = new Vector3(0f, 5f, -8f);
            FollowCamera followCamera = cameraObject.AddComponent<FollowCamera>();
            SetSerializedReference(followCamera, "target", avatar);
        }

        private static void CreateGameplaySpawner(Transform avatar, Material obstacleMaterial, Material collectibleMaterial)
        {
            GameObject obstaclePrefab = CreateObstaclePrefab(obstacleMaterial);
            GameObject collectiblePrefab = CreateCollectiblePrefab(collectibleMaterial);

            GameObject spawnerObject = new GameObject("ObstacleSpawner");
            ObstacleSpawner spawner = spawnerObject.AddComponent<ObstacleSpawner>();
            SetSerializedReference(spawner, "player", avatar);
            SetSerializedReference(spawner, "obstaclePrefab", obstaclePrefab);
            SetSerializedReference(spawner, "collectiblePrefab", collectiblePrefab);
        }

        private static GameObject CreateObstaclePrefab(Material material)
        {
            GameObject obstacle = GameObject.CreatePrimitive(PrimitiveType.Cube);
            obstacle.name = "Obstacle";
            obstacle.tag = "Obstacle";
            obstacle.transform.localScale = new Vector3(0.85f, 0.85f, 0.85f);
            obstacle.GetComponent<Collider>().isTrigger = true;
            obstacle.GetComponent<Renderer>().sharedMaterial = material;
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(obstacle, $"{PrefabFolder}/Obstacle.prefab");
            Object.DestroyImmediate(obstacle);
            return prefab;
        }

        private static GameObject CreateCollectiblePrefab(Material material)
        {
            GameObject collectible = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            collectible.name = "Collectible";
            collectible.tag = "Collectible";
            collectible.transform.localScale = new Vector3(0.95f, 0.95f, 0.95f);
            collectible.GetComponent<Collider>().isTrigger = true;
            collectible.GetComponent<Renderer>().sharedMaterial = material;
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(collectible, $"{PrefabFolder}/Collectible.prefab");
            Object.DestroyImmediate(collectible);
            return prefab;
        }

        private static WebcamMotionDetector CreateCameraAndUi(GameManager gameManager, Transform avatar)
        {
            GameObject canvasObject = new GameObject("Canvas");
            Canvas canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObject.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            canvasObject.AddComponent<GraphicRaycaster>();

            Font font = Resources.GetBuiltinResource<Font>("Arial.ttf");

            Text scoreText = CreateText(canvasObject.transform, "ScoreText", "Pontos: 0", new Vector2(24f, -24f), TextAnchor.UpperLeft, font, 32);
            Text livesText = CreateText(canvasObject.transform, "LivesText", "Vidas: 3", new Vector2(24f, -70f), TextAnchor.UpperLeft, font, 32);
            Text statusText = CreateText(canvasObject.transform, "StatusText", "Vamos jogar!", new Vector2(0f, -24f), TextAnchor.UpperCenter, font, 40);
            Text instructionsText = CreateText(canvasObject.transform, "InstructionsText", "Bracos para cima: pular.", new Vector2(0f, 34f), TextAnchor.LowerCenter, font, 30);

            RawImage preview = CreatePreview(canvasObject.transform);
            GameObject resultPanel = CreateResultPanel(canvasObject.transform, font, out Text resultTitleText, out Text resultMessageText, out Button restartButton);

            GameObject motionObject = new GameObject("WebcamMotionDetector");
            WebcamMotionDetector motionDetector = motionObject.AddComponent<WebcamMotionDetector>();
            SetSerializedReference(motionDetector, "cameraPreview", preview);

            GameObject uiControllerObject = new GameObject("GameUIController");
            GameUIController uiController = uiControllerObject.AddComponent<GameUIController>();
            SetSerializedReference(uiController, "scoreText", scoreText);
            SetSerializedReference(uiController, "livesText", livesText);
            SetSerializedReference(uiController, "statusText", statusText);
            SetSerializedReference(uiController, "instructionText", instructionsText);
            SetSerializedReference(uiController, "resultPanel", resultPanel);
            SetSerializedReference(uiController, "resultTitleText", resultTitleText);
            SetSerializedReference(uiController, "resultMessageText", resultMessageText);
            SetSerializedReference(uiController, "restartButton", restartButton);
            SetSerializedReference(uiController, "motionDetector", motionDetector);

            return motionDetector;
        }

        private static Text CreateText(Transform parent, string name, string content, Vector2 anchoredPosition, TextAnchor alignment, Font font, int size)
        {
            GameObject textObject = new GameObject(name);
            textObject.transform.SetParent(parent, false);
            Text text = textObject.AddComponent<Text>();
            text.text = content;
            text.font = font;
            text.fontSize = size;
            text.alignment = alignment;
            text.color = Color.white;

            RectTransform rect = text.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = new Vector2(-40f, 48f);
            return text;
        }

        private static RawImage CreatePreview(Transform parent)
        {
            GameObject previewObject = new GameObject("WebcamPreview");
            previewObject.transform.SetParent(parent, false);
            RawImage preview = previewObject.AddComponent<RawImage>();
            preview.color = new Color(1f, 1f, 1f, 0.7f);
            RectTransform rect = preview.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(1f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(1f, 1f);
            rect.anchoredPosition = new Vector2(-20f, -20f);
            rect.sizeDelta = new Vector2(144f, 108f);
            return preview;
        }

        private static GameObject CreateResultPanel(Transform parent, Font font, out Text titleText, out Text messageText, out Button restartButton)
        {
            GameObject panelObject = new GameObject("ResultPanel");
            panelObject.transform.SetParent(parent, false);
            Image panelImage = panelObject.AddComponent<Image>();
            panelImage.color = new Color(0.05f, 0.08f, 0.1f, 0.86f);

            RectTransform panelRect = panelObject.GetComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0.5f, 0.5f);
            panelRect.anchorMax = new Vector2(0.5f, 0.5f);
            panelRect.pivot = new Vector2(0.5f, 0.5f);
            panelRect.anchoredPosition = Vector2.zero;
            panelRect.sizeDelta = new Vector2(540f, 330f);

            titleText = CreateText(panelObject.transform, "ResultTitleText", "Vitoria!", new Vector2(0f, -42f), TextAnchor.UpperCenter, font, 48);
            RectTransform titleRect = titleText.GetComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0f, 1f);
            titleRect.anchorMax = new Vector2(1f, 1f);
            titleRect.sizeDelta = new Vector2(-40f, 56f);

            messageText = CreateText(panelObject.transform, "ResultMessageText", "Voc\u00ea conseguiu!", new Vector2(0f, -125f), TextAnchor.UpperCenter, font, 32);
            RectTransform messageRect = messageText.GetComponent<RectTransform>();
            messageRect.anchorMin = new Vector2(0f, 1f);
            messageRect.anchorMax = new Vector2(1f, 1f);
            messageRect.sizeDelta = new Vector2(-40f, 80f);

            restartButton = CreateRestartButton(panelObject.transform, font);
            RectTransform buttonRect = restartButton.GetComponent<RectTransform>();
            buttonRect.anchoredPosition = new Vector2(0f, -105f);
            panelObject.SetActive(false);
            return panelObject;
        }

        private static Button CreateRestartButton(Transform parent, Font font)
        {
            GameObject buttonObject = new GameObject("RestartButton");
            buttonObject.transform.SetParent(parent, false);
            Image image = buttonObject.AddComponent<Image>();
            image.color = new Color(0.08f, 0.35f, 0.78f, 0.9f);
            Button button = buttonObject.AddComponent<Button>();
            RectTransform rect = buttonObject.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = new Vector2(0f, -90f);
            rect.sizeDelta = new Vector2(320f, 84f);

            Text label = CreateText(buttonObject.transform, "Label", "Jogar", Vector2.zero, TextAnchor.MiddleCenter, font, 34);
            RectTransform labelRect = label.GetComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = Vector2.zero;
            labelRect.offsetMax = Vector2.zero;
            labelRect.anchoredPosition = Vector2.zero;
            return button;
        }

        private static void SetSerializedReference(Object target, string propertyName, Object value)
        {
            SerializedObject serializedObject = new SerializedObject(target);
            SerializedProperty property = serializedObject.FindProperty(propertyName);
            property.objectReferenceValue = value;
            serializedObject.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(target);
        }
    }
}
