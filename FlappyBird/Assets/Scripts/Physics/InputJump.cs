using UnityEngine;

public class Jumpinput : MonoBehaviour
{
    private Rigidbody2D rb;
    private bool isJumpPressed = false;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    void Update()
    {
        isJumpPressed = Input.GetButtonDown("Jump");
        if (isJumpPressed)
        {
            rb.linearVelocity = new Vector2(0f, 4f);
        }
    }
}
