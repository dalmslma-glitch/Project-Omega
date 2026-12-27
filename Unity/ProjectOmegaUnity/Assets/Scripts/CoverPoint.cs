using System.Collections.Generic;
using UnityEngine;

/// <summary>Place this component on a transform positioned behind solid cover.</summary>
[DisallowMultipleComponent]
public class CoverPoint : MonoBehaviour
{
    private static readonly List<CoverPoint> activePoints = new List<CoverPoint>();

    [SerializeField] private Transform standPosition;
    [SerializeField, Min(0.5f)] private float reservationRadius = 1.2f;
    [Tooltip("When enabled, more than one soldier may reserve this point.")]
    [SerializeField] private bool allowMultipleOccupants;

    private readonly HashSet<SoldierCoverController> occupants =
        new HashSet<SoldierCoverController>();

    /// <summary>
    /// Active scene cover points. The registry avoids allocating a new scene-wide
    /// FindObjectsOfType result every time an AI soldier searches for cover.
    /// </summary>
    public static IReadOnlyList<CoverPoint> ActivePoints => activePoints;

    public Vector3 Position => standPosition != null ? standPosition.position : transform.position;
    public bool IsUsable => isActiveAndEnabled;
    public bool IsAvailable => IsUsable && (allowMultipleOccupants || occupants.Count == 0);

    private void OnEnable()
    {
        if (!activePoints.Contains(this))
            activePoints.Add(this);
    }

    private void OnDisable()
    {
        activePoints.Remove(this);
    }

    public bool TryClaim(SoldierCoverController requester)
    {
        if (requester == null || !IsUsable) return false;
        occupants.RemoveWhere(item => item == null);

        if (!allowMultipleOccupants)
        {
            foreach (SoldierCoverController occupant in occupants)
                if (occupant != requester) return false;
        }

        occupants.Add(requester);
        return true;
    }

    public void Release(SoldierCoverController requester)
    {
        if (requester != null) occupants.Remove(requester);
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
