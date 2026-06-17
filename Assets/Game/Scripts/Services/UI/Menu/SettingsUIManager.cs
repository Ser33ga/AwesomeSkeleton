using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.Properties;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using VContainer;

public class SettingsUIManager:MonoBehaviour
{
    [Inject] SavesPort savesPort;
    [Inject] SettingsPort settingsPort;
    [Inject] InputPort inputPort;
    [Inject] SettingsToUI settingsToUI;
    private MenuUIController menuUIController;
    private VisualElement settingsMenuElement;
    public SettingsData settingsData=new SettingsData();
    public List<SettingsElUI> settingsElUIs;
    public ScrollView scrollView;
    public VisualElement rootList;
    public void Initialize(MenuUIController _menuUIController)
    {
        menuUIController=_menuUIController;
        settingsMenuElement=menuUIController.settingsMenuElement;
        settingsElUIs=menuUIController.settingsDataUI.settingsElUIs;
        scrollView=menuUIController.settingsMenuElement.Q<ScrollView>("SettingsList");
        rootList=menuUIController.settingsMenuElement.Q<VisualElement>("ListRoot");
    }
    public void CreateUXML()
    {
        rootList.dataSource=settingsData;
        for (int i=0; i<settingsElUIs.Count; i++)
        {
            var data=settingsElUIs[i];
            var root=menuUIController.settingsStringElement.CloneTree();
            rootList.Add(root);
            root.userData=new SettingsItemView(root);
            var view=(SettingsItemView)root.userData;
            if (data.interactiveElementType == SettingsElUI.InteractiveElementType.Slider)
            {
                var interactiveElement=menuUIController.settingsSlider.CloneTree();
                root.Add(interactiveElement);
                view.interactiveElement=interactiveElement;
                var slider=interactiveElement.Q<Slider>("InteractiveElement");
                slider.lowValue=data.Slider.Min;
                slider.highValue=data.Slider.Max;
                slider.pageSize=data.Slider.Step;
                var binding=new DataBinding
                {
                    dataSourcePath = new PropertyPath(data.dataBindingPath), bindingMode=BindingMode.TwoWay
                    
                };
                binding.MarkDirty();
                slider.SetBinding("value", binding);
            }
            if (data.interactiveElementType == SettingsElUI.InteractiveElementType.Toggle)
            {
                var interactiveElement=menuUIController.settingsToggle.CloneTree();
                root.Add(interactiveElement);
                view.interactiveElement=interactiveElement;
                var toggle=interactiveElement.Q<Toggle>("InteractiveElement");
                var binding=new DataBinding
                {
                    dataSourcePath = new PropertyPath(data.dataBindingPath), bindingMode=BindingMode.TwoWay
                    
                };
                binding.MarkDirty();
                toggle.SetBinding("value", binding);
            }
            if (data.interactiveElementType == SettingsElUI.InteractiveElementType.Enum)
            {
                var interactiveElement=menuUIController.settingsEnum.CloneTree();
                root.Add(interactiveElement);
                view.interactiveElement=interactiveElement;
                var enumer=interactiveElement.Q<EnumField>("InteractiveElement");
                var binding=new DataBinding
                {
                    dataSourcePath = new PropertyPath(data.dataBindingPath), bindingMode=BindingMode.TwoWay
                    
                };
                binding.MarkDirty();
                enumer.SetBinding("value", binding);
            }
            if (data.interactiveElementType == SettingsElUI.InteractiveElementType.InputChangeButton)
            {
                var interactiveElement=menuUIController.settingsInputBinding.CloneTree();
                root.Add(interactiveElement);
                view.interactiveElement=interactiveElement;
                var inputBinding=interactiveElement.Q<Button>("InteractiveElement");
                inputBinding.clicked += async () => await BindInput(data.inputOptions.action);
            }
        }
    }
    public async Task BindInput(InputAction action)
    {
        ShowBindingScreen();
        await inputPort.RebuildBinding(action);
        HideBindingScreen();
        rootList.Clear();
        CreateUXML();
    }

    public void SaveSettings()
    {
        settingsToUI.GetSettingsFromUI(settingsData);
        inputPort.SaveBindingOvverides();
        settingsData=settingsToUI.GetUIFromSettings();
        rootList.Clear();
        CreateUXML();
    }  
    public void LoadSettings()
    {
        settingsData=settingsToUI.GetUIFromSettings();
        inputPort.LoadBindingOvverides();
        rootList.Clear();
        CreateUXML();
    }
    public void RestoreDefaultSettings()
    {
        settingsPort.RestoreDefaultSettings();
        settingsData=settingsPort.GetSettings();
        inputPort.ResetBindingOvverides();
        rootList.Clear();
        CreateUXML();
    }
    public void ShowBindingScreen()
    {
        
    }
    public void HideBindingScreen()
    {
        
    }
    public void GetSettingsFromUI()
    {
        
    }
    public void GetUIFromSettings()
    {
        
    }
}