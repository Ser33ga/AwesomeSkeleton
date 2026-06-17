using UnityEngine;
using VContainer;
using VContainer.Unity;
using Cysharp.Threading.Tasks;
using System.Threading;

public class LevelEntryPoint: IAsyncStartable
{
    [Inject] BlocksEnergyManager blocksEnergyManager;
    public async UniTask StartAsync(CancellationToken token = default)
    {
        blocksEnergyManager.Initialize();
        blocksEnergyManager.Recalculate();
    }
}