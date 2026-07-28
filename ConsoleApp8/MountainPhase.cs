using System;

static class MountainPhase
{
    public static bool Climb(Player player, GameState gameState)
    {
        Console.WriteLine("\n>>> MOUNTAIN PHASE <<<");
        gameState.Flags["MountainClimbed"] = true;

        MountainPreparation.Prepare(player, gameState);
        ClimbingSystem.StartClimb(player, gameState);
        MountainEventSystem.Trigger(player, gameState);

        return CavePhase.Enter(player, gameState);
    }
}

static class MountainPreparation
{
    public static void Prepare(Player player, GameState gameState)
    {
        Console.WriteLine("Preparing to climb...");
        GearCheck.Check(player);
        WeatherCheck.Check(gameState);
    }
}

static class GearCheck
{
    public static void Check(Player player)
    {
        int gearQuality = GearQualityCalculator.Calculate(player);
        if (gearQuality < 3)
        {
            Console.WriteLine("Poor gear for climbing!");
            player.Energy -= 5;
        }
    }
}

static class GearQualityCalculator
{
    public static int Calculate(Player player)
    {
        int quality = 0;
        if (player.HasShield) quality++;
        if (player.HasSword) quality++;
        if (player.HasAmulet) quality++;
        return quality;
    }
}

static class WeatherCheck
{
    public static void Check(GameState gameState)
    {
        if (gameState.Weather == "Stormy" || gameState.Weather == "Rainy")
        {
            Console.WriteLine("Bad weather for climbing!");
            gameState.DangerLevel += 3;
        }
    }
}

static class ClimbingSystem
{
    public static void StartClimb(Player player, GameState gameState)
    {
        Console.WriteLine("Starting the climb...");
        ClimbingLoop.Climb(player, gameState, 3);
    }
}

static class ClimbingLoop
{
    public static void Climb(Player player, GameState gameState, int sectionsRemaining)
    {
        if (sectionsRemaining <= 0)
        {
            ClimbingCompleter.Complete(player, gameState);
            return;
        }

        ClimbingEffects.Apply(player, gameState);
        Climb(player, gameState, sectionsRemaining - 1);
    }
}

static class ClimbingEffects
{
    public static void Apply(Player player, GameState gameState)
    {
        player.Energy -= 4;
        player.Health -= 3;
        StaminaDrainHandler.Handle(player, gameState);
    }
}

static class StaminaDrainHandler
{
    public static void Handle(Player player, GameState gameState)
    {
        if (player.Energy < 15)
        {
            CriticalFatigueHandler.Handle(player);
        }
    }
}

static class CriticalFatigueHandler
{
    public static void Handle(Player player)
    {
        Console.WriteLine("Critically fatigued!");
        player.Health -= 10;
        player.StatusEffects.Add("Weak");
    }
}

static class ClimbingCompleter
{
    public static void Complete(Player player, GameState gameState)
    {
        Console.WriteLine("Reached the mountain peak!");
        TimeSystem.AdvanceTime(gameState, 3);
        SummitReward.Grant(player);
    }
}

static class SummitReward
{
    public static void Grant(Player player)
    {
        Console.WriteLine("Found a treasure at the summit!");
        player.Inventory.Add("Mountain Crystal");
        player.Mana += 10;
    }
}

static class MountainEventSystem
{
    public static void Trigger(Player player, GameState gameState)
    {
        AltitudeEffectChecker.Check(player);
        LandslideChecker.Check(player, gameState);
    }
}

static class AltitudeEffectChecker
{
    public static void Check(Player player)
    {
        Console.WriteLine("High altitude effects...");
        player.Energy -= 3;
    }
}

static class LandslideChecker
{
    public static void Check(Player player, GameState gameState)
    {
        if (gameState.DangerLevel > 5)
        {
            LandslideHandler.Handle(player);
        }
    }
}

static class LandslideHandler
{
    public static void Handle(Player player)
    {
        Console.WriteLine("Landslide!");
        player.Health -= 15;
    }
}
