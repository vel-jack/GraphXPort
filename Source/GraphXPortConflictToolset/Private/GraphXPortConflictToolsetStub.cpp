#include "Modules/ModuleManager.h"

// The real toolset lives in <Plugin>/ToolsetRegistryIntegration and is compiled only when the
// ToolsetRegistry engine plugin exists (UE 5.8+). It carries its own IMPLEMENT_MODULE, so this
// empty one exists purely so the module still loads on engines without ToolsetRegistry.
#if !GRAPHXPORT_WITH_TOOLSET_REGISTRY
IMPLEMENT_MODULE(FDefaultModuleImpl, GraphXPortConflictToolset)
#endif
