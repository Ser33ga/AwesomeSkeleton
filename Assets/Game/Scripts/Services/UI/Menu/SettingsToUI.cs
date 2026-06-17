using VContainer;

public class SettingsToUI
{
    [Inject] SettingsPort settingsPort;
    public void GetSettingsFromUI(SettingsData data)
    {
        settingsPort.SetSettingsFromData(data);
    }
    public SettingsData GetUIFromSettings()
    {
        var settings=settingsPort.GetSettings();
        return settings;
    }
}