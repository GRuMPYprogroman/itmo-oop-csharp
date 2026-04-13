using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab3.VO;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures;

public class BattleAnalyst : AbstractCreature
{
    private bool wasBuffed = false;

    public BattleAnalyst() : base(new Attack(2), new Health(4)) { }

    public override void AttackEntity(IEntity entity)
    {
        if (Attack.Value > 0 && Health.Value > 0 && !wasBuffed)
        {
            ModifyStats(new Attack(2), new Health(0));
            wasBuffed = true;

            base.AttackEntity(entity);
        }
        else
        {
            base.AttackEntity(entity);
        }
    }
}