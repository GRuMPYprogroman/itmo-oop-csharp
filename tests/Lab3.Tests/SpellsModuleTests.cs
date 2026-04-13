using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab3.Modifiers;
using Itmo.ObjectOrientedProgramming.Lab3.Spells;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests;

public class SpellsModuleTests
{
    [Fact]
    public void TryCastStrengthPotion_ShouldIncreaseAttack_WhenUsedOnCreature()
    {
        // Arrange
        var creature = new BattleAnalyst();
        var spell = new StrengthPotion();

        // Act
        spell.Cast(creature);

        // Assert
        Assert.Equal(7, creature.Attack.Value); // 2 + 5
    }

    [Fact]
    public void TryCastEndurancePotion_ShouldIncreaseHealth_WhenUsedOnCreature()
    {
        // Arrange
        var creature = new BattleAnalyst();
        var spell = new EndurancePotion();

        // Act
        spell.Cast(creature);

        // Assert
        Assert.Equal(9, creature.Health.Value); // 4 + 5
    }

    [Fact]
    public void TryCastMagicMirror_ShouldSwapStats_WhenUsedOnCreature()
    {
        // Arrange
        var creature = new BattleAnalyst(); // 2/4
        var spell = new MagicMirror();

        // Act
        spell.Cast(creature);

        // Assert
        Assert.Equal(4, creature.Attack.Value);
        Assert.Equal(2, creature.Health.Value);
    }

    [Fact]
    public void TryCastProtectionAmulet_ShouldReturnShieldedCreature_WhenApplied()
    {
        // Arrange
        var creature = new BattleAnalyst();
        var spell = new ProtectionAmulet();

        // Act
        IEntity result = spell.Cast(creature);

        // Assert
        Assert.IsType<MagicShieldModifier>(result);
    }
}