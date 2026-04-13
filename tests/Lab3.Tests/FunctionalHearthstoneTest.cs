using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab3.ModifierApplicators;
using Itmo.ObjectOrientedProgramming.Lab3.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab3.Spells;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests;

public class FunctionalHearthstoneTest
{
    [Fact]
    public void Scenario_CompleteGameFlow()
    {
        var catalog = new CreatureFactoriesCatalog();
        catalog.RegisterDefault();

        // Игрок 1 собирает команду
        var player1 = new PlayerBoard();

        IEntity? entity = catalog.TryCreate(typeof(BattleAnalyst));

        if (entity != null)
            player1.TryAddEntity(entity);

        entity = catalog.TryCreate(typeof(AngryFighter));

        if (entity != null)
            player1.TryAddEntity(entity);

        entity = catalog.TryCreate(typeof(AmuletMaster));

        if (entity != null)
            player1.TryAddEntity(entity);

        // Игрок 2 собирает команду
        var player2 = new PlayerBoard();

        entity = catalog.TryCreate(typeof(ChestMimic));

        if (entity != null)
            player2.TryAddEntity(entity);

        entity = catalog.TryCreate(typeof(ImmortalHorror));

        if (entity != null)
            player2.TryAddEntity(entity);

        // Игрок 1 применяет заклинания
        player1.ApplySpell(new StrengthPotion(), player1.Creatures[0]);
        player1.ApplySpell(new EndurancePotion(), player1.Creatures[1]);
        player1.ApplySpell(new ProtectionAmulet(), player1.Creatures[2]);

        // Игрок 2 применяет заклинания
        player2.ApplySpell(new MagicMirror(), player2.Creatures[0]); // 1/1 -> 1/1

        // Игрок 1 применяет модификаторы
        player1.ApplyModifier(player1.Creatures[0], new AttackMasteryApplicator());

        // Проводим бой
        var battle = new Battle();
        BattleExecuteResult result = battle.Execute(player1, player2);

        // Проверяем, что столы не изменились
        Assert.Equal(3, player1.Creatures.Count);
        Assert.Equal(2, player2.Creatures.Count);

        // Получаем какой-то результат боя
        Assert.True(result is BattleExecuteResult.PlayerWins ||
                    result is BattleExecuteResult.Draw);
    }
}