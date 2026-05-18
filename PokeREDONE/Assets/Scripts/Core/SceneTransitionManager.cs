using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using PokeREDONE.Overworld;

namespace PokeREDONE.Core
{
    /// <summary>
    /// Coordinates additive battle loading while the overworld remains loaded and frozen underneath.
    /// Visual transition methods are intentionally lightweight placeholders for production UI/VFX hookup.
    /// </summary>
    public sealed class SceneTransitionManager : MonoBehaviour
    {
        public static SceneTransitionManager Instance { get; private set; }

        [SerializeField] private string battleSceneName = "Battle_Additive";
        [SerializeField] private CanvasGroup fadeCanvasGroup;
        [SerializeField, Min(0.01f)] private float fadeDuration = 0.35f;

        private bool isTransitioning;

        public bool IsTransitioning => isTransitioning;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            if (fadeCanvasGroup == null)
            {
                fadeCanvasGroup = GetComponentInChildren<CanvasGroup>();
            }

            if (fadeCanvasGroup == null)
            {
                fadeCanvasGroup = CreateRuntimeFadeCanvas();
            }

            fadeCanvasGroup.alpha = 0f;
            fadeCanvasGroup.blocksRaycasts = false;
        }

        public async Task EnterBattleAsync(EncounterData encounterData)
        {
            if (isTransitioning || GameManager.Instance == null || GameManager.Instance.IsInEncounter)
            {
                return;
            }

            isTransitioning = true;
            GameManager.Instance.BeginEncounter(encounterData);
            SaveActivePlayerPosition();

            await PlayBattleIntroTransitionAsync();
            await LoadBattleSceneAsync();
            await FadeToClearAsync();

            isTransitioning = false;
        }

        public async Task ExitBattleAsync()
        {
            if (isTransitioning)
            {
                return;
            }

            isTransitioning = true;

            await FadeToBlackAsync();
            await UnloadBattleSceneAsync();

            if (GameManager.Instance != null)
            {
                GameManager.Instance.EndEncounter();
            }

            await FadeToClearAsync();
            isTransitioning = false;
        }

        public void EnterBattleFromButton()
        {
            _ = EnterBattleAsync(new EncounterData { IsTestEncounter = true, EncounterZoneId = "ManualTest" });
        }

        public void ExitBattleFromButton()
        {
            _ = ExitBattleAsync();
        }

        private CanvasGroup CreateRuntimeFadeCanvas()
        {
            GameObject canvasObject = new GameObject("Transition Fade Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(CanvasGroup));
            canvasObject.transform.SetParent(transform, false);

            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = short.MaxValue;

            GameObject imageObject = new GameObject("Fade Image", typeof(RectTransform), typeof(Image));
            imageObject.transform.SetParent(canvasObject.transform, false);

            RectTransform imageTransform = imageObject.GetComponent<RectTransform>();
            imageTransform.anchorMin = Vector2.zero;
            imageTransform.anchorMax = Vector2.one;
            imageTransform.offsetMin = Vector2.zero;
            imageTransform.offsetMax = Vector2.zero;

            Image image = imageObject.GetComponent<Image>();
            image.color = Color.black;
            image.raycastTarget = false;

            return canvasObject.GetComponent<CanvasGroup>();
        }

        private void SaveActivePlayerPosition()
        {
            OverworldPlayerController player = FindObjectOfType<OverworldPlayerController>();
            if (player == null || GameManager.Instance == null)
            {
                return;
            }

            GameManager.Instance.SavePlayerTransform(player.transform.position, player.transform.rotation);
            GameManager.Instance.PlayerState.MarkPositionSaved();
        }

        private async Task LoadBattleSceneAsync()
        {
            if (SceneManager.GetSceneByName(battleSceneName).isLoaded)
            {
                return;
            }

            AsyncOperation operation = SceneManager.LoadSceneAsync(battleSceneName, LoadSceneMode.Additive);
            await WaitForOperationAsync(operation);
        }

        private async Task UnloadBattleSceneAsync()
        {
            Scene battleScene = SceneManager.GetSceneByName(battleSceneName);
            if (!battleScene.isLoaded)
            {
                return;
            }

            AsyncOperation operation = SceneManager.UnloadSceneAsync(battleScene);
            await WaitForOperationAsync(operation);
        }

        private async Task PlayBattleIntroTransitionAsync()
        {
            // Placeholder for a radial/octopath-style wipe. The fade keeps the vertical slice testable now.
            await FadeToBlackAsync();
        }

        private async Task FadeToBlackAsync()
        {
            await FadeAsync(1f);
        }

        private async Task FadeToClearAsync()
        {
            await FadeAsync(0f);
        }

        private async Task FadeAsync(float targetAlpha)
        {
            if (fadeCanvasGroup == null)
            {
                await Task.Yield();
                return;
            }

            fadeCanvasGroup.blocksRaycasts = targetAlpha > 0f;
            float startAlpha = fadeCanvasGroup.alpha;
            float elapsed = 0f;

            while (elapsed < fadeDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                fadeCanvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, elapsed / fadeDuration);
                await Task.Yield();
            }

            fadeCanvasGroup.alpha = targetAlpha;
            fadeCanvasGroup.blocksRaycasts = targetAlpha > 0f;
        }

        private static async Task WaitForOperationAsync(AsyncOperation operation)
        {
            while (operation != null && !operation.isDone)
            {
                await Task.Yield();
            }
        }
    }
}
