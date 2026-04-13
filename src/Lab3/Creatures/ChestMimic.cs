using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab3.VO;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures;

public class ChestMimic : AbstractCreature
{
    public ChestMimic() : base(new Attack(1), new Health(1)) { }

    public override void AttackEntity(IEntity entity)
    {
        if (Attack.Value > 0 && Health.Value > 0)
        {
            Attack = new Attack(Math.Max(Attack.Value, entity.Attack.Value));
            Health = new Health(Math.Max(Health.Value, entity.Health.Value));

            base.AttackEntity(entity);
        }
    }
}