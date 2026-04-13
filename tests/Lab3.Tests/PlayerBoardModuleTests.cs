using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab3.ModifierApplicators;
using Itmo.ObjectOrientedProgramming.Lab3.Modifiers;
using Itmo.ObjectOrientedProgramming.Lab3.Spells;
using Itmo.ObjectOrientedProgramming.Lab3.VO;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests;

public class PlayerBoardModuleTests
{
    [Fact]
    public void TryAddEntity_ShouldNotAddMoreThanMaxLimit_WhenAddingMoreThanSevenCreatures()
    {
        // Arrange
        var board = new PlayerBoard();

        // Assert
        for (int i = 0; i < 7; i++)
        {
            Assert.True(board.TryAddEntity(new BattleAnalyst()));
        }

        Assert.False(board.TryAddEntity(new BattleAnalyst()));
        Assert.Equal(7, board.Creatures.Count);
    }

    [Fact]
    public void TryApplySpell_ShouldIncreaseAttack_WhenCastingStrengthPotionOnCreature()
    {
        // Arrange
        var board = new PlayerBoard();
        var creature = new BattleAnalyst();
        board.TryAddEntity(creature);

        // Act
        board.ApplySpell(new StrengthPotion(), creature);

        // Assert
        Assert.Equal(7, creature.Attack.Value);
    }

    [Fact]
    public void TryApplySpell_ShouldReturnShieldedCreature_WhenCastingProtectionAmulet()
    {
        // Arrange
        var board = new PlayerBoard();
        var creature = new BattleAnalyst();
        board.TryAddEntity(creature);

        // Act
        board.ApplySpell(new ProtectionAmulet(), creature);

        // Assert
        Assert.IsType<MagicShieldModifier>(board.Creatures[0]);
    }

    [Fact]
    public void TryApplyModifier_ShouldChangeCreatureType_WhenApplyingAttackMastery()
    {
        // Arrange
        var board = new PlayerBoard();
        var creature = new BattleAnalyst();
        board.TryAddEntity(creature);

        // Act
        board.ApplyModifier(creature, new AttackMasteryApplicator());

        // Assert
        Assert.IsType<AttackMasteryModifier>(board.Creatures[0]);
    }

    [Fact]
    public void TryCloneForBattle_ShouldCreateIndependentCopy_WhenModifyingClonedCreature()
    {
        // Arrange
        var board = new PlayerBoard();
        var creature = new BattleAnalyst();
        board.TryAddEntity(creature);
        PlayerBoard clone = board.CloneForBattle();

        // Act
        clone.Creatures[0].ModifyStats(new Attack(10), new Health(10));

        // Assert
        Assert.NotEqual(clone.Creatures[0].Attack, board.Creatures[0].Attack);
    }

    [Fact]
    public void TryCloneForBattle_ShouldCloneModifiers_WhenCreatureHasModifiers()
    {
        // Arrange
        var board = new PlayerBoard();
        var creature = new BattleAnalyst();
        board.TryAddEntity(creature);
        board.ApplyModifier(board.Creatures[0], new MagicShieldApplicator());

        // Act
        PlayerBoard clone = board.CloneForBattle();

        // Assert
        Assert.IsType<MagicShieldModifier>(clone.Creatures[0]);
    }

    [Fact]
    public void TryGetAttackingEntity_ShouldReturnRandomAliveCreature_WhenBoardContainsDeadAndAliveCreatures()
    {
        // Arrange
        var board = new PlayerBoard();
        var dead = new BattleAnalyst();
        dead.TakeDamage(new Attack(100));
        board.TryAddEntity(dead);
        board.TryAddEntity(new BattleAnalyst());

        // Act
        IEntity? attacker = board.TryGetAttackingEntity();

        // Assert
        Assert.NotNull(attacker);
        Assert.True(attacker.Health.Value > 0);
    }

    [Fact]
    public void TryGetDefendingEntity_ShouldReturnRandomAliveCreature_WhenBoardContainsDeadAndAliveCreatures()
    {
        // Arrange
        var board = new PlayerBoard();
        var dead = new BattleAnalyst();
        dead.TakeDamage(new Attack(100));
        board.TryAddEntity(dead);
        board.TryAddEntity(new AngryFighter());

        // Act
        IEntity? defender = board.TryGetDefendingEntity();

        // Assert
        Assert.NotNull(defender);
        Assert.True(defender.Health.Value > 0);
    }
}