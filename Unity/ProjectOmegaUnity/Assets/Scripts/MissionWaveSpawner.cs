using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Spawns enemy waves at WorldSpawnPoint entries marked Enemy.
/// Enemy prefabs should contain SoldierHealth so deaths can be tracked.
/// </summary>
public class MissionWaveSpawner : MonoBehaviour
{
    [System.Serializable]
    public class WaveDefinition
    {
        [Min(1)] public int enemyCount = 5;
        [Min(0.1f)] public float spawnInterval = 1.5f;
        [Min(0f)] public float delayBeforeWave = 3f;
        public GameObject[] enemyPrefabs;
    }

    [Header("Waves")]
    [SerializeField] private WaveDefinition[] waves = new WaveDefinition[0];
    [SerializeField] private bool startFirstWaveOnEnable;
    [SerializeField] private bool requireAllEnemiesDefeated = true;

    [Header("Spawn points")]
    [SerializeField] private WorldSpawnPoint[] spawnPoints;
    [SerializeField] private Transform fallbackSpawnRoot;
    [SerializeField, Min(0f)] private float minimumPlayerSpawnDistance = 18f;
    [SerializeField] private string protectedPlayerTag = "Player";
    [SerializeField] private bool rejectSpawnPointsNearPlayers = true;

    [Header("Events")]
    public UnityEvent<int> onWaveStarted = new UnityEvent<int>();
    public UnityEvent<GameObject> onEnemySpawned = new UnityEvent<GameObject>();
    public UnityEvent<int, int> onWaveProgress = new UnityEvent<int, int>();
    public UnityEvent<int> onWaveCompleted = new UnityEvent<int>();
    public UnityEvent onAllWavesCompleted = new UnityEvent();

    private readonly HashSet<SoldierHealth> livingEnemies = new HashSet<SoldierHealth>();
    private readonly Dictionary<SoldierHealth, UnityAction> deathHandlers =
        new Dictionary<SoldierHealth, UnityAction>();
    private readonly Dictionary<SoldierHealth, GameObject> enemyRoots =
        new Dictionary<SoldierHealth, GameObject>();
    private readonly Dictionary<SoldierHealth, int> enemyWaveIndices =
        new Dictionary<SoldierHealth, int>();
    private Coroutine waveRoutine;
    private int currentWaveIndex = -1;
    private int spawnedThisWave;
    private int defeatedThisWave;
    private bool waveActive;
    private bool allWavesCompleted;

    public int CurrentWaveNumber => currentWaveIndex + 1;
    public int LivingEnemyCount => livingEnemies.Count;
    public bool IsWaveActive => waveActive;
    public bool AreAllWavesCompleted => allWavesCompleted;

    private void Update()
    {
        // A wave must not remain blocked forever if another system despawns an
        // enemy without invoking SoldierHealth.onDeath.
        if (livingEnemies.Count > 0)
            PruneDestroyedEnemies();
    }

    private void PruneDestroyedEnemies()
    {
        List<SoldierHealth> stale = null;
        foreach (SoldierHealth enemy in livingEnemies)
        {
            if (enemy != null) continue;
            if (stale == null) stale = new List<SoldierHealth>();
            stale.Add(enemy);
        }

        if (stale == null) return;

        foreach (SoldierHealth enemy in stale)
        {
            int trackedWave = enemyWaveIndices.TryGetValue(enemy, out int waveIndex)
                ? waveIndex : -1;
            enemyWaveIndices.Remove(enemy);
            livingEnemies.Remove(enemy);
            deathHandlers.Remove(enemy);

            if (enemyRoots.TryGetValue(enemy, out GameObject root) && root != null)
                Destroy(root);
            enemyRoots.Remove(enemy);

            // Despawned enemies are removed from the active wave's remaining
            // count so a cleanup/despawn cannot soft-lock mission progression.
            if (trackedWave == currentWaveIndex)
            {
                defeatedThisWave++;
                onWaveProgress.Invoke(defeatedThisWave, spawnedThisWave);
            }
        }

        if (waveActive && waveRoutine == null &&
            (!requireAllEnemiesDefeated || !HasLivingEnemiesInWave(currentWaveIndex)))
            CompleteCurrentWave();
    }

    private void Awake()
    {
        if (spawnPoints == null || spawnPoints.Length == 0)
            spawnPoints = FindObjectsOfType<WorldSpawnPoint>();

        if (spawnPoints != null)
        {
            List<WorldSpawnPoint> enemyPoints = new List<WorldSpawnPoint>();
            foreach (WorldSpawnPoint point in spawnPoints)
            {
                if (point != null && point.kind == WorldSpawnPoint.SpawnKind.Enemy &&
                    point.available)
                    enemyPoints.Add(point);
            }
            spawnPoints = enemyPoints.ToArray();
        }
    }

