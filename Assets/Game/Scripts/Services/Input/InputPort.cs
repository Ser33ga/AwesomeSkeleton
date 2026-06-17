using VContainer;
using System;
using UnityEngine.InputSystem;
using System.Threading;
using Cysharp.Threading.Tasks;
public class InputPort
{
    [Inject] IInputManager inputManager;
    public void EnterMenu()
    {
        inputManager.EnterMenu();
    }
    public void EnterGame()
    {
        inputManager.EnterGame();
    }
    public void SaveBindingOvverides()
    {
        inputManager.SaveBindingOvverides();
    }
    public void LoadBindingOvverides()
    {
        inputManager.LoadBindingOvverides();
    }
    public void ResetBindingOvverides()
    {
        inputManager.ResetBindingOvverides();
    }
    public async UniTask RebuildBinding(InputAction action,CancellationToken token = default)
    {
        await inputManager.RebuildBinding(action);
    }
}