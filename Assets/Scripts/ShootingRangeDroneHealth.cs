using UnityEngine;
using UnityEngine.UI;

public class ShootingRangeDroneHealth : MonoBehaviour, IDamageable
{
    public float currentHealth;
    public float maxHealth;
    public Transform spawnPos;
    public Slider healthSlider;


    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        healthSlider.value = currentHealth / maxHealth;

        if (currentHealth <= 0) Die();
    }

    void Die()
    {
        gameObject.SetActive(false);
        healthSlider.value = maxHealth;
        currentHealth = maxHealth;
        Invoke("Respawn", 1);
    }

    void Respawn()
    {
        gameObject.transform.position = spawnPos.position;
        gameObject.transform.rotation = spawnPos.rotation;
        gameObject.SetActive(true);
    }
}
