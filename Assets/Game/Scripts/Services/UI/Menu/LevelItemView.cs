using UnityEngine;
using UnityEngine.UIElements;

public class LevelItemView
{
    public Label idLevel;
    public Label nameLevel;
    public Image previewImage;
    public LevelDataUI levelDataUI;
    public LevelItemView(VisualElement visualElement)
    {
        idLevel=visualElement.Q<Label>("Id");
        nameLevel=visualElement.Q<Label>("Name");
        previewImage=visualElement.Q<Image>("PreviewImage");
    }
    public void Bind()
    {
        idLevel.text=levelDataUI.levelData.id.ToString();
        nameLevel.text=levelDataUI.levelName.GetLocalizedString();
        previewImage.image=levelDataUI.preview.texture;
    }
    public void Unbing()
    {
    }
}