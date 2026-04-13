using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab3.Modifiers;

namespace Itmo.ObjectOrientedProgramming.Lab3.ModifierApplicators;

public class MagicShieldApplicator : IModifierApplicator
{
    public IEntity Apply(IEntity creature)
    {
        return new MagicShieldModifier(creature);
    }
}