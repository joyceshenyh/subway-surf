using System.Collections;
using UnityEngine;
using UnityEngine.Serialization;

public class RunnerCamera : MonoBehaviour
{
    [FormerlySerializedAs("player")] [SerializeField] private Transform playerTransform;
    private AudioSource audioSource;
    private AudioClip audioClip;

    private float zOffset;

    private void Start()
    {
        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
        zOffset = transform.position.z - playerTransform.position.z;
        
        audioClip = Resources.Load<AudioClip>("Cipher2");
        audioSource = GetComponent<AudioSource>();
        
        audioSource.PlayOneShot(audioClip);
    }

    private void LateUpdate()
    {
        Vector3 position = transform.position;
        position.z = playerTransform.position.z + zOffset;
        transform.position = position;
    }
}