using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab3.Modifiers;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests;

public class FactoryAndCatalogModuleTests
{
    [Fact]
    public void TryCreateCreature_ShouldApplyMagicShield_WhenUsingEntityFactoryWithSetBuilder()
    {
        // Arrange
        var factory = new EntityFactory(
            () => new BattleAnalyst(),
            builder => builder.WithMagicShield());

        // Act
        IEntity creature = factory.Create();

        // Assert
        Assert.IsType<MagicShieldModifier>(creature);
    }

    [Fact]
    public void TryCreateCreature_ShouldApplyAttackMastery_WhenExtendingFactoryWithAdditionalConfiguration()
    {
        // Arrange
        var baseFactory = new EntityFactory(
            () => new BattleAnalyst(),
            builder => builder.WithMagicShield());

        IEntityFactory enhanced = baseFactory.WithAdditionalConfiguration(
            builder => builder.WithAttackMastery());

        // Act
        IEntity creature = enhanced.Create();

        // Assert
        Assert.IsType<AttackMasteryModifier>(creature);
    }

    [Fact]
    public void TryCreateCreature_ShouldReturnAllRegisteredCreatures_WhenUsingDefaultCatalog()
    {
        // Arrange
        var catalog = new CreatureFactoriesCatalog();

        // Act
        catalog.RegisterDefault();

        // Assert
        Assert.NotNull(catalog.TryCreate(typeof(BattleAnalyst)));
        Assert.NotNull(catalog.TryCreate(typeof(AngryFighter)));
        Assert.NotNull(catalog.TryCreate(typeof(ChestMimic)));
        Assert.NotNull(catalog.TryCreate(typeof(ImmortalHorror)));
        Assert.NotNull(catalog.TryCreate(typeof(AmuletMaster)));
    }

    [Fact]
    public void TryCreateCreature_ShouldReturnNull_WhenCreatureIsNotRegistered()
    {
        // Arrange
        var catalog = new CreatureFactoriesCatalog();

        // Assert
        Assert.Null(catalog.TryCreate(typeof(Battle)));
    }

    [Fact]
    public void TryCreateCreature_ShouldHaveAttackMasteryModifier_WhenCreatingAmuletMaster()
    {
        // Arrange
        var catalog = new CreatureFactoriesCatalog();
        catalog.RegisterDefault();

        // Act
        IEntity? master = catalog.TryCreate(typeof(AmuletMaster));

        // Assert
        Assert.IsType<AttackMasteryModifier>(master);
    }
}