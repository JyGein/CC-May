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

internal class ToothPact : Artifact, IRegisterable
{
    public int counter = 0;
    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
    {
        helper.Content.Artifacts.RegisterArtifact("ToothPact", new()
        {
            ArtifactType = MethodBase.GetCurrentMethod()!.DeclaringType!,
            Meta = new()
            {
                owner = ModEntry.Instance.MayDeck.Deck,
                pools = [ArtifactPool.Boss]
            },
            Sprite = ModEntry.RegisterSprite(package, "Assets/Artifact/tooth_pact.png").Sprite,
            Name = ModEntry.Instance.AnyLocalizations.Bind(["artifact", "toothPact", "name"]).Localize,
            Description = ModEntry.Instance.AnyLocalizations.Bind(["artifact", "toothPact", "desc"]).Localize
        });
    }

    public override List<Tooltip>? GetExtraTooltips()
        => [];

    public override void OnReceiveArtifact(State state) => ++state.ship.baseEnergy;

    public override void OnRemoveArtifact(State state) => --state.ship.baseEnergy;

    public override void OnTurnStart(State state, Combat combat)
    {
        combat.QueueImmediate(new AStatus()
        {
            status = ModEntry.Instance.KokoroApi.RedrawStatus.Status,
            statusAmount = 1,
            targetPlayer = true
        });
    }

    private bool prevent = false;
    public override void OnPlayerLoseHull(State state, Combat combat, int amount)
    {
        if (prevent) return;
        this.Pulse();
        prevent = true;
        state.ship.NormalDamage(state, combat, 1, null);
        prevent = false;
    }
}
