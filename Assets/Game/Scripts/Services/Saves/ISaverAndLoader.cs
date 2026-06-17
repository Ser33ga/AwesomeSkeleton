using UnityEngine;

public interface ISaverAndLoader
{
    public abstract void InitializeSavesFiles();
    public abstract void SaveData(SavePayloadPreferences savePreferences);
    public abstract T LoadData<T>(SavePayloadPreferences savePreferences);
    public void RestoreDefaultSettings<T>(T data) where T:ISavable;
}
