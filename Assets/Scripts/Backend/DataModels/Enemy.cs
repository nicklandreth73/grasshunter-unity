using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace GrassHunter.Backend.DataModels
{
    /// <summary>
    /// Enemy data model for combat encounters
    /// </summary>
    [Serializable]
    public class Enemy
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("variant")]
        public string Variant { get; set; } // normal, elite, champion, legendary, overlord

        // Base Stats (scaled by level and variant)
        [JsonProperty("level")]
        public int Level { get; set; } = 1;

        [JsonProperty("health")]
        public int Health { get; set; }

        [JsonProperty("maxHealth")]
        public int MaxHealth { get; set; }

        [JsonProperty("attack")]
        public int Attack { get; set; }

        [JsonProperty("defense")]
        public int Defense { get; set; }

        [JsonProperty("speed")]
        public int Speed { get; set; }

        [JsonProperty("magic")]
        public int Magic { get; set; }

        // Rewards
        [JsonProperty("goldReward")]
        public long GoldReward { get; set; }

        [JsonProperty("expReward")]
        public int ExpReward { get; set; }

        [JsonProperty("possibleDrops")]
        public List<string> PossibleDrops { get; set; } = new List<string>();

        // Location data
        [JsonProperty("latitude")]
        public double Latitude { get; set; }

        [JsonProperty("longitude")]
        public double Longitude { get; set; }

        [JsonProperty("distance")]
        public float Distance { get; set; }

        [JsonProperty("region")]
        public string Region { get; set; }

        [JsonProperty("biome")]
        public string Biome { get; set; }

        // Status effects
        [JsonProperty("statusEffects")]
        public List<StatusEffect> StatusEffects { get; set; } = new List<StatusEffect>();

        // Abilities the enemy can use
        [JsonProperty("abilities")]
        public List<string> Abilities { get; set; } = new List<string>();
    }

    [Serializable]
    public class StatusEffect
    {
        [JsonProperty("type")]
        public string Type { get; set; } // burn, freeze, poison, stun, bleed, shield

        [JsonProperty("duration")]
        public int Duration { get; set; }

        [JsonProperty("value")]
        public int Value { get; set; }

        [JsonProperty("source")]
        public string Source { get; set; }
    }
}
