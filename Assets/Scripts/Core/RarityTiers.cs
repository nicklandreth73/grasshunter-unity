using System;
using UnityEngine;

namespace GrassHunter.Core
{
    /// <summary>
    /// Rarity tier definitions - 42 tiers with infinite scaling
    /// Matches the web version's tierDefinitions.js
    /// </summary>
    public static class RarityTiers
    {
        public static readonly TierDefinition[] Tiers = new TierDefinition[]
        {
            // Tier 1-5: Achievable progression
            new TierDefinition(1, "Common", new Color(0.75f, 0.75f, 0.75f)),          // Silver
            new TierDefinition(2, "Uncommon", new Color(0.0f, 0.8f, 0.0f)),            // Green
            new TierDefinition(3, "Rare", new Color(0.0f, 0.5f, 1.0f)),                // Blue
            new TierDefinition(4, "Very Rare", new Color(0.0f, 0.3f, 0.8f)),           // Darker Blue
            new TierDefinition(5, "Epic", new Color(0.6f, 0.0f, 0.8f)),                // Purple

            // Tier 6-10: Difficult but possible
            new TierDefinition(6, "Legendary", new Color(1.0f, 0.5f, 0.0f)),           // Orange
            new TierDefinition(7, "Ancient", new Color(0.8f, 0.4f, 0.0f)),             // Dark Orange
            new TierDefinition(8, "Primordial", new Color(0.7f, 0.0f, 0.0f)),          // Dark Red
            new TierDefinition(9, "Ethereal", new Color(0.5f, 0.0f, 0.5f)),            // Deep Purple
            new TierDefinition(10, "Mythic", new Color(1.0f, 0.84f, 0.0f)),            // Gold

            // Tier 11-20: Extremely rare
            new TierDefinition(11, "Ascendant", new Color(0.9f, 0.75f, 0.0f)),
            new TierDefinition(12, "Transcendent", new Color(0.8f, 0.65f, 0.0f)),
            new TierDefinition(13, "Celestial", new Color(0.7f, 0.55f, 0.0f)),
            new TierDefinition(14, "Divine", new Color(0.6f, 0.45f, 0.0f)),
            new TierDefinition(15, "Immortal", new Color(0.5f, 0.35f, 0.0f)),
            new TierDefinition(16, "Eternal", new Color(0.4f, 0.25f, 0.0f)),
            new TierDefinition(17, "Infinite", new Color(0.3f, 0.15f, 0.0f)),
            new TierDefinition(18, "Absolute", new Color(0.2f, 0.1f, 0.0f)),
            new TierDefinition(19, "Omega", new Color(0.1f, 0.05f, 0.0f)),
            new TierDefinition(20, "Godly", new Color(0.0f, 0.0f, 0.0f)),              // Black

            // Tier 21-42: Beyond normal gameplay (exponentially scaling)
            new TierDefinition(21, "Void", new Color(0.1f, 0.0f, 0.1f)),
            new TierDefinition(22, "Cosmic", new Color(0.15f, 0.0f, 0.15f)),
            new TierDefinition(23, "Universal", new Color(0.2f, 0.0f, 0.2f)),
            new TierDefinition(24, "Multiversal", new Color(0.25f, 0.0f, 0.25f)),
            new TierDefinition(25, "Omniversal", new Color(0.3f, 0.0f, 0.3f)),
            new TierDefinition(26, "Primeval", new Color(0.35f, 0.0f, 0.35f)),
            new TierDefinition(27, "Apex", new Color(0.4f, 0.0f, 0.4f)),
            new TierDefinition(28, "Paramount", new Color(0.45f, 0.0f, 0.45f)),
            new TierDefinition(29, "Ultimate", new Color(0.5f, 0.0f, 0.5f)),
            new TierDefinition(30, "Supreme", new Color(0.55f, 0.0f, 0.55f)),
            new TierDefinition(31, "Zenith", new Color(0.6f, 0.0f, 0.6f)),
            new TierDefinition(32, "Pinnacle", new Color(0.65f, 0.0f, 0.65f)),
            new TierDefinition(33, "Apex Prime", new Color(0.7f, 0.0f, 0.7f)),
            new TierDefinition(34, "Origin", new Color(0.75f, 0.0f, 0.75f)),
            new TierDefinition(35, "Source", new Color(0.8f, 0.0f, 0.8f)),
            new TierDefinition(36, "Foundation", new Color(0.85f, 0.0f, 0.85f)),
            new TierDefinition(37, "Axiom", new Color(0.9f, 0.0f, 0.9f)),
            new TierDefinition(38, "Theorem", new Color(0.92f, 0.0f, 0.92f)),
            new TierDefinition(39, "Postulate", new Color(0.94f, 0.0f, 0.94f)),
            new TierDefinition(40, "Absolute Prime", new Color(0.96f, 0.0f, 0.96f)),
            new TierDefinition(41, "Alpha", new Color(0.98f, 0.0f, 0.98f)),
            new TierDefinition(42, "Genesis", new Color(1.0f, 0.0f, 1.0f)),            // Magenta/Pink
        };

        /// <summary>
        /// Get tier definition by tier number (1-42)
        /// </summary>
        public static TierDefinition GetTier(int tierNumber)
        {
            int index = Mathf.Clamp(tierNumber - 1, 0, Tiers.Length - 1);
            return Tiers[index];
        }

        /// <summary>
        /// Calculate stat multiplier for a tier: 1.35^(tier-1)
        /// </summary>
        public static float GetMultiplier(int tierNumber)
        {
            return (float)Math.Pow(1.35, tierNumber - 1);
        }
    }

    [Serializable]
    public struct TierDefinition
    {
        public int Tier;
        public string Name;
        public Color Color;

        public TierDefinition(int tier, string name, Color color)
        {
            Tier = tier;
            Name = name;
            Color = color;
        }

        public float Multiplier => RarityTiers.GetMultiplier(Tier);
    }
}
