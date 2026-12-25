#include "OmegaAirVehiclePawn.h"
#include "Camera/CameraComponent.h"
#include "Components/BoxComponent.h"
#include "Components/InputComponent.h"
#include "Components/SceneComponent.h"
#include "Components/StaticMeshComponent.h"
#include "Engine/StaticMesh.h"
#include "GameFramework/FloatingPawnMovement.h"
#include "GameFramework/Character.h"
#include "GameFramework/Controller.h"
#include "GameFramework/CharacterMovementComponent.h"
#include "OmegaSquadCharacter.h"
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
 FlightMovement->Deceleration=500.0f;
 CameraBoom=CreateDefaultSubobject<USpringArmComponent>(TEXT("AirVehicleCameraBoom"));
 CameraBoom->SetupAttachment(CollisionRoot);
 CameraBoom->TargetArmLength=900.0f;
 CameraBoom->SetRelativeLocation(FVector(0,0,220));
 CameraBoom->bEnableCameraLag=true;
 CameraBoom->CameraLagSpeed=4.0f;
 FollowCamera=CreateDefaultSubobject<UCameraComponent>(TEXT("AirVehicleCamera"));
 FollowCamera->SetupAttachment(CameraBoom,USpringArmComponent::SocketName);
 AutoPossessPlayer=EAutoReceiveInput::Disabled;
}
void AOmegaAirVehiclePawn::BeginPlay()
{
 Super::BeginPlay();
 if(VehicleVisual&&!VehicleMeshAsset.IsNull())
 {
  if(UStaticMesh* ImportedMesh=VehicleMeshAsset.LoadSynchronous())
  {
   VehicleVisual->SetStaticMesh(ImportedMesh);
   UE_LOG(LogTemp,Log,TEXT("PROJECT OMEGA: Air vehicle mesh assigned: %s"),*ImportedMesh->GetName());
  }
  else UE_LOG(LogTemp,Warning,TEXT("PROJECT OMEGA: Configured aircraft mesh could not be loaded."));
 }
 HomeLocation=GetActorLocation();
 AltitudeHoldTargetZ=HomeLocation.Z;
 BatteryRemainingSeconds=FMath::Max(0.0f,BatteryCapacitySeconds);
}
void AOmegaAirVehiclePawn::Tick(float DeltaSeconds)
{
 Super::Tick(DeltaSeconds);
 if(DeltaSeconds<=0.0f)return;
 const float SignalPercent=GetSignalPercent();
 bSignalLost=SignalPercent<=0.0f;
 if(bSignalLost){bReturnToHome=true;bAltitudeHoldEnabled=true;ThrottleInput=0.0f;YawInput=0.0f;PitchInput=0.0f;RollInput=0.0f;}
 if(CameraBoom)CameraBoom->SetRelativeRotation(FRotator(RemoteCameraPitch,RemoteCameraYaw,0.0f));
 const float BatteryRatio=BatteryCapacitySeconds>0.0f?BatteryRemainingSeconds/BatteryCapacitySeconds:0.0f;
 const float BatterySpeedScale=BatteryRatio<=0.0f?0.25f:(BatteryRatio<0.15f?0.45f:1.0f);
 const float EffectiveThrottle=(bBrakePressed||BatteryRatio<=0.0f)?0.0f:ThrottleInput;
 if(bReturnToHome)
 {
  FVector ToHome=HomeLocation-GetActorLocation();
  ToHome.Z=0.0f;
  if(ToHome.SizeSquared2D()>FMath::Square(ReturnHomeArrivalRadius))
   AddMovementInput(ToHome.GetSafeNormal2D(),1.0f);
  else bReturnToHome=false;
 }
 else if(!FMath::IsNearlyZero(PitchInput)) AddMovementInput(GetActorForwardVector(),PitchInput);
 if(bAltitudeHoldEnabled)
 {
  const float AltitudeError=AltitudeHoldTargetZ-GetActorLocation().Z;
  const float HoldCorrection=FMath::Clamp(AltitudeError*AltitudeHoldGain,-0.45f,0.45f);
  AddMovementInput(FVector::UpVector,HoldCorrection+(bReturnToHome?0.0f:EffectiveThrottle*0.35f));
 }
 else if(!FMath::IsNearlyZero(EffectiveThrottle)) AddMovementInput(FVector::UpVector,EffectiveThrottle);
 const float Pitch=bReturnToHome?0.0f:FMath::Clamp(PitchInput,-1.0f,1.0f)*MaximumPitchDegrees;
 const float Roll=bReturnToHome?0.0f:FMath::Clamp(RollInput,-1.0f,1.0f)*MaximumRollDegrees;
 AddActorLocalRotation(FRotator(Pitch*DeltaSeconds,YawInput*65.0f*DeltaSeconds,Roll*DeltaSeconds));
 if(FlightMovement)FlightMovement->MaxSpeed=MaximumSpeed*BatterySpeedScale*(bBrakePressed?0.25f:1.0f);
 const float Demand=FMath::Abs(EffectiveThrottle)+FMath::Abs(PitchInput)+FMath::Abs(RollInput)+(bReturnToHome?0.5f:0.0f);
 const float Drain=(BatteryIdleDrainPerSecond+BatteryFlightDrainPerSecond*FMath::Clamp(Demand,0.0f,2.5f))*DeltaSeconds;
 BatteryRemainingSeconds=FMath::Max(0.0f,BatteryRemainingSeconds-Drain);
 const float RotorScale=BatteryRatio<=0.0f?0.35f:(BatteryRatio<0.15f?0.65f:1.0f);
 const FQuat RotorDelta(RotorSpinAxis.GetSafeNormal(),FMath::DegreesToRadians(RotorDegreesPerSecond*RotorScale*DeltaSeconds));
 for(const TObjectPtr<UStaticMeshComponent>& Rotor:RotorComponents)
  if(IsValid(Rotor))Rotor->AddLocalRotation(RotorDelta);
 UpdateMovingParts(DeltaSeconds);
}
void AOmegaAirVehiclePawn::SetupPlayerInputComponent(UInputComponent* Input)
{
 Super::SetupPlayerInputComponent(Input);
 if(!Input)return;
 Input->BindAxis(TEXT("AirThrottle"),this,&AOmegaAirVehiclePawn::HandleThrottleAxis);
 Input->BindAxis(TEXT("AirYaw"),this,&AOmegaAirVehiclePawn::HandleYawAxis);
 Input->BindAxis(TEXT("AirPitch"),this,&AOmegaAirVehiclePawn::HandlePitchAxis);
 Input->BindAxis(TEXT("AirRoll"),this,&AOmegaAirVehiclePawn::HandleRollAxis);
 Input->BindAction(TEXT("VehicleExit"),IE_Pressed,this,&AOmegaAirVehiclePawn::TouchExitVehicle);
}

