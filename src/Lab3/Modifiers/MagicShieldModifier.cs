using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab3.VO;

namespace Itmo.ObjectOrientedProgramming.Lab3.Modifiers;

public sealed class MagicShieldModifier : IEntity
{
    private readonly IEntity _inner;
    private bool _shieldActive = true;

    public MagicShieldModifier(IEntity inner, bool shieldActive = true)
    {
        _inner = inner;
        _shieldActive = shieldActive;
    }

    public void TakeDamage(Attack damage)
    {
        if (_shieldActive) _shieldActive = false;
        else _inner.TakeDamage(damage);
    }

    public void AttackEntity(IEntity entity)
    {
        _inner.AttackEntity(entity);
    }

    public void ModifyStats(Attack attackDelta, Health healthDelta)
    {
        _inner.ModifyStats(attackDelta, healthDelta);
    }

    public void SetStats(Attack newAttack, Health newHealth)
    {
        _inner.ModifyStats(newAttack, newHealth);
    }

    public bool IsAlive => _inner.IsAlive;

    public Attack Attack => _inner.Attack;

    public Health Health => _inner.Health;

    public IEntity Clone()
    {
        IEntity clonedInner = _inner.Clone();

        return new MagicShieldModifier(clonedInner, _shieldActive);
    }
}