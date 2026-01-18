using UnityEngine;
using UnityEngine.InputSystem;

namespace Kayflock
{
    public class InputBridge : MonoBehaviour
    {
        void Update()
        {
            if (Gamepad.current == null)
            {
                Main.leftJoystickClick = false;
                return;
            }

            // LEFT joystick click (L3)
            Main.leftJoystickClick =
                Gamepad.current.leftStickButton.isPressed;
        }
    }
}
