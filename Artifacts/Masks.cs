using JyGein.May.Cards;
using Nanoray.PluginManager;
using Nickel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace JyGein.May.Artifacts;

internal class Masks : Artifact, IRegisterable
{
    public int counter = 0;
    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
    {
        helper.Content.Artifacts.RegisterArtifact("Masks", new()
        {
            ArtifactType = MethodBase.GetCurrentMethod()!.DeclaringType!,
            Meta = new()
            {
                owner = ModEntry.Instance.MayDeck.Deck,
                pools = [ArtifactPool.Common]
            },
            Sprite = ModEntry.RegisterSprite(package, "Assets/Artifact/masks.png").Sprite,
            Name = ModEntry.Instance.AnyLocalizations.Bind(["artifact", "masks", "name"]).Localize,
            Description = ModEntry.Instance.AnyLocalizations.Bind(["artifact", "masks", "desc"]).Localize
        });
    }

    public override List<Tooltip>? GetExtraTooltips()
        => [.. StatusMeta.GetTooltips(Status.libra, 1)];

    public override void OnTurnStart(State state, Combat combat)
    {
        this.counter += 1;
        if (this.counter >= 3)
        {
            combat.QueueImmediate(new AStatus()
            {
                status = Status.libra,
                statusAmount = 1,
                targetPlayer = true
            });
            this.Pulse();
            counter = 0;
        }
    }
    public override int? GetDisplayNumber(State s)
    {
        if (this.counter != 0)
            return this.counter;
        return null;
    }
}
