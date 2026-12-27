using UnityEngine;
using ProjectOmega;

/// <summary>
/// Connects gameplay events to localized radio voice playback.
/// Voice clips and translated subtitles are authored in the Inspector.
/// </summary>
[DisallowMultipleComponent]
public sealed class OmegaRadioEventBridge : MonoBehaviour
{
    [SerializeField] private OmegaRadioVoiceController radio;
    [SerializeField] private SoldierHealth soldierHealth;
    [SerializeField] private MissionDirector missionDirector;
    [SerializeField] private bool playOpeningCommanderLine = true;

    private void Awake() => ResolveReferences();

    private void Start()
    {
        if (playOpeningCommanderLine && radio != null)
            radio.PlayCommanderReady();
    }

    private void OnEnable()
    {
        ResolveReferences();
        if (radio == null) return;
        if (soldierHealth != null)
        {
            soldierHealth.onDowned.AddListener(radio.PlayNeedMedic);
            soldierHealth.onRevived.AddListener(radio.PlayRevive);
            soldierHealth.onDamaged.AddListener(radio.PlayTakingFire);
        }
        if (missionDirector != null)
            missionDirector.OnMissionCompleted.AddListener(radio.PlayMissionComplete);
    }

    private void OnDisable()
    {
        if (radio != null && soldierHealth != null)
        {
            soldierHealth.onDowned.RemoveListener(radio.PlayNeedMedic);
            soldierHealth.onRevived.RemoveListener(radio.PlayRevive);
            soldierHealth.onDamaged.RemoveListener(radio.PlayTakingFire);
        }
        if (radio != null && missionDirector != null)
            missionDirector.OnMissionCompleted.RemoveListener(radio.PlayMissionComplete);
    }

    private void ResolveReferences()
    {
        if (radio == null) radio = GetComponent<OmegaRadioVoiceController>();
        if (soldierHealth == null) soldierHealth = GetComponentInParent<SoldierHealth>();
        if (missionDirector == null) missionDirector = FindObjectOfType<MissionDirector>();
    }
}
