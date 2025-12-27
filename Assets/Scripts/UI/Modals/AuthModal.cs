using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Cysharp.Threading.Tasks;
using GrassHunter.Backend;
using DG.Tweening;

namespace GrassHunter.UI.Modals
{
    /// <summary>
    /// Authentication modal - Simple Login UI
    /// </summary>
    public class AuthModal : MonoBehaviour
    {
        [Header("Container")]
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private GameObject modalPanel;

        [Header("Input Fields")]
        [SerializeField] private TMP_InputField emailInput;
        [SerializeField] private TMP_InputField passwordInput;

        [Header("Buttons")]
        [SerializeField] private Button loginButton;
        [SerializeField] private TextMeshProUGUI loginButtonText;

        [Header("Status")]
        [SerializeField] private TextMeshProUGUI errorText;
        [SerializeField] private GameObject loadingIndicator;

        private bool isLoading = false;

        private void Start()
        {
            SetupEventListeners();
            ClearError();

            // Add CanvasGroup if missing
            if (canvasGroup == null)
                canvasGroup = GetComponent<CanvasGroup>();
            if (canvasGroup == null)
                canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }

        private void SetupEventListeners()
        {
            loginButton?.onClick.AddListener(() => OnLoginClicked().Forget());

            // Subscribe to auth events
            if (AuthService.Instance != null)
            {
                AuthService.Instance.OnLoginSuccess += OnAuthSuccess;
                AuthService.Instance.OnLoginFailed += OnAuthFailed;
            }
        }

        private void OnDestroy()
        {
            if (AuthService.Instance != null)
            {
                AuthService.Instance.OnLoginSuccess -= OnAuthSuccess;
                AuthService.Instance.OnLoginFailed -= OnAuthFailed;
            }
        }

        public void Show()
        {
            gameObject.SetActive(true);

            if (canvasGroup != null)
            {
                canvasGroup.alpha = 0f;
                canvasGroup.DOFade(1f, 0.3f);
            }

            if (modalPanel != null)
            {
                modalPanel.transform.localScale = Vector3.one * 0.9f;
                modalPanel.transform.DOScale(1f, 0.3f).SetEase(Ease.OutBack);
            }
        }

        public void Hide()
        {
            if (canvasGroup != null)
            {
                canvasGroup.DOFade(0f, 0.2f).OnComplete(() =>
                {
                    gameObject.SetActive(false);
                });
            }
            else
            {
                gameObject.SetActive(false);
            }
        }

        private async UniTaskVoid OnLoginClicked()
        {
            if (isLoading) return;

            string email = emailInput?.text?.Trim();
            string password = passwordInput?.text;

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ShowError("Please enter email and password");
                return;
            }

            SetLoading(true, "Signing in...");
            ClearError();

            bool success = await AuthService.Instance.Login(email, password);

            SetLoading(false);

            // Auth events will handle success/failure
        }

        private void OnAuthSuccess(Backend.DataModels.Player player)
        {
            Debug.Log($"[AuthModal] Login successful: {player.Username}");
            ClearError();
            Hide();
        }

        private void OnAuthFailed(string error)
        {
            ShowError(error);
        }

        private void ShowError(string message)
        {
            if (errorText != null)
            {
                errorText.text = message;
                errorText.gameObject.SetActive(true);
            }
            Debug.LogWarning($"[AuthModal] Error: {message}");
        }

        private void ClearError()
        {
            if (errorText != null)
            {
                errorText.text = "";
                errorText.gameObject.SetActive(false);
            }
        }

        private void SetLoading(bool loading, string buttonText = "")
        {
            isLoading = loading;

            if (loadingIndicator != null)
                loadingIndicator.SetActive(loading);

            if (loginButton != null)
                loginButton.interactable = !loading;

            if (loginButtonText != null)
                loginButtonText.text = loading ? buttonText : "Sign In";
        }
    }
}