bool AOmegaAirVehiclePawn::CanEnterVehicle() const
{
 return !OccupantCharacter && !Controller;
}
bool AOmegaAirVehiclePawn::EnterVehicle(ACharacter* Character)
{
 if(!IsValid(Character)||!CanEnterVehicle())return false;
 AController* CharacterController=Character->GetController();
 if(!CharacterController)return false;
 OccupantCharacter=Character;
 Character->SetActorHiddenInGame(true);
 Character->SetActorEnableCollision(false);
 CharacterController->Possess(this);
 if(Controller!=CharacterController)
 {
  Character->SetActorHiddenInGame(false);
  Character->SetActorEnableCollision(true);
  OccupantCharacter=nullptr;
  return false;
 }
 ThrottleInput=YawInput=PitchInput=RollInput=0.0f;
 bBrakePressed=false;
 return true;
}
bool AOmegaAirVehiclePawn::ExitVehicle()
{
 if(!IsValid(OccupantCharacter)||!Controller)return false;
 ACharacter* Character=OccupantCharacter;
 AController* DriverController=Controller;
 const FVector Right=GetActorRightVector();
 const FVector Forward=GetActorForwardVector();
 const FVector Candidates[]={GetActorLocation()-Right*ExitDistance-Forward*100.0f,GetActorLocation()+Right*ExitDistance-Forward*100.0f};
 Character->SetActorHiddenInGame(false);
 Character->SetActorEnableCollision(true);
 bool bPlaced=false;
 for(const FVector& Candidate:Candidates)
 {
  if(Character->TeleportTo(Candidate,GetActorRotation(),false,false)){bPlaced=true;break;}
 }
 if(!bPlaced)
 {
  Character->SetActorHiddenInGame(true);
  Character->SetActorEnableCollision(false);
  return false;
 }
 DriverController->Possess(Character);
 if(Character->GetController()!=DriverController)
 {
  Character->SetActorHiddenInGame(true);
  Character->SetActorEnableCollision(false);
  return false;
 }
 OccupantCharacter=nullptr;
 ThrottleInput=YawInput=PitchInput=RollInput=0.0f;
 bBrakePressed=false;
 return true;
}
void AOmegaAirVehiclePawn::TouchExitVehicle(){ExitVehicle();}

