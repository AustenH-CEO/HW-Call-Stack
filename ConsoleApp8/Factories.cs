using System;

static class PlayerFactory
{
    public static Player Create()
    {
        Player player = new Player
        {
            Health = 120,  // Increased from 100
            MaxHealth = 120,  // Increased from 100
            Energy = 60,  // Increased from 50
            MaxEnergy = 60,  // Increased from 50
            Mana = 40,  // Increased from 30
            MaxMana = 40,  // Increased from 30
            Strength = 12,  // Increased from 10
            Defense = 8,  // Increased from 5
            Intelligence = 8,
            Luck = 5,
            HasKey = false,
            HasMap = true,
            HasCompass = false,
            HasTorch = true,
            HasShield = false,
            HasSword = false,
            HasAmulet = false
        };

        PlayerInitializer.SetupAttributes(player);
        PlayerInitializer.SetupSkills(player);

        return player;
    }
}

static class PlayerInitializer
{
    public static void SetupAttributes(Player player)
    {
        player.Attributes["Vitality"] = 10;
        player.Attributes["Endurance"] = 8;
        player.Attributes["Focus"] = 7;
        player.Attributes["Agility"] = 6;
        player.Attributes["Wisdom"] = 5;
    }

    public static void SetupSkills(Player player)
    {
        player.Skills.Add("BasicAttack");
        player.Skills.Add("Defend");
        SkillUnlocker.CheckInitialSkills(player);
    }
}

static class SkillUnlocker
{
    public static void CheckInitialSkills(Player player)
    {
        if (player.Intelligence >= 8)
        {
            player.Skills.Add("MagicMissile");
        }
    }
}

static class GameStateFactory
{
    public static GameState Initialize()
    {
        GameState state = new GameState
        {
            TimeOfDay = 8,
            Weather = "Clear",
            DangerLevel = 1,
            IsNight = false,
            TurnCount = 0
        };

        GameStateInitializer.SetupFlags(state);

        return state;
    }
}

static class GameStateInitializer
{
    public static void SetupFlags(GameState state)
    {
        state.Flags["TownVisited"] = false;
        state.Flags["ForestCleared"] = false;
        state.Flags["BridgeCrossed"] = false;
        state.Flags["MountainClimbed"] = false;
        state.Flags["CaveExplored"] = false;
        state.Flags["DungeonCompleted"] = false;
        state.Flags["BossDefeated"] = false;
    }
}

static class EnemyFactory
{
    public static Enemy CreateBoss()
    {
        return BossGenerator.Generate();
    }

    public static Enemy Create()
    {
        return new Enemy
        {
            Name = "Orc Warrior",
            Health = 60,
            MaxHealth = 60,
            Damage = 15,
            Defense = 5,
            Type = "Humanoid"
        };
    }
}

static class BossGenerator
{
    public static Enemy Generate()
    {
        Enemy boss = new Enemy
        {
            Name = "Dark Lord Malachar",
            Health = 100,  // Reduced from 150
            MaxHealth = 100,  // Reduced from 150
            Damage = 18,  // Reduced from 25
            Defense = 10,  // Reduced from 15
            Type = "Demon"
        };

        BossAbilityGranter.Grant(boss);
        return boss;
    }
}

static class BossAbilityGranter
{
    public static void Grant(Enemy boss)
    {
        boss.Abilities.Add("Dark Bolt");
        boss.Abilities.Add("Life Drain");
        boss.Abilities.Add("Shadow Shield");
    }
}

static class GuardianFactory
{
    public static Enemy Create()
    {
        return new Enemy
        {
            Name = "Stone Guardian",
            Health = 80,
            MaxHealth = 80,
            Damage = 20,
            Defense = 10,
            Type = "Construct"
        };
    }
}
