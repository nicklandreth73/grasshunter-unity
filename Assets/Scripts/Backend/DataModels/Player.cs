using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace GrassHunter.Backend.DataModels
{
    /// <summary>
    /// Player data model matching the backend Player schema
    /// </summary>
    [Serializable]
    public class Player
    {
        [JsonProperty("_id")]
        public string Id { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("username")]
        public string Username { get; set; }

        // Character Stats
        [JsonProperty("level")]
        public int Level { get; set; } = 1;

        [JsonProperty("experience")]
        public int Experience { get; set; } = 0;

        [JsonProperty("health")]
        public int Health { get; set; } = 160;

        [JsonProperty("maxHealth")]
        public int MaxHealth { get; set; } = 160;

        [JsonProperty("attack")]
        public int Attack { get; set; } = 20;

        [JsonProperty("defense")]
        public int Defense { get; set; } = 20;

        [JsonProperty("speed")]
        public int Speed { get; set; } = 10;

        [JsonProperty("bravery")]
        public int Bravery { get; set; } = 1;

        [JsonProperty("lifesteal")]
        public int Lifesteal { get; set; } = 0;

        [JsonProperty("magic")]
        public int Magic { get; set; } = 10;

        [JsonProperty("intelligence")]
        public int Intelligence { get; set; } = 10;

        [JsonProperty("special")]
        public int Special { get; set; } = 10;

        // Currency
        [JsonProperty("gold")]
        public long Gold { get; set; } = 0;

        // Equipment (26 slots)
        [JsonProperty("equipment")]
        public PlayerEquipment Equipment { get; set; } = new PlayerEquipment();

        // Inventory
        [JsonProperty("inventory")]
        public List<InventoryItem> Inventory { get; set; } = new List<InventoryItem>();

        // Abilities
        [JsonProperty("unlockedAbilities")]
        public List<string> UnlockedAbilities { get; set; } = new List<string>();

        [JsonProperty("abilityLoadout")]
        public List<string> AbilityLoadout { get; set; } = new List<string>();

        // Character Appearance
        [JsonProperty("appearance")]
        public CharacterAppearance Appearance { get; set; } = new CharacterAppearance();

        // Timestamps
        [JsonProperty("createdAt")]
        public DateTime CreatedAt { get; set; }

        [JsonProperty("updatedAt")]
        public DateTime UpdatedAt { get; set; }

        [JsonProperty("lastLogin")]
        public DateTime LastLogin { get; set; }
    }

    [Serializable]
    public class PlayerEquipment
    {
        // Primary Gear (5 slots)
        [JsonProperty("weapon")]
        public InventoryItem Weapon { get; set; }

        [JsonProperty("armor")]
        public InventoryItem Armor { get; set; }

        [JsonProperty("helmet")]
        public InventoryItem Helmet { get; set; }

        [JsonProperty("boots")]
        public InventoryItem Boots { get; set; }

        [JsonProperty("shield")]
        public InventoryItem Shield { get; set; }

        // Accessories (6 slots)
        [JsonProperty("ring")]
        public InventoryItem Ring { get; set; }

        [JsonProperty("necklace")]
        public InventoryItem Necklace { get; set; }

        [JsonProperty("bracelet")]
        public InventoryItem Bracelet { get; set; }

        [JsonProperty("earring")]
        public InventoryItem Earring { get; set; }

        [JsonProperty("charm")]
        public InventoryItem Charm { get; set; }

        [JsonProperty("amulet")]
        public InventoryItem Amulet { get; set; }

        // Specialized Gear (15 slots)
        [JsonProperty("cloak")]
        public InventoryItem Cloak { get; set; }

        [JsonProperty("belt")]
        public InventoryItem Belt { get; set; }

        [JsonProperty("gloves")]
        public InventoryItem Gloves { get; set; }

        [JsonProperty("pants")]
        public InventoryItem Pants { get; set; }

        [JsonProperty("shoulderPads")]
        public InventoryItem ShoulderPads { get; set; }

        [JsonProperty("kneePads")]
        public InventoryItem KneePads { get; set; }

        [JsonProperty("wristGuards")]
        public InventoryItem WristGuards { get; set; }

        [JsonProperty("anklets")]
        public InventoryItem Anklets { get; set; }

        [JsonProperty("tiara")]
        public InventoryItem Tiara { get; set; }

        [JsonProperty("mask")]
        public InventoryItem Mask { get; set; }

        [JsonProperty("talisman")]
        public InventoryItem Talisman { get; set; }

        [JsonProperty("orb")]
        public InventoryItem Orb { get; set; }

        [JsonProperty("crystal")]
        public InventoryItem Crystal { get; set; }

        [JsonProperty("rune")]
        public InventoryItem Rune { get; set; }

        [JsonProperty("ring2")]
        public InventoryItem Ring2 { get; set; }
    }

    [Serializable]
    public class CharacterAppearance
    {
        [JsonProperty("skinTone")]
        public int SkinTone { get; set; } = 0;

        [JsonProperty("hairStyle")]
        public int HairStyle { get; set; } = 0;

        [JsonProperty("hairColor")]
        public int HairColor { get; set; } = 0;

        [JsonProperty("eyeColor")]
        public int EyeColor { get; set; } = 0;

        [JsonProperty("bodyType")]
        public int BodyType { get; set; } = 0;
    }
}
