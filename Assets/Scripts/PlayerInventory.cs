using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    [Header("Key Settings")]
    [SerializeField] private Transform handSocket;
    [SerializeField] private Vector3 keyPosition;
    [SerializeField] private Vector3 keyRotation;

    [Header("Audio")]
    [SerializeField] private AudioClip keyPickUpClip;
    [SerializeField, Range(0f, 1f)] private float keyPickUpVolume = 1f;

    private Transform heldKey;

    public bool HasKey { get; private set; }
    public bool HasUsedKey { get; private set; }
    public bool PasswordCorrect { get; private set; }

    private void Start()
    {
        RestoreSavedProgress();
    }

    private void RestoreSavedProgress()
    {
        if (!GameSessionProgress.HasProgress)
        {
            return;
        }

        HasUsedKey = GameSessionProgress.HasUsedKey;
        PasswordCorrect = GameSessionProgress.PasswordCorrect;

        KeyInteraction keyInteraction = FindFirstObjectByType<KeyInteraction>();

        if (HasUsedKey)
        {
            HasKey = false;
            heldKey = null;

            if (keyInteraction != null)
            {
                Destroy(keyInteraction.gameObject);
            }

            return;
        }

        HasKey = GameSessionProgress.HasKey;

        if (HasKey && keyInteraction != null)
        {
            AttachHeldKey(keyInteraction.transform);
        }
    }

    public bool PickUpKey(Transform key)
    {
        if (HasKey || HasUsedKey)
            return false;

        AttachHeldKey(key);

        HasKey = true;

        if (keyPickUpClip != null)
        {
            AudioSource.PlayClipAtPoint(keyPickUpClip, transform.position, keyPickUpVolume);
        }

        ScreenMessageUI.Show("Key Picked Up!");

        return true;
    }

    private void AttachHeldKey(Transform key)
    {
        heldKey = key;

        key.SetParent(handSocket, false);
        key.localPosition = keyPosition;
        key.localEulerAngles = keyRotation;

        Collider[] colliders =
            key.GetComponentsInChildren<Collider>();

        foreach (Collider col in colliders)
        {
            col.enabled = false;
        }

        Rigidbody[] rigidbodies =
            key.GetComponentsInChildren<Rigidbody>();

        foreach (Rigidbody rb in rigidbodies)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }
    }

    public void UseKey()
    {
        if (!HasKey || heldKey == null)
            return;

        Destroy(heldKey.gameObject);

        heldKey = null;
        HasKey = false;
        HasUsedKey = true;

        ScreenMessageUI.Show("Key Used!");
    }

    public void SetPasswordCorrect()
    {
        PasswordCorrect = true;
    }
}
