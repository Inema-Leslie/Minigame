using UnityEngine;

public class Wasp : Character
{
    [SerializeField] private int damageAmount = 10;

    public override void Move(float horizontalInput)
    {
      //no real implementation since i decided later the enemy should stay still  
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out Player player))
        {
            player.TakeDamage(damageAmount);
        }
    }
}