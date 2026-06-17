using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine.InputSystem;
using VContainer;
public class InputManager:IInputManager, IGameInputChannel,IUIInputChannel
{
    [Inject] SavesPort savesPort;
    [Inject] PlayerInput playerInput;
    private readonly MainInputActions _inputActions;

    public event Action UITest;
    public event Action GameTest;
    public InputOverrideData inputOverrideData=new InputOverrideData();
    
    public InputManager()
    {
        _inputActions=new MainInputActions();
        _inputActions.UI.TestActionUI.performed+= _ => UITest?.Invoke();
        _inputActions.Game.TestActionGame.performed+= _ => GameTest?.Invoke();
    }
    public void EnterMenu()
    {
        _inputActions.Game.Disable();
        _inputActions.UI.Enable();
    }
    public void EnterGame()
    {
        _inputActions.UI.Disable();
        _inputActions.Game.Enable();
    }
    public void SaveBindingOvverides()
    {
        inputOverrideData.overrideString=_inputActions.SaveBindingOverridesAsJson();
        savesPort.Save<InputOverrideData>(inputOverrideData);
    }
    public void LoadBindingOvverides()
    {
        savesPort.Load<InputOverrideData>(ref inputOverrideData);
        _inputActions.LoadBindingOverridesFromJson(inputOverrideData.overrideString);
    }
    public void ResetBindingOvverides()
    {
        _inputActions.RemoveAllBindingOverrides();
        inputOverrideData.overrideString="";
        savesPort.Save<InputOverrideData>(inputOverrideData);
    }
    public async UniTask RebuildBinding(InputAction action,CancellationToken token = default)
    {
        action.Disable();
        string scheme = playerInput.currentControlScheme;
        int bindingIndex = action.GetBindingIndex(group: scheme);
        InputActionRebindingExtensions.RebindingOperation _operation = action
            .PerformInteractiveRebinding(bindingIndex)
            .OnComplete(op =>
            {
                action.Enable();
                op.Dispose();
                _operation = null;
            })
            .Start();
    }
}