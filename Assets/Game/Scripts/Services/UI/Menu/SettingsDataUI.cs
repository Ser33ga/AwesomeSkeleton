using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UIElements;
[CreateAssetMenu(fileName = "SettingsDataUI", menuName = "Scriptable Objects/SettingsDataUI")]
public class SettingsDataUI : ScriptableObject
{
    public List<SettingsElUI> settingsElUIs;
}