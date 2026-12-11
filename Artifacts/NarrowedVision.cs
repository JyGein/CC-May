using JyGein.May.Cards;
using JyGein.May.External;
using Nanoray.PluginManager;
using Nickel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace JyGein.May.Artifacts;

internal class NarrowedVision : Artifact, IRegisterable
{
    private static NarrowedVisionManager managerInstance = null!;
    public int counter = 0;
    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
    {
        managerInstance = new();
        helper.Content.Artifacts.RegisterArtifact("NarrowedVision", new()
        {
            ArtifactType = MethodBase.GetCurrentMethod()!.DeclaringType!,
            Meta = new()
            {
                owner = ModEntry.Instance.MayDeck.Deck,
                pools = [ArtifactPool.Boss]
            },
            Sprite = ModEntry.RegisterSprite(package, "Assets/Artifact/narrowed_vision.png").Sprite,
            Name = ModEntry.Instance.AnyLocalizations.Bind(["artifact", "narrowedVision", "name"]).Localize,
            Description = ModEntry.Instance.AnyLocalizations.Bind(["artifact", "narrowedVision", "desc"]).Localize
        });

        ModEntry.Instance.KokoroApi.RedrawStatus.RegisterHook(managerInstance);
    }

    public override List<Tooltip>? GetExtraTooltips()
        => [.. StatusMeta.GetTooltips(ModEntry.Instance.KokoroApi.RedrawStatus.Status, 1), .. StatusMeta.GetTooltips(Status.tempShield, 1)];

    public override void OnReceiveArtifact(State state) => state.ship.baseDraw -= 1;

    public override void OnRemoveArtifact(State state) => state.ship.baseDraw += 1;
}

internal class NarrowedVisionManager : IKokoroApi.IV2.IRedrawStatusApi.IHook
{
    public void AfterRedraw(IKokoroApi.IV2.IRedrawStatusApi.IHook.IAfterRedrawArgs args)
    {
        foreach (Artifact a in args.State.EnumerateAllArtifacts())
            if (a is NarrowedVision)
            {
                a.Pulse();
                args.Combat.Queue(
                    new AStatus
                    {
                        status = Status.tempShield,
                        statusAmount = 1,
                        targetPlayer = true
                    });
            }
    }
}
