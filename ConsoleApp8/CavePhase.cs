using System;

static class CavePhase
{
    public static bool Enter(Player player, GameState gameState)
    {
        Console.WriteLine("\n>>> CAVE PHASE <<<");
        gameState.Flags["CaveExplored"] = true;

        CaveEntrance.Enter(player, gameState);
        CaveExploration.Explore(player, gameState);
        PuzzleSystem.Run(player, gameState);
        CaveExit.Exit(player, gameState);

        return DungeonPhase.Enter(player, gameState);
    }
}

static class CaveEntrance
{
    public static void Enter(Player player, GameState gameState)
    {
        Console.WriteLine("Entering the mysterious cave...");
        DarknessCheck.Check(player, gameState);
    }
}

static class DarknessCheck
{
    public static void Check(Player player, GameState gameState)
    {
        if (!player.HasTorch)
        {
            Console.WriteLine("Complete darkness!");
            player.Health -= 10;
            VisibilityHandler.Handle(player, gameState);
        }
    }
}

static class VisibilityHandler
{
    public static void Handle(Player player, GameState gameState)
    {
        player.StatusEffects.Add("Blind");
        gameState.DangerLevel += 2;
    }
}

static class CaveExploration
{
    public static void Explore(Player player, GameState gameState)
    {
        Console.WriteLine("Exploring the cave depths...");
        CaveResourceGathering.Gather(player);
        CaveHazardChecker.Check(player, gameState);
    }
}

static class CaveResourceGathering
{
    public static void Gather(Player player)
    {
        CrystalFinder.Find(player);
        OreFinder.Find(player);
    }
}

static class CrystalFinder
{
    public static void Find(Player player)
    {
        if (player.HasTorch)
        {
            player.Inventory.Add("Glowing Crystal");
            Console.WriteLine("Found glowing crystal!");
        }
    }
}

static class OreFinder
{
    public static void Find(Player player)
    {
        player.Inventory.Add("Iron Ore");
    }
}

static class CaveHazardChecker
{
    public static void Check(Player player, GameState gameState)
    {
        BatSwarmChecker.Check(player);
        RockfallChecker.Check(player, gameState);
    }
}

static class BatSwarmChecker
{
    public static void Check(Player player)
    {
        Console.WriteLine("Bats flutter overhead...");
        player.Energy -= 2;
    }
}

static class RockfallChecker
{
    public static void Check(Player player, GameState gameState)
    {
        if (gameState.DangerLevel > 7)
        {
            RockfallHandler.Handle(player);
        }
    }
}

static class RockfallHandler
{
    public static void Handle(Player player)
    {
        Console.WriteLine("Rocks falling!");
        player.Health -= 12;
    }
}

static class PuzzleSystem
{
    public static void Run(Player player, GameState gameState)
    {
        Console.WriteLine("\nAncient puzzle blocks your path...");
        Console.WriteLine("You can attempt to solve it, or take a dark passage around it.");
        Console.Write("Solve the puzzle? (y/n): ");
        string choice = Console.ReadLine()?.ToLower() ?? "y";

        if (choice == "y" || choice == "yes")
        {
            PuzzleInitializer.Initialize(player, gameState);
            PuzzleSolver.Solve(player, gameState);
        }
        else
        {
            Console.WriteLine("You take the dark passage...");
            player.Health -= 15;
            Console.WriteLine("The passage was treacherous!");
        }
    }
}

static class PuzzleInitializer
{
    public static void Initialize(Player player, GameState gameState)
    {
        PuzzleComplexityCalculator.Calculate(gameState);
        PuzzleHintSystem.ProvideHints(player);
    }
}

static class PuzzleComplexityCalculator
{
    public static int Calculate(GameState gameState)
    {
        return gameState.DangerLevel + gameState.TurnCount / 10;
    }
}

static class PuzzleHintSystem
{
    public static void ProvideHints(Player player)
    {
        if (player.Intelligence > 8)
        {
            Console.WriteLine("You understand the puzzle better...");
        }
    }
}

static class PuzzleSolver
{
    public static void Solve(Player player, GameState gameState)
    {
        int code = CodeGenerator.Generate(player, gameState);
        bool solved = CodeValidator.Validate(code, player);
        PuzzleResultHandler.Handle(player, solved, gameState);
    }
}

static class CodeGenerator
{
    public static int Generate(Player player, GameState gameState)
    {
        return CodeCalculator.Calculate(player, gameState);
    }
}

static class CodeCalculator
{
    public static int Calculate(Player player, GameState gameState)
    {
        if (player.HasKey)
        {
            return KeyCodeGenerator.Generate(player);
        }
        else
        {
            return DefaultCodeGenerator.Generate();
        }
    }
}

static class KeyCodeGenerator
{
    public static int Generate(Player player)
    {
        int baseCode = 1234;
        int modifier = IntelligenceModifier.Calculate(player);
        return baseCode + modifier;
    }
}

static class IntelligenceModifier
{
    public static int Calculate(Player player)
    {
        return player.Intelligence > 10 ? 0 : 0;
    }
}

static class DefaultCodeGenerator
{
    public static int Generate()
    {
        return 9999;
    }
}

static class CodeValidator
{
    public static bool Validate(int code, Player player)
    {
        int expectedCode = ExpectedCodeCalculator.Calculate(player);
        return CodeComparator.Compare(code, expectedCode);
    }
}

static class ExpectedCodeCalculator
{
    public static int Calculate(Player player)
    {
        return 1234;
    }
}

static class CodeComparator
{
    public static bool Compare(int actual, int expected)
    {
        return actual == expected;
    }
}

static class PuzzleResultHandler
{
    public static void Handle(Player player, bool solved, GameState gameState)
    {
        if (solved)
        {
            PuzzleSuccessHandler.Handle(player);
        }
        else
        {
            PuzzleFailureHandler.Handle(player, gameState);
        }
    }
}

static class PuzzleSuccessHandler
{
    public static void Handle(Player player)
    {
        Console.WriteLine("Puzzle solved!");
        player.Inventory.Add("Ancient Tome");
        player.Mana += 5;
    }
}

static class PuzzleFailureHandler
{
    public static void Handle(Player player, GameState gameState)
    {
        Console.WriteLine("Puzzle failed - trap triggered!");
        TrapDamageCalculator.Calculate(player, gameState);
    }
}

static class TrapDamageCalculator
{
    public static void Calculate(Player player, GameState gameState)
    {
        int damage = BaseTrapDamage.Get();
        DamageModifierSystem.Modify(ref damage, player);
        DamageApplier.Apply(player, damage);
    }
}

static class BaseTrapDamage
{
    public static int Get()
    {
        return 40;
    }
}

static class DamageModifierSystem
{
    public static void Modify(ref int damage, Player player)
    {
        if (player.HasShield)
        {
            damage = damage / 2;
        }
    }
}

static class DamageApplier
{
    public static void Apply(Player player, int damage)
    {
        player.Health -= damage;
        Console.WriteLine($"Took {damage} damage from trap!");
    }
}

static class CaveExit
{
    public static void Exit(Player player, GameState gameState)
    {
        Console.WriteLine("Leaving the cave...");
        TimeSystem.AdvanceTime(gameState, 2);
    }
}
