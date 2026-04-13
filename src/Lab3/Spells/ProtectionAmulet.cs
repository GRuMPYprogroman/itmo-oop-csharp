using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab3.ModifierApplicators;

namespace Itmo.ObjectOrientedProgramming.Lab3.Spells;

public class ProtectionAmulet : ISpell
{
    public IEntity Cast(IEntity target)
    {
        var applicator = new MagicShieldApplicator();

        return applicator.Apply(target);
    }
}