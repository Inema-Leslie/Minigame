using UnityEngine;

public interface IMovementStrategy
{
    void Move(Rigidbody2D rb, float horizontalInput, float speed);
}