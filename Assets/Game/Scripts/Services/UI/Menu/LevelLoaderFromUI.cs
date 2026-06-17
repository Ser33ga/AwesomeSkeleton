using System.Threading;
using System.Threading.Tasks;
using VContainer;
using VContainer.Unity;
using Cysharp.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
public class LevelLoaderFromUI
{
    [Inject] SceneLoader sceneLoader;
    public async Task LoadLevel(string sceneName)
    {
        await sceneLoader.LoadAddressableScene(sceneName);
    }
}