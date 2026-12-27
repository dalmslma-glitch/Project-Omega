using UnityEngine;

/// <summary>
/// Applies the relaxed presentation state to a character while it is displayed
/// in the lobby. The state is set at runtime so it survives scene serialization.
/// </summary>
[DisallowMultipleComponent]
public sealed class OmegaLobbyCharacterPresentation : MonoBehaviour
{
    private OmegaAnimationDriver animationDriver;

    private void Awake()
    {
        animationDriver = GetComponentInChildren<OmegaAnimationDriver>(true);
        if (animationDriver != null)
            animationDriver.SetLobbyIdle(true);
    }

    private void OnDestroy()
    {
        if (animationDriver != null)
            animationDriver.SetLobbyIdle(false);
    }
}
