using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class PlayBounceSound : MonoBehaviour
{
    private AudioSource audioSource;
    public float minVelocity = 0.5f;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.relativeVelocity.magnitude >= minVelocity)
        {
            audioSource.Play();
        }
    }
}