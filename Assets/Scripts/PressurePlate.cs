using UnityEngine;

public class PressurePlate : MonoBehaviour
{
    [HideInInspector]
    public PuzzleManager puzzleManager;

    private bool isActivated = false;

    private void OnTriggerEnter(Collider other)
    {
        if (!isActivated && other.CompareTag("Box"))
        {
            isActivated = true;
            puzzleManager?.PlateActivated();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (isActivated && other.CompareTag("Box"))
        {
            isActivated = false;
            puzzleManager?.PlateDeactivated();
        }
    }
}
