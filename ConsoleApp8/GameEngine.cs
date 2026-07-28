using System;

static class GameEngine
{
    public static bool Run(Player player, GameState gameState)
    {
        GameInitializer.Prepare(player, gameState);
        return GameLoop.Start(player, gameState);
    }
}

static class GameInitializer
{
    public static void Prepare(Player player, GameState gameState)
    {
        Console.WriteLine("Preparing adventure...");
        GlobalBuffSystem.ApplyStartingBuffs(player);
        TimeSystem.Initialize(gameState);
    }
}

static class GlobalBuffSystem
{
    public static void ApplyStartingBuffs(Player player)
    {
        BuffCalculator.CalculateInitialBonus(player);
    }
}

static class BuffCalculator
{
    public static void CalculateInitialBonus(Player player)
    {
        if (player.Luck > 4)
        {
            player.Health += 5;
        }
    }
}

static class GameLoop
{
    public static bool Start(Player player, GameState gameState)
    {
        PreGameChecks.Validate(player, gameState);
        return TownPhase.Execute(player, gameState);
    }
}

static class PreGameChecks
{
    public static void Validate(Player player, GameState gameState)
    {
        HealthValidator.Check(player);
        StateValidator.Check(gameState);
    }
}

static class HealthValidator
{
    public static void Check(Player player)
    {
        if (player.Health <= 0)
        {
            player.Health = 1;
        }
    }
}

static class StateValidator
{
    public static void Check(GameState gameState)
    {
        if (gameState.DangerLevel < 0)
        {
            gameState.DangerLevel = 0;
        }
    }
}
