#include "OmegaAirVehiclePawn.h"
#include "Camera/CameraComponent.h"
#include "Components/BoxComponent.h"
#include "Components/InputComponent.h"
#include "Components/SceneComponent.h"
#include "Components/StaticMeshComponent.h"
#include "GameFramework/FloatingPawnMovement.h"
#include "GameFramework/SpringArmComponent.h"
AOmegaAirVehiclePawn::AOmegaAirVehiclePawn()
{
 PrimaryActorTick.bCanEverTick=true;
 CollisionRoot=CreateDefaultSubobject<UBoxComponent>(TEXT("AirVehicleCollision"));
 SetRootComponent(CollisionRoot);
 CollisionRoot->SetBoxExtent(FVector(220,150,70));
 CollisionRoot->SetCollisionProfileName(TEXT("Pawn"));
 VehicleVisual=CreateDefaultSubobject<UStaticMeshComponent>(TEXT("AirVehicleVisual"));
 VehicleVisual->SetupAttachment(CollisionRoot);
 VehicleVisual->SetCollisionEnabled(ECollisionEnabled::NoCollision);
 FlightMovement=CreateDefaultSubobject<UFloatingPawnMovement>(TEXT("FlightMovement"));
 FlightMovement->UpdatedComponent=CollisionRoot;
 FlightMovement->MaxSpeed=MaximumSpeed;
 FlightMovement->Acceleration=Acceleration;
 FlightMovement->Deceleration=500;
 CameraBoom=CreateDefaultSubobject<USpringArmComponent>(TEXT("AirVehicleCameraBoom"));
 CameraBoom->SetupAttachment(CollisionRoot);
 CameraBoom->TargetArmLength=900;
 CameraBoom->SetRelativeLocation(FVector(0,0,220));
 CameraBoom->bEnableCameraLag=true;
 CameraBoom->CameraLagSpeed=4;
 FollowCamera=CreateDefaultSubobject<UCameraComponent>(TEXT("AirVehicleCamera"));
 FollowCamera->SetupAttachment(CameraBoom,USpringArmComponent::SocketName);
 AutoPossessPlayer=EAutoReceiveInput::Disabled;
}
void AOmegaAirVehiclePawn::Tick(float DeltaSeconds)
{
 Super::Tick(DeltaSeconds);
 const float EffectiveThrottle=bBrakePressed?0.0f:ThrottleInput;
 if(!FMath::IsNearlyZero(EffectiveThrottle))
  AddMovementInput(FVector::UpVector,EffectiveThrottle);
 if(!FMath::IsNearlyZero(PitchInput))
  AddMovementInput(GetActorForwardVector(),PitchInput);
 const float Pitch=FMath::Clamp(PitchInput,-1.0f,1.0f)*MaximumPitchDegrees;
 const float Roll=FMath::Clamp(RollInput,-1.0f,1.0f)*MaximumRollDegrees;
 AddActorLocalRotation(FRotator(Pitch*DeltaSeconds,YawInput*65.0f*DeltaSeconds,Roll*DeltaSeconds));
 FlightMovement->MaxSpeed=bBrakePressed?MaximumSpeed*0.25f:MaximumSpeed;
 const FQuat RotorDelta(RotorSpinAxis.GetSafeNormal(),FMath::DegreesToRadians(RotorDegreesPerSecond*DeltaSeconds));
 for(const TObjectPtr<UStaticMeshComponent>& Rotor:RotorComponents)
  if(IsValid(Rotor)) Rotor->AddLocalRotation(RotorDelta);
}
void AOmegaAirVehiclePawn::SetupPlayerInputComponent(UInputComponent* Input)
{
 Super::SetupPlayerInputComponent(Input);
 if(!Input)return;
 Input->BindAxis(TEXT("AirThrottle"),this,&AOmegaAirVehiclePawn::HandleThrottleAxis);
 Input->BindAxis(TEXT("AirYaw"),this,&AOmegaAirVehiclePawn::HandleYawAxis);
 Input->BindAxis(TEXT("AirPitch"),this,&AOmegaAirVehiclePawn::HandlePitchAxis);
 Input->BindAxis(TEXT("AirRoll"),this,&AOmegaAirVehiclePawn::HandleRollAxis);
}
void AOmegaAirVehiclePawn::TouchThrottle(float V){ThrottleInput=FMath::Clamp(V,-1.0f,1.0f);}
void AOmegaAirVehiclePawn::TouchYaw(float V){YawInput=FMath::Clamp(V,-1.0f,1.0f);}
void AOmegaAirVehiclePawn::TouchPitch(float V){PitchInput=FMath::Clamp(V,-1.0f,1.0f);}
void AOmegaAirVehiclePawn::TouchRoll(float V){RollInput=FMath::Clamp(V,-1.0f,1.0f);}
void AOmegaAirVehiclePawn::TouchBrake(bool V){bBrakePressed=V;}
void AOmegaAirVehiclePawn::SetLandingGearDeployed(bool V)
{
 bLandingGearDeployed=V;
 for(const TObjectPtr<USceneComponent>& P:LandingGearPivots)
  if(IsValid(P))P->SetRelativeRotation(V?LandingGearDeployedRotation:LandingGearRetractedRotation);
}
void AOmegaAirVehiclePawn::SetDoorOpen(bool V)
{
 bDoorOpen=V;
 for(const TObjectPtr<USceneComponent>& P:DoorPivots)
  if(IsValid(P))P->SetRelativeRotation(V?DoorOpenRotation:DoorClosedRotation);
}
void AOmegaAirVehiclePawn::HandleThrottleAxis(float V){TouchThrottle(V);}
void AOmegaAirVehiclePawn::HandleYawAxis(float V){TouchYaw(V);}
void AOmegaAirVehiclePawn::HandlePitchAxis(float V){TouchPitch(V);}
void AOmegaAirVehiclePawn::HandleRollAxis(float V){TouchRoll(V);}
