using System;
using UnityEngine;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using GrassHunter.Backend.DataModels;

namespace GrassHunter.Backend
{
    /// <summary>
    /// Authentication service - handles login, register, and session management
    /// Matches the backend /api/auth endpoints
    /// </summary>
    public class AuthService : MonoBehaviour
    {
        public static AuthService Instance { get; private set; }

        private const string TOKEN_KEY = "auth_token";
        private const string PLAYER_CACHE_KEY = "player_cache";

        // Events
        public event Action<Player> OnLoginSuccess;
        public event Action<string> OnLoginFailed;
        public event Action OnLogout;

        // State
        public bool IsLoggedIn { get; private set; }
        public Player CurrentPlayer { get; private set; }
        public string AuthToken { get; private set; }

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

        /// <summary>
        /// Try to restore session from saved token
        /// </summary>
        public async UniTask<bool> TryAutoLogin()
        {
            string savedToken = PlayerPrefs.GetString(TOKEN_KEY, null);

            if (string.IsNullOrEmpty(savedToken))
            {
                Debug.Log("[AuthService] No saved token found");
                return false;
            }

            Debug.Log("[AuthService] Found saved token, verifying session...");

            try
            {
                AuthToken = savedToken;
                ApiClient.Instance.SetAuthToken(savedToken);

                var response = await ApiClient.Instance.Get<VerifySessionResponse>("/auth/verify-session");

                if (response.valid)
                {
                    CurrentPlayer = response.player;
                    IsLoggedIn = true;
                    Debug.Log($"[AuthService] Auto-login successful: {CurrentPlayer.Username}");
                    OnLoginSuccess?.Invoke(CurrentPlayer);
                    return true;
                }
                else
                {
                    Debug.Log("[AuthService] Session expired");
                    ClearSession();
                    return false;
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"[AuthService] Auto-login failed: {e.Message}");
                ClearSession();
                return false;
            }
        }

        /// <summary>
        /// Register a new player
        /// </summary>
        public async UniTask<bool> Register(string email, string username, string password)
        {
            try
            {
                var request = new RegisterRequest
                {
                    email = email,
                    username = username,
                    password = password
                };

                var response = await ApiClient.Instance.Post<AuthResponse>("/auth/register", request);

                if (response.success)
                {
                    HandleSuccessfulAuth(response);
                    return true;
                }
                else
                {
                    OnLoginFailed?.Invoke(response.error ?? "Registration failed");
                    return false;
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"[AuthService] Registration error: {e.Message}");
                OnLoginFailed?.Invoke(GetUserFriendlyError(e));
                return false;
            }
        }

        /// <summary>
        /// Login with email and password
        /// </summary>
        public async UniTask<bool> Login(string email, string password)
        {
            try
            {
                var request = new LoginRequest
                {
                    email = email,
                    password = password
                };

                var response = await ApiClient.Instance.Post<AuthResponse>("/auth/login", request);

                if (response.success)
                {
                    HandleSuccessfulAuth(response);
                    return true;
                }
                else
                {
                    OnLoginFailed?.Invoke(response.error ?? "Login failed");
                    return false;
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"[AuthService] Login error: {e.Message}");
                // Show user-friendly error, log technical details
                OnLoginFailed?.Invoke(GetUserFriendlyError(e));
                return false;
            }
        }

        /// <summary>
        /// Convert technical exceptions to user-friendly messages
        /// </summary>
        private string GetUserFriendlyError(Exception e)
        {
            string msg = e.Message.ToLower();

            // Network errors
            if (msg.Contains("cannot resolve") || msg.Contains("network") || msg.Contains("connection"))
                return "Cannot connect to server. Check your internet connection.";

            // Server errors
            if (msg.Contains("500") || msg.Contains("internal server"))
                return "Server error. Please try again later.";

            // Auth errors from backend
            if (msg.Contains("invalid email") || msg.Contains("invalid password"))
                return "Invalid email or password";

            if (msg.Contains("not found"))
                return "Account not found";

            if (msg.Contains("already exists"))
                return "Account already exists with this email";

            // JSON/parsing errors (data model mismatch - log but show generic error)
            if (msg.Contains("could not convert") || msg.Contains("json") || msg.Contains("deserialize"))
            {
                Debug.LogWarning($"[AuthService] Data model mismatch - check Unity models match backend: {e.Message}");
                return "Login successful but data sync error. Please try again.";
            }

            // Generic fallback
            return "Login failed. Please try again.";
        }

        /// <summary>
        /// Login with Google OAuth token
        /// </summary>
        public async UniTask<bool> LoginWithGoogle(string idToken)
        {
            try
            {
                var request = new GoogleSignInRequest
                {
                    idToken = idToken
                };

                var response = await ApiClient.Instance.Post<AuthResponse>("/auth/google", request);

                if (response.success)
                {
                    HandleSuccessfulAuth(response);
                    return true;
                }
                else
                {
                    OnLoginFailed?.Invoke(response.error ?? "Google sign-in failed");
                    return false;
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"[AuthService] Google sign-in error: {e.Message}");
                OnLoginFailed?.Invoke(GetUserFriendlyError(e));
                return false;
            }
        }

        /// <summary>
        /// Logout and clear session (local only - backend invalidates on new login)
        /// </summary>
        public void Logout()
        {
            Debug.Log("[AuthService] Logging out...");
            ClearSession();
            OnLogout?.Invoke();
        }

        private void HandleSuccessfulAuth(AuthResponse response)
        {
            AuthToken = response.token;
            CurrentPlayer = response.player;
            IsLoggedIn = true;

            // Save token for auto-login
            PlayerPrefs.SetString(TOKEN_KEY, response.token);
            PlayerPrefs.Save();

            // Set token on API client
            ApiClient.Instance.SetAuthToken(response.token);

            // Cache player data
            CachePlayerData(response.player);

            Debug.Log($"[AuthService] Login successful: {CurrentPlayer.Username}");
            OnLoginSuccess?.Invoke(CurrentPlayer);
        }

        private void ClearSession()
        {
            AuthToken = null;
            CurrentPlayer = null;
            IsLoggedIn = false;

            PlayerPrefs.DeleteKey(TOKEN_KEY);
            PlayerPrefs.DeleteKey(PLAYER_CACHE_KEY);
            PlayerPrefs.Save();

            ApiClient.Instance.SetAuthToken(null);
        }

        private void CachePlayerData(Player player)
        {
            string json = JsonConvert.SerializeObject(player);
            PlayerPrefs.SetString(PLAYER_CACHE_KEY, json);
        }

        public Player GetCachedPlayer()
        {
            string json = PlayerPrefs.GetString(PLAYER_CACHE_KEY, null);
            if (string.IsNullOrEmpty(json)) return null;
            return JsonConvert.DeserializeObject<Player>(json);
        }
    }

    #region Request/Response Models

    [Serializable]
    public class RegisterRequest
    {
        public string email;
        public string username;
        public string password;
    }

    [Serializable]
    public class LoginRequest
    {
        public string email;
        public string password;
    }

    [Serializable]
    public class GoogleSignInRequest
    {
        public string idToken;
    }

    [Serializable]
    public class AuthResponse
    {
        public bool success;
        public string token;
        public Player player;
        public string error;
    }

    [Serializable]
    public class VerifySessionResponse
    {
        public bool valid;
        public Player player;
        public string error;
    }

    #endregion
}
