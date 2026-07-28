using System;

static class TimeSystem
{
    public static void Initialize(GameState gameState)
    {
        gameState.TimeOfDay = 8;
        UpdateDayNightCycle(gameState);
    }

    public static void AdvanceTime(GameState gameState, int hours)
    {
        gameState.TimeOfDay += hours;
        if (gameState.TimeOfDay >= 24)
        {
            gameState.TimeOfDay -= 24;
        }
        UpdateDayNightCycle(gameState);
    }

    private static void UpdateDayNightCycle(GameState gameState)
    {
        gameState.IsNight = gameState.TimeOfDay < 6 || gameState.TimeOfDay >= 20;
    }
}

static class WeatherSystem
{
    public static void CheckWeather(Player player, GameState gameState)
    {
        WeatherGenerator.Generate(gameState);
        WeatherEffectApplier.Apply(player, gameState);
    }
}

static class WeatherGenerator
{
    public static void Generate(GameState gameState)
    {
        if (gameState.TimeOfDay > 12)
        {
            gameState.Weather = "Cloudy";
        }
    }
}

static class WeatherEffectApplier
{
    public static void Apply(Player player, GameState gameState)
    {
        if (gameState.Weather == "Cloudy")
        {
            player.Energy -= 1;
        }
    }
}

static class StatusEffectProcessor
{
    public static void Process(Player player)
    {
        foreach (string effect in player.StatusEffects)
        {
            StatusEffectApplier.Apply(player, effect);
        }
    }
}

static class StatusEffectApplier
{
    public static void Apply(Player player, string effect)
    {
        if (effect == "Tired")
        {
            player.Strength -= 1;
        }
    }
}

static class StatusEffectAdder
{
    public static void Add(Player player, string effect)
    {
        player.StatusEffects.Add(effect);
        StatusEffectProcessor.Process(player);
    }
}

static class ReputationSystem
{
    public static void CheckReputation(Player player)
    {
        int reputation = ReputationCalculator.Calculate(player);
        if (reputation > 5)
        {
            Console.WriteLine("You are well known here!");
        }
    }
}

static class ReputationCalculator
{
    public static int Calculate(Player player)
    {
        return player.Luck + player.Intelligence / 2;
    }
}

static class EconomySystem
{
    public static void UpdateEconomy(GameState gameState)
    {
        if (gameState.TurnCount > 10)
        {
            gameState.DangerLevel++;
        }
    }
}
