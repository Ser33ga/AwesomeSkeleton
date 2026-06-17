using Cysharp.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.SceneManagement;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using System.Threading;
using VContainer;
using VContainer.Unity;
public class SceneLoader
{
    [Inject]private LifetimeScope lifeTimeScope;
    public bool isLoading=false;
    private AsyncOperationHandle<SceneInstance> loadedSceneHandle;
    private AsyncOperationHandle<SceneInstance> previousSceneHandle;
    public async UniTask LoadAddressableScene(string loadSceneAddress,CancellationToken token = default)
    {
        if (!isLoading)
        {
            using (LifetimeScope.EnqueueParent(lifeTimeScope))
            {
                isLoading=true;
                await UniTask.Yield(token);
                
                var operation=Addressables.LoadSceneAsync(loadSceneAddress, LoadSceneMode.Additive, activateOnLoad: false);
                loadedSceneHandle=operation;
                while (operation.IsDone == false)
                {
                    await UniTask.Yield(token);
                }
                await operation.Result.ActivateAsync();

                var unloadOperation=Addressables.UnloadSceneAsync(previousSceneHandle);
                while (unloadOperation.IsDone == false)
                {
                    await UniTask.Yield(token);
                }
                previousSceneHandle=loadedSceneHandle;
                isLoading=false;
            }
        }
    }
    public async UniTask LoadMenuFromBoot(string loadSceneAddress,string unloadSceneAddress,CancellationToken token = default)
    {
        if (!isLoading)
        {
                isLoading=true;
                await UniTask.Yield(token);
            
            var operation=Addressables.LoadSceneAsync(loadSceneAddress, LoadSceneMode.Additive, activateOnLoad: false);
            loadedSceneHandle=operation;
            while (operation.IsDone == false)
            {
                await UniTask.Yield(token);
            }
            
            await operation.Result.ActivateAsync();
            var unloadOperation=SceneManager.UnloadSceneAsync(unloadSceneAddress);
            while (unloadOperation.isDone == false)
            {
                await UniTask.Yield(token);
            }
            previousSceneHandle=loadedSceneHandle;
            isLoading=false;
        }
    }
}