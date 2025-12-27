using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

namespace GrassHunter.UI.Screens
{
    /// <summary>
    /// Loading screen shown during game initialization
    /// </summary>
    public class LoadingScreen : MonoBehaviour
    {
        [Header("UI Elements")]
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private Image spinnerImage;
        [SerializeField] private TextMeshProUGUI loadingText;
        [SerializeField] private TextMeshProUGUI statusText;
        [SerializeField] private Slider progressBar;

        [Header("Settings")]
        [SerializeField] private float spinSpeed = 180f;
        [SerializeField] private float fadeSpeed = 0.5f;

        private bool isSpinning = false;

        private void Start()
        {
            if (canvasGroup == null)
                canvasGroup = GetComponent<CanvasGroup>();

            StartSpinner();
        }

        private void Update()
        {
            if (isSpinning && spinnerImage != null)
            {
                spinnerImage.transform.Rotate(0, 0, -spinSpeed * Time.deltaTime);
            }
        }

        public void Show()
        {
            gameObject.SetActive(true);
            canvasGroup.alpha = 1f;
            StartSpinner();
        }

        public void Hide(float delay = 0f)
        {
            StopSpinner();
            canvasGroup.DOFade(0f, fadeSpeed).SetDelay(delay).OnComplete(() =>
            {
                gameObject.SetActive(false);
            });
        }

        public void SetStatus(string status)
        {
            if (statusText != null)
                statusText.text = status;
        }

        public void SetProgress(float progress)
        {
            if (progressBar != null)
            {
                progressBar.gameObject.SetActive(true);
                progressBar.value = Mathf.Clamp01(progress);
            }
        }

        public void HideProgress()
        {
            if (progressBar != null)
                progressBar.gameObject.SetActive(false);
        }

        private void StartSpinner()
        {
            isSpinning = true;
        }

        private void StopSpinner()
        {
            isSpinning = false;
        }
    }
}
