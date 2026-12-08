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

internal class StealingTeethManager : IRegisterable, IKokoroApi.IV2.IStatusLogicApi.IHook, IKokoroApi.IV2.IStatusRenderingApi.IHook
{
    internal static StealingTeethManager Instance = null!;
    internal static IStatusEntry StealingTeeth = null!;
    internal static ISpriteEntry StealingTeethIcon = null!;
    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
    {
        Instance = new StealingTeethManager();

        StealingTeethIcon = ModEntry.RegisterSprite(package, "Assets/Icons/stealing_teeth.png");

        StealingTeeth = helper.Content.Statuses.RegisterStatus("StealingTeeth", new()
        {
            Definition = new()
            {
                affectedByTimestop = true,
                color = Colors.textMain,
                icon = StealingTeethIcon.Sprite,
                isGood = true
            },
            Name = ModEntry.Instance.AnyLocalizations.Bind(["status", "stealingTeeth", "name"]).Localize,
            Description = ModEntry.Instance.AnyLocalizations.Bind(["status", "stealingTeeth", "desc"]).Localize
        });

        IKokoroApi.IV2 Kokoro = ModEntry.Instance.KokoroApi;
        Kokoro.StatusLogic.RegisterHook(Instance);
        Kokoro.StatusRendering.RegisterHook(Instance);

        ModEntry.Instance.Helper.Events.RegisterAfterArtifactsHook(nameof(Artifact.OnEnemyGetHit), (State state, Combat combat, Part? part) =>
        {
            int stealingTeethAmount = state.ship.Get(StealingTeeth.Status);
            if (stealingTeethAmount > 0)
            {
                combat.Queue(new AStatus
                {
                    status = Status.shard,
                    statusAmount = stealingTeethAmount,
                    targetPlayer = true,
                    statusPulse = StealingTeeth.Status
                });
            }
        });
    }

    public bool HandleStatusTurnAutoStep(IHandleStatusTurnAutoStepArgs args)
    {
        if (args.Status != StealingTeeth.Status || args.Timing != IKokoroApi.IV2.IStatusLogicApi.StatusTurnTriggerTiming.TurnEnd) return false;
        args.Amount--;
        return true;
    }

    public IReadOnlyList<Tooltip> OverrideStatusTooltips(IOverrideStatusTooltipsArgs args)
    {
        if (args.Status != StealingTeeth.Status) return args.Tooltips;
        List<Tooltip> ttList = [.. args.Tooltips];
        ttList.AddRange(StatusMeta.GetTooltips(Status.shard, args.Amount));
        return ttList;
    }
}
