using UnityEngine;

public class PlayerMovement3D : MonoBehaviour
{
    public float moveSpeed = 5f;   // Player movement speed
    public float jumpForce = 5f;   // Strength of the jump
    private Rigidbody rb;          // Reference to the Rigidbody
    private bool isGrounded = true; // Tracks if the player is on the ground

    private Vector3 movement;      // Stores movement input

    void Start()
    {
        // Get the Rigidbody component attached to the player
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // Get input from WASD / Arrow Keys
        float moveX = Input.GetAxis("Horizontal");  // A/D or Left/Right
        float moveZ = Input.GetAxis("Vertical");    // W/S or Up/Down

        // Store the movement vector (physics applied in FixedUpdate)
        movement = new Vector3(moveX, 0f, moveZ);

        // Jump if Space is pressed and the player is grounded
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false; // Prevent double jumping
        }
    }

    void FixedUpdate()
    {
        // Apply movement in sync with physics
        rb.MovePosition(rb.position + movement * moveSpeed * Time.fixedDeltaTime);
    }

    private void OnCollisionEnter(Collision collision)
    {
        // Simple ground check: reset when touching any collider with an upward surface
        if (collision.contacts.Length > 0 && collision.contacts[0].normal.y > 0.5f)
        {
            isGrounded = true;
        }
    }
}
