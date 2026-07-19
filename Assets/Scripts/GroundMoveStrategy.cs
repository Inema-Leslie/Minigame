using UnityEngine;
public class GroundMoveStrategy : IMovementStrategy
{
    public void Move (Rigidbody2D rb, float horizontalInput, float speed)
    {
        rb.linearVelocity = new Vector2(horizontalInput * speed, rb.linearVelocity.y);
    }
}