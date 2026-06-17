using System;
using UnityEngine;
using UnityEngine.EventSystems;
public class SwitcherEnergy:MonoBehaviour, IPointerClickHandler
{
    public event Action Clicked;
    public string id;
    public void OnPointerClick(PointerEventData eventData)
    {
        Clicked?.Invoke();
    }
}