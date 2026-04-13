using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab3.Modifiers;

namespace Itmo.ObjectOrientedProgramming.Lab3.ModifierApplicators;

public class AttackMasteryApplicator : IModifierApplicator
{
    public IEntity Apply(IEntity creature)
    {
        return new AttackMasteryModifier(creature);
    }
}