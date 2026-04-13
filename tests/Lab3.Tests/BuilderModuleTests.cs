using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab3.Modifiers;
using Itmo.ObjectOrientedProgramming.Lab3.VO;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests;

public class BuilderModuleTests
{
    [Fact]
    public void TryBuildComplexCreature_ShouldCombineStatsAndModifiers_WhenUsingBuilder()
    {
        // Arrange
        var builder = new EntityBuilder(() => new BattleAnalyst());

        // Act
        IEntity creature = builder
            .WithStatsModification(new Attack(10), new Health(10))
            .WithMagicShield()
            .WithAttackMastery()
            .Build();

        // Assert
        Assert.Equal(12, creature.Attack.Value);
        Assert.Equal(14, creature.Health.Value);
        Assert.IsType<AttackMasteryModifier>(creature);
    }
}