using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public int health = 100;
    public Slider healthSlider;
    public RawImage damageOverlay;
    public float fadeSpeed = 1.5f;

    // 1. ADD THIS: A link to the Game Controller
    public ZombieSpawnController gameController;

    void Start()
    {
        // Auto-find the controller if you forget to drag it in
        if (gameController == null)
            gameController = FindFirstObjectByType<ZombieSpawnController>();

        // Health Slider setup
        if (healthSlider != null)
        {
            healthSlider.maxValue = health;
            healthSlider.value = health;
        }

        // Blood overlay setup
        if (damageOverlay != null)
        {
            var color = damageOverlay.color;
            color.a = 0f;
            damageOverlay.color = color;
        }
    }

    void Update()
    {
        // Blood fade logic
        if (damageOverlay != null)
        {
            if (damageOverlay.color.a > 0)
            {
                var color = damageOverlay.color;
                color.a -= Time.deltaTime * fadeSpeed;
                damageOverlay.color = color;
            }
        }
    }

    public void TakeDamage(int damage)
    {
        health -= damage;

        if (healthSlider != null)
        {
            healthSlider.value = health;
        }

        if (damageOverlay != null)
        {
            var color = damageOverlay.color;
            color.a = 1f;
            damageOverlay.color = color;
        }

        if (health <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        // 2. THE FIX: Don't reload the scene! Call LoseGame() instead.
        if (gameController != null)
        {
            gameController.LoseGame();
        }
        else
        {
            Debug.LogError("Game Controller not found! Cannot show Game Over screen.");
        }
    }
}