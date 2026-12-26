using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

/// <summary>Routes pointer press/release to mobile actions such as hold-to-aim and crouch.</summary>
[DisallowMultipleComponent]
public sealed class OmegaUIHoldAction : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    public UnityEvent onPressed = new UnityEvent();
    public UnityEvent onReleased = new UnityEvent();

    public void OnPointerDown(PointerEventData eventData) => onPressed.Invoke();
    public void OnPointerUp(PointerEventData eventData) => onReleased.Invoke();
    public void OnPointerExit(PointerEventData eventData) => onReleased.Invoke();

    private void OnDisable() => onReleased.Invoke();
}