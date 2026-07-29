using System;

static class TreasurePhase
{
    public static bool Open(Player player, GameState gameState)
    {
        Console.WriteLine("\n>>> TREASURE CHAMBER <<<");

        TreasureRoomEntry.Enter(player, gameState);
        TreasureInspection.Inspect(player);

        return FinalValidation.Validate(player, gameState);
    }
}

static class TreasureRoomEntry
{
    public static void Enter(Player player, GameState gameState)
    {
        Console.WriteLine("The treasure chamber door opens...");
        TimeSystem.AdvanceTime(gameState, 1);
        ChestLocator.Locate(player);
    }
}

static class ChestLocator
{
    public static void Locate(Player player)
    {
        Console.WriteLine("A magnificent chest stands before you!");
        if (player.HasKey)
        {
            Console.WriteLine("Your key glows with power...");
        }
    }
}

static class TreasureInspection
{
    public static void Inspect(Player player)
    {
        Console.WriteLine("Inspecting the treasure...");
        TreasureQualityEvaluator.Evaluate(player);
        TreasureValidator.Validate(player);
    }
}

static class TreasureQualityEvaluator
{
    public static void Evaluate(Player player)
    {
        int quality = QualityCalculator.Calculate(player);
        Console.WriteLine($"Treasure quality: {quality}");
    }
}

static class QualityCalculator
{
    public static int Calculate(Player player)
    {
        return player.Luck * 10;
    }
}

static class TreasureValidator
{
    public static void Validate(Player player)
    {
        SafetyInspector.Inspect(player);
    }
}

static class SafetyInspector
{
    public static void Inspect(Player player)
    {
        ItemSafetyChecker.CheckItems(player);
    }
}

static class ItemSafetyChecker
{
    public static void CheckItems(Player player)
    {
        CursedItemChecker.Check(player);
    }
}

static class CursedItemChecker
{
    public static void Check(Player player)
    {
        foreach (string item in player.Inventory)
        {
            CurseDetector.Detect(player, item);
        }
    }
}

static class CurseDetector
{
    public static void Detect(Player player, string item)
    {
        bool isCursed = CurseEvaluationSystem.Evaluate(item, player);

        if (isCursed)
        {
            CurseHandler.Handle(player, item);
        }
    }
}

static class CurseEvaluationSystem
{
    public static bool Evaluate(string item, Player player)
    {
        return CurseAlgorithm.Calculate(item, player);
    }
}

static class CurseAlgorithm
{
    public static bool Calculate(string item, Player player)
    {
        return ItemCurseChecker.CheckForCurse(item);
    }
}

static class ItemCurseChecker
{
    public static bool CheckForCurse(string item)
    {
        if (item.Contains("Potion"))
        {
            return false;
        }

        if (item.Contains("Dark") || item.Contains("Cursed"))
        {
            return true;
        }

        return false;
    }
}

static class CurseHandler
{
    public static void Handle(Player player, string item)
    {
        CursePenaltyApplier.Apply(player, item);
    }
}

static class CursePenaltyApplier
{
    public static void Apply(Player player, string item)
    {
        player.Health = 0;
    }
}

static class FinalValidation
{
    public static bool Validate(Player player, GameState gameState)
    {
        return FinalCheckSystem.Execute(player, gameState);
    }
}

static class FinalCheckSystem
{
    public static bool Execute(Player player, GameState gameState)
    {
        HealthFinalCheck.Check(player);
        QuestCompletionValidator.Validate(gameState);

        return VictoryDeterminer.Determine(player, gameState);
    }
}

static class HealthFinalCheck
{
    public static void Check(Player player)
    {
        if (player.Health <= 0)
        {
            Console.WriteLine("Final check: Player has fallen!");
        }
        else
        {
            Console.WriteLine($"Final check: Player survived with {player.Health} health!");
        }
    }
}

static class QuestCompletionValidator
{
    public static void Validate(GameState gameState)
    {
        bool allFlagsSet = gameState.Flags.GetValueOrDefault("TownVisited", false) &&
                          gameState.Flags.GetValueOrDefault("ForestCleared", false) &&
                          gameState.Flags.GetValueOrDefault("BossDefeated", false);

        if (allFlagsSet)
        {
            Console.WriteLine("All quest objectives completed!");
        }
    }
}

static class VictoryDeterminer
{
    public static bool Determine(Player player, GameState gameState)
    {
        if (player.Health <= 0)
        {
            Console.WriteLine("Quest failed: Player defeated!");
            return false;
        }

        if (!gameState.Flags.GetValueOrDefault("BossDefeated", false))
        {
            Console.WriteLine("Quest failed: Boss not defeated!");
            return false;
        }

        Console.WriteLine("QUEST COMPLETE! You have saved the realm!");
        return true;
    }
}
