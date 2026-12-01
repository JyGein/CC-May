using HarmonyLib;
using JyGein.May.Actions;
using JyGein.May.Features;
using JyGein.May.Statuses;
using Nanoray.PluginManager;
using Nickel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace JyGein.May.Cards;

internal class Comfort : Card, IRegisterable
{
    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
    {
        helper.Content.Cards.RegisterCard("Comfort", new()
        {
            CardType = MethodBase.GetCurrentMethod()!.DeclaringType!,
            Meta = new()
            {
                deck = ModEntry.Instance.MayDeck.Deck,
                rarity = Rarity.common,
                upgradesTo = [Upgrade.A, Upgrade.B]
            },
            Name = ModEntry.Instance.AnyLocalizations.Bind(["card", "comfort", "name"]).Localize
        });
    }

    public override CardData GetData(State state)
        => new()
        {
            art = ModEntry.Instance.DefaultCardBackground.Sprite,
            cost = 1
        };

    public override List<CardAction> GetActions(State s, Combat c)
        => [
            upgrade == Upgrade.A ? ModEntry.Instance.BjornApi.NewASmartShield(2)
            : new AStatus {
                status = Status.tempShield,
                statusAmount = 2,
                targetPlayer = true
            },
            upgrade == Upgrade.B ? new ASpawn {
                thing = new Geode()
            }
            : new AStatus {
                status = Status.shard,
                statusAmount = 1,
                targetPlayer = true
            }
        ];
}
