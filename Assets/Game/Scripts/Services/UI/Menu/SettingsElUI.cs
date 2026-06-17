using System.Collections.Generic;
using Unity.Properties;
using UnityEngine.UIElements;
using UnityEngine.Localization;
using UnityEngine.InputSystem;
[System.Serializable]
public class SettingsElUI
{
    public LocalizedString name;
    public LocalizedString description;
    [System.Serializable]
    public enum InteractiveElementType
    {
        Slider,
        Toggle,
        Enum,
        InputChangeButton
    }
    public InteractiveElementType interactiveElementType;
    public string dataBindingPath;
    public VisualTreeAsset rootElement;
    public VisualElement interactiveElement;
    public SliderOptions Slider;
    [System.Serializable]
    public class SliderOptions
    {
    public float Min;
    public float Max;
    public float Step;
    }
    public ToggleOptions Toggle;
    [System.Serializable]
    public class ToggleOptions
    {
    }
    public EnumOptions Enum;
    [System.Serializable]
    public class EnumOptions
    {
        public List<string> variants;
    }
    public InputOptions inputOptions;
    [System.Serializable]
    public class InputOptions
    {
        public InputAction action;
    }
}