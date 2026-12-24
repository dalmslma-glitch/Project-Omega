#include "OmegaGraphicsSettings.h"
#include "Scalability.h"

void UOmegaGraphicsSettings::ApplyOmegaPreset(EOmegaGraphicsPreset Preset)
{
    ActivePreset = Preset;

    Scalability::FQualityLevels Levels;
    switch (Preset)
    {
        case EOmegaGraphicsPreset::Smooth:
            Levels.SetFromSingleQualityLevel(0);
            SetResolutionScaleValueEx(70.0f);
            break;
        case EOmegaGraphicsPreset::Balanced:
            Levels.SetFromSingleQualityLevel(1);
            SetResolutionScaleValueEx(85.0f);
            break;
        case EOmegaGraphicsPreset::HD:
            Levels.SetFromSingleQualityLevel(2);
            SetResolutionScaleValueEx(100.0f);
            break;
        case EOmegaGraphicsPreset::HDR:
            Levels.SetFromSingleQualityLevel(3);
            SetResolutionScaleValueEx(100.0f);
            break;
        case EOmegaGraphicsPreset::UltraHD:
            // Ultra HD is a requested high-fidelity profile, not a guarantee
            // of native 4K output or HDR display support on every Android device.
            Levels.SetFromSingleQualityLevel(3);
            SetResolutionScaleValueEx(100.0f);
            break;
        default:
            Levels.SetFromSingleQualityLevel(1);
            SetResolutionScaleValueEx(85.0f);
            ActivePreset = EOmegaGraphicsPreset::Balanced;
            break;
    }

    Scalability::SetQualityLevels(Levels);
    ApplySettings(false);
}

void UOmegaGraphicsSettings::ApplyAndSaveOmegaPreset(EOmegaGraphicsPreset Preset)
{
    ApplyOmegaPreset(Preset);
    SaveSettings();
}
