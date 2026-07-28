using System;

static class CombatPhase
{
    public static bool Fight(Player player, GameState gameState)
    {
        Console.WriteLine(">>> FINAL BOSS FIGHT <<<");

        Enemy boss = EnemyFactory.CreateBoss();
        CombatSetup.Setup(player, boss, gameState);

        while (boss.Health > 0 && player.Health > 0)
        {
            FullCombatTurn.Execute(player, boss, gameState);
        }

        return ResolutionSystem.Resolve(player, boss, gameState);
    }
}

static class CombatSetup
{
    public static void Setup(Player player, Enemy enemy, GameState gameState)
    {
        Console.WriteLine($"{enemy.Name} appears!");
        CombatPreBuffs.Apply(player, gameState);
        BossPhaseInitializer.Initialize(enemy);
    }
}

static class CombatPreBuffs
{
    public static void Apply(Player player, GameState gameState)
    {
        StatusEffectCleaner.Clean(player);
        FinalPreparationBuffs.Apply(player);
    }
}

static class StatusEffectCleaner
{
    public static void Clean(Player player)
    {
        player.StatusEffects.Clear();
        Console.WriteLine("Status effects cleared!");
    }
}

static class FinalPreparationBuffs
{
    public static void Apply(Player player)
    {
        if (player.HasSword)
        {
            player.Strength += 5;
        }
        if (player.HasShield)
        {
            player.Defense += 5;
        }
    }
}

static class BossPhaseInitializer
{
    public static void Initialize(Enemy boss)
    {
        Console.WriteLine($"{boss.Name} at full power!");
    }
}

static class FullCombatTurn
{
    public static void Execute(Player player, Enemy enemy, GameState gameState)
    {
        PlayerCombatPhase.Execute(player, enemy, gameState);
        EnemyCombatPhase.Execute(player, enemy, gameState);
        CombatStatusUpdate.Update(player, enemy);
    }
}

static class PlayerCombatPhase
{
    public static void Execute(Player player, Enemy enemy, GameState gameState)
    {
        DamageSystem.ApplyPlayerAttack(player, enemy, gameState);
    }
}

static class DamageSystem
{
    public static void ApplyPlayerAttack(Player player, Enemy enemy, GameState gameState)
    {
        AttackDamageCalculator.Calculate(player, enemy, gameState);
        AttackEnergyConsumption.Consume(player);
    }

    public static void ApplyEnemyAttack(Player player, Enemy enemy, GameState gameState)
    {
        if (enemy.Health > 0)
        {
            BossEnemyDamageCalculator.Calculate(player, enemy, gameState);
        }
    }
}

static class AttackDamageCalculator
{
    public static void Calculate(Player player, Enemy enemy, GameState gameState)
    {
        int baseDamage = PlayerBaseDamage.Get(player);
        int finalDamage = DamageProcessor.Process(baseDamage, player, enemy);

        enemy.Health -= finalDamage;
        Console.WriteLine($"You deal {finalDamage} damage! Boss health: {enemy.Health}");
    }
}

static class PlayerBaseDamage
{
    public static int Get(Player player)
    {
        return 20 + player.Strength * 2;
    }
}

static class DamageProcessor
{
    public static int Process(int baseDamage, Player player, Enemy enemy)
    {
        int damage = baseDamage;
        CriticalHitChecker.Check(player, ref damage);
        DefenseReduction.Apply(enemy, ref damage);
        return damage;
    }
}

static class CriticalHitChecker
{
    public static void Check(Player player, ref int damage)
    {
        if (player.Luck > 7)
        {
            damage = (int)(damage * 1.5);
            Console.WriteLine("Critical hit!");
        }
    }
}

static class DefenseReduction
{
    public static void Apply(Enemy enemy, ref int damage)
    {
        damage = Math.Max(damage - enemy.Defense, 1);
    }
}

static class AttackEnergyConsumption
{
    public static void Consume(Player player)
    {
        player.Energy -= 3;
        player.Mana -= 2;
    }
}

static class EnemyCombatPhase
{
    public static void Execute(Player player, Enemy enemy, GameState gameState)
    {
        DamageSystem.ApplyEnemyAttack(player, enemy, gameState);
    }
}

static class BossEnemyDamageCalculator
{
    public static void Calculate(Player player, Enemy enemy, GameState gameState)
    {
        int damage = BossEnemyBaseDamage.Get(enemy);
        SpecialAbilityChecker.Check(enemy, player, ref damage, gameState);

        PlayerDefenseCalculator.Apply(player, ref damage);

        player.Health -= damage;
        Console.WriteLine($"{enemy.Name} deals {damage} damage! Your health: {player.Health}");
    }
}

static class BossEnemyBaseDamage
{
    public static int Get(Enemy enemy)
    {
        return enemy.Damage;
    }
}

