using UnityEngine;

/// <summary>Place this component on a transform positioned behind solid cover.</summary>
[DisallowMultipleComponent]
public class CoverPoint : MonoBehaviour
{
    [SerializeField] private Transform standPosition;
    [SerializeField, Min(0.5f)] private float reservationRadius = 1.2f;
    [SerializeField] private bool allowMultipleOccupants;

    private SoldierCoverController occupant;

    public Vector3 Position => standPosition != null ? standPosition.position : transform.position;
    public bool IsAvailable => allowMultipleOccupants || occupant == null;

    public bool TryClaim(SoldierCoverController requester)
    {
        if (requester == null || (!allowMultipleOccupants && occupant != null && occupant != requester))
            return false;
        occupant = requester;
        return true;
    }

    public void Release(SoldierCoverController requester)
    {
        if (occupant == requester) occupant = null;
    }

    public bool IsNear(Vector3 position)
    {
        return Vector3.Distance(Position, position) <= reservationRadius;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = IsAvailable ? Color.green : Color.red;
        Gizmos.DrawWireSphere(Position, reservationRadius);
        Gizmos.DrawLine(transform.position, Position);
    }
}
