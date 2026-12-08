// Elise Li, Sophia Cho
// ============================================================================
// EnemyTouchPlayer.cs
// If the enemy's trigger collider intersects with the player's collider
// (enemy too close) and the enemy can see the player (not blocked behind an
// obstacle), the player loses.
// ============================================================================

using UnityEngine;
using UnityEngine.AI;

public class EnemyTouchPlayer : MonoBehaviour
{
    private Vector3 startPosition;
    private Quaternion startRotation;
    private NavMeshAgent agent;
    private EnemyFSM fsm;
    [Tooltip("Set to this enemy's Sight script.")]
    [SerializeField] private Sight sightSensor;
    [Tooltip("The audio that plays when the player is caught.")]
    [SerializeField] private AudioClip lossClip;

    // Turned off by scripted scares so touching the player doesn't end the game
    [HideInInspector] public bool canCatch = true;

    private AudioSource lossAudioSource;

    void Awake()
    {
        startPosition = transform.position;
        startRotation = transform.rotation;
        agent = GetComponent<NavMeshAgent>();
        fsm = GetComponentInChildren<EnemyFSM>();

        lossAudioSource = gameObject.AddComponent<AudioSource>();
        lossAudioSource.clip = lossClip;
        lossAudioSource.loop = false;
        lossAudioSource.playOnAwake = false;
    }

    void OnTriggerStay(Collider other)
    {
        if (canCatch && other.CompareTag("Player") && sightSensor.detectedObject != null) {
            lossAudioSource.Play();
            GameManager.Instance.Lose();
        }
    }

    public void ResetEnemy()
    {
        agent.Warp(startPosition);
        transform.rotation = startRotation;
        if (fsm != null) fsm.ResetState();
    }
}
