using UnityEngine;
using UnityEngine.UI;
using TMPro;
using GrassHunter.Backend;
using GrassHunter.Backend.DataModels;

namespace GrassHunter.UI.HUD
{
    /// <summary>
    /// Main game HUD - displays player stats, gold, level, etc.
    /// </summary>
    public class GameHUD : MonoBehaviour
    {
        [Header("Health Bar")]
        [SerializeField] private Slider healthBar;
        [SerializeField] private TextMeshProUGUI healthText;

        [Header("Player Info")]
        [SerializeField] private TextMeshProUGUI usernameText;
        [SerializeField] private TextMeshProUGUI levelText;
        [SerializeField] private TextMeshProUGUI goldText;

        [Header("Experience Bar")]
        [SerializeField] private Slider expBar;
        [SerializeField] private TextMeshProUGUI expText;

        [Header("Menu Button")]
        [SerializeField] private Button menuButton;

        [Header("Quick Stats")]
        [SerializeField] private TextMeshProUGUI attackText;
        [SerializeField] private TextMeshProUGUI defenseText;

        private Player currentPlayer;

        private void Start()
        {
            // Get player data from AuthService
            if (AuthService.Instance != null && AuthService.Instance.IsLoggedIn)
            {
                currentPlayer = AuthService.Instance.CurrentPlayer;
                UpdateHUD();
            }

            // Setup menu button
            menuButton?.onClick.AddListener(OnMenuClicked);
        }

        public void UpdateHUD()
        {
            if (currentPlayer == null) return;

            var stats = currentPlayer.Stats;
            if (stats == null) return;

            // Username
            if (usernameText != null)
                usernameText.text = currentPlayer.Username ?? "Player";

            // Level
            if (levelText != null)
                levelText.text = $"Lv. {stats.Level}";

            // Gold
            if (goldText != null)
                goldText.text = FormatGold(currentPlayer.Gold);

            // Health bar
            if (healthBar != null)
            {
                healthBar.maxValue = stats.MaxHealth;
                healthBar.value = stats.Health;
            }
            if (healthText != null)
                healthText.text = $"{stats.Health} / {stats.MaxHealth}";

            // Experience bar
            if (expBar != null)
            {
                expBar.maxValue = stats.ExperienceToNextLevel;
                expBar.value = stats.Experience;
            }
            if (expText != null)
                expText.text = $"{stats.Experience} / {stats.ExperienceToNextLevel} XP";

            // Quick stats
            if (attackText != null)
                attackText.text = $"ATK: {stats.Attack}";
            if (defenseText != null)
                defenseText.text = $"DEF: {stats.Defense}";
        }

        public void UpdateHealth(int current, int max)
        {
            if (healthBar != null)
            {
                healthBar.maxValue = max;
                healthBar.value = current;
            }
            if (healthText != null)
                healthText.text = $"{current} / {max}";
        }

        public void UpdateGold(long gold)
        {
            if (goldText != null)
                goldText.text = FormatGold(gold);
        }

        public void UpdateExperience(int current, int toNext)
        {
            if (expBar != null)
            {
                expBar.maxValue = toNext;
                expBar.value = current;
            }
            if (expText != null)
                expText.text = $"{current} / {toNext} XP";
        }

        private string FormatGold(long gold)
        {
            if (gold >= 1_000_000_000)
                return $"{gold / 1_000_000_000f:F1}B";
            if (gold >= 1_000_000)
                return $"{gold / 1_000_000f:F1}M";
            if (gold >= 1_000)
                return $"{gold / 1_000f:F1}K";
            return gold.ToString("N0");
        }

        private void OnMenuClicked()
        {
            Debug.Log("[GameHUD] Menu button clicked");
            // TODO: Open game menu
        }
    }
}
