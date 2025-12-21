using UnityEngine;

namespace GrassHunter.Core
{
    /// <summary>
    /// Main game manager singleton - controls game state and initialization
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Game State")]
        public bool IsInitialized { get; private set; }
        public bool IsLoggedIn { get; private set; }

        [Header("References")]
        [SerializeField] private GameObject loadingScreen;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private async void Start()
        {
            await InitializeGame();
        }

        private async Cysharp.Threading.Tasks.UniTask InitializeGame()
        {
            Debug.Log("[GameManager] Initializing GrassHunter...");

            // TODO: Initialize services
            // - ApiClient
            // - AudioManager
            // - LocationService

            IsInitialized = true;
            Debug.Log("[GameManager] Initialization complete!");
        }

        public void SetLoggedIn(bool value)
        {
            IsLoggedIn = value;
            Debug.Log($"[GameManager] Login state: {value}");
        }
    }
}
