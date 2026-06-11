using UnityEngine;

public class PlayerPushBox : MonoBehaviour
{
    public float pushForce = 5f;

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        Rigidbody body = hit.collider.attachedRigidbody;

        if (body == null || body.isKinematic || hit.moveDirection.y < -0.3f)
            return;

        if (hit.collider.CompareTag("Box"))
        {
            Vector3 forceDir = hit.moveDirection;
            forceDir.y = 0;

            body.AddForce(forceDir * pushForce, ForceMode.Force);
        }
    }
}
