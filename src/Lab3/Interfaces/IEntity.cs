using Itmo.ObjectOrientedProgramming.Lab3.VO;

namespace Itmo.ObjectOrientedProgramming.Lab3.Interfaces;

public interface IEntity
{
    Attack Attack { get; }

    Health Health { get; }

    void TakeDamage(Attack damage);

    void AttackEntity(IEntity entity);

    void ModifyStats(Attack attackDelta, Health healthDelta);

    void SetStats(Attack newAttack, Health newHealth);

    bool IsAlive { get; }

    IEntity Clone();
}