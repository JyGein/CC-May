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

internal class HolyShard : Card, IRegisterable
{
    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
    {
        helper.Content.Cards.RegisterCard("HolyShard", new()
        {
            CardType = MethodBase.GetCurrentMethod()!.DeclaringType!,
            Meta = new()
            {
                deck = ModEntry.Instance.MayDeck.Deck,
                rarity = Rarity.rare,
                upgradesTo = [Upgrade.A, Upgrade.B]
            },
            Name = ModEntry.Instance.AnyLocalizations.Bind(["card", "holyShard", "name"]).Localize
        });
    }

    public override CardData GetData(State state)
        => new()
        {
            art = ModEntry.Instance.DefaultCardBackground.Sprite,
            cost = upgrade == Upgrade.A ? 0 : 1,
            exhaust = upgrade != Upgrade.B,
            singleUse = upgrade == Upgrade.B
        };

    public override List<CardAction> GetActions(State s, Combat c)
        => upgrade switch
        {
            Upgrade.B => [
                new AAddCardUpgraded {
                    shardcost = 1,
                    amount = 1,
                    card = new Cake { upgrade = Upgrade.B },
                    destination = CardDestination.Discard,
                    upgrade = Upgrade.B
                },
                new AAddCardUpgraded {
                    shardcost = 1,
                    amount = 1,
                    card = new Cake { upgrade = Upgrade.B },
                    destination = CardDestination.Discard,
                    upgrade = Upgrade.B,
                    omitFromTooltips = true
                }
            ],
            _ => [
                new AAddCard {
                    shardcost = 1,
                    amount = 1,
                    card = new Cake { upgrade = Upgrade.None },
                    destination = upgrade == Upgrade.A ? CardDestination.Deck : CardDestination.Discard
                },
                new AAddCard {
                    shardcost = 1,
                    amount = 1,
                    card = new Cake { upgrade = Upgrade.None },
                    destination = upgrade == Upgrade.A ? CardDestination.Deck : CardDestination.Discard,
                    omitFromTooltips = true
                }
            ]
        };
}
