using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UIElements;
[CreateAssetMenu(fileName = "LevelDataUI", menuName = "Scriptable Objects/LevelDataUI")]
public class LevelDataUI : ScriptableObject
{
    public LevelData levelData;
    public LocalizedString levelName;
    public LocalizedString description;
    public Sprite preview;
    public Sprite onLevelView;
}
