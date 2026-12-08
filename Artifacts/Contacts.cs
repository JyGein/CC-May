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

internal class Contacts : Artifact, IRegisterable
{
    public int counter = 0;
    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
    {
        helper.Content.Artifacts.RegisterArtifact("Contacts", new()
        {
            ArtifactType = MethodBase.GetCurrentMethod()!.DeclaringType!,
            Meta = new()
            {
                owner = ModEntry.Instance.MayDeck.Deck,
                pools = [ArtifactPool.Boss]
            },
            Sprite = ModEntry.RegisterSprite(package, "Assets/Artifact/contacts.png").Sprite,
            Name = ModEntry.Instance.AnyLocalizations.Bind(["artifact", "contacts", "name"]).Localize,
            Description = ModEntry.Instance.AnyLocalizations.Bind(["artifact", "contacts", "desc"]).Localize
        });
    }

    public override List<Tooltip>? GetExtraTooltips()
        => [.. StatusMeta.GetTooltips(Status.shard, 1)];

    public override void OnTurnStart(State state, Combat combat)
    {
        Pulse();
        combat.QueueImmediate(new AStatus()
        {
            status = Status.shard,
            statusAmount = 1,
            targetPlayer = true
        });
    }
}
