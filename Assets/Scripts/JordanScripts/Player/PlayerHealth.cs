using UnityEngine;
using TMPro;

// Jordan/Libby Script\\
public class PlayerHealth : MonoBehaviour, IDamageable
{
    public float health;
    [SerializeField] TMP_Text healthUI;
    [SerializeField] GameObject deadUI;


    void IDamageable.TakeDamage(float damage)
    {
        health -= damage;
        healthUI.text = "HP: " + health + "/20";
        if (health <= 0) DeathLogic();
    }

    public void DeathLogic()
    {
        deadUI.SetActive(true);
    }
}
