using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab3.VO;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures;

public class ImmortalHorror : AbstractCreature
{
    private bool hasRebirthed = false;

    public ImmortalHorror() : base(new Attack(4), new Health(4)) { }

    public override void TakeDamage(Attack damage)
    {
        base.TakeDamage(damage);

        if (Health.Value == 0 && !hasRebirthed)
        {
            ModifyStats(new Attack(0), new Health(1));
            hasRebirthed = true;
        }
    }
}