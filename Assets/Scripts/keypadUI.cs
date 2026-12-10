
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.InputSystem;
using System.Collections;

public class KeypadUI : MonoBehaviour
{
    [Header("Keypad UI")]
    [SerializeField] private GameObject keypadPanel;
    [SerializeField] private TMP_Text passwordText;
    [SerializeField] private TMP_Text statusText;

    [Header("Password Settings")]
    [SerializeField] private string correctPassword = "3810";

    [Header("Player Inventory")]
    [SerializeField] private PlayerInventory playerInventory;

    [Header("Player Controls")]
    [SerializeField] private Behaviour playerController;
    [SerializeField] private Behaviour cameraInput;
    [SerializeField] private PlayerInteraction playerInteraction;

    [Header("Number Buttons")]
    [SerializeField] private Button[] digitButtons;

    [Header("Control Buttons")]
    [SerializeField] private Button resetButton;
    [SerializeField] private Button enterButton;

    [Header("Keypad Audio")]
    [SerializeField] private AudioSource keypadAudioSource;
    [SerializeField] private AudioClip keypadButtonClip;
    [SerializeField, Range(0f, 1f)] private float keypadButtonVolume = 1f;

    private string enteredPassword = "";
    private Coroutine statusCoroutine;

    public bool IsOpen { get; private set; }

    public void SetCorrectPassword(string password)
    {
        if (string.IsNullOrEmpty(password))
        {
            return;
        }

        correctPassword = password;
    }

    private void Start()
    {
        for (int i = 0; i < digitButtons.Length; i++)
        {
            int digit = i;

            digitButtons[i].onClick.AddListener(() =>
            {
                PlayButtonSound();
                AddDigit(digit);
            });
        }

        resetButton.onClick.AddListener(() =>
        {
            PlayButtonSound();
            ResetPassword();
        });

        enterButton.onClick.AddListener(() =>
        {
            PlayButtonSound();
            CheckPassword();
        });

        keypadPanel.SetActive(false);
        statusText.gameObject.SetActive(false);

        statusText.fontSize = 26f;
        statusText.raycastTarget = false;
        statusText.rectTransform.sizeDelta = new Vector2(400f, 44f);

        IsOpen = false;
    }

    private void Update()
    {
        if (IsOpen &&
            Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            CloseKeypad();
        }
    }

    public void OpenKeypad()
    {
      
        enteredPassword = "";
        UpdatePasswordDisplay();

        statusText.gameObject.SetActive(false);

        keypadPanel.SetActive(true);
        IsOpen = true;

        playerController.enabled = false;
        cameraInput.enabled = false;
        playerInteraction.setInteractionEnabled(false);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void CloseKeypad()
    {
        keypadPanel.SetActive(false);
        IsOpen = false;

        playerController.enabled = true;
        cameraInput.enabled = true;
        playerInteraction.setInteractionEnabled(true);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void AddDigit(int digit)
    {
        if (enteredPassword.Length >= 4)
            return;

        enteredPassword += digit.ToString();
        UpdatePasswordDisplay();
    }

    private void ResetPassword()
    {
        enteredPassword = "";
        UpdatePasswordDisplay();

        statusText.gameObject.SetActive(false);
    }

    private void CheckPassword()
    {
        if (enteredPassword.Length != 4)
        {
            ShowStatus("MASUKKAN 4 DIGIT!");

            return;
        }

        if (enteredPassword == correctPassword)
        {
            if (playerInventory != null)
            {
                playerInventory.SetPasswordCorrect();
            }
            else
            {
                Debug.LogWarning("PlayerInventory belum dihubungkan!");
            }

            CloseKeypad();
            ShowStatus("PASSWORD BENAR!");
        }
        else
        {
            ShowStatus("PASSWORD SALAH!");
        }
    }

    private void ShowStatus(string message)
    {
        if (statusCoroutine != null)
        {
            StopCoroutine(statusCoroutine);
        }

        statusText.text = message;
        statusText.fontSize = 26f;
        statusText.gameObject.SetActive(true);

        statusCoroutine = StartCoroutine(HideStatusAfterDelay());
    }

    private void PlayButtonSound()
    {
        if (keypadAudioSource == null || keypadButtonClip == null)
        {
            return;
        }

        keypadAudioSource.PlayOneShot(keypadButtonClip, keypadButtonVolume);
    }

    private IEnumerator HideStatusAfterDelay()
    {
        yield return new WaitForSeconds(2f);

        statusText.gameObject.SetActive(false);
        statusCoroutine = null;
    }

    private void UpdatePasswordDisplay()
    {
        passwordText.text = enteredPassword.Length == 0
            ? "_ _ _ _"
            : enteredPassword;
    }
}

