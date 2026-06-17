using UnityEngine;
using UnityEngine.UIElements;
using VContainer;
public class MenuUIController : MonoBehaviour
{
    [Inject] QuitGame quitGame;
    [Inject] LevelsUIGenerator levelsUIGenerator;
    [Inject] SettingsUIManager settingsUIManager;
    [SerializeField] private UIDocument rootDocument;
    [SerializeField] public VisualTreeAsset LevelUIAsset;
    [SerializeField] public VisualTreeAsset LevelUIAssetClosed;
    [SerializeField] public VisualTreeAsset LevelUIAssetFull;
    private VisualElement rootElement;
    private VisualElement mainMenuElement;
    public VisualElement settingsMenuElement;
    public VisualElement levelChoosingElement;
    private VisualElement leaveGameElement;
    public VisualElement levelFullViewElement;
    [SerializeField] public VisualTreeAsset settingsStringElement;
    [SerializeField] public VisualTreeAsset settingsSlider;
    [SerializeField] public VisualTreeAsset settingsToggle;
    [SerializeField] public VisualTreeAsset settingsEnum;
    [SerializeField] public VisualTreeAsset settingsInputBinding;
    [SerializeField] public SettingsDataUI settingsDataUI;

    public void Initialize()
    {
        rootElement=rootDocument.rootVisualElement;
        mainMenuElement=rootElement.Q<TemplateContainer>("MainMenu");
        settingsMenuElement=rootElement.Q<TemplateContainer>("SettingsMenu");
        levelChoosingElement=rootElement.Q<TemplateContainer>("ChooseLVLMenu");
        leaveGameElement=rootElement.Q<TemplateContainer>("LeaveGameMenu");
        levelFullViewElement=rootElement.Q<TemplateContainer>("LevelFullView");

        mainMenuElement.Q<Button>("LeaveGameBTN").clicked += OpenLeavingGame;
        mainMenuElement.Q<Button>("SettingsBTN").clicked += OpenSettings;
        mainMenuElement.Q<Button>("ChooseLVLBTN").clicked += OpenChoosingLVL;

        settingsMenuElement.Q<Button>("BackToMenu").clicked += OpenMenu;
        settingsMenuElement.Q<Button>("BackToMenu").clicked += settingsUIManager.SaveSettings;
        settingsMenuElement.Q<Button>("SaveSettings").clicked += settingsUIManager.SaveSettings;
        settingsMenuElement.Q<Button>("ResetSettings").clicked += settingsUIManager.RestoreDefaultSettings;

        levelChoosingElement.Q<Button>("BackToMenu").clicked += OpenMenu;

        leaveGameElement.Q<Button>("BackToMenu").clicked += OpenMenu;
        leaveGameElement.Q<Button>("LeaveGame").clicked += LeaveGame;

        levelFullViewElement.Q<Button>("BackToMenu").clicked += OpenMenu;

        levelsUIGenerator.Initialize(this);
        settingsUIManager.Initialize(this);
    }
    public void OpenBaseMenu()
    {
        OpenMenu();
    }

    public void ChooseScreen(VisualElement element)
    {
        mainMenuElement.style.display = DisplayStyle.None;
        settingsMenuElement.style.display = DisplayStyle.None;
        levelChoosingElement.style.display = DisplayStyle.None;
        leaveGameElement.style.display = DisplayStyle.None;
        levelFullViewElement.style.display = DisplayStyle.None;

        element.style.display = DisplayStyle.Flex;
    }

    public void OpenSettings()
    {
        settingsUIManager.LoadSettings();
        ChooseScreen(settingsMenuElement);
        
    }
    public void OpenMenu()
    {
        ChooseScreen(mainMenuElement);
    }
    public void OpenChoosingLVL()
    {
        levelsUIGenerator.GenerateUXMLPreview();
        ChooseScreen(levelChoosingElement);
    }
    public void OpenLeavingGame()
    {
        ChooseScreen(leaveGameElement);
    }
    public void OpenFullLevel(LevelItemView levelItemView)
    {
        levelsUIGenerator.GenerateUXMLFull(levelItemView);
        ChooseScreen(levelFullViewElement);
    }
    public void LeaveGame()
    {
        quitGame.Quit();
    }

    public void GenerateUXMLLevels()
    {
        
    }
    
}
