using UnityEngine;
using VContainer;
using VContainer.Unity;
using Cysharp.Threading.Tasks;
using System.Threading;

public class BootEntryPoint: IAsyncStartable
{
    [Inject] ConfigsPort configsPort;
    [Inject] CDNPort cDNPort;
    [Inject] SavesPort savesPort;
    [Inject] SettingsPort settingsPort;
    [Inject] TestScript testScript;
    [Inject] SceneLoader sceneLoader;

    public async UniTask StartAsync(CancellationToken token = default)
    {
        configsPort.ReadData();

        await cDNPort.InitializeAdressables();
        await cDNPort.CheckAndDownloadAssets(LabelAddressablesNames.coreName);

        savesPort.InitializeSaves();
        settingsPort.LoadSettingsFromSave();

        BootData data=configsPort.GetData<BootData>();
        await sceneLoader.LoadMenuFromBoot(data.sceneMenuName, data.sceneBootName);

        settingsPort.SetSettingsFromData(settingsPort.GetSettings());
    }
}
