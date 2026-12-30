using UnrealBuildTool;

public class ProjectOmega : ModuleRules
{
    public ProjectOmega(ReadOnlyTargetRules Target) : base(Target)
    {
        PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;
        PublicDependencyModuleNames.AddRange(new string[]
        {
            "Core", "CoreUObject", "Engine", "InputCore", "AIModule", "NavigationSystem", "UMG", "Slate", "SlateCore", "ChaosVehicles"
        });
    }
}
