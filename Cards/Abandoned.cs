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

internal class Abandoned : Card, IRegisterable
{
    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
    {
        helper.Content.Cards.RegisterCard("Abandoned", new()
        {
            CardType = MethodBase.GetCurrentMethod()!.DeclaringType!,
            Meta = new()
            {
                deck = ModEntry.Instance.MayDeck.Deck,
                rarity = Rarity.rare,
                upgradesTo = [Upgrade.A, Upgrade.B]
            },
            Name = ModEntry.Instance.AnyLocalizations.Bind(["card", "abandoned", "name"]).Localize
        });
    }

    public override CardData GetData(State state)
        => new()
        {
            art = ModEntry.Instance.DefaultCardBackground.Sprite,
            cost = upgrade == Upgrade.A ? 0 : 1
        };

    public override List<CardAction> GetActions(State s, Combat c)
    {
        List<CardAction> actions = [
            new AAttack {
                damage = GetDmg(s, upgrade == Upgrade.B ? 4 : 6),
                shardcost = upgrade == Upgrade.B ? 1 : 2
            }
        ];

        if (upgrade == Upgrade.B) actions.Add(new AAttack
        {
            damage = GetDmg(s, 4),
            shardcost = 1
        });

        return actions;
    }
}
