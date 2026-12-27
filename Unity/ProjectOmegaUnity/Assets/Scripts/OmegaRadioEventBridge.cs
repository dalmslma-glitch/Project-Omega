using UnityEngine;
using ProjectOmega;

/// <summary>
/// Connects mission and soldier gameplay events to localized radio playback.
/// References are resolved at Start as well as OnEnable because the scene
/// bootstrap creates some mission objects after the player object.
/// </summary>
[DisallowMultipleComponent]
public sealed class OmegaRadioEventBridge : MonoBehaviour
{
    [SerializeField] private OmegaRadioVoiceController radio;
    [SerializeField] private SoldierHealth soldierHealth;
    [SerializeField] private MissionDirector missionDirector;
    [SerializeField] private EnemySquadAwareness enemySquadAwareness;
    [SerializeField] private MissionWaveSpawner reinforcementSpawner;
    [SerializeField] private bool playOpeningCommanderLine = true;

    private bool hasStarted;

    private void Awake() => ResolveReferences();

    private void Start()
    {
        hasStarted = true;
        ResolveReferences();
        SubscribeListeners();

        if (playOpeningCommanderLine && radio != null)
            radio.PlayCommanderReady();
    }

    private void OnEnable()
    {
        ResolveReferences();
        if (hasStarted) SubscribeListeners();
    }

    private void OnDisable() => UnsubscribeListeners();

    private void SubscribeListeners()
    {
        if (radio == null) return;

        if (soldierHealth != null)
        {
            soldierHealth.onDowned.AddListener(radio.PlayNeedMedic);
            soldierHealth.onRevived.AddListener(radio.PlayRevive);
            soldierHealth.onDamaged.AddListener(radio.PlayTakingFire);
        }

        if (missionDirector != null)
        {
            missionDirector.OnProgressChanged.AddListener(OnMissionProgressChanged);
            missionDirector.OnMissionCompleted.AddListener(radio.PlayMissionComplete);
        }

        if (enemySquadAwareness != null)
            enemySquadAwareness.onSquadAlerted.AddListener(OnEnemySquadAlerted);
        if (reinforcementSpawner != null)
            reinforcementSpawner.onWaveStarted.AddListener(OnReinforcementWaveStarted);
    }

    private void UnsubscribeListeners()
    {
        if (radio != null && soldierHealth != null)
        {
            soldierHealth.onDowned.RemoveListener(radio.PlayNeedMedic);
            soldierHealth.onRevived.RemoveListener(radio.PlayRevive);
            soldierHealth.onDamaged.RemoveListener(radio.PlayTakingFire);
        }

        if (missionDirector != null)
        {
            missionDirector.OnProgressChanged.RemoveListener(OnMissionProgressChanged);
            if (radio != null)
                missionDirector.OnMissionCompleted.RemoveListener(radio.PlayMissionComplete);
        }

        if (enemySquadAwareness != null)
            enemySquadAwareness.onSquadAlerted.RemoveListener(OnEnemySquadAlerted);
        if (reinforcementSpawner != null)
            reinforcementSpawner.onWaveStarted.RemoveListener(OnReinforcementWaveStarted);
    }

    private void OnReinforcementWaveStarted(int waveNumber)
    {
        if (radio != null)
            radio.PlayReinforcementsRequested();
    }

    private void OnMissionProgressChanged(int completed, int required)
    {
        if (completed > 0 && completed < required && radio != null)
            radio.PlayObjectiveUpdated();
    }

    private void OnEnemySquadAlerted(Transform target)
    {
        if (target != null && radio != null)
            radio.PlayEnemySpotted();
    }

    private void ResolveReferences()
    {
        if (radio == null) radio = GetComponent<OmegaRadioVoiceController>();
        if (soldierHealth == null) soldierHealth = GetComponentInParent<SoldierHealth>();
        if (missionDirector == null) missionDirector = FindObjectOfType<MissionDirector>();
        if (enemySquadAwareness == null)
            enemySquadAwareness = FindObjectOfType<EnemySquadAwareness>();
        if (reinforcementSpawner == null)
            reinforcementSpawner = FindObjectOfType<MissionWaveSpawner>();
    }
}
