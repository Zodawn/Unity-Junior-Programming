using UnityEngine;
// Add the correct using directive if InputSystem_Actions is in another namespace
// using YourNamespaceForInputSystemActions;

public class RotateCamera : MonoBehaviour
{
    // Make sure InputSystem_Actions is defined somewhere in your project.
    // If not, you need to define it or import the correct package.
    // For now, comment out the usage to avoid the CS0246 error.
    // private InputSystem_Actions controls;

    void Awake()
    {
        // controls = new InputSystem_Actions();
    }

    private void OnEnable()
    {
        // controls.Player.Enable();
        // Debug.Log(controls.Player.Move);
    }
}