using System;
using Newtonsoft.Json;

namespace GrassHunter.Backend.DataModels
{
    /// <summary>
    /// Inventory item data model - supports 42 rarity tiers
    /// </summary>
    [Serializable]
    public class InventoryItem
    {
        [JsonProperty("_id")]
        public string Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("slot")]
        public string Slot { get; set; }

        // Rarity tier (1-42)
        [JsonProperty("tier")]
        public int Tier { get; set; } = 1;

        [JsonProperty("rarity")]
        public string Rarity { get; set; } = "Common";

        // Item level
        [JsonProperty("level")]
        public int Level { get; set; } = 1;

        // Stats
        [JsonProperty("attack")]
        public int Attack { get; set; } = 0;

        [JsonProperty("defense")]
        public int Defense { get; set; } = 0;

        [JsonProperty("health")]
        public int Health { get; set; } = 0;

        [JsonProperty("speed")]
        public int Speed { get; set; } = 0;

        [JsonProperty("magic")]
        public int Magic { get; set; } = 0;

        [JsonProperty("intelligence")]
        public int Intelligence { get; set; } = 0;

        [JsonProperty("special")]
        public int Special { get; set; } = 0;

        [JsonProperty("lifesteal")]
        public int Lifesteal { get; set; } = 0;

        [JsonProperty("bravery")]
        public int Bravery { get; set; } = 0;

        // Economy
        [JsonProperty("value")]
        public long Value { get; set; } = 0;

        [JsonProperty("marketLock")]
        public string MarketLock { get; set; } // "gold" or "usd"

        // Source tracking
        [JsonProperty("source")]
        public string Source { get; set; }

        [JsonProperty("droppedBy")]
        public string DroppedBy { get; set; }

        // Timestamps
        [JsonProperty("createdAt")]
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Get the stat multiplier based on tier (1.35^(tier-1))
        /// </summary>
        public float GetTierMultiplier()
        {
            return (float)Math.Pow(1.35, Tier - 1);
        }
    }
}
