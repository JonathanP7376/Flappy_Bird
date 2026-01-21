using UnityEngine;
using UnityEngine.InputSystem;


public class BirdScript : MonoBehaviour
{
    public Rigidbody2D myRigidbody;
    public InputSystem_Actions controls;
    public float flappingvalue;
    private void Awake()
    {
        controls = new InputSystem_Actions();
    }

    private void OnEnable()
    {
        controls.Player.Enable();
        controls.Player.Jump.performed += OnJump;
    }


    private void OnDisable()
    {
        controls.Player.Jump.performed -= OnJump;
        controls.Player.Disable();
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if(myRigidbody.simulated==false)
          {
            myRigidbody.simulated = true;
          }
        myRigidbody.linearVelocity = Vector2.up*flappingvalue;

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        myRigidbody.simulated = false;

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
