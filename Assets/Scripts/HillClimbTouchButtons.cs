using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// Screen par BRAKE aur GAS buttons, mobile ke liye.
// Mouse, ungli ya keyboard, teeno par daba hua effect ek jaisa hai.
// Setup: terrain wale "object" par lagao, kuch assign nahi karna.
public class HillClimbTouchButtons : MonoBehaviour
{
    [Tooltip("Buttons ka size. Bara value = bare buttons.")]
    public float buttonSize = 170f;

    private HillClimbCarController car;

    private void Awake()
    {
        car = FindFirstObjectByType<HillClimbCarController>();
    }

    private void OnGUI()
    {
        if (Time.timeScale == 0f) return; // menu/game over par buttons nahi
        if (car == null) return;

        float margin = 30f;
        Rect brakeRect = new Rect(margin, Screen.height - buttonSize - margin,
            buttonSize, buttonSize);
        Rect gasRect = new Rect(Screen.width - buttonSize - margin,
            Screen.height - buttonSize - margin, buttonSize, buttonSize);

        if (DrawButton(brakeRect, "BRAKE", car.BrakeHeld)) car.BrakeDown();
        else car.BrakeUp();

        if (DrawButton(gasRect, "GAS", car.GasHeld)) car.GasDown();
        else car.GasUp();
    }

    private bool DrawButton(Rect rect, string label, bool heldByKey)
    {
        // Mouse ya ungli button ke andar dabaye hue hai ya nahi.
        bool pointerDown = false;
        Vector2 pointerPos = Event.current.mousePosition;
#if ENABLE_INPUT_SYSTEM
        if (Mouse.current != null && Mouse.current.leftButton.isPressed)
            pointerDown = true;
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
        {
            pointerDown = true;
            Vector2 touch = Touchscreen.current.primaryTouch.position.ReadValue();
            pointerPos = new Vector2(touch.x, Screen.height - touch.y);
        }
#else
        pointerDown = Input.GetMouseButton(0);
#endif
        bool pressed = heldByKey || (pointerDown && rect.Contains(pointerPos));

        // Daba hua button thoda chhota aur gehra rang ka dikhta hai.
        // Dabane wali jagah poori rehti hai, sirf dikhai chhota deta hai,
        // taake mouse kinare par ho to effect band na ho.
        Rect drawRect = rect;
        Color oldColor = GUI.color;
        if (pressed)
        {
            float shrink = 10f;
            drawRect = new Rect(rect.x + shrink, rect.y + shrink,
                rect.width - shrink * 2f, rect.height - shrink * 2f);
            GUI.color = new Color(0.55f, 0.85f, 0.55f, 1f);
        }

        GUIStyle style = new GUIStyle(GUI.skin.button);
        style.fontSize = 34;
        style.fontStyle = FontStyle.Bold;
        style.hover = style.normal;
        style.active = style.normal;
        style.focused = style.normal;
        style.onHover = style.normal;
        style.onActive = style.normal;
        style.onFocused = style.normal;
        GUI.Box(drawRect, label, style);

        GUI.color = oldColor;
        return pointerDown && rect.Contains(pointerPos);
    }
}
