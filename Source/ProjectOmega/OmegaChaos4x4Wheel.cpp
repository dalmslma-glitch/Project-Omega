#include "OmegaChaos4x4Wheel.h"

UOmegaChaos4x4FrontWheel::UOmegaChaos4x4FrontWheel()
{
    AxleType = EAxleType::Front;
    WheelRadius = 46.0f;
    WheelWidth = 28.0f;
    bAffectedByEngine = true;
    bAffectedByBrake = true;
    bAffectedByHandbrake = false;
    bAffectedBySteering = true;
    MaxSteerAngle = 34.0f;
    MaxBrakeTorque = 2600.0f;
    SuspensionMaxRaise = 18.0f;
    SuspensionMaxDrop = 28.0f;
    SuspensionDampingRatio = 0.72f;
    SpringRate = 420000.0f;
    SpringPreload = 12000.0f;
    CorneringStiffness = 850.0f;
    FrictionForceMultiplier = 1.15f;
    WheelLoadRatio = 1.0f;
    bABSEnabled = true;
    bTractionControlEnabled = true;
}

UOmegaChaos4x4RearWheel::UOmegaChaos4x4RearWheel()
{
    AxleType = EAxleType::Rear;
    WheelRadius = 46.0f;
    WheelWidth = 28.0f;
    bAffectedByEngine = true;
    bAffectedByBrake = true;
    bAffectedByHandbrake = true;
    bAffectedBySteering = false;
    MaxBrakeTorque = 2600.0f;
    MaxHandBrakeTorque = 5200.0f;
    SuspensionMaxRaise = 18.0f;
    SuspensionMaxDrop = 30.0f;
    SuspensionDampingRatio = 0.78f;
    SpringRate = 390000.0f;
    SpringPreload = 10000.0f;
    CorneringStiffness = 800.0f;
    FrictionForceMultiplier = 1.15f;
    WheelLoadRatio = 1.0f;
    bABSEnabled = true;
    bTractionControlEnabled = true;
}
