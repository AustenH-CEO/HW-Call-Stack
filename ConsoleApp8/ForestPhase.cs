using System;

static class ForestPhase
{
    public static bool Enter(Player player, GameState gameState)
    {
        Console.WriteLine("\n>>> FOREST PHASE <<<");
        gameState.Flags["ForestCleared"] = true;

        ForestEntryHandler.HandleEntry(player, gameState);
        ForestExploration.Explore(player, gameState);
        EventSystem.Trigger(player, gameState);

        return BridgePhase.Cross(player, gameState);
    }
}

static class ForestEntryHandler
{
    public static void HandleEntry(Player player, GameState gameState)
    {
        Console.WriteLine("Entering the dark forest...");
        ForestAmbiance.Set(gameState);
        TorchCheck.Check(player, gameState);
    }
}

static class ForestAmbiance
{
    public static void Set(GameState gameState)
    {
        if (gameState.IsNight)
        {
            Console.WriteLine("The forest is especially dark at night...");
            gameState.DangerLevel += 2;
        }
    }
}

static class TorchCheck
{
    public static void Check(Player player, GameState gameState)
    {
        if (player.HasTorch)
        {
            Console.WriteLine("Your torch lights the way.");
            TorchBenefitApplier.Apply(player);
        }
        else
        {
            DarknessHandler.Handle(player, gameState);
        }
    }
}

static class TorchBenefitApplier
{
    public static void Apply(Player player)
    {
        player.Attributes["Perception"] = player.Attributes.GetValueOrDefault("Perception", 0) + 2;
    }
}

static class DarknessHandler
{
    public static void Handle(Player player, GameState gameState)
    {
        Console.WriteLine("Stumbling in the darkness...");
        player.Health -= 5;
    }
}

static class ForestExploration
{
    public static void Explore(Player player, GameState gameState)
    {
        Console.WriteLine("Exploring the forest...");
        ResourceGathering.Gather(player, gameState);
        WildlifeEncounter.Check(player, gameState);
    }
}

static class ResourceGathering
{
    public static void Gather(Player player, GameState gameState)
    {
        HerbFinder.Find(player);
        BerryFinder.Find(player);
        WoodCollector.Collect(player, gameState);
    }
}

static class HerbFinder
{
    public static void Find(Player player)
    {
        if (player.Intelligence > 7)
        {
            player.Inventory.Add("Rare Herb");
            Console.WriteLine("Found a rare herb!");
        }
    }
}

static class BerryFinder
{
    public static void Find(Player player)
    {
        player.Inventory.Add("Berries");
        BerryEffectApplier.Apply(player);
    }
}

static class BerryEffectApplier
{
    public static void Apply(Player player)
    {
        player.Energy += 3;
    }
}

static class WoodCollector
{
    public static void Collect(Player player, GameState gameState)
    {
        player.Inventory.Add("Wood");
        CollectionTimeTracker.Track(gameState);
    }
}

static class CollectionTimeTracker
{
    public static void Track(GameState gameState)
    {
        TimeSystem.AdvanceTime(gameState, 1);
    }
}

static class WildlifeEncounter
{
    public static void Check(Player player, GameState gameState)
    {
        int encounterChance = WildlifeChanceCalculator.Calculate(gameState);
        if (encounterChance > 6)
        {
            WildlifeHandler.Handle(player, gameState);
        }
    }
}

static class WildlifeChanceCalculator
{
    public static int Calculate(GameState gameState)
    {
        return gameState.DangerLevel + (gameState.IsNight ? 3 : 0);
    }
}

static class WildlifeHandler
{
    public static void Handle(Player player, GameState gameState)
    {
        Console.WriteLine("A wild animal appears!");
        MinorCombatSystem.Fight(player, "Wolf", gameState);
    }
}

static class MinorCombatSystem
{
    public static void Fight(Player player, string enemyType, GameState gameState)
    {
        Console.WriteLine($"Fighting a {enemyType}...");
        QuickCombatResolver.Resolve(player, enemyType);
    }
}

