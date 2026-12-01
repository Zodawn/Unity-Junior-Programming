using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private InputSystem_Actions controls;
    public float playerSpeed = 150f;
    private Rigidbody playerRb;
    private GameObject focalPoint;
   
    
    void Awake()
    {
        controls = new InputSystem_Actions();
        playerRb = GetComponent<Rigidbody>();
        focalPoint = GameObject.Find("Focal Point");
    }


    private void OnEnable()
    {
        controls.Player.Enable();
        

    }

    private void Update()
    {
        // Read the Move action(which is a Vector2)
        Vector2 moveInput = controls.Player.Move.ReadValue<Vector2>();
        float forwardInput = moveInput.y; 
        playerRb.AddForce(focalPoint.transform.forward * forwardInput * playerSpeed * Time.deltaTime);
    }
}
