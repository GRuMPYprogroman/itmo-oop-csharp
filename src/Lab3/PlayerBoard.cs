using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;
using System.Security.Cryptography;

namespace Itmo.ObjectOrientedProgramming.Lab3;

public class PlayerBoard
{
    private const int _maxCreatures = 7;
    private readonly List<IEntity> _entities = new List<IEntity>();

    public IReadOnlyList<IEntity> Creatures => _entities;

    public bool TryAddEntity(IEntity entity)
    {
        if (_entities.Count >= _maxCreatures)
            return false;

        _entities.Add(entity);

        return true;
    }

    public bool TryRemoveEntity(IEntity entity)
    {
        if (!_entities.Remove(entity))
            return false;

        return true;
    }

    public IEntity? TryGetAttackingEntity()
    {
        var validTargets = _entities.Where(c => c.IsAlive && c.Attack.Value > 0).ToList();

        if (validTargets.Count == 0)
            return null;

        int min = 0;
        int max = validTargets.Count;

        return validTargets[RandomNumberGenerator.GetInt32(min, max)];
    }

    public IEntity? TryGetDefendingEntity()
    {
        var validTargets = _entities.Where(c => c.IsAlive).ToList();

        if (validTargets.Count == 0)
            return null;

        int min = 0;
        int max = validTargets.Count;

        return validTargets[RandomNumberGenerator.GetInt32(min, max)];
    }

    public void ApplySpell(ISpell spell, IEntity entity)
    {
        int index = _entities.FindIndex(c => c == entity);

        if (index == -1)
            return;

        _entities[index] = spell.Cast(_entities[index]);
    }

    public void ApplyModifier(IEntity entity, IModifierApplicator applicator)
    {
        int index = _entities.FindIndex(c => c == entity);

        if (index == -1)
            return;

        _entities[index] = applicator.Apply(_entities[index]);
    }

    public bool HasAliveCreatures() => _entities.Any(c => c.IsAlive);

    public bool HasAttackingCreatures() => _entities.Any(c => c.IsAlive && c.Attack.Value > 0);

    public PlayerBoard CloneForBattle()
    {
        var clone = new PlayerBoard();

        foreach (IEntity entity in _entities)
        {
            clone.TryAddEntity(entity.Clone());
        }

        return clone;
    }
}