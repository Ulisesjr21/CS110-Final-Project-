using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// Works with BOTH Unity's old Input Manager and the new Input System package.
public static class InputHelper
{
    public static bool Held(KeyCode k)
    {
#if ENABLE_INPUT_SYSTEM
        var kb = Keyboard.current;
        if (kb == null) return false;
        Key key = Map(k);
        return key != Key.None && kb[key].isPressed;
#else
        return Input.GetKey(k);
#endif
    }

    public static bool Pressed(KeyCode k)
    {
#if ENABLE_INPUT_SYSTEM
        var kb = Keyboard.current;
        if (kb == null) return false;
        Key key = Map(k);
        return key != Key.None && kb[key].wasPressedThisFrame;
#else
        return Input.GetKeyDown(k);
#endif
    }

#if ENABLE_INPUT_SYSTEM
    static Key Map(KeyCode k)
    {
        switch (k)
        {
            case KeyCode.W: return Key.W;
            case KeyCode.A: return Key.A;
            case KeyCode.S: return Key.S;
            case KeyCode.D: return Key.D;
            case KeyCode.F: return Key.F;
            case KeyCode.R: return Key.R;
            case KeyCode.Space: return Key.Space;
            case KeyCode.UpArrow: return Key.UpArrow;
            case KeyCode.DownArrow: return Key.DownArrow;
            case KeyCode.LeftArrow: return Key.LeftArrow;
            case KeyCode.RightArrow: return Key.RightArrow;
            case KeyCode.Return: return Key.Enter;
            case KeyCode.RightShift: return Key.RightShift;
            case KeyCode.LeftShift: return Key.LeftShift;
            case KeyCode.Slash: return Key.Slash;
            case KeyCode.Escape: return Key.Escape;
            default: return Key.None;
        }
    }
#endif
}
