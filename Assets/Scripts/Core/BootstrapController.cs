using UnityEngine;
using UnityEngine.SceneManagement;
using Cysharp.Threading.Tasks;
using GrassHunter.Backend;
using GrassHunter.UI.Screens;
using GrassHunter.UI.Modals;

namespace GrassHunter.Core
{
    /// <summary>
    /// Bootstrap controller - handles game initialization and auth flow
    /// Attach this to a GameObject in your loading/auth scene
    /// </summary>
    public class BootstrapController : MonoBehaviour
    {
        [Header("Scene References")]
        [SerializeField] private LoadingScreen loadingScreen;
        [SerializeField] private AuthModal authModal;
        [SerializeField] private GameObject authBackground;

        [Header("Scene Names")]
        [SerializeField] private string mainGameScene = "MainGame";

        [Header("Backend Configuration")]
        [SerializeField] private string apiBaseUrl = "http://localhost:3001/api";
        [SerializeField] private string wsUrl = "ws://localhost:3001/ws";
        [SerializeField] private bool enableWebSocket = false; // Disabled - backend doesn't have WS yet

        [Header("Debug")]
        [SerializeField] private bool skipAuth = false;
        [SerializeField] private bool skipMainGameLoad = true; // Stay in auth scene - MainGame not built yet

        private async void Start()
        {
            await Initialize();
        }

        private async UniTask Initialize()
        {
            Debug.Log("[Bootstrap] Starting GrassHunter...");

            // Show loading screen
            loadingScreen?.Show();
            loadingScreen?.SetStatus("Initializing...");

            // Configure API client
            if (ApiClient.Instance != null)
            {
                ApiClient.Instance.SetBaseUrl(apiBaseUrl);
            }

            // Configure WebSocket
            if (WebSocketManager.Instance != null)
            {
                WebSocketManager.Instance.SetUrl(wsUrl);
            }

            // Small delay for visual feedback
            await UniTask.Delay(500);

            if (skipAuth)
            {
                Debug.Log("[Bootstrap] Skipping auth (debug mode)");
                await LoadMainGame();
                return;
            }

            // Try auto-login with saved token
            loadingScreen?.SetStatus("Checking session...");

            bool autoLoggedIn = false;

            if (AuthService.Instance != null)
            {
                autoLoggedIn = await AuthService.Instance.TryAutoLogin();
            }

            if (autoLoggedIn)
            {
                Debug.Log("[Bootstrap] Auto-login successful");
                loadingScreen?.SetStatus("Welcome back!");
                await UniTask.Delay(500);
                await LoadMainGame();
            }
            else
            {
                Debug.Log("[Bootstrap] No valid session, showing auth modal");
                ShowAuthScreen();
            }
        }

        private void ShowAuthScreen()
        {
            loadingScreen?.Hide(0.3f);

            // Show auth background and modal
            if (authBackground != null)
                authBackground.SetActive(true);

            if (authModal != null)
            {
                authModal.Show();
            }

            // Subscribe to successful login
            if (AuthService.Instance != null)
            {
                AuthService.Instance.OnLoginSuccess += OnLoginSuccess;
            }
        }

        private void OnLoginSuccess(Backend.DataModels.Player player)
        {
            Debug.Log($"[Bootstrap] Login successful: {player.Username}");

            // Unsubscribe
            if (AuthService.Instance != null)
            {
                AuthService.Instance.OnLoginSuccess -= OnLoginSuccess;
            }

            // Load main game
            LoadMainGame().Forget();
        }

        private async UniTask LoadMainGame()
        {
            loadingScreen?.Show();
            loadingScreen?.SetStatus("Loading game...");

            // Connect to WebSocket for real-time updates (only if enabled)
            if (enableWebSocket && WebSocketManager.Instance != null)
            {
                try
                {
                    await WebSocketManager.Instance.Connect();
                }
                catch (System.Exception e)
                {
                    Debug.LogWarning($"[Bootstrap] WebSocket connection failed: {e.Message}");
                }
            }

            await UniTask.Delay(500);

            // Skip loading MainGame scene if not built yet
            if (skipMainGameLoad)
            {
                var player = AuthService.Instance?.CurrentPlayer;
                if (player != null)
                {
                    Debug.Log($"[Bootstrap] === LOGIN SUCCESSFUL ===");
                    Debug.Log($"[Bootstrap] Player: {player.Username}");
                    Debug.Log($"[Bootstrap] Level: {player.Stats?.Level ?? 1}, Gold: {player.Gold}");
                    Debug.Log($"[Bootstrap] Inventory: {player.Inventory?.Count ?? 0} items");
                    Debug.Log($"[Bootstrap] Equipment slots filled: checking...");

                    loadingScreen?.SetStatus($"Welcome, {player.Username}!");
                    await UniTask.Delay(1500);
                    loadingScreen?.SetStatus("Login successful! (MainGame scene coming soon)");
                }
                else
                {
                    loadingScreen?.SetStatus("Ready! (MainGame scene coming soon)");
                }
                return;
            }

            // Load the main game scene
            Debug.Log($"[Bootstrap] Loading scene: {mainGameScene}");

            AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(mainGameScene);

            if (asyncLoad != null)
            {
                while (!asyncLoad.isDone)
                {
                    float progress = Mathf.Clamp01(asyncLoad.progress / 0.9f);
                    loadingScreen?.SetProgress(progress);
                    loadingScreen?.SetStatus($"Loading game... {(int)(progress * 100)}%");
                    await UniTask.Yield();
                }
            }
        }

        private void OnDestroy()
        {
            if (AuthService.Instance != null)
            {
                AuthService.Instance.OnLoginSuccess -= OnLoginSuccess;
            }
        }
    }
}
