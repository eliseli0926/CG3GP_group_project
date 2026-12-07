// Elise Li, Sophia Cho
// ============================================================================
// ReadablePage.cs
// A note page the user can click on to view. Cannot be picked up, but can be
// viewed multiple times. Click to open the page; click again or press Esc to
// close it.
//
// Needs ONE normal collider (Is Trigger unticked) so the crosshair can hit it.
// How close you have to be is set by Max Distance on the Main Camera's
// Playerinteractor. Needs a PageContents in the scene.
// ============================================================================

using UnityEngine;
using UnityEngine.Events;

public class ReadablePage : MonoBehaviour, IInteractable
{
    [Header("Item")]
    [Tooltip("Contents of the page")]
    [TextArea(5, 15)]
    [SerializeField] private string pageContents;

    [Header("Riddle (optional)")]
    [Tooltip("Leave empty for a normal page. If set, an answer box appears under the text. Not case-sensitive.")]
    [SerializeField] private string answer = "";
    [SerializeField] private string correctMessage = "Something clicked open...";
    [SerializeField] private string wrongMessage = "Nothing happens. That must be wrong.";
    [Tooltip("Runs when the right answer is given (e.g. TurnAroundScare -> Begin).")]
    [SerializeField] private UnityEvent onSolved;

    private bool solved;

    // Click: open the page, or close it if it's already open.
    public void Interact()
    {
        if (PageContents.Instance.IsOpen) PageContents.Instance.Hide();
        else PageContents.Instance.Show(pageContents, answer != "" && !solved ? this : null);
    }

    // Called by PageContents when the player submits an answer
    public void SubmitAnswer(string guess)
    {
        if (guess.Trim().ToLower() == answer.Trim().ToLower())
        {
            solved = true;
            PageContents.Instance.Hide();
            MessagePopup.Instance.Show(correctMessage);
            onSolved.Invoke();
        }
        else
        {
            MessagePopup.Instance.Show(wrongMessage);
        }
    }
}