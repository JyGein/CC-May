using JyGein.May.Actions;
using JyGein.May.External;
using JyGein.May.Midrow;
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

internal class ReimagineManager : IRegisterable, IKokoroApi.IV2.IStatusLogicApi.IHook, IKokoroApi.IV2.IStatusRenderingApi.IHook
{
    internal static ReimagineManager Instance = null!;
    internal static IStatusEntry Reimagine = null!;
    internal static ISpriteEntry ReimagineIcon = null!;
    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
    {
        Instance = new();

        ReimagineIcon = ModEntry.RegisterSprite(package, "Assets/Icons/reimagine.png");

        Reimagine = helper.Content.Statuses.RegisterStatus("Reimagine", new()
        {
            Definition = new()
            {
                affectedByTimestop = true,
                color = Colors.textMain,
                icon = ReimagineIcon.Sprite,
                isGood = true
            },
            Name = ModEntry.Instance.AnyLocalizations.Bind(["status", "reimagine", "name"]).Localize,
            Description = ModEntry.Instance.AnyLocalizations.Bind(["status", "reimagine", "desc"]).Localize
        });

        IKokoroApi.IV2 Kokoro = ModEntry.Instance.KokoroApi;
        Kokoro.StatusLogic.RegisterHook(Instance);
        Kokoro.StatusRendering.RegisterHook(Instance);
    }

    public bool HandleStatusTurnAutoStep(IHandleStatusTurnAutoStepArgs args)
    {
        if (args.Status != Reimagine.Status || args.Timing != IKokoroApi.IV2.IStatusLogicApi.StatusTurnTriggerTiming.TurnStart) return false;
        for (int i = 0; i < args.Amount; i++)
            args.Combat.Queue(new ASpawn
            {
                thing = new PaintedBoulder(),
                statusPulse = Reimagine.Status
            });
        return true;
    }

    public IReadOnlyList<Tooltip> OverrideStatusTooltips(IOverrideStatusTooltipsArgs args)
    {
        if (args.Status != Reimagine.Status) return args.Tooltips;
        List<Tooltip> ttList = [.. args.Tooltips];
        ttList.AddRange(new PaintedBoulder().GetTooltips());
        return ttList;
    }
}
