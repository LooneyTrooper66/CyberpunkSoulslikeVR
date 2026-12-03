using UnityEngine;
using TMPro;

// Jordan/Libby Script\\
public class PlayerHealth : MonoBehaviour, IDamageable
{
    public float playerHealth;
    [SerializeField] TMP_Text healthUI;
    [SerializeField] GameObject deadUI;


    void IDamageable.TakeDamage(float damage)
    {
        playerHealth -= damage;
        healthUI.text = "HP: " + playerHealth + "/20";
        if (playerHealth <= 0) DeathLogic();
    }

    public void DeathLogic()
    {
        deadUI.SetActive(true);
    }
}
