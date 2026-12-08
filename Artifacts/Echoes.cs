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

internal class Echoes : Artifact, IRegisterable
{
    public int counter = 0;
    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
    {
        helper.Content.Artifacts.RegisterArtifact("Echoes", new()
        {
            ArtifactType = MethodBase.GetCurrentMethod()!.DeclaringType!,
            Meta = new()
            {
                owner = ModEntry.Instance.MayDeck.Deck,
                pools = [ArtifactPool.Common]
            },
            Sprite = ModEntry.RegisterSprite(package, "Assets/Artifact/echoes.png").Sprite,
            Name = ModEntry.Instance.AnyLocalizations.Bind(["artifact", "echoes", "name"]).Localize,
            Description = ModEntry.Instance.AnyLocalizations.Bind(["artifact", "echoes", "desc"]).Localize
        });
    }

    public override List<Tooltip>? GetExtraTooltips()
        => [.. StatusMeta.GetTooltips(Status.overdrive, 1)];

    public override void OnTurnStart(State state, Combat combat)
    {
        this.counter += 1;
        if (this.counter <= 2)
        {
            combat.QueueImmediate(new AStatus()
            {
                status = Status.overdrive,
                statusAmount = 1,
                targetPlayer = true
            });
            this.Pulse();
        }
    }
    public override void OnCombatStart(State state, Combat combat)
    {
        counter = 0;
    }
}
