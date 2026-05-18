using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using PokeREDONE.Core;
using PokeREDONE.Overworld;
using PokeREDONE.Presentation;

namespace PokeREDONE.Editor
{
    public static class StarterSceneBootstrap
    {
        [MenuItem("Tools/PokeREDONE/Create Starter Scene Objects")]
        public static void CreateStarterSceneObjects()
        {
            GameObject gameManager = GetOrCreateGameObject("GameManager");
            AddIfMissing<GameManager>(gameManager);

            GameObject transitionManager = GetOrCreateGameObject("SceneTransitionManager");
            SceneTransitionManager sceneTransitionManager = AddIfMissing<SceneTransitionManager>(transitionManager);
            CanvasGroup fadeCanvasGroup = CreateFadeCanvas(transitionManager.transform);
            SerializedObject transitionSerializedObject = new SerializedObject(sceneTransitionManager);
            transitionSerializedObject.FindProperty("fadeCanvasGroup").objectReferenceValue = fadeCanvasGroup;
            transitionSerializedObject.ApplyModifiedPropertiesWithoutUndo();

            GameObject player = GetOrCreateGameObject("Player");
            CharacterController characterController = AddIfMissing<CharacterController>(player);
            characterController.radius = 0.35f;
            characterController.height = 1.7f;
            AddIfMissing<OverworldPlayerController>(player);

            GameObject playerSprite = GetOrCreateChild(player.transform, "Sprite");
            AddIfMissing<SpriteRenderer>(playerSprite);
            AddIfMissing<BillboardSpriteController>(playerSprite);

            GameObject mainCamera = GetOrCreateGameObject("Main Camera");
            Camera camera = AddIfMissing<Camera>(mainCamera);
            mainCamera.tag = "MainCamera";
            mainCamera.transform.position = new Vector3(0f, 8f, -7f);
            mainCamera.transform.rotation = Quaternion.Euler(55f, 0f, 0f);
            camera.orthographic = true;
            camera.orthographicSize = 5.5f;

            GameObject encounterZone = GetOrCreateGameObject("EncounterZone Placeholder");
            BoxCollider boxCollider = AddIfMissing<BoxCollider>(encounterZone);
            boxCollider.isTrigger = true;
            boxCollider.size = new Vector3(6f, 2f, 6f);
            AddIfMissing<EncounterZone>(encounterZone);

            Selection.activeGameObject = player;
            EditorUtility.SetDirty(gameManager);
            EditorUtility.SetDirty(transitionManager);
            EditorUtility.SetDirty(player);
            EditorUtility.SetDirty(mainCamera);
            EditorUtility.SetDirty(encounterZone);
        }

        private static CanvasGroup CreateFadeCanvas(Transform parent)
        {
            GameObject canvasObject = GetOrCreateChild(parent, "Transition Fade Canvas");
            Canvas canvas = AddIfMissing<Canvas>(canvasObject);
            AddIfMissing<CanvasScaler>(canvasObject);
            AddIfMissing<GraphicRaycaster>(canvasObject);
            CanvasGroup canvasGroup = AddIfMissing<CanvasGroup>(canvasObject);

            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = short.MaxValue;
            canvasGroup.alpha = 0f;
            canvasGroup.blocksRaycasts = false;

            GameObject imageObject = GetOrCreateRectChild(canvasObject.transform, "Fade Image");
            RectTransform imageTransform = imageObject.GetComponent<RectTransform>();
            Image image = AddIfMissing<Image>(imageObject);
            image.color = Color.black;
            image.raycastTarget = false;
            imageTransform.anchorMin = Vector2.zero;
            imageTransform.anchorMax = Vector2.one;
            imageTransform.offsetMin = Vector2.zero;
            imageTransform.offsetMax = Vector2.zero;

            return canvasGroup;
        }

        private static GameObject GetOrCreateGameObject(string name)
        {
            GameObject existing = GameObject.Find(name);
            if (existing != null)
            {
                return existing;
            }

            GameObject created = new GameObject(name);
            Undo.RegisterCreatedObjectUndo(created, $"Create {name}");
            return created;
        }

        private static GameObject GetOrCreateChild(Transform parent, string name)
        {
            Transform existing = parent.Find(name);
            if (existing != null)
            {
                return existing.gameObject;
            }

            GameObject child = new GameObject(name);
            Undo.RegisterCreatedObjectUndo(child, $"Create {name}");
            child.transform.SetParent(parent, false);
            return child;
        }

        private static GameObject GetOrCreateRectChild(Transform parent, string name)
        {
            Transform existing = parent.Find(name);
            if (existing != null)
            {
                return existing.gameObject;
            }

            GameObject child = new GameObject(name, typeof(RectTransform));
            Undo.RegisterCreatedObjectUndo(child, $"Create {name}");
            child.transform.SetParent(parent, false);
            return child;
        }

        private static T AddIfMissing<T>(GameObject target) where T : Component
        {
            T component = target.GetComponent<T>();
            if (component != null)
            {
                return component;
            }

            component = Undo.AddComponent<T>(target);
            return component;
        }
    }
}
