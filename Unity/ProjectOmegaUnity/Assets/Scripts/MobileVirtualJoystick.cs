using UnityEngine;
using UnityEngine.EventSystems;

public class MobileVirtualJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [SerializeField] private RectTransform joystickArea;
    [SerializeField] private RectTransform handle;
    [SerializeField, Range(0.1f, 1f)] private float handleRange = 0.65f;
    public MobileCombatInput combatInput;

    private Vector2 input;
    private float radius;

    private void Awake()
    {
        if (joystickArea == null) joystickArea = transform as RectTransform;
        if (joystickArea != null)
            radius = Mathf.Min(joystickArea.rect.width, joystickArea.rect.height) * 0.5f;
    }

    public void OnPointerDown(PointerEventData eventData) => OnDrag(eventData);

    public void OnDrag(PointerEventData eventData)
    {
        if (joystickArea == null || radius <= 0f) return;

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            joystickArea, eventData.position, eventData.pressEventCamera, out Vector2 localPoint))
        {
            input = Vector2.ClampMagnitude(localPoint / radius, 1f);
            if (handle != null)
                handle.anchoredPosition = input * radius * handleRange;
            if (combatInput != null)
                combatInput.SetMoveInput(input);
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        input = Vector2.zero;
        if (handle != null) handle.anchoredPosition = Vector2.zero;
        if (combatInput != null) combatInput.ClearMoveInput();
    }
}
