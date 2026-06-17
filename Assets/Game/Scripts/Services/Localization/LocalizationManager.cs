using UnityEngine.Localization.Settings;
public class LocalizationManager:ILocalizationManager
{
    public int counter;   
    public void ApplyLanguageByCounter()
    {
        LocalizationSettings.SelectedLocale=LocalizationSettings.AvailableLocales.Locales[counter];
    }
    public void NextLanguage()
    {
        if (counter + 1 <= LocalizationSettings.AvailableLocales.Locales.Count)
        {
            counter+=1;
        } else
        {
            counter=0;
        }
    }
    public void PreviousLanguage()
    {
        if (counter -1 >=0)
        {
            counter-=1;
        } else
        {
            counter=LocalizationSettings.AvailableLocales.Locales.Count-1;
        }
    }
    public void SetLanguage(string locale)
    {
        LocalizationSettings.SelectedLocale=LocalizationSettings.AvailableLocales.GetLocale(locale);
    }
}