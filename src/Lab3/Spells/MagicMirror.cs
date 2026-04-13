using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab3.VO;

namespace Itmo.ObjectOrientedProgramming.Lab3.Spells;

public class MagicMirror : ISpell
{
    public IEntity Cast(IEntity target)
    {
        target.SetStats(
            new Attack(target.Health.Value),
            new Health(target.Attack.Value));

        return target;
    }
}