using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

public class SettingsItemView
{
    public Label name;
    public Label description;
    public VisualElement interactiveElement;
    public SettingsElUI settingsElUI;
    public SettingsItemView(VisualElement visualElement)
    {
        name=visualElement.Q<Label>("Name");
        description=visualElement.Q<Label>("Description");
    }
    public void Bind()
    {
        name.text=settingsElUI.name.GetLocalizedString();
        description.text=settingsElUI.description.GetLocalizedString();
    }
}