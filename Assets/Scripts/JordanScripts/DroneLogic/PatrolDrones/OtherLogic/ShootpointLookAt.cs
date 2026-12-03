using UnityEngine;

public class ShootpointLookAt : MonoBehaviour
{
    [SerializeField] Transform player;


    private void Update()
    {
        transform.LookAt(player.position);
    }
}
