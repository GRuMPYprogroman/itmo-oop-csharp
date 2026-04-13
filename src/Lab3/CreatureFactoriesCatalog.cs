using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab3;

// Реализация репозитория, возвращающего фабрику для заданного существа
public class CreatureFactoriesCatalog : IEntityFactoriesCatalog
{
    private readonly Dictionary<Type, IEntityFactory> _factories = new();

    public void Register(Type type, IEntityFactory factory)
    {
        if (!typeof(IEntity).IsAssignableFrom(type))
            return;

        _factories.TryAdd(type, factory);
    }

    public void Unregister(Type type)
    {
        _factories.Remove(type);
    }

    public IEntity? TryCreate(Type type)
    {
        if (!_factories.TryGetValue(type, out IEntityFactory? factory))
            return null;

        return factory.Create();
    }

    public void UpdateEntry(Type type, IEntityFactory factory)
    {
        if (!_factories.TryGetValue(type, out IEntityFactory? oldFactory))
            return;

        _factories[type] = factory;
    }

    public void RegisterDefault()
    {
        Register(
            typeof(BattleAnalyst),
            new EntityFactory(() => new BattleAnalyst()));

        Register(
            typeof(AngryFighter),
            new EntityFactory(() => new AngryFighter()));

        Register(
            typeof(ChestMimic),
            new EntityFactory(() => new ChestMimic()));

        Register(
            typeof(ImmortalHorror),
            new EntityFactory(() => new ImmortalHorror()));

        Register(
            typeof(AmuletMaster),
            new EntityFactory(
                () => new AmuletMaster(),
                builder => builder.WithMagicShield().WithAttackMastery()));
    }
}