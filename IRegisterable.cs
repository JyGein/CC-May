using Nanoray.PluginManager;
using Nickel;

namespace JyGein.May;

internal interface IRegisterable
{
    static abstract void Register(IPluginPackage<IModManifest> package, IModHelper helper);
}