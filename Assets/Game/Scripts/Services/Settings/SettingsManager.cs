using VContainer;

public class SettingsManager:ISettingsManager
{
    [Inject] SavesPort savesPort;
    [Inject] SettingsAplyer settingsAplyer;
    public SettingsData settingsData
    {
        get
        {
            return _settingsData;
        }
        set
        {
            _settingsData=value;
        }
    }
    private SettingsData _settingsData=new SettingsData();
    public void SetNewData(SettingsData data)
    {
        settingsData=data;
    }
    public void ApplySettingsData(SettingsData settingsData)
    {
        settingsAplyer.ApplySettingsData(settingsData);
    }
    public void LoadSettingsFromSave()
    {
        savesPort.Load<SettingsData>(ref _settingsData);
    }
    public void SaveSettingsFromSave()
    {
        savesPort.Save<SettingsData>(settingsData);
    }
    public void RestoreDefaultSettings()
    {
        savesPort.RestoreDefaultSettings<SettingsData>(settingsData);
        savesPort.Load<SettingsData>(ref _settingsData);
    }
}