static class QuickCombatResolver
{
    public static void Resolve(Player player, string enemyType)
    {
        int damage = CombatDamageCalculator.CalculateQuickDamage(player, enemyType);
        player.Health -= damage;
        Console.WriteLine($"Took {damage} damage!");
    }
}

static class CombatDamageCalculator
{
    public static int CalculateQuickDamage(Player player, string enemyType)
    {
        int baseDamage = 10;
        int reduction = player.Defense / 2;
        return Math.Max(baseDamage - reduction, 0);
    }
}

static class EventSystem
{
    public static void Trigger(Player player, GameState gameState)
    {
        Console.WriteLine("Forest event triggered...");
        EventEvaluator.Evaluate(player, gameState);
    }
}

static class EventEvaluator
{
    public static void Evaluate(Player player, GameState gameState)
    {
        EnergyThresholdChecker.Check(player, gameState);
        TimeBasedEventChecker.Check(player, gameState);
    }
}

static class EnergyThresholdChecker
{
    public static void Check(Player player, GameState gameState)
    {
        if (player.Energy < 30)
        {
            LowEnergyHandler.Handle(player, gameState);
        }
        else
        {
            HighEnergyHandler.Handle(player, gameState);
        }
    }
}

static class LowEnergyHandler
{
    public static void Handle(Player player, GameState gameState)
    {
        Console.WriteLine("Low energy penalty...");
        HealthPenalty.Apply(player);
        StatusEffectAdder.Add(player, "Exhausted");
    }
}

static class HealthPenalty
{
    public static void Apply(Player player)
    {
        player.Health -= 15;
    }
}

static class HighEnergyHandler
{
    public static void Handle(Player player, GameState gameState)
    {
        Console.WriteLine("Feeling energetic!");
        BonusItemFinder.Find(player);
    }
}

static class BonusItemFinder
{
    public static void Find(Player player)
    {
        player.Inventory.Add("Mysterious Herb");
    }
}

static class TimeBasedEventChecker
{
    public static void Check(Player player, GameState gameState)
    {
        if (gameState.IsNight)
        {
            NightEventHandler.Handle(player, gameState);
        }
    }
}

static class NightEventHandler
{
    public static void Handle(Player player, GameState gameState)
    {
        Console.WriteLine("Night brings danger...");
        gameState.DangerLevel++;
    }
}

static class BridgePhase
{
    public static bool Cross(Player player, GameState gameState)
    {
        Console.WriteLine("\n>>> BRIDGE PHASE <<<");
        gameState.Flags["BridgeCrossed"] = true;

        BridgeInspection.Inspect(player, gameState);
        return BridgeCrossing.Cross(player, gameState);
    }
}

static class BridgeInspection
{
    public static void Inspect(Player player, GameState gameState)
    {
        Console.WriteLine("Examining the old bridge...");
        BridgeStabilityChecker.Check(gameState);
    }
}

static class BridgeStabilityChecker
{
    public static void Check(GameState gameState)
    {
        if (gameState.Weather == "Stormy")
        {
            Console.WriteLine("The bridge looks unstable!");
            gameState.DangerLevel += 2;
        }
    }
}

static class BridgeCrossing
{
    public static bool Cross(Player player, GameState gameState)
    {
        CrossingAttempt.Attempt(player, gameState);
        return MountainPhase.Climb(player, gameState);
    }
}

static class CrossingAttempt
{
    public static void Attempt(Player player, GameState gameState)
    {
        Console.WriteLine("Crossing the bridge...");
        CrossingSkillCheck.Check(player, gameState);
    }
}

static class CrossingSkillCheck
{
    public static void Check(Player player, GameState gameState)
    {
        int agilityCheck = player.Attributes.GetValueOrDefault("Agility", 0);
        if (agilityCheck < 5)
        {
            CrossingFailureHandler.Handle(player);
        }
        else
        {
            CrossingSuccessHandler.Handle(player);
        }
    }
}

static class CrossingFailureHandler
{
    public static void Handle(Player player)
    {
        Console.WriteLine("Nearly fell!");
        player.Health -= 10;
        player.Energy -= 5;
    }
}

static class CrossingSuccessHandler
{
    public static void Handle(Player player)
    {
        Console.WriteLine("Crossed safely!");
    }
}
