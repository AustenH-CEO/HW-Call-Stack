using System;

static class DungeonPhase
{
    public static bool Enter(Player player, GameState gameState)
    {
        Console.WriteLine("\n>>> DUNGEON PHASE <<<");
        gameState.Flags["DungeonCompleted"] = true;

        DungeonEntrance.Enter(player, gameState);
        DungeonExploration.Explore(player, gameState);

        return BossChamber.Enter(player, gameState);
    }
}

static class DungeonEntrance
{
    public static void Enter(Player player, GameState gameState)
    {
        Console.WriteLine("Entering the ancient dungeon...");
        DungeonAtmosphere.Set(gameState);
        EntryRequirementCheck.Check(player);
    }
}

static class DungeonAtmosphere
{
    public static void Set(GameState gameState)
    {
        Console.WriteLine("The air is thick with ancient magic...");
        gameState.DangerLevel += 5;
    }
}

static class EntryRequirementCheck
{
    public static void Check(Player player)
    {
        if (!player.HasKey)
        {
            Console.WriteLine("Warning: Entering without the key!");
        }
    }
}

static class DungeonExploration
{
    public static void Explore(Player player, GameState gameState)
    {
        Console.WriteLine("Exploring the dungeon halls...");
        TrapRoomNavigator.Navigate(player, gameState);
        TreasureRoomFinder.Find(player, gameState);
        GuardianEncounter.Check(player, gameState);
    }
}

static class TrapRoomNavigator
{
    public static void Navigate(Player player, GameState gameState)
    {
        Console.WriteLine("Navigating trap rooms...");
        TrapDetector.Detect(player);
        TrapDisarmer.Disarm(player, gameState);
    }
}

static class TrapDetector
{
    public static void Detect(Player player)
    {
        int detectionSkill = player.Attributes.GetValueOrDefault("Perception", 0);
        if (detectionSkill < 5)
        {
            Console.WriteLine("Failed to detect trap!");
            player.Health -= 15;
        }
    }
}

static class TrapDisarmer
{
    public static void Disarm(Player player, GameState gameState)
    {
        player.Energy -= 5;
        TimeSystem.AdvanceTime(gameState, 1);
    }
}

static class TreasureRoomFinder
{
    public static void Find(Player player, GameState gameState)
    {
        if (player.Luck > 6)
        {
            TreasureRoomHandler.Handle(player);
        }
    }
}

static class TreasureRoomHandler
{
    public static void Handle(Player player)
    {
        Console.WriteLine("Found a hidden treasure room!");
        player.Inventory.Add("Gold Coins");
        player.Inventory.Add("Ruby");
    }
}

static class GuardianEncounter
{
    public static void Check(Player player, GameState gameState)
    {
        Console.WriteLine("A dungeon guardian blocks your path!");
        GuardianCombat.Fight(player, gameState);
    }
}

static class GuardianCombat
{
    public static void Fight(Player player, GameState gameState)
    {
        Enemy guardian = GuardianFactory.Create();
        MidLevelCombatSystem.ExecuteCombat(player, guardian, gameState);
    }
}

static class MidLevelCombatSystem
{
    public static void ExecuteCombat(Player player, Enemy enemy, GameState gameState)
    {
        Console.WriteLine($"Combat with {enemy.Name}!");
        CombatInitializer.Initialize(player, enemy, gameState);
        CombatLoopExecutor.Execute(player, enemy, gameState);
    }
}

static class CombatInitializer
{
    public static void Initialize(Player player, Enemy enemy, GameState gameState)
    {
        PreCombatBuffs.Apply(player);
        EnemyStanceChecker.Check(enemy);
    }
}

static class PreCombatBuffs
{
    public static void Apply(Player player)
    {
        if (player.HasAmulet)
        {
            player.Defense += 3;
            Console.WriteLine("Amulet provides protection!");
        }
    }
}

static class EnemyStanceChecker
{
    public static void Check(Enemy enemy)
    {
        Console.WriteLine($"{enemy.Name} prepares to fight!");
    }
}

