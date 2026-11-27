using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class SeaBoundaryAudio : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Collider seaCollider;
    [SerializeField] private Transform playerTransform;

    [Header("Volume & Falloff")]
    [SerializeField] [Range(0f, 1f)] private float maxVolume = 1f;
    [SerializeField] [Min(0.01f)] private float maxFadeDistance = 25f;
    [SerializeField] private AnimationCurve volumeCurve = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);
    [SerializeField] private float smoothSpeed = 8f;

    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.loop = true;
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;
        audioSource.volume = 0f;
    }

    private void Update()
    {
        if (seaCollider == null || playerTransform == null)
        {
            return;
        }

        Vector3 playerPos = playerTransform.position;
        Vector3 closestPoint = seaCollider.ClosestPoint(playerPos);

        // Inside or touching the collider, ClosestPoint equals playerPos (distance == 0)
        float distanceToBoundary = Vector3.Distance(playerPos, closestPoint);

        float targetVolume = 0f;
        if (distanceToBoundary <= 0.001f)
        {
            targetVolume = maxVolume;
        }
        else if (distanceToBoundary < maxFadeDistance)
        {
            float normalizedDistance = Mathf.Clamp01(distanceToBoundary / maxFadeDistance);
            float curveWeight = Mathf.Clamp01(volumeCurve.Evaluate(normalizedDistance));
            targetVolume = maxVolume * curveWeight;
        }

        audioSource.volume = Mathf.MoveTowards(
            audioSource.volume,
            targetVolume,
            smoothSpeed * Time.deltaTime
        );

        if (audioSource.volume > 0.0001f)
        {
            if (!audioSource.isPlaying)
            {
                audioSource.Play();
            }
        }
        else if (audioSource.isPlaying)
        {
            audioSource.Pause();
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (seaCollider == null || playerTransform == null)
        {
            return;
        }

        Vector3 closest = seaCollider.ClosestPoint(playerTransform.position);
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(playerTransform.position, closest);
        Gizmos.DrawWireSphere(closest, 0.25f);
    }
}