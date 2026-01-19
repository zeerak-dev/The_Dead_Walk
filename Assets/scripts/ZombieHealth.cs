using UnityEngine;

public class ZombieHealth : MonoBehaviour
{
    public float health = 100f;
    public Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    public void TakeDamage(float damageAmount)
    {
        health -= damageAmount;

        if (health <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        // 1. IMPORTANT: Remove the "Zombie" tag immediately so the counter drops
        gameObject.tag = "Untagged";

        // 2. Play death animation (if you have one)
        // if(animator != null) animator.SetTrigger("die");

        // 3. Destroy the object
        Destroy(gameObject);
    }
}