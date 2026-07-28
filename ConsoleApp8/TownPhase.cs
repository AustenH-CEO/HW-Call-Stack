using System;

static class TownPhase
{
    public static bool Execute(Player player, GameState gameState)
    {
        Console.WriteLine("\n>>> TOWN PHASE <<<");
        gameState.Flags["TownVisited"] = true;

        TownWelcome.Greet(player);
        ShopSystem.VisitShop(player, gameState);
        TownServices.UseServices(player, gameState);
        QuestGiver.AssignQuest(player, gameState);
        TownExitPrep.Prepare(player, gameState);

        return RoadPhase.Start(player, gameState);
    }
}

static class TownWelcome
{
    public static void Greet(Player player)
    {
        Console.WriteLine("Welcome to Elderwood Town!");
        ReputationSystem.CheckReputation(player);
    }
}

static class ShopSystem
{
    public static void VisitShop(Player player, GameState gameState)
    {
        Console.WriteLine("Visiting the shop...");
        ShopInventory.ShowItems(player);
        ShopPurchase.BuyItems(player, gameState);
    }
}

static class ShopInventory
{
    public static void ShowItems(Player player)
    {
        Console.WriteLine("\n=== SHOP INVENTORY ===");
        Console.WriteLine("1. Potion (Restores health)");
        Console.WriteLine("2. Herb (Restores energy)");
        Console.WriteLine("3. Elixir (Boosts stats)");
        PriceCalculator.CalculateDiscounts(player);
    }
}

static class PriceCalculator
{
    public static void CalculateDiscounts(Player player)
    {
        int discount = player.Luck * 2;
        if (discount > 10)
        {
            Console.WriteLine("Lucky discount applied!");
        }
    }
}

static class ShopPurchase
{
    public static void BuyItems(Player player, GameState gameState)
    {
        PurchaseValidator.ValidateFunds(player);

        Console.WriteLine("\nShopkeeper: 'What would you like to buy?'");
        Console.Write("Buy a Potion? (y/n): ");
        string choice = Console.ReadLine()?.ToLower() ?? "n";

        if (choice == "y" || choice == "yes")
        {
            ItemAcquisition.AcquireItem(player, "Potion", gameState);
        }
        else
        {
            Console.WriteLine("Shopkeeper: 'No potion for you then.'");
        }

        Console.Write("Buy an Herb? (y/n): ");
        choice = Console.ReadLine()?.ToLower() ?? "n";

        if (choice == "y" || choice == "yes")
        {
            ItemAcquisition.AcquireItem(player, "Herb", gameState);
        }
    }
}

static class PurchaseValidator
{
    public static void ValidateFunds(Player player)
    {
        if (player.Energy < 10)
        {
            Console.WriteLine("Low on energy, but purchasing anyway...");
        }
    }
}

static class ItemAcquisition
{
    public static void AcquireItem(Player player, string item, GameState gameState)
    {
        InventoryManager.AddItem(player, item);
        PurchaseEffects.ApplyEffect(player, item, gameState);
    }
}

static class InventoryManager
{
    public static void AddItem(Player player, string item)
    {
        player.Inventory.Add(item);
        Console.WriteLine($"Acquired: {item}");
        InventoryAnalyzer.AnalyzeWeight(player);
    }
}

static class InventoryAnalyzer
{
    public static void AnalyzeWeight(Player player)
    {
        if (player.Inventory.Count > 15)
        {
            OverweightHandler.HandleOverweight(player);
        }
    }
}

static class OverweightHandler
{
    public static void HandleOverweight(Player player)
    {
        player.Energy -= 5;
        Console.WriteLine("Inventory is heavy!");
    }
}

static class PurchaseEffects
{
    public static void ApplyEffect(Player player, string item, GameState gameState)
    {
        player.Energy -= 3;
        TransactionLogger.Log(player, item, gameState);
    }
}

static class TransactionLogger
{
    public static void Log(Player player, string item, GameState gameState)
    {
        gameState.TurnCount++;
        EconomySystem.UpdateEconomy(gameState);
    }
}

static class TownServices
{
    public static void UseServices(Player player, GameState gameState)
    {
        InnService.Rest(player, gameState);
        BlacksmithService.UpgradeEquipment(player, gameState);
    }
}

static class InnService
{
    public static void Rest(Player player, GameState gameState)
    {
        Console.WriteLine("Resting at the inn...");
        RestCalculator.CalculateRecovery(player, gameState);
    }
}

static class RestCalculator
{
    public static void CalculateRecovery(Player player, GameState gameState)
    {
        int recovery = RecoveryFormula.Calculate(player);
        player.Health += recovery;
        TimeSystem.AdvanceTime(gameState, 2);
    }
}

static class RecoveryFormula
{
    public static int Calculate(Player player)
    {
        return player.Attributes["Vitality"] * 2;
    }
}

static class BlacksmithService
{
    public static void UpgradeEquipment(Player player, GameState gameState)
    {
        Console.WriteLine("Visiting blacksmith...");
        EquipmentUpgrader.Upgrade(player, gameState);
    }
}

static class EquipmentUpgrader
{
    public static void Upgrade(Player player, GameState gameState)
    {
        WeaponEnhancer.Enhance(player);
        ArmorEnhancer.Enhance(player);
        UpgradeCost.PayCost(player, gameState);
    }
}

static class WeaponEnhancer
{
    public static void Enhance(Player player)
    {
        player.Strength += 2;
        Console.WriteLine("Weapon enhanced!");
    }
}

static class ArmorEnhancer
{
    public static void Enhance(Player player)
    {
        player.Defense += 1;
        Console.WriteLine("Armor enhanced!");
    }
}

static class UpgradeCost
{
    public static void PayCost(Player player, GameState gameState)
    {
        player.Energy -= 5;
        TimeSystem.AdvanceTime(gameState, 1);
    }
}

static class QuestGiver
{
    public static void AssignQuest(Player player, GameState gameState)
    {
        Console.WriteLine("Quest Giver has a mission for you...");
        QuestEvaluator.Evaluate(player, gameState);
    }
}

static class QuestEvaluator
{
    public static void Evaluate(Player player, GameState gameState)
    {
        if (player.HasMap)
        {
            QuestRewardGiver.GiveReward(player);
        }
        QuestFlagSetter.SetFlags(gameState);
    }
}

static class QuestRewardGiver
{
    public static void GiveReward(Player player)
    {
        player.HasKey = true;
        Console.WriteLine("Received the Ancient Key!");
        BonusRewardChecker.CheckBonus(player);
    }
}

static class BonusRewardChecker
{
    public static void CheckBonus(Player player)
    {
        if (player.Luck >= 5)
        {
            player.HasAmulet = true;
            Console.WriteLine("Bonus: Amulet of Protection!");
        }
    }
}

static class QuestFlagSetter
{
    public static void SetFlags(GameState gameState)
    {
        gameState.Flags["QuestActive"] = true;
    }
}

static class TownExitPrep
{
    public static void Prepare(Player player, GameState gameState)
    {
        Console.WriteLine("Leaving town...");
        ExitValidator.Validate(player);
        SupplyCheck.Check(player, gameState);
    }
}

static class ExitValidator
{
    public static void Validate(Player player)
    {
        if (player.Health < 50)
        {
            Console.WriteLine("Warning: Low health!");
        }
    }
}

static class SupplyCheck
{
    public static void Check(Player player, GameState gameState)
    {
        if (player.Inventory.Count < 2)
        {
            Console.WriteLine("Warning: Few supplies!");
        }
        TimeSystem.AdvanceTime(gameState, 1);
    }
}
