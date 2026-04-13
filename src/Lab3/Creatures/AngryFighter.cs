using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab3.VO;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures;

public class AngryFighter : AbstractCreature
{
    private bool wasBuffed = false;

    public AngryFighter() : base(new Attack(1), new Health(6)) { }

    public override void TakeDamage(Attack damage)
    {
        if (!wasBuffed)
        {
            base.TakeDamage(damage);

            if (Health.Value > 0)
            {
                ModifyStats(Attack, new Health(0));
            }

            wasBuffed = true;
        }
        else
        {
            base.TakeDamage(damage);
        }
    }
}