    private void OnEnable()
    {
        if (startFirstWaveOnEnable) StartNextWave();
    }

    public void StartNextWave()
    {
        if (waveActive || allWavesCompleted || waves == null || waves.Length == 0)
            return;

        currentWaveIndex++;
        if (currentWaveIndex >= waves.Length)
        {
            allWavesCompleted = true;
            onAllWavesCompleted.Invoke();
            return;
        }

        WaveDefinition nextWave = waves[currentWaveIndex];
        if (nextWave == null)
        {
            Debug.LogError($"MissionWaveSpawner has no definition for wave {CurrentWaveNumber}.", this);
            currentWaveIndex--;
            return;
        }

        if (waveRoutine != null) StopCoroutine(waveRoutine);
        waveRoutine = StartCoroutine(SpawnWaveRoutine(nextWave));
    }

    public void StartWaveOne() 
    {
        if (currentWaveIndex >= 0 || waveActive) return;
        currentWaveIndex = -1;
        StartNextWave();
    }

    private IEnumerator SpawnWaveRoutine(WaveDefinition wave)
    {
        waveActive = true;
        spawnedThisWave = 0;
        defeatedThisWave = 0;
        onWaveStarted.Invoke(CurrentWaveNumber);

        if (wave.delayBeforeWave > 0f)
            yield return new WaitForSeconds(wave.delayBeforeWave);

        int amount = Mathf.Max(1, wave.enemyCount);
        for (int i = 0; i < amount; i++)
        {
            if (SpawnEnemy(wave))
            {
                spawnedThisWave++;
                // Progress always reports defeated / successfully spawned enemies.
                // The second value therefore never switches between planned and actual counts.
                onWaveProgress.Invoke(defeatedThisWave, spawnedThisWave);
            }

            if (i < amount - 1 && wave.spawnInterval > 0f)
                yield return new WaitForSeconds(wave.spawnInterval);
        }

        waveRoutine = null;
        onWaveProgress.Invoke(defeatedThisWave, spawnedThisWave);
        if (spawnedThisWave <= 0)
        {
            Debug.LogError("MissionWaveSpawner could not spawn any valid enemies. Check wave prefabs and spawn points.", this);
            waveActive = false;
            currentWaveIndex--;
            return;
        }

        if (!requireAllEnemiesDefeated || !HasLivingEnemiesInWave(currentWaveIndex))
            CompleteCurrentWave();
    }

    private bool SpawnEnemy(WaveDefinition wave)
    {
        GameObject prefab = PickPrefab(wave.enemyPrefabs);
        if (prefab == null) return false;

        Transform spawn = PickSpawnPoint();
        if (spawn == null && spawnPoints != null && spawnPoints.Length > 0)
        {
            Debug.LogWarning("MissionWaveSpawner found no safe enemy spawn point outside the player exclusion radius.", this);
            return false;
        }
        Vector3 position = spawn != null ? spawn.position :
            (fallbackSpawnRoot != null ? fallbackSpawnRoot.position : transform.position);
        if (spawn == null && !IsSpawnPositionSafe(position))
        {
            Debug.LogWarning("MissionWaveSpawner fallback location is inside the player exclusion radius; enemy spawn was skipped.", this);
            return false;
        }
        Quaternion rotation = spawn != null ? spawn.rotation :
            (fallbackSpawnRoot != null ? fallbackSpawnRoot.rotation : transform.rotation);

        GameObject enemy = Instantiate(prefab, position, rotation);
        SoldierHealth health = enemy.GetComponentInChildren<SoldierHealth>();
        if (health == null)
        {
            Debug.LogWarning($"Enemy prefab '{prefab.name}' has no SoldierHealth; wave tracking cannot count its death.", enemy);
            Destroy(enemy);
            return false;
        }

        livingEnemies.Add(health);
        enemyRoots[health] = enemy;
        enemyWaveIndices[health] = currentWaveIndex;
        UnityAction deathHandler = () => OnEnemyDefeated(health);
        deathHandlers.Add(health, deathHandler);
        health.onDeath.AddListener(deathHandler);
        onEnemySpawned?.Invoke(enemy);
        return true;
    }

