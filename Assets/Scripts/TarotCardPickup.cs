using UnityEngine;

public class TarotCardPickup : MonoBehaviour
{
    private bool collected = false;

    private void OnTriggerEnter(Collider other)
    {
        if (collected) return;

        if (other.CompareTag("Player") || other.transform.root.CompareTag("Player"))
        {
            PlayerMovementController controller = other.GetComponent<PlayerMovementController>();
            if (controller == null)
            {
                controller = other.GetComponentInParent<PlayerMovementController>();
            }

            if (controller != null)
            {
                controller.EnableDoubleJump();
                Debug.Log("Player picked up tarot and unlocked double jump!");
            }
            else
            {
                Debug.LogWarning("PlayerMovementController not found on Player object.");
            }

            collected = true;
            gameObject.SetActive(false);
        }
    }
}
