using Itmo.ObjectOrientedProgramming.Lab3.VO;

namespace Itmo.ObjectOrientedProgramming.Lab3.Interfaces;

public interface IEntityBuilder
{
    IEntityBuilder WithBaseCreature(Func<AbstractCreature> creatureFactory);

    IEntityBuilder WithMagicShield();

    IEntityBuilder WithAttackMastery();

    IEntityBuilder WithStatsModification(Attack attackDelta, Health healthDelta);

    IEntity Build();
}