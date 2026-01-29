using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class playerPhysicsMovement : MonoBehaviour
{
    [Header("Basic Initialization Stuff")]
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float jumpForce = 5f;
    [SerializeField] private float groundCheckDistance = 0.15f;
    [SerializeField] private LayerMask groundLayer;
    

    [Header("Making Gravity Feel Good")]
    [SerializeField] private float fallGravityMultiplier = 5f;   
    [SerializeField] private float lowJumpMultiplier = 3f;      
    [SerializeField] private float riseGravityMultiplier = 2.2f; 

    private Rigidbody rb;
    private CapsuleCollider col;
    private Vector2 moveInput;
    

    private bool isGrounded;
    private bool jumpQueued;
    private bool jumpHeld;

    void Awake(){
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        col = GetComponent<CapsuleCollider>();
    }

    void Update(){
        CheckGround();
        if (jumpQueued && isGrounded){
            jumpQueued = false;
            Jump();
        }
    }

    void FixedUpdate(){
        Move();
        BetterJumpFeel();
    }

    public void OnMove(InputAction.CallbackContext context){
        moveInput = context.ReadValue<Vector2>();
    }

    public void OnJump(InputAction.CallbackContext context){
        if (context.started){
            jumpQueued = true;
            jumpHeld = true;
        }
        if (context.canceled){
            jumpHeld = false;
        }
    }

    private void Move(){
        Vector3 move = transform.right * moveInput.x + transform.forward * moveInput.y;
        Vector3 desired = move * moveSpeed;

        rb.linearVelocity = new Vector3(desired.x, rb.linearVelocity.y, desired.z);
    }

    private void Jump(){
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
    }

    private void CheckGround(){
    Vector3 origin = col.bounds.center;
    float radius = col.radius * 0.95f;
    float castDist = (col.bounds.extents.y - radius) + groundCheckDistance;

    isGrounded = Physics.SphereCast(origin, radius, Vector3.down, out _, castDist, groundLayer);
    }

    private void BetterJumpFeel(){
        float yVel = rb.linearVelocity.y;
        if (yVel < 0f){
            rb.AddForce(Physics.gravity * (fallGravityMultiplier - 1f), ForceMode.Acceleration);
        }
        else if (yVel > 0f){
            float mult = jumpHeld ? riseGravityMultiplier : lowJumpMultiplier;
            rb.AddForce(Physics.gravity * (mult - 1f), ForceMode.Acceleration);
        }
    }
}
