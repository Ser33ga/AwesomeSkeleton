using VContainer;

public class LocalizationPort
{
    [Inject] ILocalizationManager localizationManager;
    public void ApplyLanguageByCounter()
    {
        localizationManager.ApplyLanguageByCounter();
    }
    public void NextLanguage()
    {
        localizationManager.NextLanguage();
    }
    public void PreviousLanguage()
    {
        localizationManager.PreviousLanguage();
    }
    public void SetLanguage(string locale)
    {
        localizationManager.SetLanguage(locale);
    }
}