bool AOmegaAirVehiclePawn::BoardPassenger(AOmegaSquadCharacter* Soldier)
{
 if(!IsValid(Soldier)||!IsValid(Soldier->GetController())||PassengerSeatPoints.IsEmpty()||PassengerOccupants.Contains(Soldier))return false;
 if(FVector::DistSquared(Soldier->GetActorLocation(),GetActorLocation())>FMath::Square(1800.0f))return false;
 int32 SeatIndex=INDEX_NONE;
 for(int32 Index=0;Index<PassengerSeatPoints.Num();++Index)
 {
  if(IsValid(PassengerSeatPoints[Index])&&(!PassengerOccupants.IsValidIndex(Index)||!IsValid(PassengerOccupants[Index]))){SeatIndex=Index;break;}
 }
 if(SeatIndex==INDEX_NONE)return false;
 if(PassengerOccupants.Num()<PassengerSeatPoints.Num())PassengerOccupants.SetNum(PassengerSeatPoints.Num());
 UCharacterMovementComponent* Movement=Soldier->GetCharacterMovement();
 if(Movement){Movement->StopMovementImmediately();Movement->DisableMovement();}
 Soldier->StopAnimMontage();
 Soldier->GetController()->StopMovement();
 Soldier->SetActorEnableCollision(false);
 if(!Soldier->AttachToComponent(PassengerSeatPoints[SeatIndex],FAttachmentTransformRules::SnapToTargetNotIncludingScale))
 {
  Soldier->SetActorEnableCollision(true);
  if(Movement)Movement->SetMovementMode(MOVE_Walking);
  return false;
 }
 PassengerOccupants[SeatIndex]=Soldier;
 return true;
}
int32 AOmegaAirVehiclePawn::DisembarkAllPassengers()
{
 int32 Count=0;
 for(int32 Index=0;Index<PassengerOccupants.Num();++Index)
 {
  AOmegaSquadCharacter* Soldier=PassengerOccupants[Index];
  if(!IsValid(Soldier))continue;
  Soldier->DetachFromActor(FDetachmentTransformRules::KeepWorldTransform);
  const FVector Side=GetActorRightVector()*(Index%2==0?-1.0f:1.0f);
  const FVector ExitLocation=GetActorLocation()+Side*(320.0f+100.0f*(Index/2))-GetActorForwardVector()*180.0f;
  Soldier->SetActorLocation(ExitLocation,false,nullptr,ETeleportType::TeleportPhysics);
  Soldier->SetActorEnableCollision(true);
  if(UCharacterMovementComponent* Movement=Soldier->GetCharacterMovement())Movement->SetMovementMode(MOVE_Walking);
  PassengerOccupants[Index]=nullptr;
  ++Count;
 }
 return Count;
}
int32 AOmegaAirVehiclePawn::GetPassengerCount() const
{
 int32 Count=0;
 for(const AOmegaSquadCharacter* Soldier:PassengerOccupants)if(IsValid(Soldier))++Count;
 return Count;
}


