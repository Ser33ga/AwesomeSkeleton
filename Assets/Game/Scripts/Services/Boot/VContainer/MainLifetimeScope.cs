using VContainer;
using VContainer.Unity;

public class MainLifetimeScope : LifetimeScope
{
    protected override void Configure(IContainerBuilder builder)
    {
        builder.RegisterEntryPoint<BootEntryPoint>(Lifetime.Scoped);
        builder.Register<IConfigReader, ConfigFromJSONReader>(Lifetime.Singleton);
        builder.Register<DataProvider>(Lifetime.Singleton);
        builder.Register<LifetimeScope>(Lifetime.Singleton);
        builder.Register<ConfigsPort>(Lifetime.Singleton);
        builder.Register<CDNPort>(Lifetime.Singleton);
        builder.Register<IAssetsDownloader, DownloaderAssets>(Lifetime.Singleton);
        builder.Register<ISavesManager, SavesManager>(Lifetime.Singleton);
        builder.Register<ISaverAndLoader, SaverAndLoaderFromJSON>(Lifetime.Singleton);
        builder.Register<ISaveJsonSerialisable, SaveJsonSerialisable>(Lifetime.Singleton);
        builder.Register<SavesPort>(Lifetime.Singleton);
        builder.RegisterComponent(FindAnyObjectByType<TestScript>());
        builder.Register<ISettingsManager, SettingsManager>(Lifetime.Singleton);
        builder.Register<SettingsAplyer>(Lifetime.Singleton);
        builder.Register<SettingsPort>(Lifetime.Singleton);
        builder.Register<AudioPort>(Lifetime.Singleton);
        builder.Register<IAudioManager, AudioManager>(Lifetime.Singleton);
        MonoBehaviourBootLinks monoBehaviourBootLinks=FindAnyObjectByType<MonoBehaviourBootLinks>();
        builder.RegisterComponent(monoBehaviourBootLinks.audioMixer);
        builder.RegisterComponent(monoBehaviourBootLinks.playerInput);
        builder.Register<IInputManager, InputManager>(Lifetime.Singleton);
        builder.Register<InputPort>(Lifetime.Singleton);
        builder.Register<SceneLoader>(Lifetime.Singleton);

    }
}
