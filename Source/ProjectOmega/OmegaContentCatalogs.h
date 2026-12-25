#pragma once

#include "CoreMinimal.h"
#include "Engine/DataAsset.h"
#include "OmegaContentCatalogs.generated.h"

class APawn;
class UAnimInstance;
class USkeletalMesh;
class UStaticMesh;
class USoundBase;

UENUM(BlueprintType)
enum class EOmegaVehicleCategory : uint8
{
    UtilityTransport,
    ArmoredTransport,
    MainBattleTank,
    ArtilleryPlatform,
    Helicopter,
    FixedWingAircraft,
    SupportVehicle,
    ReconnaissanceVehicle,
    UnmannedAerialVehicle,
    InfantryFightingVehicle,
    MortarCarrier,
    AirDefenseVehicle,
    ArmoredReconnaissanceVehicle,
    MineResistantVehicle,
    LogisticsVehicle,
    EngineeringVehicle,
    RecoveryVehicle,
    AmphibiousVehicle,
    MobileCommandVehicle
};

UENUM(BlueprintType)
enum class EOmegaWeaponCategory : uint8
{
    Sidearm,
    AssaultWeapon,
    SubmachineWeapon,
    PrecisionWeapon,
    Shotgun,
    SupportWeapon,
    Launcher,
    RocketLauncher,
    HeavyEmplacement,
    NonLethal,
    Mortar,
    AntiAircraftLauncher,
    AntiAircraftCannon
};

UENUM(BlueprintType)
enum class EOmegaVehicleControlMode : uint8
{
    GroundWheeled,
    GroundTracked,
    Rotorcraft,
    FixedWing,
    RemoteDrone,
    StationaryEmplacement,
    Amphibious,
    TurretedEmplacement
};

/** Metadata only. A playable vehicle still needs a configured Pawn, movement,
 * physics, meshes, seats, animations, audio and QA. */
USTRUCT(BlueprintType)
struct PROJECTOMEGA_API FOmegaVehicleDefinition
{
    GENERATED_BODY()

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Vehicles")
    FName VehicleId = NAME_None;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Vehicles")
    FText DisplayName;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Vehicles")
    bool bUnlockedByDefault = false;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Vehicles")
    EOmegaVehicleCategory Category = EOmegaVehicleCategory::UtilityTransport;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Vehicles")
    EOmegaVehicleControlMode ControlMode = EOmegaVehicleControlMode::GroundWheeled;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Vehicles", meta=(ClampMin="1"))
    int32 SeatCount = 1;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Vehicles", meta=(ClampMin="0.0"))
    float DesignTopSpeedKmh = 0.0f;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Vehicles", meta=(ClampMin="1.0"))
    float GameplayDurability = 1000.0f;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Vehicles")
    bool bCanCarrySquad = false;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Vehicles")
    bool bSupportsPhotoMode = true;

    /** Main imported body or assembled static vehicle mesh. */
    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Vehicles")
    TSoftObjectPtr<UStaticMesh> VehicleMesh;

    /** Optional skeletal rig for animated wheels, tracks, rotors or moving parts. */
    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Vehicles")
    TSoftObjectPtr<USkeletalMesh> VehicleRigMesh;

    /** Optional Animation Blueprint class associated with VehicleRigMesh. */
    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Vehicles")
    TSoftClassPtr<UAnimInstance> VehicleAnimationClass;

    /** Optional separately imported pieces such as wheels, tracks and rotor blades. */
    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Vehicles")
    TArray<TSoftObjectPtr<UStaticMesh>> ComponentMeshes;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Vehicles")
    TSoftClassPtr<APawn> VehiclePawnClass;
};

/** Values are fictional game-balance parameters, not real-world specifications. */
USTRUCT(BlueprintType)
struct PROJECTOMEGA_API FOmegaWeaponDefinition
{
    GENERATED_BODY()

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Weapons")
    FName WeaponId = NAME_None;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Weapons")
    FText DisplayName;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Weapons")
    EOmegaWeaponCategory Category = EOmegaWeaponCategory::AssaultWeapon;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Weapons", meta=(ClampMin="1"))
    int32 MagazineCapacity = 30;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Weapons", meta=(ClampMin="0.0"))
    float GameplayDamage = 20.0f;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Weapons", meta=(ClampMin="0.01"))
    float GameplayFireInterval = 0.1f;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Weapons")
    TSoftObjectPtr<USkeletalMesh> FirstPersonMesh;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Weapons")
    TSoftObjectPtr<USkeletalMesh> ThirdPersonMesh;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Weapons")
    TSoftObjectPtr<USoundBase> FireSound;
};

USTRUCT(BlueprintType)
struct PROJECTOMEGA_API FOmegaGarageEntry
{
    GENERATED_BODY()

    UPROPERTY(BlueprintReadOnly, Category="Omega|Garage")
    FOmegaVehicleDefinition Vehicle;

    UPROPERTY(BlueprintReadOnly, Category="Omega|Garage")
    bool bIsUnlocked = false;

    UPROPERTY(BlueprintReadOnly, Category="Omega|Garage")
    bool bIsSelected = false;

    UPROPERTY(BlueprintReadOnly, Category="Omega|Garage")
    bool bHasVehicleVisual = false;

    UPROPERTY(BlueprintReadOnly, Category="Omega|Garage")
    bool bHasPlayablePawnClass = false;
};

UCLASS(BlueprintType)
class PROJECTOMEGA_API UOmegaVehicleCatalog : public UDataAsset
{
    GENERATED_BODY()

public:
    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Vehicles")
    TArray<FOmegaVehicleDefinition> Vehicles;
};

UCLASS(BlueprintType)
class PROJECTOMEGA_API UOmegaWeaponCatalog : public UDataAsset
{
    GENERATED_BODY()

public:
    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Weapons")
    TArray<FOmegaWeaponDefinition> Weapons;
};
