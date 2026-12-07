// Elise Li, Sophia Cho
// ============================================================================
// MessagePopup.cs
// Displays a popup text when the user interacts with something and needs to
// learn some information. For example, an object which needs another item to be
// usable.
//
// Attach to the Canvas.
// ============================================================================

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class MessagePopup : MonoBehaviour
{
    public static MessagePopup Instance {get; private set;}

    [Header("UI")]
    [Tooltip("The panel that holds the message.")]
    [SerializeField] private GameObject popupPanel;
    [Tooltip("Text inside the popup panel.")]
    [SerializeField] private TMP_Text messageText;

    [Tooltip("The duration to display the message.")]
    [SerializeField] private float displaySeconds = 3f;

    // The remaining time until the message popup disappears.
    private float timeLeft;

    void Start()
    {
        Instance = this;
        popupPanel.SetActive(false);
    }

    void Update()
    {
        if (timeLeft > 0f)
        {
            timeLeft -= Time.deltaTime;
            if (timeLeft <= 0f)
            {
                popupPanel.SetActive(false);
            }
        }
    }

    // seconds: how long to show it (leave out to use Display Seconds)
    public void Show(string message, float seconds = -1f)
    {
        messageText.text = message;
        popupPanel.SetActive(true);
        timeLeft = seconds > 0f ? seconds : displaySeconds;
    }
}
