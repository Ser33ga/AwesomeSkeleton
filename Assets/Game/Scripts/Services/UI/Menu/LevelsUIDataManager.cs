using System.Collections.Generic;
using VContainer;
using UnityEngine;
using System.Linq;
public class LevelsUIDataManager
{
    [Inject] ConfigsPort portConfigs;
    [Inject] SavesPort portSaves;
    [Inject] LevelsDataManager levelsDataManager;
    public List<LevelDataUI> levelsDataUI;
    public void InitializeLevelsDataUI()
    {
        portSaves.Load<LevelsDataManager>(ref levelsDataManager);
    }
    public void InitializeLevelsUIAssets()
    {
        string stringPath=portConfigs.GetData<GameData>().pathToLevelsUIAssets;
        levelsDataUI=Resources.LoadAll<LevelDataUI>(stringPath).ToList<LevelDataUI>();

        for (int i=0; i<levelsDataManager.levelsData.Count(); i += 1)
        {
            levelsDataUI[i].levelData=levelsDataManager.levelsData[i];
        }
    }
}