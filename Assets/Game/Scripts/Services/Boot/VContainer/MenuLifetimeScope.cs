using VContainer;
using VContainer.Unity;
using UnityEngine;
public class MenuLifetimeScope : LifetimeScope
{
    protected override void Configure(IContainerBuilder builder)
    {
        builder.RegisterEntryPoint<MenuEntryPoint>(Lifetime.Scoped);
        builder.Register<QuitGame>(Lifetime.Singleton);
        builder.RegisterComponent(FindAnyObjectByType<MenuUIController>());
        builder.Register<LevelsUIDataManager>(Lifetime.Singleton);
        builder.Register<LevelsDataManager>(Lifetime.Singleton);
        builder.Register<LevelsUIGenerator>(Lifetime.Singleton);
        builder.Register<LevelLoaderFromUI>(Lifetime.Singleton);
        SettingsUIManager manager=FindAnyObjectByType<SettingsUIManager>();
        builder.RegisterComponent(manager);
        builder.Register<SettingsToUI>(Lifetime.Singleton);
    }
}
