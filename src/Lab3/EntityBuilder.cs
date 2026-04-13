using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab3.ModifierApplicators;
using Itmo.ObjectOrientedProgramming.Lab3.VO;

namespace Itmo.ObjectOrientedProgramming.Lab3;

public class EntityBuilder : IEntityBuilder
{
    private readonly List<IModifierApplicator> _modifiers = new();
    private Func<IEntity> _creatureFactory;
    private Attack attackDelta = new Attack(0);
    private Health healthDelta = new Health(0);

    public EntityBuilder(Func<IEntity> creatureFactory)
    {
        _creatureFactory = creatureFactory;
    }

    public IEntityBuilder WithBaseCreature(Func<AbstractCreature> creatureFactory)
    {
        _creatureFactory = creatureFactory;
        return this;
    }

    public IEntityBuilder WithMagicShield()
    {
        _modifiers.Add(new MagicShieldApplicator());
        return this;
    }

    public IEntityBuilder WithAttackMastery()
    {
        _modifiers.Add(new AttackMasteryApplicator());
        return this;
    }

    public IEntityBuilder WithStatsModification(Attack attackDelta, Health healthDelta)
    {
        this.attackDelta += attackDelta;
        this.healthDelta += healthDelta;
        return this;
    }

    public IEntity Build()
    {
        IEntity creature = _creatureFactory();

        if (attackDelta.Value != 0 || healthDelta.Value != 0)
        {
            creature.ModifyStats(attackDelta, healthDelta);
        }

        foreach (IModifierApplicator modifier in _modifiers)
        {
            creature = modifier.Apply(creature);
        }

        return creature;
    }
}