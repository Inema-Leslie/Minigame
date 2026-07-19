using UnityEngine;
using UnityEngine.InputSystem;

public class Player : Character
{
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float jumpForce = 8f;

    private IMovementStrategy moveStrategy = new GroundMoveStrategy();
    private EnergySystem energy;

    private void Awake()
    {
        energy = GetComponent<EnergySystem>();
    }

    public void SetStrategy(IMovementStrategy strategy) => moveStrategy = strategy;

    public override void Move(float horizontalInput)
{
    if (!energy.HasEnergy) return;

    moveStrategy.Move(rb, horizontalInput, moveSpeed);

    if (Mathf.Abs(horizontalInput) > 0.01f) 
    {
        energy.DrainOnMove();
    }
}
    private void Update()
    {
        float h = 0f;
        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) h = -1f;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) h = 1f;

        Move(h);

        if (Keyboard.current.spaceKey.wasPressedThisFrame && IsGrounded())
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }

    private bool IsGrounded() =>
        Physics2D.OverlapCircle(groundCheck.position, 0.15f, groundLayer);

   private void OnTriggerEnter2D(Collider2D other)
{
    if (other.TryGetComponent(out ICollectible item))
    {
        item.Collect();
    }
    if (other.CompareTag("Stoneground"))
    {
        SetStrategy(new BouncyMoveStrategy());
    }
    if (other.CompareTag("Ground"))
    {
        SetStrategy(new GroundMoveStrategy());
    }
}
}