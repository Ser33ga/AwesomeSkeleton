using VContainer;
public class SavesPort
{
    [Inject] ISavesManager savesManager;
    [Inject] ISaverAndLoader saverAndLoaderFromJSON;
    public void InitializeSaves()
    {
        saverAndLoaderFromJSON.InitializeSavesFiles();
    }
    public void Save<T>(T data) where T:class,ISavable
    {
        savesManager.Save<T>(data);
    }
    public void Load<T>(ref T data) where T:class,ISavable
    {
        savesManager.Load<T>(ref data);
    } 
    public void RestoreDefaultSettings<T>(T data) where T : ISavable
    {
        savesManager.RestoreDefaultSettings<T>(data);
    }
}