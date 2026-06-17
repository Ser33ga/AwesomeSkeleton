using System;
using UnityEngine.InputSystem;
using System.Threading;
using Cysharp.Threading.Tasks;
public interface IInputManager
{
    public abstract void EnterMenu();
    public abstract void EnterGame();
    public void SaveBindingOvverides();
    public void LoadBindingOvverides();
    public void ResetBindingOvverides();
    public abstract UniTask RebuildBinding(InputAction action,CancellationToken token = default);
}