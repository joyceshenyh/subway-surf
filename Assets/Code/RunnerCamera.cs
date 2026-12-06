using System.Collections;
using UnityEngine;
using UnityEngine.Serialization;

public class RunnerCamera : MonoBehaviour
{
    [FormerlySerializedAs("player")] [SerializeField] private Transform playerTransform;

    private float zOffset;

    private void Start()
    {
        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
        zOffset = transform.position.z - playerTransform.position.z;
    }

    private void LateUpdate()
    {
        Vector3 position = transform.position;
        position.z = playerTransform.position.z + zOffset;
        transform.position = position;
    }
}