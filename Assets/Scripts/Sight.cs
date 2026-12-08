// Elise Li, Sophia Cho
// ============================================================================
// Sight.cs
// The enemy's sight, used for its movement AI.
// Set objectsLayers to the Player's layer, and set obstacleLayers to the
// Default layer.
// ============================================================================

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Sight : MonoBehaviour
{
    [Header("Vision Settings")]
    [Tooltip("The distance the enemy can see.")]
    [SerializeField] private float distance;
    [Tooltip("The angle the enemy can see to each side from the centerline.")]
    [SerializeField] private float angle;

    [Header("Object Detection")]
    [Tooltip("Layers that can block the enemy from seeing the target.")]
    [SerializeField] private LayerMask obstacleLayers;
    [Tooltip("Layers for the enemy to view as a target. The target must have a collider.")]
    [SerializeField] private LayerMask objectsLayers;
    [Tooltip("How frequently to check for detection (seconds)")]
    [SerializeField] private float checkInterval = 0.1f;
    [Tooltip("The currently detected object. Do not change this in the inspector.")]
    public Collider detectedObject;

    [Header("Sound")]
    [Tooltip("Loops while the enemy can see the player.")]
    [SerializeField] private AudioClip laughClip;
    [Tooltip("Within this distance the laugh plays at full volume; it fades out beyond it.")]
    [SerializeField] private float laughRange = 10f;
    [Tooltip("Music played when the enemy can see the player.")]
    [SerializeField] private AudioClip onDetectedClip;

    private readonly Collider[] overlapBuffer = new Collider[4];
    private float cosAngle;
    private float nextCheckTime;

    private AudioSource audioSource;
    private AudioSource musicSource;

    public bool silenced;

    void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.clip = laughClip;
        audioSource.loop = true;
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 1f;   // 3D sound: louder when the enemy is closer
        audioSource.minDistance = laughRange;

        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.clip = onDetectedClip;
        musicSource.loop = true;
        musicSource.playOnAwake = false;

        cosAngle = Mathf.Cos(angle * Mathf.Deg2Rad);
        nextCheckTime = Random.Range(0f, checkInterval);
    }

    // Determines the currently detected object based on whether the target is within the viewing angle and distance and not blocked by obstacles
    void Update()
    {
        if (silenced) return;

        if (Time.time >= nextCheckTime) {
            nextCheckTime = Time.time + checkInterval;
            FindTarget();
        }

        // Loop the laugh while the player is visible; stop when out of sight
        bool seesPlayer = detectedObject != null;
        if (seesPlayer && !audioSource.isPlaying) {
            audioSource.Play();
            musicSource.Play();
        }
        else if (!seesPlayer && (audioSource.isPlaying || musicSource.isPlaying)) {
            audioSource.Stop();
            musicSource.Stop();
        }
    }

    private void FindTarget()
    {
        detectedObject = null;
        Vector3 origin = transform.position;
        Vector3 forward = transform.forward;

        int count = Physics.OverlapSphereNonAlloc(origin, distance, overlapBuffer, objectsLayers);

        for (int i = 0; i < count; i++)
        {
            Collider collider = overlapBuffer[i];
            Vector3 center = collider.bounds.center;
            Vector3 toTarget = center - origin;
            float sqrDist = toTarget.sqrMagnitude;
            if (sqrDist < 0.0001f) {
                detectedObject = collider;
                break;
            }

            float dotProduct = Vector3.Dot(forward, toTarget) / Mathf.Sqrt(sqrDist);
            if (dotProduct < cosAngle) continue;

            if (!Physics.Linecast(origin, center, out RaycastHit hit, obstacleLayers, QueryTriggerInteraction.Ignore) || hit.collider.transform.root == collider.transform.root)
            {
                // Debug.DrawLine(transform.position, collider.bounds.center, Color.green);
                detectedObject = collider;
                break;
            }
            // else
            // {
                // Debug.Log($"Blocked by {hit.collider.name} (layer: {LayerMask.LayerToName(hit.collider.gameObject.layer)})", hit.collider);
                // Debug.DrawLine(transform.position, hit.point, Color.red);
            // }
        }
    }

    // Displays gizmos for enemy viewing distance and angle
    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, distance);

        Vector3 rightDirection = Quaternion.Euler(0, angle, 0) * transform.forward;
        Gizmos.DrawRay(transform.position, rightDirection * distance);

        Vector3 leftDirection = Quaternion.Euler(0, -angle, 0) * transform.forward;
        Gizmos.DrawRay(transform.position, leftDirection * distance);
    }

    // Stop both chase audios when player loses
    public void StopAllSound()
    {
        silenced = true;
        audioSource.Stop();
        musicSource.Stop();
    }
}
