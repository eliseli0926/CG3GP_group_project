// Elise Li, Sophia Cho
// ============================================================================
// GameManager.cs
// Handles loss conditions for respawning the player and resetting positions
// ============================================================================

using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Settings")]
    [Tooltip("Set this to the loss panel in the Canvas.")]
    public GameObject losePanel;
    [Tooltip("Set this to the win panel in the Canvas.")]
    public GameObject winPanel;
    public GameObject player;
    public Transform playerSpawnPoint;
    [Tooltip("Seconds the win panel stays up before returning to the main menu")]
    [SerializeField] private float winReturnSeconds = 5f;

    [Tooltip("Exact name of the main menu scene (as it appears in the Project window, without .unity).")]
    [SerializeField] private string mainMenuName = "MainMenu";

    private bool isGameOver;
    public bool IsGameOver => isGameOver;

    // Scripts that use Esc themselves (closing a page, leaving the keypad) set this
    // to Time.frameCount so the same Esc press doesn't also free the cursor.
    public static int EscHandledFrame = -1;
    private bool cursorFreed;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        } else
        {
            Debug.Log("Duplicated GameManager.", gameObject);
        }
        Time.timeScale = 1f;
        if (losePanel != null) losePanel.SetActive(false);
        if (winPanel != null) winPanel.SetActive(false);
    }

    // The player escaped: show the win panel and freeze the game (hook the final door's On Unlocked to this)
    public void Win()
    {
        if (isGameOver) return;
        isGameOver = true;

        Sight enemySight = FindFirstObjectByType<Sight>();
        if (enemySight != null) enemySight.StopAllSound();

        if (winPanel != null) winPanel.SetActive(true);
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (winReturnSeconds > 0f) StartCoroutine(ReturnToMenuAfterWin());
    }

    // Wait in real time, because time is frozen during the win panel
    IEnumerator ReturnToMenuAfterWin()
    {
        yield return new WaitForSecondsRealtime(winReturnSeconds);
        BackToMainMenu();
    }

    // Esc frees the mouse cursor (builds and web don't do this on their own).
    // Click in the game or press Esc again to lock it and keep playing.
    void LateUpdate()
    {
        if (isGameOver || Keyboard.current == null) return;
        bool escPressed = Keyboard.current.escapeKey.wasPressedThisFrame && EscHandledFrame != Time.frameCount;

        if (!cursorFreed && escPressed)
            SetCursorFree(true);
        else if (cursorFreed && (escPressed || (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)))
            SetCursorFree(false);
    }

    // While the cursor is free, the camera stops following the mouse and clicks don't interact
    void SetCursorFree(bool free)
    {
        cursorFreed = free;
        Cursor.lockState = free ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = free;

        ThirdPersonCamera cam = FindFirstObjectByType<ThirdPersonCamera>();
        if (cam != null) cam.enabled = !free;
        Playerinteractor interactor = FindFirstObjectByType<Playerinteractor>();
        if (interactor != null) interactor.SetBlocked(free);
    }

    public void Lose()
    {
        if (isGameOver) return;
        isGameOver = true;

        Sight enemySight = FindFirstObjectByType<Sight>();
        enemySight.StopAllSound();

        losePanel.SetActive(true);
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Respawn()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void RespawnFromCheckpoint()
    {
        TeleportPlayer(CheckpointManager.Instance.GetRespawnPosition());
        CloseDoors();
        ResetEnemy();
        ResetGameMode();
    }

    // Shut every door so the enemy can't walk into the room the player respawns in
    void CloseDoors()
    {
        foreach (DoorInteractable door in FindObjectsByType<DoorInteractable>(FindObjectsSortMode.None))
            door.CloseInstantly();
    }

    public void BackToMainMenu()
    {
        SceneManager.LoadScene(mainMenuName);
    }

    // Move the player back. A CharacterController must be disabled
    // while teleporting or it snaps the player back.
    void TeleportPlayer(Transform spawn)
    {
        CharacterController cc = player.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;
        player.transform.SetPositionAndRotation(spawn.position, spawn.rotation);
        if (cc != null) cc.enabled = true;

        Rigidbody rb = player.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
    }

    // Send every enemy back to where it started
    void ResetEnemy()
    {
        foreach (EnemyTouchPlayer enemy in FindObjectsByType<EnemyTouchPlayer>(FindObjectsSortMode.None))
            enemy.ResetEnemy();
    }

    void ResetGameMode()
    {
        if (cursorFreed) SetCursorFree(false);   // undo Esc's free cursor if it was on when caught
        Sight enemySight = FindFirstObjectByType<Sight>();
        enemySight.silenced = false;
        losePanel.SetActive(false);
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        isGameOver = false;
    }
}
