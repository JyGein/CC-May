using JyGein.May.Actions;
using JyGein.May.External;
using Nanoray.PluginManager;
using Nickel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static JyGein.May.External.IKokoroApi.IV2.IStatusLogicApi.IHook;

namespace JyGein.May.Statuses;

internal class ToBeReturnedManager : IRegisterable, IKokoroApi.IV2.IStatusLogicApi.IHook
{
    internal static ToBeReturnedManager Instance = null!;
    internal static IStatusEntry ToBeReturnedLeft = null!;
    internal static IStatusEntry ToBeReturnedRight = null!;
    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
    {
        Instance = new ToBeReturnedManager();

        ToBeReturnedLeft = helper.Content.Statuses.RegisterStatus("ToBeReturnedLeft", new()
        {
            Definition = new()
            {
                affectedByTimestop = true,
                color = Colors.textMain,
                icon = ANeverMoved.NeverMovedLeft.Sprite,
                isGood = true
            },
            Name = ModEntry.Instance.AnyLocalizations.Bind(["status", "toBeReturned", "name"]).Localize,
            Description = ModEntry.Instance.AnyLocalizations.Bind(["status", "toBeReturned", "desc", "left"]).Localize
        });
        ToBeReturnedRight = helper.Content.Statuses.RegisterStatus("ToBeReturnedRight", new()
        {
            Definition = new()
            {
                affectedByTimestop = true,
                color = Colors.textMain,
                icon = ANeverMoved.NeverMovedRight.Sprite,
                isGood = true
            },
            Name = ModEntry.Instance.AnyLocalizations.Bind(["status", "toBeReturned", "name"]).Localize,
            Description = ModEntry.Instance.AnyLocalizations.Bind(["status", "toBeReturned", "desc", "right"]).Localize
        });

        IKokoroApi.IV2 Kokoro = ModEntry.Instance.KokoroApi;
        Kokoro.StatusLogic.RegisterHook(Instance);
    }

    public bool HandleStatusTurnAutoStep(IHandleStatusTurnAutoStepArgs args)
    {
        if (args.Ship.Get(Status.timeStop) > 0 || args.Timing != IKokoroApi.IV2.IStatusLogicApi.StatusTurnTriggerTiming.TurnEnd) return false;

        if (args.Status == ToBeReturnedLeft.Status && args.Amount > 0)
        {
            args.Combat.Queue(new AMove
            {
                dir = -args.Amount,
                isTeleport = true,
                targetPlayer = args.Ship == args.State.ship,
                statusPulse = ToBeReturnedLeft.Status
            });
            args.Amount = 0;
            return true;
        }
        else if (args.Status == ToBeReturnedRight.Status && args.Amount > 0)
        {
            args.Combat.Queue(new AMove
            {
                dir = args.Amount,
                isTeleport = true,
                targetPlayer = args.Ship == args.State.ship,
                statusPulse = ToBeReturnedRight.Status
            });
            args.Amount = 0;
            return true;
        }
        return false;
    }
}
