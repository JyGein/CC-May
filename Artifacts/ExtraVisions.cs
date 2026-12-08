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

internal class ExtraVisions : Artifact, IRegisterable
{
    public int counter = 0;
    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
    {
        helper.Content.Artifacts.RegisterArtifact("ExtraVisions", new()
        {
            ArtifactType = MethodBase.GetCurrentMethod()!.DeclaringType!,
            Meta = new()
            {
                owner = ModEntry.Instance.MayDeck.Deck,
                pools = [ArtifactPool.Common]
            },
            Sprite = ModEntry.RegisterSprite(package, "Assets/Artifact/extra_visions.png").Sprite,
            Name = ModEntry.Instance.AnyLocalizations.Bind(["artifact", "extraVisions", "name"]).Localize,
            Description = ModEntry.Instance.AnyLocalizations.Bind(["artifact", "extraVisions", "desc"]).Localize
        });
    }

    public override List<Tooltip>? GetExtraTooltips()
        => [new TTCard() { card = new CrystalBall() }, .. StatusMeta.GetTooltips(Status.evade, 1)];

    public override void OnPlayerPlayCard(int energyCost, Deck deck, Card card, State state, Combat combat, int handPosition, int handCount)
    {
        if (card is not CrystalBall) return;
        this.counter += 1;
        if (this.counter >= 3)
        {
            combat.QueueImmediate(new AStatus()
            {
                status = Status.evade,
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