void AOmegaAirVehiclePawn::TouchThrottle(float V){ThrottleInput=FMath::Clamp(V,-1.0f,1.0f);}
void AOmegaAirVehiclePawn::TouchYaw(float V){YawInput=FMath::Clamp(V,-1.0f,1.0f);}
void AOmegaAirVehiclePawn::TouchPitch(float V){PitchInput=FMath::Clamp(V,-1.0f,1.0f);}
void AOmegaAirVehiclePawn::TouchRoll(float V){RollInput=FMath::Clamp(V,-1.0f,1.0f);}
void AOmegaAirVehiclePawn::TouchBrake(bool V){bBrakePressed=V;}
void AOmegaAirVehiclePawn::SetAltitudeHoldEnabled(bool V)
{
 bAltitudeHoldEnabled=V;
 if(V)AltitudeHoldTargetZ=GetActorLocation().Z;
}
void AOmegaAirVehiclePawn::SetReturnToHomeEnabled(bool V)
{
 bReturnToHome=V;
 if(V)bAltitudeHoldEnabled=true;
}
float AOmegaAirVehiclePawn::GetBatteryPercent() const
{
 return BatteryCapacitySeconds>0.0f?100.0f*FMath::Clamp(BatteryRemainingSeconds/BatteryCapacitySeconds,0.0f,1.0f):0.0f;
}
void AOmegaAirVehiclePawn::SetRemoteCameraInput(float Yaw,float Pitch)
{
 if(bSignalLost||!GetWorld())return;
 const float DeltaSeconds=GetWorld()->GetDeltaSeconds();
 RemoteCameraYaw=FMath::UnwindDegrees(RemoteCameraYaw+Yaw*CameraDegreesPerInputSecond*DeltaSeconds);
 RemoteCameraPitch=FMath::Clamp(RemoteCameraPitch+Pitch*CameraDegreesPerInputSecond*DeltaSeconds,-CameraPitchLimit,CameraPitchLimit);
}
float AOmegaAirVehiclePawn::GetSignalPercent() const
{
 if(RemoteControlRange<=0.0f)return 0.0f;
 const float Distance=FVector::Dist2D(GetActorLocation(),HomeLocation);
 return 100.0f*FMath::Clamp(1.0f-Distance/RemoteControlRange,0.0f,1.0f);
}
void AOmegaAirVehiclePawn::SetLandingGearDeployed(bool V){bLandingGearDeployed=V;}
void AOmegaAirVehiclePawn::SetDoorOpen(bool V){bDoorOpen=V;}
void AOmegaAirVehiclePawn::UpdateMovingParts(float DeltaSeconds)
{
 const FRotator GearTarget=bLandingGearDeployed?LandingGearDeployedRotation:LandingGearRetractedRotation;
 for(const TObjectPtr<USceneComponent>& Pivot:LandingGearPivots)
  if(IsValid(Pivot))Pivot->SetRelativeRotation(FMath::RInterpTo(Pivot->GetRelativeRotation(),GearTarget,DeltaSeconds,MovingPartInterpSpeed));
 const FRotator DoorTarget=bDoorOpen?DoorOpenRotation:DoorClosedRotation;
 for(const TObjectPtr<USceneComponent>& Pivot:DoorPivots)
  if(IsValid(Pivot))Pivot->SetRelativeRotation(FMath::RInterpTo(Pivot->GetRelativeRotation(),DoorTarget,DeltaSeconds,MovingPartInterpSpeed));
}
void AOmegaAirVehiclePawn::HandleThrottleAxis(float V){TouchThrottle(V);}
void AOmegaAirVehiclePawn::HandleYawAxis(float V){TouchYaw(V);}
void AOmegaAirVehiclePawn::HandlePitchAxis(float V){TouchPitch(V);}
void AOmegaAirVehiclePawn::HandleRollAxis(float V){TouchRoll(V);}
