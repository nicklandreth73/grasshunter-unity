using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Newtonsoft.Json;

namespace GrassHunter.Backend.DataModels
{
    /// <summary>
    /// Inventory item data model - supports 42 rarity tiers
    /// Matches backend Player.js inventory schema
    /// </summary>
    [Serializable]
    public class InventoryItem
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("slot")]
        public string Slot { get; set; }

        // Rarity tier KEY (e.g., "TIER_1_COMMON", "TIER_5_EPIC", "TIER_42_GENESIS")
        [JsonProperty("tier")]
        public string Tier { get; set; }

        [JsonProperty("rarity")]
        public string Rarity { get; set; }

        [JsonProperty("emoji")]
        public string Emoji { get; set; }

        // Stats stored as flexible object (backend uses Mixed type)
        [JsonProperty("stats")]
        public Dictionary<string, object> Stats { get; set; }

        [JsonProperty("level")]
        public int Level { get; set; } = 1;

        [JsonProperty("quantity")]
        public int Quantity { get; set; } = 1;

        [JsonProperty("value")]
        public long Value { get; set; } = 0;

        // Ability ID if this item grants an ability
        [JsonProperty("abilityId")]
        public string AbilityId { get; set; }

        // === MARKETPLACE FIELDS ===

        // Item origin: how this item entered the game
        [JsonProperty("origin")]
        public string Origin { get; set; }

        // Market lock: which economy this item belongs to
        [JsonProperty("marketLock")]
        public string MarketLock { get; set; }

        // Can this item be traded/sold
        [JsonProperty("transferable")]
        public bool Transferable { get; set; } = true;

        // Temporary trading restrictions
        [JsonProperty("soulboundUntil")]
        public DateTime? SoulboundUntil { get; set; }

        // Which markets can this item be sold in
        [JsonProperty("allowedMarkets")]
        public List<string> AllowedMarkets { get; set; }

        // Provenance: flexible tracking for item history
        [JsonProperty("provenance")]
        public Dictionary<string, object> Provenance { get; set; }

        // Simplified source field for quick queries
        [JsonProperty("source")]
        public string Source { get; set; }

        // Currently listed for sale
        [JsonProperty("listedForSale")]
        public bool ListedForSale { get; set; } = false;

        // Reference to active listing
        [JsonProperty("listingId")]
        public string ListingId { get; set; }

        // === ITEM VERIFICATION (Anti-cheat) ===
        [JsonProperty("_verified")]
        public ItemVerification Verified { get; set; }

        /// <summary>
        /// Extract tier number from tier key (e.g., "TIER_5_EPIC" -> 5)
        /// </summary>
        public int GetTierNumber()
        {
            if (string.IsNullOrEmpty(Tier)) return 1;
            var match = Regex.Match(Tier, @"TIER_(\d+)_");
            return match.Success && int.TryParse(match.Groups[1].Value, out int n) ? n : 1;
        }

        /// <summary>
        /// Get the stat multiplier based on tier (1.35^(tier-1))
        /// </summary>
        public float GetTierMultiplier()
        {
            return (float)Math.Pow(1.35, GetTierNumber() - 1);
        }

        /// <summary>
        /// Get a stat value from the stats dictionary
        /// </summary>
        public int GetStat(string statName)
        {
            if (Stats == null || !Stats.ContainsKey(statName)) return 0;
            var value = Stats[statName];
            if (value is int intVal) return intVal;
            if (value is long longVal) return (int)longVal;
            if (value is double doubleVal) return (int)doubleVal;
            return int.TryParse(value?.ToString(), out int parsed) ? parsed : 0;
        }
    }

    /// <summary>
    /// Item verification data for anti-cheat
    /// </summary>
    [Serializable]
    public class ItemVerification
    {
        [JsonProperty("sig")]
        public string Signature { get; set; }

        [JsonProperty("ts")]
        public long? Timestamp { get; set; }

        [JsonProperty("src")]
        public string Source { get; set; }
    }
}
