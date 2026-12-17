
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
    private AudioClip trimmedButtonClip;

    public bool IsOpen { get; private set; }

    public void SetCorrectPassword(string password)
    {
        if (string.IsNullOrEmpty(password))
        {
            return;
        }

        correctPassword = password;
    }

    private void Awake()
    {
        PrepareButtonSoundClip();
    }

    private void OnDestroy()
    {
        if (trimmedButtonClip != null)
        {
            Destroy(trimmedButtonClip);
            trimmedButtonClip = null;
        }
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

        AudioClip clipToPlay = trimmedButtonClip != null ? trimmedButtonClip : keypadButtonClip;
        keypadAudioSource.PlayOneShot(clipToPlay, keypadButtonVolume);
    }

    /// <summary>
    /// Memotong hening di awal/akhir keypadButtonClip agar suara langsung terdengar saat tombol diklik.
    /// </summary>
    private void PrepareButtonSoundClip()
    {
        trimmedButtonClip = null;

        if (keypadButtonClip == null)
        {
            return;
        }

        int channels = keypadButtonClip.channels;
        int frequency = keypadButtonClip.frequency;
        int totalSamples = keypadButtonClip.samples;

        if (totalSamples <= 0)
        {
            return;
        }

        float[] data = new float[totalSamples * channels];

        if (!keypadButtonClip.GetData(data, 0))
        {
            return;
        }

        const float silenceThreshold = 0.002f;
        int firstLoudSample = -1;
        int lastLoudSample = -1;

        for (int frame = 0; frame < totalSamples; frame++)
        {
            bool loud = false;

            for (int c = 0; c < channels; c++)
            {
                if (Mathf.Abs(data[frame * channels + c]) > silenceThreshold)
                {
                    loud = true;
                    break;
                }
            }

            if (!loud)
            {
                continue;
            }

            if (firstLoudSample < 0)
            {
                firstLoudSample = frame;
            }

            lastLoudSample = frame;
        }

        if (firstLoudSample < 0)
        {
            return;
        }

        int paddingSamples = Mathf.RoundToInt(0.005f * frequency);
        firstLoudSample = Mathf.Max(0, firstLoudSample - paddingSamples);
        lastLoudSample = Mathf.Min(totalSamples - 1, lastLoudSample + paddingSamples);

        int lengthSamples = lastLoudSample - firstLoudSample + 1;

        if (lengthSamples >= totalSamples)
        {
            return;
        }

        float[] trimmedData = new float[lengthSamples * channels];
        System.Array.Copy(data, firstLoudSample * channels, trimmedData, 0, trimmedData.Length);

        int fadeSamples = Mathf.Min(paddingSamples, lengthSamples / 2);

        for (int i = 0; i < fadeSamples; i++)
        {
            float gain = i / (float)fadeSamples;

            for (int c = 0; c < channels; c++)
            {
                trimmedData[i * channels + c] *= gain;
                trimmedData[(lengthSamples - 1 - i) * channels + c] *= gain;
            }
        }

        AudioClip clip = AudioClip.Create("KeypadButton", lengthSamples, channels, frequency, false);
        clip.SetData(trimmedData, 0);
        trimmedButtonClip = clip;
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

