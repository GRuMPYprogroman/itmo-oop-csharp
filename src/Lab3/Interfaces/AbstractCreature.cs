using Itmo.ObjectOrientedProgramming.Lab3.VO;

namespace Itmo.ObjectOrientedProgramming.Lab3.Interfaces;

public abstract class AbstractCreature : IEntity
{
    protected AbstractCreature(Attack attack, Health health)
    {
        Attack = attack;
        Health = health;
    }

    public Health Health { get; protected set; }

    public Attack Attack { get; protected set; }

    public bool IsAlive => Health.Value > 0;

    public virtual void AttackEntity(IEntity entity)
    {
        entity.TakeDamage(Attack);
    }

    public virtual void TakeDamage(Attack damage)
    {
        Health = new Health(Math.Max(0, Health.Value - damage.Value));
    }

    public virtual IEntity Clone()
    {
        return (AbstractCreature)MemberwiseClone();
    }

    public void ModifyStats(Attack attackDelta, Health healthDelta)
    {
        Attack = new Attack(Attack.Value + attackDelta.Value);
        Health = new Health(Health.Value + healthDelta.Value);
    }

    public void SetStats(Attack newAttack, Health newHealth)
    {
        Attack = newAttack;
        Health = newHealth;
    }
}