using System;

static class RoadPhase
{
    public static bool Start(Player player, GameState gameState)
    {
        Console.WriteLine("\n>>> ROAD PHASE <<<");
        RoadNavigator.Navigate(player, gameState);
        return TravelPhase.Start(player, gameState);
    }
}

static class RoadNavigator
{
    public static void Navigate(Player player, GameState gameState)
    {
        Console.WriteLine("Traveling down the road...");
        RoadEventChecker.CheckEvents(player, gameState);
        RoadProgressTracker.Track(player, gameState);
    }
}

static class RoadEventChecker
{
    public static void CheckEvents(Player player, GameState gameState)
    {
        WeatherSystem.CheckWeather(player, gameState);
        RandomEncounterSystem.CheckEncounter(player, gameState);
    }
}

static class RandomEncounterSystem
{
    public static void CheckEncounter(Player player, GameState gameState)
    {
        int roll = EncounterRoller.Roll(player);
        if (roll > 5)
        {
            EncounterHandler.Handle(player, gameState);
        }
    }
}

static class EncounterRoller
{
    public static int Roll(Player player)
    {
        return player.Luck / 2 + 3;
    }
}

static class EncounterHandler
{
    public static void Handle(Player player, GameState gameState)
    {
        Console.WriteLine("A traveler appears!");
        TravelerInteraction.Interact(player, gameState);
    }
}

static class TravelerInteraction
{
    public static void Interact(Player player, GameState gameState)
    {
        TravelerDialogue.Speak();
        TravelerTrade.Trade(player, gameState);
    }
}

static class TravelerDialogue
{
    public static void Speak()
    {
        Console.WriteLine("'Safe travels, friend!'");
    }
}

static class TravelerTrade
{
    public static void Trade(Player player, GameState gameState)
    {
        player.Inventory.Add("Map Piece");
        player.Energy -= 2;
    }
}

static class RoadProgressTracker
{
    public static void Track(Player player, GameState gameState)
    {
        gameState.TurnCount++;
        TimeSystem.AdvanceTime(gameState, 1);
    }
}

static class TravelPhase
{
    public static bool Start(Player player, GameState gameState)
    {
        Console.WriteLine("\n>>> TRAVEL PHASE <<<");
        TravelPreparation.Prepare(player, gameState);
        return PathingSystem.Navigate(player, gameState, 4);
    }
}

static class TravelPreparation
{
    public static void Prepare(Player player, GameState gameState)
    {
        StaminaChecker.Check(player);
        RouteCalculator.Calculate(player, gameState);
    }
}

static class StaminaChecker
{
    public static void Check(Player player)
    {
        if (player.Energy < 30)
        {
            FatigueHandler.Handle(player);
        }
    }
}

static class FatigueHandler
{
    public static void Handle(Player player)
    {
        Console.WriteLine("Feeling fatigued...");
        player.StatusEffects.Add("Tired");
        StatusEffectProcessor.Process(player);
    }
}

static class RouteCalculator
{
    public static void Calculate(Player player, GameState gameState)
    {
        if (player.HasCompass)
        {
            OptimalRouteSelector.Select(player, gameState);
        }
        else
        {
            StandardRouteSelector.Select(player, gameState);
        }
    }
}

static class OptimalRouteSelector
{
    public static void Select(Player player, GameState gameState)
    {
        Console.WriteLine("Taking optimal route...");
        player.Energy -= 1;
    }
}

static class StandardRouteSelector
{
    public static void Select(Player player, GameState gameState)
    {
        Console.WriteLine("Taking standard route...");
        player.Energy -= 2;
    }
}

static class PathingSystem
{
    public static bool Navigate(Player player, GameState gameState, int steps)
    {
        if (steps <= 0)
        {
            NavigationCompleter.Complete(player, gameState);
            return ForestPhase.Enter(player, gameState);
        }

        PathingEffects.ApplyEffects(player, gameState, steps);
        return Navigate(player, gameState, steps - 1);
    }
}

static class PathingEffects
{
    public static void ApplyEffects(Player player, GameState gameState, int stepsRemaining)
    {
        EnergyConsumption.Consume(player, gameState);
        ProgressMarker.Mark(gameState, stepsRemaining);
    }
}

static class EnergyConsumption
{
    public static void Consume(Player player, GameState gameState)
    {
        player.Energy -= 2;
        ConsumptionLogger.Log(player);
    }
}

static class ConsumptionLogger
{
    public static void Log(Player player)
    {
        if (player.Energy < 20)
        {
            Console.WriteLine($"Energy low: {player.Energy}");
        }
    }
}

static class ProgressMarker
{
    public static void Mark(GameState gameState, int steps)
    {
        gameState.TurnCount++;
    }
}

static class NavigationCompleter
{
    public static void Complete(Player player, GameState gameState)
    {
        Console.WriteLine("Navigation complete!");
        TimeSystem.AdvanceTime(gameState, 2);
    }
}
