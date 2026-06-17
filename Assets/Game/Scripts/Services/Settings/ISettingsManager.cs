public interface ISettingsManager
{
    public abstract void SetNewData(SettingsData data);
    public abstract void ApplySettingsData(SettingsData settingsData);
    public abstract void LoadSettingsFromSave();
    public abstract void SaveSettingsFromSave();
    public abstract void RestoreDefaultSettings();
    public SettingsData settingsData{get;set;}
}