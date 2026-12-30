#pragma once

#include "CoreMinimal.h"
#include "ChaosVehicleWheel.h"
#include "OmegaChaos4x4Wheel.generated.h"

/** Front axle wheel: steering + AWD drive + service brake. */
UCLASS()
class PROJECTOMEGA_API UOmegaChaos4x4FrontWheel : public UChaosVehicleWheel
{
    GENERATED_BODY()

public:
    UOmegaChaos4x4FrontWheel();
};

/** Rear axle wheel: AWD drive + service brake + handbrake. */
UCLASS()
class PROJECTOMEGA_API UOmegaChaos4x4RearWheel : public UChaosVehicleWheel
{
    GENERATED_BODY()

public:
    UOmegaChaos4x4RearWheel();
};
