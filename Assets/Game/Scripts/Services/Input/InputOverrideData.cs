[System.Serializable]
public class InputOverrideData:ISavable
{
    public string idSaveObj{get => _idSaveObj;
    set => _idSaveObj = value;}
    public string idSaveGroupObj{get => _idSaveGroupObj;
    set => _idSaveGroupObj = value;}
    public string _idSaveObj="main";
    public string _idSaveGroupObj="example";
    public string overrideString="sadasd";
}