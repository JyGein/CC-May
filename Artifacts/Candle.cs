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

internal class Candle : Artifact, IRegisterable
{
    public int counter = 0;
    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
    {
        helper.Content.Artifacts.RegisterArtifact("Candle", new()
        {
            ArtifactType = MethodBase.GetCurrentMethod()!.DeclaringType!,
            Meta = new()
            {
                owner = ModEntry.Instance.MayDeck.Deck,
                pools = [ArtifactPool.Common]
            },
            Sprite = ModEntry.RegisterSprite(package, "Assets/Artifact/candle.png").Sprite,
            Name = ModEntry.Instance.AnyLocalizations.Bind(["artifact", "candle", "name"]).Localize,
            Description = ModEntry.Instance.AnyLocalizations.Bind(["artifact", "candle", "desc"]).Localize
        });
    }

    public override List<Tooltip>? GetExtraTooltips()
        => [.. StatusMeta.GetTooltips(ModEntry.Instance.KokoroApi.RedrawStatus.Status, 1)];

    public override void OnTurnStart(State state, Combat combat)
    {
        combat.QueueImmediate(new AStatus()
        {
            status = ModEntry.Instance.KokoroApi.RedrawStatus.Status,
            statusAmount = 1,
            targetPlayer = true
        });
    }
}
