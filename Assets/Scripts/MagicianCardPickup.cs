using UnityEngine;

public class MagicianCardPickup : MonoBehaviour
{
    private bool collected = false;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Trigger entered by: " + other.name);

        // This line is NEW — it checks parent/root for Player tag
        Transform root = other.transform.root;

        if (collected) return;

        if (other.CompareTag("Player") || root.CompareTag("Player"))
        {
            collected = true;
            Debug.Log("Magician Card picked up! Level complete!");
            gameObject.SetActive(false); // Hide the card
        }
    }
}