static class CombatLoopExecutor
{
    public static void Execute(Player player, Enemy enemy, GameState gameState)
    {
        int turnCount = 0;
        while (enemy.Health > 0 && player.Health > 0)
        {
            CombatTurnProcessor.Process(player, enemy, gameState, turnCount);
            turnCount++;
        }

        CombatConcluder.Conclude(player, enemy);
    }
}

static class CombatTurnProcessor
{
    public static void Process(Player player, Enemy enemy, GameState gameState, int turnNumber)
    {
        PlayerTurnHandler.Execute(player, enemy, gameState);
        EnemyTurnHandler.Execute(player, enemy, gameState);
    }
}

static class PlayerTurnHandler
{
    public static void Execute(Player player, Enemy enemy, GameState gameState)
    {
        PlayerAttackCalculator.Calculate(player, enemy);
        PlayerActionEffects.Apply(player, gameState);
    }
}

static class PlayerAttackCalculator
{
    public static void Calculate(Player player, Enemy enemy)
    {
        int damage = BasePlayerDamage.Calculate(player);
        DungeonDamageDealer.DealToEnemy(enemy, damage);
    }
}

static class BasePlayerDamage
{
    public static int Calculate(Player player)
    {
        return 15 + player.Strength;
    }
}

static class DungeonDamageDealer
{
    public static void DealToEnemy(Enemy enemy, int damage)
    {
        enemy.Health -= damage;
        Console.WriteLine($"Dealt {damage} damage! Enemy health: {enemy.Health}");
    }

    public static void DealToPlayer(Player player, int damage)
    {
        player.Health -= damage;
        Console.WriteLine($"Player took {damage} damage! Health: {player.Health}");
    }
}

static class PlayerActionEffects
{
    public static void Apply(Player player, GameState gameState)
    {
        player.Energy -= 2;
        player.Mana -= 1;
    }
}

static class EnemyTurnHandler
{
    public static void Execute(Player player, Enemy enemy, GameState gameState)
    {
        if (enemy.Health > 0)
        {
            EnemyAttackCalculator.Calculate(player, enemy);
        }
    }
}

static class EnemyAttackCalculator
{
    public static void Calculate(Player player, Enemy enemy)
    {
        int damage = BaseEnemyDamage.Calculate(enemy, player);
        DungeonDamageDealer.DealToPlayer(player, damage);
    }
}

static class BaseEnemyDamage
{
    public static int Calculate(Enemy enemy, Player player)
    {
        int baseDamage = enemy.Damage;
        int reduction = player.Defense;
        return Math.Max(baseDamage - reduction, 0);
    }
}

static class CombatConcluder
{
    public static void Conclude(Player player, Enemy enemy)
    {
        if (player.Health <= 0)
        {
            Console.WriteLine("You have been defeated!");
        }
        else
        {
            Console.WriteLine($"Defeated {enemy.Name}!");
        }
    }
}

static class BossChamber
{
    public static bool Enter(Player player, GameState gameState)
    {
        Console.WriteLine("\n>>> BOSS CHAMBER <<<");

        ChamberPreparation.Prepare(player, gameState);
        return CombatPhase.Fight(player, gameState);
    }
}

static class ChamberPreparation
{
    public static void Prepare(Player player, GameState gameState)
    {
        Console.WriteLine("The final chamber awaits...");
        FinalBuffApplication.Apply(player);
        BossIntroduction.Introduce(gameState);
    }
}

static class FinalBuffApplication
{
    public static void Apply(Player player)
    {
        foreach (string item in player.Inventory)
        {
            ItemBuffSystem.ApplyItemBuff(player, item);
        }
    }
}

static class ItemBuffSystem
{
    public static void ApplyItemBuff(Player player, string item)
    {
        if (item.Contains("Crystal"))
        {
            player.Mana += 2;
        }
        if (item.Contains("Herb"))
        {
            player.Health += 3;
        }
    }
}

static class BossIntroduction
{
    public static void Introduce(GameState gameState)
    {
        Console.WriteLine("The ancient evil stirs...");
        gameState.Flags["BossEncountered"] = true;
    }
}
