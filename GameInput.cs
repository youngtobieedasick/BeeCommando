using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Lớp bọc đầu vào: chạy được với cả Input Manager cũ lẫn Input System mới,
/// nên không cần chỉnh Project Settings.
/// </summary>
public static class GameInput
{
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
    static Keyboard K { get { return Keyboard.current; } }

    public static bool Left      { get { return K != null && (K.aKey.isPressed || K.leftArrowKey.isPressed); } }
    public static bool Right     { get { return K != null && (K.dKey.isPressed || K.rightArrowKey.isPressed); } }
    public static bool Up        { get { return K != null && (K.wKey.isPressed || K.upArrowKey.isPressed); } }
    public static bool Down      { get { return K != null && (K.sKey.isPressed || K.downArrowKey.isPressed); } }
    public static bool JumpDown  { get { return K != null && K.spaceKey.wasPressedThisFrame; } }
    public static bool Fire      { get { return K != null && (K.jKey.isPressed || K.zKey.isPressed); } }
    public static bool RestartDown { get { return K != null && K.rKey.wasPressedThisFrame; } }
#else
    public static bool Left      { get { return Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow); } }
    public static bool Right     { get { return Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow); } }
    public static bool Up        { get { return Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow); } }
    public static bool Down      { get { return Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow); } }
    public static bool JumpDown  { get { return Input.GetKeyDown(KeyCode.Space); } }
    public static bool Fire      { get { return Input.GetKey(KeyCode.J) || Input.GetKey(KeyCode.Z); } }
    public static bool RestartDown { get { return Input.GetKeyDown(KeyCode.R); } }
#endif
}
