using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== EPIC QUEST START ===\n");

        Player player = PlayerFactory.Create();
        GameState gameState = GameStateFactory.Initialize();

        bool result = GameEngine.Run(player, gameState);

        // Minimal output - just success or failure
        Console.WriteLine("\n=== " + (result ? "VICTORY!" : "DEFEAT") + " ===");
        Console.WriteLine($"Health: {player.Health}");
    }
}
