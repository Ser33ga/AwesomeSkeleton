using UnityEngine;
public interface ISavesManager
{
    public abstract void Save<T>(T data)where T:class,ISavable;
    public abstract void Load<T>(ref T data)where T:class,ISavable;
    public void RestoreDefaultSettings<T>(T data) where T:ISavable;
}