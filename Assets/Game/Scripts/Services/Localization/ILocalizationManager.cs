public interface ILocalizationManager
{
    public abstract void ApplyLanguageByCounter();
    public abstract void NextLanguage();
    public abstract void PreviousLanguage();
    public abstract void SetLanguage(string locale);
}