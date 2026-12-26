using UnityEngine;

public class RealWorldMapTileStreamer : MonoBehaviour
{
    [System.Serializable]
    public class LoadedTile
    {
        public RealWorldMapTile tileData;
        public Transform sceneRoot;
        public Transform geographicCenter;
        [Min(10f)] public float loadDistance = 1200f;
    }

    public Transform player;
    public LoadedTile[] tiles;
    [Min(0.1f)] public float updateInterval = 1f;
    private float nextUpdate;

    private void Start() { Refresh(); }

    private void Update()
    {
        if (Time.time < nextUpdate) return;
        nextUpdate = Time.time + updateInterval;
        Refresh();
    }

    public void Refresh()
    {
        if (player == null || tiles == null) return;
        foreach (LoadedTile item in tiles)
        {
            if (item == null || item.sceneRoot == null) continue;
            Transform center = item.geographicCenter != null ? item.geographicCenter : item.sceneRoot;
            bool active = Vector3.Distance(player.position, center.position) <= item.loadDistance;
            if (item.sceneRoot.gameObject.activeSelf != active)
                item.sceneRoot.gameObject.SetActive(active);
        }
    }
}
