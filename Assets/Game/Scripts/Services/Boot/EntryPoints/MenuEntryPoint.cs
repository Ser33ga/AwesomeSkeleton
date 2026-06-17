using UnityEngine;
using VContainer;
using VContainer.Unity;
using Cysharp.Threading.Tasks;
using System.Threading;

public class MenuEntryPoint: IAsyncStartable
{
    [Inject] LevelsUIDataManager levelsUIDataManager;
    [Inject] LevelsUIGenerator levelsUIGenerator;
    [Inject] MenuUIController menuUIController;
    public async UniTask StartAsync(CancellationToken token = default)
    {
        levelsUIDataManager.InitializeLevelsDataUI();
        levelsUIDataManager.InitializeLevelsUIAssets();
        menuUIController.Initialize();
        menuUIController.OpenBaseMenu();
    }
}