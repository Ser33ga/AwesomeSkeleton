using VContainer;
using UnityEngine;
using UnityEngine.UIElements;
public class LevelsUIGenerator
{
    [Inject] LevelsUIDataManager levelsUIDataManager;
    [Inject] LevelLoaderFromUI levelLoaderFromUI;
    private MenuUIController menuUIController;
    public ScrollView listView;
    public VisualElement grid;
    public void Initialize(MenuUIController _menuUIController)
    {
        menuUIController=_menuUIController;
        listView=menuUIController.levelChoosingElement.Q<ScrollView>("LevelsToChoose");
        grid=menuUIController.levelChoosingElement.Q<VisualElement>("LevelsGrid");
    }
    public void GenerateUXMLPreview()
    {
        grid.Clear();

        for (int i=0; i<levelsUIDataManager.levelsDataUI.Count; i++)
        {
            if (levelsUIDataManager.levelsDataUI[i].levelData.isOpened)
            {
                var item=MakeItemPreview();
                BindItemPreview(item,i);
                grid.Add(item);
                item.RegisterCallback<ClickEvent>(OnCardClick);
            }
            else
            {
                var root=menuUIController.LevelUIAssetClosed.CloneTree();
                grid.Add(root);
            }
        }
    }
    public void OnCardClick(ClickEvent evt)
    {
        var item = (VisualElement)evt.currentTarget;
        menuUIController.OpenFullLevel((LevelItemView)item.userData);
    }
    public void UnRenderUXML()
    {
        
    }
    public TemplateContainer MakeItemPreview()
        {
            var root=menuUIController.LevelUIAsset.CloneTree();
            root.userData=new LevelItemView(root);
            return root;
        }

        public void BindItemPreview(TemplateContainer element, int index)
        {
            var view=(LevelItemView)element.userData;
            view.levelDataUI=levelsUIDataManager.levelsDataUI[index];
            view.Bind();
        }

        public void UnBindItemPreview(TemplateContainer element, int index)
        {
            var view=(LevelItemView)element.userData;
            view.Unbing();  
        }
    
    public void GenerateUXMLFull(LevelItemView data)
    {
        var root=menuUIController.levelFullViewElement;
        root.userData=data;
        var view=(LevelItemView)root.userData;

        root.Q<Label>("Name").text=view.levelDataUI.name;
        root.Q<Label>("Score").text=view.levelDataUI.levelData.score.ToString();
        root.Q<Label>("Description").text=view.levelDataUI.description.GetLocalizedString();
        root.Q<Label>("Id").text=view.levelDataUI.levelData.id.ToString();
        root.Q<Image>("LevelFullImage").sprite=view.levelDataUI.onLevelView;

        root.Q<Button>("OpenLevel").clicked += async () => await levelLoaderFromUI.LoadLevel(data.levelDataUI.levelData.sceneLevelName);
    }

}