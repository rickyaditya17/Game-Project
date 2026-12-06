using UnityEngine;

public class PuzzleCodeManager : MonoBehaviour
{
    [Header("References (auto-found when empty)")]
    [SerializeField] private NoteInteraction[] notes;
    [SerializeField] private KeypadUI keypad;

    [Header("Code")]
    [SerializeField, Min(1)] private int codeLength = 4;

    public string CurrentCode { get; private set; } = string.Empty;

    private void Awake()
    {
        if (keypad == null)
        {
            keypad = FindFirstObjectByType<KeypadUI>();
        }

        if (notes == null || notes.Length == 0)
        {
            notes = FindObjectsByType<NoteInteraction>(FindObjectsSortMode.None);
            System.Array.Sort(notes, (a, b) =>
                ExtractNoteIndex(a.gameObject.name).CompareTo(ExtractNoteIndex(b.gameObject.name)));
        }

        GenerateCode();
    }

    private void GenerateCode()
    {
        char[] digits = new char[codeLength];

        for (int i = 0; i < codeLength; i++)
        {
            digits[i] = (char)('0' + Random.Range(0, 10));
        }

        CurrentCode = new string(digits);

        if (keypad != null)
        {
            keypad.SetCorrectPassword(CurrentCode);
        }

        if (notes == null)
        {
            return;
        }

        int noteCount = Mathf.Min(notes.Length, codeLength);

        for (int i = 0; i < noteCount; i++)
        {
            if (notes[i] == null)
            {
                continue;
            }

            int digitIndex = i + 1;
            notes[i].SetNote($"Catatan {digitIndex}", $"Digit {digitIndex}: {CurrentCode[i]}");
        }

        Debug.Log($"PuzzleCodeManager: kode keypad yang digenerate = {CurrentCode}");
    }

    private static int ExtractNoteIndex(string objectName)
    {
        int separator = objectName.LastIndexOf('_');

        if (separator >= 0 && int.TryParse(objectName.Substring(separator + 1), out int index))
        {
            return index;
        }

        return int.MaxValue;
    }
}
