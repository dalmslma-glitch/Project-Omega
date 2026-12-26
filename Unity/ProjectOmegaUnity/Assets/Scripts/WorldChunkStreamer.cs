using UnityEngine;

/// <summary>
/// Enables nearby world chunks and disables distant ones.
/// Place this component on a manager and assign chunk root objects.
/// </summary>
public class WorldChunkStreamer : MonoBehaviour
{
    [System.Serializable]
    public class WorldChunk
    {
        public string chunkName;
        public Transform root;
        public Transform center;
        public float activationDistance = 450f;
    }

    public Transform player;
    public WorldChunk[] chunks;
    [Min(0.1f)] public float refreshInterval = 0.5f;

    private float nextRefresh;

    private void Start()
    {
        RefreshChunks();
    }

    private void Update()
    {
        if (Time.time < nextRefresh) return;
        nextRefresh = Time.time + refreshInterval;
        RefreshChunks();
    }

    public void RefreshChunks()
    {
        if (player == null || chunks == null) return;

        foreach (WorldChunk chunk in chunks)
        {
            if (chunk == null || chunk.root == null) continue;

            Transform point = chunk.center != null ? chunk.center : chunk.root;
            float distance = Vector3.Distance(player.position, point.position);
            bool shouldBeActive = distance <= Mathf.Max(0f, chunk.activationDistance);

            if (chunk.root.gameObject.activeSelf != shouldBeActive)
                chunk.root.gameObject.SetActive(shouldBeActive);
        }
    }
}
