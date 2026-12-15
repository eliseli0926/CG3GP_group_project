// Elise Li, Sophia Cho
// ============================================================================
// TurnAroundScare.cs
// Scripted scare for the room 2 riddle. After the riddle is solved, it waits
// until the player turns the camera more than turnAngle degrees. Then the
// caretaker appears at spawnPoint and rushes the player. When it reaches them,
// the camera zooms in on its face, then a full-screen message fades in
// instead of the lose screen.
//
// Hook the riddle page's On Solved event to Begin().
// ============================================================================

using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;
using TMPro;

public class TurnAroundScare : MonoBehaviour
{
    [Header("References")]
    [Tooltip("The caretaker's root object (the one with EnemyTouchPlayer and the NavMeshAgent).")]
    [SerializeField] private EnemyTouchPlayer caretaker;
    [Tooltip("Where the caretaker appears, e.g. an empty object in the doorway. Its blue Z axis is the way it faces.")]
    [SerializeField] private Transform spawnPoint;
    [Tooltip("Empty child of the caretaker, placed in front of its face with the blue Z axis pointing at the face. The camera zooms to it.")]
    [SerializeField] private Transform faceCameraPoint;

    [Header("Scare")]
    [Tooltip("How far (in degrees) the player must turn after solving the riddle.")]
    [SerializeField] private float turnAngle = 120f;
    [SerializeField] private float rushSpeed = 6f;
    [Tooltip("How close (in meters, ignoring height) the caretaker gets before the zoom starts.")]
    [SerializeField] private float touchDistance = 2f;
    [Tooltip("Seconds to stare at the caretaker's face before the message.")]
    [SerializeField] private float faceSeconds = 2f;

    [Header("Ending Screen")]
    [Tooltip("Full-screen panel shown at the end. Put it at the bottom of the Canvas so it covers everything.")]
    [SerializeField] private GameObject endScreen;
    [SerializeField] private TMP_Text endText;
    [SerializeField] private string message = "You really thought you could escape?";
    [Tooltip("Seconds for the end screen to fade in (needs a Canvas Group on the end screen; otherwise it appears instantly).")]
    [SerializeField] private float fadeSeconds = 1f;
    [Tooltip("Seconds the message stays before On Finished runs.")]
    [SerializeField] private float messageSeconds = 5f;

    [Tooltip("Runs after the message has shown (e.g. GameManager -> BackToMainMenu). Leave empty to stay on the end screen.")]
    [SerializeField] private UnityEvent onFinished;

    private enum Stage { Waiting, Armed, Rushing, Done }
    private Stage stage = Stage.Waiting;

    private Vector3 startForward;
    private Transform cam;
    private ThirdPersonCamera thirdPersonCamera;
    private PlayerMovement player;
    private NavMeshAgent agent;
    private EnemyFSM fsm;

    void Start()
    {
        cam = Camera.main.transform;
        thirdPersonCamera = cam.GetComponent<ThirdPersonCamera>();
        player = FindObjectOfType<PlayerMovement>();
        agent = caretaker.GetComponent<NavMeshAgent>();
        fsm = caretaker.GetComponentInChildren<EnemyFSM>();
        if (endScreen != null) endScreen.SetActive(false);
    }

    // Called when the riddle is solved: remember which way the player is looking
    public void Begin()
    {
        if (stage != Stage.Waiting) return;
        startForward = Flat(cam.forward);
        stage = Stage.Armed;
    }

    void Update()
    {
        // Once the game is won (or lost), turning around no longer triggers the scare
        if (stage == Stage.Armed && GameManager.Instance != null && GameManager.Instance.IsGameOver) return;

        if (stage == Stage.Armed &&Vector3.Angle(startForward, Flat(cam.forward)) > turnAngle)
        {
            Spawn();
        }
        else if (stage == Stage.Rushing)
        {
            // Run straight at the player, ignoring the NavMesh (it may not connect the doorway to the player)
            Transform body = caretaker.transform;
            Vector3 gap = player.transform.position - body.position;
            gap.y = 0f;   // stay at the caretaker's own height

            if (gap.magnitude <= touchDistance)
            {
                StartCoroutine(Ending());
                return;
            }
            body.position += gap.normalized * Mathf.Min(rushSpeed * Time.deltaTime, gap.magnitude);
            body.rotation = Quaternion.LookRotation(gap);
        }
    }

    // Caretaker appears in the doorway and runs at the frozen player
    void Spawn()
    {
        stage = Stage.Rushing;
        caretaker.canCatch = false;   // no lose screen during the scare
        fsm.enabled = false;          // stop its normal patrol/chase AI
        agent.Warp(spawnPoint.position);
        agent.transform.rotation = spawnPoint.rotation;
        agent.enabled = false;        // the scare moves the caretaker itself from here on
        player.SetControlEnabled(false);
    }

    // Stop, zoom in on the caretaker's face, then fade in the end screen
    IEnumerator Ending()
    {
        stage = Stage.Done;

        // Face the player, then move the camera to the face point
        Vector3 toPlayer = player.transform.position - agent.transform.position;
        toPlayer.y = 0f;
        if (toPlayer != Vector3.zero) agent.transform.rotation = Quaternion.LookRotation(toPlayer);
        if (thirdPersonCamera != null && faceCameraPoint != null) thirdPersonCamera.SetFocus(faceCameraPoint);

        yield return new WaitForSeconds(faceSeconds);

        if (endScreen != null)
        {
            if (endText != null) endText.text = message;
            endScreen.SetActive(true);

            CanvasGroup group = endScreen.GetComponent<CanvasGroup>();
            if (group != null)
            {
                for (float t = 0f; t < fadeSeconds; t += Time.deltaTime)
                {
                    group.alpha = t / fadeSeconds;
                    yield return null;
                }
                group.alpha = 1f;
            }
        }

        yield return new WaitForSeconds(messageSeconds);
        onFinished.Invoke();
    }

    // Direction with the up/down part removed, so only turning left/right counts
    static Vector3 Flat(Vector3 v)
    {
        v.y = 0f;
        return v.normalized;
    }
}
