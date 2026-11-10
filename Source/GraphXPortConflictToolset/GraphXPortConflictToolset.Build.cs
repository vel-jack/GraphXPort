using System.IO;
using EpicGames.Core;
using UnrealBuildTool;

public class GraphXPortConflictToolset : ModuleRules
{
    public GraphXPortConflictToolset(ReadOnlyTargetRules Target) : base(Target)
    {
        PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;
        PrivateDependencyModuleNames.AddRange(new[] { "Core", "CoreUObject", "Engine", "UnrealEd", "GraphXPortMerge", "UnrealMCP", "Json" });

        // ToolsetRegistry is an Experimental engine plugin introduced in UE 5.8, and this toolset
        // derives a UCLASS from its UToolsetDefinition. UHT rejects a UCLASS inside a preprocessor
        // block, so the dependent sources live outside this module directory and are only compiled
        // in when the plugin exists. On older engines the module loads empty and the same conflict
        // workflow stays reachable through GraphXPortMerge and UnrealMCP's own tools.
        bool bHasToolsetRegistry = Target.Version.MajorVersion > 5
            || (Target.Version.MajorVersion == 5 && Target.Version.MinorVersion >= 8);

        if (bHasToolsetRegistry)
        {
            PrivateDependencyModuleNames.Add("ToolsetRegistry");

            DirectoryReference IntegrationDir = DirectoryReference.Combine(
                new DirectoryReference(PluginDirectory), "ToolsetRegistryIntegration");
            if (!ConditionalAddModuleDirectory(IntegrationDir))
            {
                throw new BuildException("GraphXPort: ToolsetRegistryIntegration sources are missing at " + IntegrationDir);
            }
            PrivateIncludePaths.Add(Path.Combine(PluginDirectory, "ToolsetRegistryIntegration", "Private"));
        }

        PublicDefinitions.Add("GRAPHXPORT_WITH_TOOLSET_REGISTRY=" + (bHasToolsetRegistry ? "1" : "0"));
    }
}