    private void OnEnemyDefeated(SoldierHealth enemy)
    {
        if (enemy == null || !livingEnemies.Remove(enemy)) return;

        int defeatedWaveIndex = enemyWaveIndices.TryGetValue(enemy, out int trackedWave)
            ? trackedWave : -1;
        enemyWaveIndices.Remove(enemy);

        if (deathHandlers.TryGetValue(enemy, out UnityAction deathHandler))
        {
            enemy.onDeath.RemoveListener(deathHandler);
            deathHandlers.Remove(enemy);
        }
        enemyRoots.Remove(enemy);

        if (defeatedWaveIndex == currentWaveIndex)
        {
            defeatedThisWave++;
            onWaveProgress.Invoke(defeatedThisWave, spawnedThisWave);

            if (waveActive && waveRoutine == null &&
                (!requireAllEnemiesDefeated || !HasLivingEnemiesInWave(currentWaveIndex)))
                CompleteCurrentWave();
        }
    }

    private bool HasLivingEnemiesInWave(int waveIndex)
    {
        foreach (KeyValuePair<SoldierHealth, int> entry in enemyWaveIndices)
        {
            if (entry.Value == waveIndex && entry.Key != null)
                return true;
        }
        return false;
    }

    private void CompleteCurrentWave()
    {
        if (!waveActive) return;
        waveActive = false;
        onWaveCompleted.Invoke(CurrentWaveNumber);

        if (currentWaveIndex >= waves.Length - 1)
        {
            allWavesCompleted = true;
            onAllWavesCompleted.Invoke();
        }
    }

    private Transform PickSpawnPoint()
    {
        if (spawnPoints == null || spawnPoints.Length == 0) return null;
        int start = Random.Range(0, spawnPoints.Length);
        for (int i = 0; i < spawnPoints.Length; i++)
        {
            WorldSpawnPoint point = spawnPoints[(start + i) % spawnPoints.Length];
            if (point != null && point.available &&
                point.kind == WorldSpawnPoint.SpawnKind.Enemy &&
                IsSpawnPositionSafe(point.transform.position))
                return point.transform;
        }
        return null;
    }

    private bool IsSpawnPositionSafe(Vector3 candidatePosition)
    {
        if (!rejectSpawnPointsNearPlayers || minimumPlayerSpawnDistance <= 0f)
            return true;
        if (string.IsNullOrEmpty(protectedPlayerTag)) return true;

        GameObject[] players;
        try
        {
            players = GameObject.FindGameObjectsWithTag(protectedPlayerTag);
        }
        catch (UnityException)
        {
            // An undefined tag should not silently disable mission spawning.
            return true;
        }

        float minimumDistanceSquared = minimumPlayerSpawnDistance * minimumPlayerSpawnDistance;
        foreach (GameObject player in players)
        {
            if (player == null) continue;
            Vector3 offset = candidatePosition - player.transform.position;
            offset.y = 0f;
            if (offset.sqrMagnitude < minimumDistanceSquared)
                return false;
        }
        return true;
    }

    private static GameObject PickPrefab(GameObject[] prefabs)
    {
        if (prefabs == null || prefabs.Length == 0) return null;

        // Start at a random slot, but skip empty entries instead of allowing
        // a null prefab to randomly waste a spawn attempt.
        int start = Random.Range(0, prefabs.Length);
        for (int i = 0; i < prefabs.Length; i++)
        {
            GameObject candidate = prefabs[(start + i) % prefabs.Length];
            if (candidate != null) return candidate;
        }

        return null;
    }

    public void ResetWaves()
    {
        if (waveRoutine != null) StopCoroutine(waveRoutine);
        waveRoutine = null;

        UnsubscribeAllEnemyDeaths();
        foreach (SoldierHealth enemy in livingEnemies)
        {
            if (enemy == null) continue;
            GameObject root = enemyRoots.TryGetValue(enemy, out GameObject instance)
                ? instance : enemy.gameObject;
            if (root != null) Destroy(root);
        }
        livingEnemies.Clear();
        enemyRoots.Clear();
        enemyWaveIndices.Clear();

        currentWaveIndex = -1;
        spawnedThisWave = 0;
        defeatedThisWave = 0;
        waveActive = false;
        allWavesCompleted = false;
    }

    private void UnsubscribeAllEnemyDeaths()
    {
        foreach (KeyValuePair<SoldierHealth, UnityAction> entry in deathHandlers)
        {
            if (entry.Key != null && entry.Value != null)
                entry.Key.onDeath.RemoveListener(entry.Value);
        }
        deathHandlers.Clear();
    }

    private void OnDestroy()
    {
        UnsubscribeAllEnemyDeaths();
    }

    private void OnDisable()
    {
        // A disabled spawner cannot safely resume a partially emitted wave.
        // Reset also detaches callbacks and destroys enemies owned by this wave.
        ResetWaves();
    }
}
