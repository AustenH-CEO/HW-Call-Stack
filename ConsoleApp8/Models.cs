using System.Collections.Generic;

class Player
{
    public int Health { get; set; }
    public int MaxHealth { get; set; }
    public int Energy { get; set; }
    public int MaxEnergy { get; set; }
    public int Mana { get; set; }
    public int MaxMana { get; set; }
    public int Strength { get; set; }
    public int Defense { get; set; }
    public int Intelligence { get; set; }
    public int Luck { get; set; }
    public bool HasKey { get; set; }
    public bool HasMap { get; set; }
    public bool HasCompass { get; set; }
    public bool HasTorch { get; set; }
    public bool HasShield { get; set; }
    public bool HasSword { get; set; }
    public bool HasAmulet { get; set; }
    public List<string> Inventory { get; set; } = new List<string>();
    public List<string> StatusEffects { get; set; } = new List<string>();
    public List<string> Skills { get; set; } = new List<string>();
    public Dictionary<string, int> Attributes { get; set; } = new Dictionary<string, int>();
}

class Enemy
{
    public string Name { get; set; }
    public int Health { get; set; }
    public int MaxHealth { get; set; }
    public int Damage { get; set; }
    public int Defense { get; set; }
    public string Type { get; set; }
    public List<string> Abilities { get; set; } = new List<string>();
}

class GameState
{
    public int TimeOfDay { get; set; }
    public string Weather { get; set; }
    public int DangerLevel { get; set; }
    public bool IsNight { get; set; }
    public Dictionary<string, bool> Flags { get; set; } = new Dictionary<string, bool>();
    public int TurnCount { get; set; }
}
