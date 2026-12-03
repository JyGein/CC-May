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

internal class BendingLight : Card, IRegisterable
{
    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
    {
        helper.Content.Cards.RegisterCard("BendingLight", new()
        {
            CardType = MethodBase.GetCurrentMethod()!.DeclaringType!,
            Meta = new()
            {
                deck = ModEntry.Instance.MayDeck.Deck,
                rarity = Rarity.uncommon,
                upgradesTo = [Upgrade.A, Upgrade.B]
            },
            Name = ModEntry.Instance.AnyLocalizations.Bind(["card", "bendingLight", "name"]).Localize
        });
    }

    public override CardData GetData(State state)
        => new()
        {
            art = ModEntry.Instance.DefaultCardBackground.Sprite,
            cost = 1,
            flippable = true
        };

    public override List<CardAction> GetActions(State s, Combat c)
    {
        List<CardAction> actions = [new ANeverMoved {
            targetPlayer = true,
            dir = upgrade == Upgrade.B ? 7 : 5
        }];

        if (upgrade == Upgrade.A) actions.Add(new AStatus
        {
            status = Status.droneShift,
            statusAmount = 1,
            targetPlayer = true
        });

        return actions;
    }
}
