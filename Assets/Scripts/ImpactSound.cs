using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class ImpactSound : MonoBehaviour
{
    private AudioSource audioSource;

    public float minImpact = 0.3f;
    public float maxImpact = 8f;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        float impact = collision.relativeVelocity.magnitude;

        if (impact < minImpact) return;

        audioSource.volume = Mathf.Clamp01(impact / maxImpact);
        audioSource.Play();
    }
}
