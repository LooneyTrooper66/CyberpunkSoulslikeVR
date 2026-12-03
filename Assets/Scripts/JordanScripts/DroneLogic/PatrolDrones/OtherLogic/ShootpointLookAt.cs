using UnityEngine;

// Jordan/Libby Script\\
public class ShootpointLookAt : MonoBehaviour
{
    [SerializeField] Transform player;


    private void Update()
    {
        transform.LookAt(player.position);
    }
}
