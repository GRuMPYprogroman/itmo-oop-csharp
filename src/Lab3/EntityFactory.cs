using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab3;

public class EntityFactory : IEntityFactory
{
    private readonly Func<AbstractCreature> baseCreatureFactory;
    private readonly Action<IEntityBuilder>? configuration;

    public EntityFactory(
        Func<AbstractCreature> baseCreatureFactory,
        Action<IEntityBuilder>? configuration = null)
    {
        this.baseCreatureFactory = baseCreatureFactory;
        this.configuration = configuration;
    }

    public IEntity Create()
    {
        var builder = new EntityBuilder(baseCreatureFactory);

        configuration?.Invoke(builder);

        return builder.Build();
    }

    public IEntityFactory WithAdditionalConfiguration(Action<IEntityBuilder> additionalConfig)
    {
        Action<IEntityBuilder> combinedConfig = builder =>
        {
            configuration?.Invoke(builder);
            additionalConfig?.Invoke(builder);
        };

        return new EntityFactory(baseCreatureFactory, combinedConfig);
    }
}