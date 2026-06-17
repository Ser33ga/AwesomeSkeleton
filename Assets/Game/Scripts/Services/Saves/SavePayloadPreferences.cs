public class SavePayloadPreferences
{
    public string idSave{get;set;}
    public string idSaveGroup{get;set;}
    public string jsonPayload{get;set;}
    public SavePayloadPreferences(string _idSave, string _idSaveGroup, string _jsonPayload)
    {
        idSave=_idSave;
        idSaveGroup=_idSaveGroup;
        jsonPayload=_jsonPayload;
    }
}