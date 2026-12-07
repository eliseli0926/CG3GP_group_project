// Elise Li, Sophia Cho
// ============================================================================
// CheckpointManager.cs
// Handles setting the current room checkpoint. When the player enters a room,
// their checkpoint is set to a position in that room; if the caretaker catches
// the player, they will respawn at their last checkpoint.
// ============================================================================

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckpointManager : MonoBehaviour
{
    public static CheckpointManager Instance;

    [Header("Initial Settings")]
    [Tooltip("Set the player's initial spawnpoint.")]
    [SerializeField] private Transform defaultSpawnPoint;
    [Tooltip("Checkpoints the main menu can start the game at. The menu button passes the index (0 = first).")]
    [SerializeField] private Checkpoint[] startCheckpoints;
    private Checkpoint currentCheckpoint;

    // Set by the main menu before loading the game scene. -1 = normal start.
    public static int StartCheckpointIndex = -1;

    // A CheckpointManager is a singleton.
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        } else
        {
            Debug.Log("Duplicated CheckpointManager.", gameObject);
        }
    }

    // If the main menu asked to start at a checkpoint, set it and move the player there
    void Start()
    {
        int index = StartCheckpointIndex;
        StartCheckpointIndex = -1;   // only once, so Restart goes back to the real start
        if (index < 0 || index >= startCheckpoints.Length) return;

        SetCheckpoint(startCheckpoints[index]);

        PlayerMovement player = FindObjectOfType<PlayerMovement>();
        if (player == null) return;
        Transform spawn = startCheckpoints[index].RespawnPoint;
        player.transform.SetPositionAndRotation(spawn.position, spawn.rotation);
        Rigidbody rb = player.GetComponent<Rigidbody>();
        if (rb != null) rb.velocity = Vector3.zero;
    }

    // Set the checkpoint
    public void SetCheckpoint(Checkpoint checkpoint)
    {
        if (checkpoint == currentCheckpoint) {return;}
        currentCheckpoint = checkpoint;
    }

    // Fetch the checkpoint
    public Transform GetRespawnPosition()
    {
        return currentCheckpoint != null ? currentCheckpoint.RespawnPoint : defaultSpawnPoint;
    }
}
