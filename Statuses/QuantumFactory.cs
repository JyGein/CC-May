using JyGein.May.Actions;
using JyGein.May.Cards;
using JyGein.May.External;
using Nanoray.PluginManager;
using Nickel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static JyGein.May.External.IKokoroApi.IV2.IStatusLogicApi.IHook;
using static JyGein.May.External.IKokoroApi.IV2.IStatusRenderingApi.IHook;

namespace JyGein.May.Statuses;

internal class QuantumFactoryManager : IRegisterable, IKokoroApi.IV2.IStatusLogicApi.IHook, IKokoroApi.IV2.IStatusRenderingApi.IHook
{
    internal static QuantumFactoryManager Instance = null!;
    internal static IStatusEntry QuantumFactory = null!;
    internal static ISpriteEntry QuantumFactoryIcon = null!;
    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
    {
        Instance = new QuantumFactoryManager();

        QuantumFactoryIcon = ModEntry.RegisterSprite(package, "Assets/Icons/quantum_factory.png");

        QuantumFactory = helper.Content.Statuses.RegisterStatus("QuantumFactory", new()
        {
            Definition = new()
            {
                affectedByTimestop = true,
                color = Colors.textMain,
                icon = QuantumFactoryIcon.Sprite,
                isGood = true
            },
            Name = ModEntry.Instance.AnyLocalizations.Bind(["status", "quantumFactory", "name"]).Localize,
            Description = ModEntry.Instance.AnyLocalizations.Bind(["status", "quantumFactory", "desc"]).Localize
        });

        IKokoroApi.IV2 Kokoro = ModEntry.Instance.KokoroApi;
        Kokoro.StatusLogic.RegisterHook(Instance);
        Kokoro.StatusRendering.RegisterHook(Instance);
    }

    public bool HandleStatusTurnAutoStep(IHandleStatusTurnAutoStepArgs args)
    {
        if (args.Status != QuantumFactory.Status || args.Timing != IKokoroApi.IV2.IStatusLogicApi.StatusTurnTriggerTiming.TurnStart) return false;
        for(int i = 0; i < args.Amount; i++) 
            args.Combat.Queue(new ASpawn 
            {
                thing = new Geode(),
                statusPulse = QuantumFactory.Status
            });
        return true;
    }

    public IReadOnlyList<Tooltip> OverrideStatusTooltips(IOverrideStatusTooltipsArgs args)
    {
        if (args.Status != QuantumFactory.Status) return args.Tooltips;
        List<Tooltip> ttList = [.. args.Tooltips];
        ttList.AddRange(new Geode().GetTooltips());
        return ttList;
    }
}
