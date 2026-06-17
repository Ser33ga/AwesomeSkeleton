using System.Collections.Generic;
[System.Serializable]
public class LevelsDataManager:ISavable
{
    public string idSaveObj{get => _idSaveObj;
    set => _idSaveObj = value;}
    public string idSaveGroupObj{get => _idSaveGroupObj;
    set => _idSaveGroupObj = value;}
    public string _idSaveObj="levels";
    public string _idSaveGroupObj="levelsData";
    public List<LevelData> levelsData=new List<LevelData>();
}