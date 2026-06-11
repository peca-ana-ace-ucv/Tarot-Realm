using UnityEngine;

public class PuzzleManager : MonoBehaviour
{
    [Header("Tarot Card Settings")]
    [Tooltip("The tarot card object that becomes visible when the puzzle is solved.")]
    public GameObject tarotCardObject;  //  assign in inspector (set inactive in scene)

    [Header("Puzzle Plates")]
    [Tooltip("Will auto-detect pressure plates in children if left empty.")]
    public PressurePlate[] plates;

    private int activatedCount = 0;
    private bool puzzleCompleted = false;

    void Start()
    {
        if (plates == null || plates.Length == 0)
        {
            plates = GetComponentsInChildren<PressurePlate>();
        }

        if (plates == null || plates.Length == 0)
        {
            Debug.LogWarning("PuzzleManager: No pressure plates found!");
            return;
        }

        foreach (var plate in plates)
        {
            if (plate != null)
                plate.puzzleManager = this;
        }

        // Make sure the tarot card is hidden initially
        if (tarotCardObject != null)
            tarotCardObject.SetActive(false);
    }

    public void PlateActivated()
    {
        activatedCount++;
        CheckPuzzleCompletion();
    }

    public void PlateDeactivated()
    {
        activatedCount--;
    }

    private void CheckPuzzleCompletion()
    {
        if (!puzzleCompleted && activatedCount >= plates.Length)
        {
            puzzleCompleted = true;
            EnableTarotCard();
        }
    }

    private void EnableTarotCard()
    {
        if (tarotCardObject != null)
        {
            tarotCardObject.SetActive(true);
        }
        else
        {
            Debug.LogWarning("PuzzleManager: Tarot card object not assigned.");
        }
    }
}
