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

        [JsonProperty("playerId")]
        public string PlayerId { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("username")]
        public string Username { get; set; }

        // Player stats (nested object in backend)
        [JsonProperty("stats")]
        public PlayerStats Stats { get; set; } = new PlayerStats();

        // Currency
        [JsonProperty("gold")]
        public long Gold { get; set; } = 100;

        // Equipment (26 slots)
        [JsonProperty("equipment")]
        public PlayerEquipment Equipment { get; set; } = new PlayerEquipment();

        // Inventory
        [JsonProperty("inventory")]
        public List<InventoryItem> Inventory { get; set; } = new List<InventoryItem>();

        // Seed inventory (for farming)
        [JsonProperty("seedInventory")]
        public List<SeedItem> SeedInventory { get; set; } = new List<SeedItem>();

        // Crop inventory (harvested produce)
        [JsonProperty("cropInventory")]
        public List<CropItem> CropInventory { get; set; } = new List<CropItem>();

        // Abilities
        [JsonProperty("knownAbilities")]
        public List<string> KnownAbilities { get; set; } = new List<string> { "basic_attack" };

        [JsonProperty("combatLoadout")]
        public List<string> CombatLoadout { get; set; } = new List<string> { "basic_attack" };

        // Character Appearance
        [JsonProperty("appearance")]
        public CharacterAppearance Appearance { get; set; } = new CharacterAppearance();

        // Progression
        [JsonProperty("progression")]
        public PlayerProgression Progression { get; set; } = new PlayerProgression();

        // Daily login streak
        [JsonProperty("dailyLoginStreak")]
        public DailyLoginStreak DailyLoginStreak { get; set; } = new DailyLoginStreak();

        // Stripe Connect (USD marketplace)
        [JsonProperty("stripe")]
        public StripeConnect Stripe { get; set; }

        // Timestamps
        [JsonProperty("createdAt")]
        public DateTime CreatedAt { get; set; }

        [JsonProperty("lastLogin")]
        public DateTime LastLogin { get; set; }

        [JsonProperty("lastSave")]
        public DateTime LastSave { get; set; }
    }

    /// <summary>
    /// Player stats (nested object in backend)
    /// </summary>
    [Serializable]
    public class PlayerStats
    {
        [JsonProperty("level")]
        public int Level { get; set; } = 1;

        [JsonProperty("experience")]
        public int Experience { get; set; } = 0;

        [JsonProperty("experienceToNextLevel")]
        public int ExperienceToNextLevel { get; set; } = 100;

        [JsonProperty("health")]
        public int Health { get; set; } = 160;

        [JsonProperty("maxHealth")]
        public int MaxHealth { get; set; } = 160;

        [JsonProperty("attack")]
        public int Attack { get; set; } = 20;

        [JsonProperty("defense")]
        public int Defense { get; set; } = 20;

        [JsonProperty("speed")]
        public int Speed { get; set; } = 8;

        [JsonProperty("bravery")]
        public int Bravery { get; set; } = 0;

        [JsonProperty("lifesteal")]
        public int Lifesteal { get; set; } = 0;

        [JsonProperty("magic")]
        public int Magic { get; set; } = 0;

        [JsonProperty("intelligence")]
        public int Intelligence { get; set; } = 0;

        [JsonProperty("special")]
        public int Special { get; set; } = 0;

        [JsonProperty("luck")]
        public int Luck { get; set; } = 0;
    }

    /// <summary>
    /// Equipment slots (26 slots matching backend)
    /// </summary>
    [Serializable]
    public class PlayerEquipment
    {
        // Primary Gear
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

        // Accessories
        [JsonProperty("ring1")]
        public InventoryItem Ring1 { get; set; }

        [JsonProperty("ring2")]
        public InventoryItem Ring2 { get; set; }

        [JsonProperty("necklace")]
        public InventoryItem Necklace { get; set; }

        [JsonProperty("bracelet")]
        public InventoryItem Bracelet { get; set; }

        [JsonProperty("earring")]
        public InventoryItem Earring { get; set; }

        [JsonProperty("charm")]
        public InventoryItem Charm { get; set; }

        // Specialized Gear
        [JsonProperty("cloak")]
        public InventoryItem Cloak { get; set; }

        [JsonProperty("belt")]
        public InventoryItem Belt { get; set; }

        [JsonProperty("gloves")]
        public InventoryItem Gloves { get; set; }

        [JsonProperty("pants")]
        public InventoryItem Pants { get; set; }

        [JsonProperty("shoulderpads")]
        public InventoryItem ShoulderPads { get; set; }

        [JsonProperty("kneepads")]
        public InventoryItem KneePads { get; set; }

        [JsonProperty("wristguards")]
        public InventoryItem WristGuards { get; set; }

        [JsonProperty("anklets")]
        public InventoryItem Anklets { get; set; }

        [JsonProperty("tiara")]
        public InventoryItem Tiara { get; set; }

        [JsonProperty("mask")]
        public InventoryItem Mask { get; set; }

        [JsonProperty("amulet")]
        public InventoryItem Amulet { get; set; }

        [JsonProperty("talisman")]
        public InventoryItem Talisman { get; set; }

        [JsonProperty("orb")]
        public InventoryItem Orb { get; set; }

        [JsonProperty("crystal")]
        public InventoryItem Crystal { get; set; }

        [JsonProperty("rune")]
        public InventoryItem Rune { get; set; }
    }

    /// <summary>
    /// Character appearance customization
    /// </summary>
    [Serializable]
    public class CharacterAppearance
    {
        [JsonProperty("bodyType")]
        public string BodyType { get; set; } = "masculine";

        [JsonProperty("skinTone")]
        public string SkinTone { get; set; } = "tan";

        [JsonProperty("hairstyle")]
        public string Hairstyle { get; set; } = "short_02";

        [JsonProperty("hairColor")]
        public string HairColor { get; set; } = "brown";

        [JsonProperty("shirtType")]
        public string ShirtType { get; set; } = "shirt_01";

        [JsonProperty("shirtColor")]
        public string ShirtColor { get; set; } = "blue";

        [JsonProperty("pantsType")]
        public string PantsType { get; set; } = "pants_03";

        [JsonProperty("pantsColor")]
        public string PantsColor { get; set; } = "brown";

        [JsonProperty("shoesType")]
        public string ShoesType { get; set; } = "shoes_01";

        [JsonProperty("shoesColor")]
        public string ShoesColor { get; set; } = "black";

        [JsonProperty("eyebrows")]
        public string Eyebrows { get; set; } = "none";

        [JsonProperty("eyebrowsColor")]
        public string EyebrowsColor { get; set; } = "brown";

        [JsonProperty("facialHair")]
        public string FacialHair { get; set; } = "none";

        [JsonProperty("facialHairColor")]
        public string FacialHairColor { get; set; } = "brown";

        [JsonProperty("eyewear")]
        public string Eyewear { get; set; } = "none";
    }

    /// <summary>
    /// Player progression tracking
    /// </summary>
    [Serializable]
    public class PlayerProgression
    {
        [JsonProperty("enemiesDefeated")]
        public int EnemiesDefeated { get; set; } = 0;

        [JsonProperty("questsCompleted")]
        public int QuestsCompleted { get; set; } = 0;

        [JsonProperty("treasuresFound")]
        public int TreasuresFound { get; set; } = 0;

        [JsonProperty("totalPlayTime")]
        public int TotalPlayTime { get; set; } = 0;

        [JsonProperty("storybookCompleted")]
        public bool StorybookCompleted { get; set; } = false;

        [JsonProperty("characterCreated")]
        public bool CharacterCreated { get; set; } = false;
    }

    /// <summary>
    /// Daily login streak tracking
    /// </summary>
    [Serializable]
    public class DailyLoginStreak
    {
        [JsonProperty("consecutiveDays")]
        public int ConsecutiveDays { get; set; } = 0;

        [JsonProperty("lastLoginDate")]
        public DateTime? LastLoginDate { get; set; }

        [JsonProperty("lastRewardClaimedDate")]
        public DateTime? LastRewardClaimedDate { get; set; }

        [JsonProperty("totalLoginDays")]
        public int TotalLoginDays { get; set; } = 0;

        [JsonProperty("longestStreak")]
        public int LongestStreak { get; set; } = 0;
    }

    /// <summary>
    /// Stripe Connect for USD marketplace
    /// </summary>
    [Serializable]
    public class StripeConnect
    {
        [JsonProperty("connectedAccountId")]
        public string ConnectedAccountId { get; set; }

        [JsonProperty("onboardingComplete")]
        public bool OnboardingComplete { get; set; } = false;

        [JsonProperty("kycStatus")]
        public string KycStatus { get; set; } = "not_started";

        [JsonProperty("chargesEnabled")]
        public bool ChargesEnabled { get; set; } = false;

        [JsonProperty("payoutsEnabled")]
        public bool PayoutsEnabled { get; set; } = false;
    }

    /// <summary>
    /// Seed inventory item
    /// </summary>
    [Serializable]
    public class SeedItem
    {
        [JsonProperty("seedId")]
        public string SeedId { get; set; }

        [JsonProperty("quantity")]
        public int Quantity { get; set; } = 1;

        [JsonProperty("acquiredDate")]
        public DateTime AcquiredDate { get; set; }

        [JsonProperty("source")]
        public string Source { get; set; }

        [JsonProperty("origin")]
        public string Origin { get; set; }

        [JsonProperty("provenance")]
        public Dictionary<string, object> Provenance { get; set; }

        [JsonProperty("_verified")]
        public ItemVerification Verified { get; set; }
    }

    /// <summary>
    /// Crop inventory item (harvested produce)
    /// </summary>
    [Serializable]
    public class CropItem
    {
        [JsonProperty("cropId")]
        public string CropId { get; set; }

        [JsonProperty("quantity")]
        public int Quantity { get; set; } = 1;

        [JsonProperty("harvestedDate")]
        public DateTime HarvestedDate { get; set; }

        [JsonProperty("source")]
        public string Source { get; set; }

        [JsonProperty("origin")]
        public string Origin { get; set; }

        [JsonProperty("provenance")]
        public Dictionary<string, object> Provenance { get; set; }

        [JsonProperty("_verified")]
        public ItemVerification Verified { get; set; }
    }
}
