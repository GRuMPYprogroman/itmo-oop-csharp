using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab3.VO;

namespace Itmo.ObjectOrientedProgramming.Lab3.Spells;

public class EndurancePotion : ISpell
{
    public IEntity Cast(IEntity target)
    {
        target.ModifyStats(
            new Attack(0),
            new Health(5));

        return target;
    }
}