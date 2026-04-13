using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab3.VO;

namespace Itmo.ObjectOrientedProgramming.Lab3.Spells;

public class StrengthPotion : ISpell
{
    public IEntity Cast(IEntity target)
    {
        target.ModifyStats(
            new Attack(5),
            new Health(0));

        return target;
    }
}