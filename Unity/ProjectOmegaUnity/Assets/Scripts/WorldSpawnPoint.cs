using UnityEngine;

public class WorldSpawnPoint : MonoBehaviour
{
    public enum SpawnKind
    {
        Player,
        Squad,
        Enemy,
        Vehicle,
        MissionObjective
    }

    public SpawnKind kind = SpawnKind.Player;
    public string spawnId = "spawn_01";
    public int teamId = 0;
    public bool available = true;

    public Vector3 Position => transform.position;
    public Quaternion Rotation => transform.rotation;

    public void SetAvailable(bool value)
    {
        available = value;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = kind switch
        {
            SpawnKind.Player => Color.green,
            SpawnKind.Squad => Color.cyan,
            SpawnKind.Enemy => Color.red,
            SpawnKind.Vehicle => Color.yellow,
            SpawnKind.MissionObjective => Color.magenta,
            _ => Color.white
        };

        Gizmos.DrawWireSphere(transform.position, 1.2f);
        Gizmos.DrawLine(transform.position, transform.position + transform.forward * 3f);
    }
}
