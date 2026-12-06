using UnityEngine;

public class RunnerCamera : MonoBehaviour
{
    [SerializeField] private Transform player;

    private float zOffset;

    private void Start()
    {
        zOffset = transform.position.z - player.position.z;
    }

    private void LateUpdate()
    {
        Vector3 position = transform.position;
        position.z = player.position.z + zOffset;
        transform.position = position;
    }
}