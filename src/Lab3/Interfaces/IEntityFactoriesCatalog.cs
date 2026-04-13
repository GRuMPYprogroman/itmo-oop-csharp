namespace Itmo.ObjectOrientedProgramming.Lab3.Interfaces;

// Интерфейс репозитория
public interface IEntityFactoriesCatalog
{
    IEntity? TryCreate(Type type);

    void Register(Type type, IEntityFactory factory);

    void Unregister(Type type);

    void UpdateEntry(Type type, IEntityFactory factory);
}