static class SpecialAbilityChecker
{
    public static void Check(Enemy enemy, Player player, ref int damage, GameState gameState)
    {
        if (enemy.Type == "Demon" && gameState.IsNight)
        {
            damage = (int)(damage * 1.3);
            Console.WriteLine($"{enemy.Name} is empowered by darkness!");
        }

        if (enemy.Abilities.Count > 0)
        {
            AbilitySelector.Select(enemy, player, ref damage);
        }
    }
}

static class AbilitySelector
{
    public static void Select(Enemy enemy, Player player, ref int damage)
    {
        if (enemy.Health < enemy.MaxHealth / 2)
        {
            SpecialAbilityExecutor.Execute(enemy, player, ref damage);
        }
    }
}

static class SpecialAbilityExecutor
{
    public static void Execute(Enemy enemy, Player player, ref int damage)
    {
        if (enemy.Abilities.Contains("Life Drain"))
        {
            LifeDrainAbility.Execute(enemy, player, ref damage);
        }
    }
}

static class LifeDrainAbility
{
    public static void Execute(Enemy enemy, Player player, ref int damage)
    {
        Console.WriteLine($"{enemy.Name} uses Life Drain!");
        damage += 10;
        enemy.Health += 5;
    }
}

static class PlayerDefenseCalculator
{
    public static void Apply(Player player, ref int damage)
    {
        DefenseModifierApplier.Apply(player, ref damage);
        ShieldBlockChecker.Check(player, ref damage);
    }
}

static class DefenseModifierApplier
{
    public static void Apply(Player player, ref int damage)
    {
        int reduction = player.Defense;
        damage = Math.Max(damage - reduction, 0);
    }
}

static class ShieldBlockChecker
{
    public static void Check(Player player, ref int damage)
    {
        if (player.HasShield && player.Energy > 10)
        {
            damage = damage / 2;
            player.Energy -= 5;
            Console.WriteLine("Shield blocked some damage!");
        }
    }
}

static class CombatStatusUpdate
{
    public static void Update(Player player, Enemy enemy)
    {
        StatusThresholdChecker.Check(player, enemy);
    }
}

static class StatusThresholdChecker
{
    public static void Check(Player player, Enemy enemy)
    {
        if (player.Health < 30)
        {
            Console.WriteLine("WARNING: Health critical!");
        }

        if (enemy.Health < enemy.MaxHealth / 3)
        {
            Console.WriteLine($"{enemy.Name} is weakening!");
        }
    }
}

static class ResolutionSystem
{
    public static bool Resolve(Player player, Enemy enemy, GameState gameState)
    {
        Console.WriteLine("\n>>> COMBAT RESOLUTION <<<");

        VictoryConditionChecker.Check(player, enemy, gameState);
        return RewardSystem.Check(player, enemy, gameState);
    }
}

static class VictoryConditionChecker
{
    public static void Check(Player player, Enemy enemy, GameState gameState)
    {
        if (player.Health <= 0)
        {
            DefeatHandler.Handle(player, gameState);
        }
        else if (enemy.Health <= 0)
        {
            VictoryHandler.Handle(player, enemy, gameState);
        }
    }
}

static class DefeatHandler
{
    public static void Handle(Player player, GameState gameState)
    {
        Console.WriteLine("You have fallen in battle...");
        gameState.Flags["PlayerDefeated"] = true;
    }
}

static class VictoryHandler
{
    public static void Handle(Player player, Enemy enemy, GameState gameState)
    {
        Console.WriteLine($"Victory! {enemy.Name} has been defeated!");
        gameState.Flags["BossDefeated"] = true;
        ExperienceGranter.Grant(player, enemy);
    }
}

static class ExperienceGranter
{
    public static void Grant(Player player, Enemy enemy)
    {
        int exp = enemy.MaxHealth / 10;
        Console.WriteLine($"Gained {exp} experience!");
        LevelUpChecker.Check(player, exp);
    }
}

static class LevelUpChecker
{
    public static void Check(Player player, int exp)
    {
        if (exp > 10)
        {
            StatUpgrader.Upgrade(player);
        }
    }
}

static class StatUpgrader
{
    public static void Upgrade(Player player)
    {
        player.Strength += 2;
        player.Defense += 1;
        player.MaxHealth += 10;
    }
}

static class RewardSystem
{
    public static bool Check(Player player, Enemy enemy, GameState gameState)
    {
        if (player.Health <= 0)
            return false;

        SurvivalBonusCalculator.Calculate(player);

        if (!player.HasKey)
        {
            Console.WriteLine("You didn't have the key - something feels wrong...");
            return false;
        }

        return TreasurePhase.Open(player, gameState);
    }
}

static class SurvivalBonusCalculator
{
    public static void Calculate(Player player)
    {
        if (player.Health > 50)
        {
            Console.WriteLine("Survival bonus: Remaining health is strong!");
        }
    }
}
