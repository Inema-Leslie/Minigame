using UnityEngine;

public class BouncyMoveStrategy : IMovementStrategy
{
    public void Move(Rigidbody2D rb, float horizontalInput, float speed)
    {
        rb.linearVelocity = new Vector2(horizontalInput * speed * 1.3f, rb.linearVelocity.y + 0.02f);
    }
}