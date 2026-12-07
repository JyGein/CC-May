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

internal class ConstantGroundManager : IRegisterable, IKokoroApi.IV2.IStatusLogicApi.IHook, IKokoroApi.IV2.IStatusRenderingApi.IHook
{
    internal static ConstantGroundManager Instance = null!;
    internal static IStatusEntry ConstantGround = null!;
    internal static ISpriteEntry ConstantGroundIcon = null!;
    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
    {
        Instance = new ConstantGroundManager();

        ConstantGroundIcon = ModEntry.RegisterSprite(package, "Assets/Icons/constant_ground.png");

        ConstantGround = helper.Content.Statuses.RegisterStatus("ConstantGround", new()
        {
            Definition = new()
            {
                affectedByTimestop = true,
                color = Colors.textMain,
                icon = ConstantGroundIcon.Sprite,
                isGood = true
            },
            Name = ModEntry.Instance.AnyLocalizations.Bind(["status", "constantGround", "name"]).Localize,
            Description = ModEntry.Instance.AnyLocalizations.Bind(["status", "constantGround", "desc"]).Localize
        });

        IKokoroApi.IV2 Kokoro = ModEntry.Instance.KokoroApi;
        Kokoro.StatusLogic.RegisterHook(Instance);
        Kokoro.StatusRendering.RegisterHook(Instance);
    }

    public bool HandleStatusTurnAutoStep(IHandleStatusTurnAutoStepArgs args)
    {
        if (args.Status != ConstantGround.Status || args.Timing != IKokoroApi.IV2.IStatusLogicApi.StatusTurnTriggerTiming.TurnEnd) return false;
        args.Combat.Queue(new AStatus
        {
            status = Status.tempShield,
            statusAmount = args.Amount,
            targetPlayer = args.Ship.isPlayerShip,
            statusPulse = ConstantGround.Status
        });
        return true;
    }
}
