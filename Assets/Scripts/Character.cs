using UnityEngine;

public abstract class Character : MonoBehaviour, IDamageable
{
    [SerializeField] protected int health = 100;
    [SerializeField] protected float moveSpeed = 4f;

    public int Health => health;

    public abstract void Move(float horizontalInput);

    public virtual void TakeDamage(int amount)
    {
        health = Mathf.Max(0, health - amount);
        if (health == 0) Die();
    }

    protected virtual void Die()
    {
        Debug.Log($"{gameObject.name} died.");
    }
}