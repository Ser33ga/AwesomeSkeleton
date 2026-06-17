using VContainer;
using System;
using UnityEngine;
using VContainer.Unity;
using Newtonsoft.Json;
public class ConfigFromJSONReader:IConfigReader
{
    [Inject] DataProvider dataProvider;
    public void ReadDataFromConfigs()
    {
        TextAsset textAssetBootConfig=Resources.Load<TextAsset>(ConfigPath.BootConfigPath);
        dataProvider.bootData = JsonConvert.DeserializeObject<BootData>(textAssetBootConfig.text);
        TextAsset textAssetSavesLocationConfig=Resources.Load<TextAsset>(ConfigPath.SavesLocationPath);
        dataProvider.savesLocationData = JsonConvert.DeserializeObject<SavesLocationData>(textAssetSavesLocationConfig.text);
        TextAsset textAssetGameDataConfig=Resources.Load<TextAsset>(ConfigPath.GameDataPath);
        dataProvider.gameData = JsonConvert.DeserializeObject<GameData>(textAssetGameDataConfig.text);
    }
}