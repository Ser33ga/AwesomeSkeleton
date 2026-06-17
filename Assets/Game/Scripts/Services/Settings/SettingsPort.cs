using VContainer;

public class SettingsPort
{
    [Inject] ISettingsManager settingsManager;
    public void LoadSettingsFromSave()
    {
        settingsManager.LoadSettingsFromSave();
    }
    public void SaveSettingsFromSave()
    {
        settingsManager.SaveSettingsFromSave();
    }
    public void RestoreDefaultSettings()
    {
        settingsManager.RestoreDefaultSettings();
    }
    public void SetSettingsFromData(SettingsData data)
    {
        settingsManager.SetNewData(data);
        settingsManager.ApplySettingsData(data);
        SaveSettingsFromSave();
    }
    public SettingsData GetSettings()
    {
        return settingsManager.settingsData;
    }

}