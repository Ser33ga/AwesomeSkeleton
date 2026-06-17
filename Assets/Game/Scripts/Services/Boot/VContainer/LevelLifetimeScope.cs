using VContainer;
using VContainer.Unity;

public class LevelLifetimeScope : LifetimeScope
{
    protected override void Configure(IContainerBuilder builder)
    {
        builder.RegisterEntryPoint<LevelEntryPoint>(Lifetime.Scoped);
        builder.RegisterComponent(FindAnyObjectByType<BlocksEnergyManager>());
    }
}
