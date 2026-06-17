using VContainer;

public class SavesManager:ISavesManager
{
    [Inject] ISaveJsonSerialisable saveJsonSerialisable;
    [Inject] ISaverAndLoader saverAndLoader;
    public void Save<T>(T data) where T:class,ISavable
    {
        SavePayloadPreferences savePayloadPreferences=new SavePayloadPreferences(data.idSaveObj, data.idSaveGroupObj, saveJsonSerialisable.ToJson<T>(data));
        saverAndLoader.SaveData(savePayloadPreferences);
    }
    public void Load<T>(ref T data) where T:class,ISavable
    {
        SavePayloadPreferences savePayloadPreferences=new SavePayloadPreferences(data.idSaveObj, data.idSaveGroupObj, "");
        data=saverAndLoader.LoadData<T>(savePayloadPreferences);
    } 
    public void RestoreDefaultSettings<T>(T data) where T : ISavable
    {
        saverAndLoader.RestoreDefaultSettings<T>(data);
    }
}