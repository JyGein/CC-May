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

internal class Determination : Card, IRegisterable
{
    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
    {
        helper.Content.Cards.RegisterCard("Determination", new()
        {
            CardType = MethodBase.GetCurrentMethod()!.DeclaringType!,
            Meta = new()
            {
                deck = ModEntry.Instance.MayDeck.Deck,
                rarity = Rarity.uncommon,
                upgradesTo = [Upgrade.A, Upgrade.B]
            },
            Name = ModEntry.Instance.AnyLocalizations.Bind(["card", "determination", "name"]).Localize
        });
    }

    public override CardData GetData(State state)
        => new()
        {
            art = ModEntry.Instance.DefaultCardBackground.Sprite,
            cost = 2
        };

    public override List<CardAction> GetActions(State s, Combat c)
    {
        List<CardAction> actions = [upgrade == Upgrade.B ? ModEntry.Instance.BjornApi.NewASmartShield(2)
            : new AStatus {
                status = Status.shield,
                statusAmount = 2,
                targetPlayer = true
            }
        ];

        if (upgrade == Upgrade.A) actions.Add(new AStatus
        {
            status = Status.tempShield,
            statusAmount = 2,
            targetPlayer = true
        });

        actions.Add(new AStatus
        {
            status = Status.overdrive,
            statusAmount = upgrade == Upgrade.B ? 3 : 1,
            targetPlayer = true,
            shardcost = upgrade == Upgrade.B ? 2 : null
        });

        if (upgrade == Upgrade.A) actions.Add(new AStatus
        {
            status = Status.overdrive,
            statusAmount = 1,
            targetPlayer = true,
            shardcost = 1
        });

        return actions;
    }
}
