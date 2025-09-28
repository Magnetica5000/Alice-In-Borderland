using UnityEngine;

[RequireComponent(typeof(Collider))]
public class Door : MonoBehaviour
{
    [Tooltip("Which room (1..9) this door leads to.")]
    public int roomNumber = 1;

    [Tooltip("Place an empty GameObject at the door front where the sacrified person walks to.")]
    public Transform doorFrontPosition;

    [Tooltip("Teleport destination point inside the room.")]
    public Transform roomTeleportPoint;

    private void Reset()
    {
        // ensure collider is trigger so raycast still hits it (or keep non-trigger)
        Collider col = GetComponent<Collider>();
        col.isTrigger = false;
    }

    private void OnDrawGizmosSelected()
    {
        if (doorFrontPosition != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(doorFrontPosition.position, 0.2f);
        }
        if (roomTeleportPoint != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireCube(roomTeleportPoint.position, Vector3.one * 0.3f);
        }
    }
}