using UnityEngine;

// Jordan/Libby Script\\
public class HealPlayer : MonoBehaviour
{
    [SerializeField] PlayerHealth playerHP;
    [SerializeField] ParticleSystem healParticles;


    private void Start()
    {
        // heal player and show particles to indicate
        healParticles.Play();
        playerHP.health = 20;
    }
}
