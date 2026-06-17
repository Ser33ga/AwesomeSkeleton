using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using VContainer;
public class SaverAndLoaderFromJSON:ISaverAndLoader
{
    [Inject]public ISaveJsonSerialisable saveJsonSerialisable;
    [Inject]public ConfigsPort configsPort;
    public Dictionary<string, string> jsonSaveGroups=new Dictionary<string, string>()
    {
        {"example","ExampleDefaultSave.json"},
        {"Settings", "SettingsDefault.json"}, 
        {"levelsData","ExampleLevelsDataSave.json"},      
    }; //{nameGroup,nameOfFile}W
    public void InitializeSavesFiles()
    {
        foreach (string value in jsonSaveGroups.Values)
        {
            if (!File.Exists(Path.Combine(Application.persistentDataPath, value)))
            {
                SavesLocationData savesLocationData=configsPort.GetData<SavesLocationData>();
                TextAsset text=Resources.Load<TextAsset>(savesLocationData.jsonDefaultSaveGroupsPathes[value]);
                File.WriteAllText(Path.Combine(Application.persistentDataPath, value), text.text);
            }
        }
    }
    public void RestoreDefaultSettings<T>(T data) where T:ISavable
    {
        string value=jsonSaveGroups[data.idSaveGroupObj];
        SavesLocationData savesLocationData=configsPort.GetData<SavesLocationData>();
        TextAsset text=Resources.Load<TextAsset>(savesLocationData.jsonDefaultSaveGroupsPathes[value]);
        File.WriteAllText(Path.Combine(Application.persistentDataPath, value), text.ToString());
    }
    public void SaveData(SavePayloadPreferences savePreferences)
    {
        string path = Path.Combine(Application.persistentDataPath,jsonSaveGroups[savePreferences.idSaveGroup]);
        JObject obj=JObject.Parse(File.ReadAllText(path));
        JToken payloadToken = JToken.Parse(savePreferences.jsonPayload);
        obj[savePreferences.idSave]=payloadToken;
        File.WriteAllText(path, obj.ToString());
    }
    public T LoadData<T>(SavePayloadPreferences savePreferences)
    {
        string path = Path.Combine(Application.persistentDataPath,jsonSaveGroups[savePreferences.idSaveGroup]);
        JObject obj=JObject.Parse(File.ReadAllText(path));
        JToken returnContent = obj[savePreferences.idSave];
        return saveJsonSerialisable.FromJson<T>(returnContent.ToString());
    }
}