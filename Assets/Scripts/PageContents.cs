// Elise Li, Sophia Cho
// ============================================================================
// PageContents.cs
// Displays the text contents of the page when the player clicks on a note.
// The player presses Esc to leave the page.
// Only one is needed; every ReadablePage in the scene uses it.
//
// Attach to the Canvas.
// ============================================================================

using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PageContents : MonoBehaviour
{
    public static PageContents Instance { get; private set; }

    [Header("UI")]
    [Tooltip("The panel that holds the page contents.")]
    [SerializeField] private GameObject pagePanel;
    [Tooltip("Text inside the page.")]
    [SerializeField] private TMP_Text pageText;

    [Header("Riddle Answer (optional)")]
    [Tooltip("Child of the page panel holding the answer input and Submit button. Shown only for riddle pages.")]
    [SerializeField] private GameObject answerArea;
    [SerializeField] private TMP_InputField answerInput;

    private ReadablePage currentRiddle;

    // True while a page is showing.
    public bool IsOpen => pagePanel.activeSelf;

    // Awake runs before any Start, so Instance is ready before other scripts need it.
    void Awake()
    {
        Instance = this;
        pagePanel.SetActive(false);
        if (answerArea != null) answerArea.SetActive(false);
        if (answerInput != null) answerInput.onSubmit.AddListener(_ => SubmitAnswer());
    }

    void Update()
    {
        // Esc closes the page.
        if (IsOpen && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            GameManager.EscHandledFrame = Time.frameCount;   // this Esc is used up
            Hide();
        }
    }

    // riddle: the page being answered, or null for a normal page
    public void Show(string message, ReadablePage riddle = null)
    {
        pageText.text = message;
        pagePanel.SetActive(true);

        currentRiddle = answerArea != null ? riddle : null;
        if (answerArea != null) answerArea.SetActive(currentRiddle != null);
        if (currentRiddle != null)
        {
            SetAnswering(true);
            answerInput.text = "";
            answerInput.ActivateInputField();
        }
    }

    public void Hide()
    {
        pagePanel.SetActive(false);
        if (answerArea != null) answerArea.SetActive(false);
        if (currentRiddle != null) SetAnswering(false);
        currentRiddle = null;
    }

    // Hook the Submit button's OnClick to this
    public void SubmitAnswer()
    {
        if (currentRiddle == null) return;
        currentRiddle.SubmitAnswer(answerInput.text);

        // Wrong answer: page is still open, so clear the box for another try
        if (currentRiddle != null)
        {
            answerInput.text = "";
            answerInput.ActivateInputField();
        }
    }

    // While typing an answer: freeze the player and camera, and free the cursor
    // so WASD doesn't move the player and the Submit button can be clicked.
    private void SetAnswering(bool answering)
    {
        PlayerMovement movement = FindObjectOfType<PlayerMovement>();
        if (movement != null) movement.SetControlEnabled(!answering);
        Playerinteractor interactor = FindObjectOfType<Playerinteractor>();
        if (interactor != null) interactor.SetBlocked(answering);
        ThirdPersonCamera cam = FindObjectOfType<ThirdPersonCamera>();
        if (cam != null) cam.enabled = !answering;

        Cursor.lockState = answering ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = answering;
    }
}