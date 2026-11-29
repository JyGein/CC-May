using HarmonyLib;
using JyGein.May.Actions;
using JyGein.May.Features;
using Nanoray.PluginManager;
using Nickel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace JyGein.May.Cards;

internal class PieceofPraise : Card, IRegisterable
{
    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
    {
        helper.Content.Cards.RegisterCard("PieceofPraise", new()
        {
            CardType = MethodBase.GetCurrentMethod()!.DeclaringType!,
            Meta = new()
            {
                deck = ModEntry.Instance.MayDeck.Deck,
                rarity = Rarity.common,
                upgradesTo = [Upgrade.A, Upgrade.B]
            },
            Name = ModEntry.Instance.AnyLocalizations.Bind(["card", "pieceofPraise", "name"]).Localize
        });

        ReversibleManager.IsReversibleCardHook.Add(c => c.GetType() == typeof(PieceofPraise) && c.upgrade != Upgrade.B);
    }

    public override CardData GetData(State state)
        => new()
        {
            art = ModEntry.Instance.DefaultCardBackground.Sprite,
            cost = 1,
            flippable = upgrade != Upgrade.B
        };

    public override List<CardAction> GetActions(State s, Combat c)
    {
        List<CardAction> cardActions = [];

        cardActions.Add(new AStatus
        {
            status = Status.overdrive,
            statusAmount = 1,
            shardcost = 1,
            targetPlayer = true
        });

        if (upgrade == Upgrade.A) cardActions.Add(new AStatus
        {
            status = Status.droneShift,
            statusAmount = 1,
            targetPlayer = true
        });

        cardActions.Add(new AStatus
        {
            status = Status.tempShield,
            statusAmount = 1,
            targetPlayer = true
        });

        cardActions.Add(new AStatus
        {
            status = Status.shield,
            statusAmount = 1,
            shardcost = upgrade == Upgrade.B ? null : 1,
            targetPlayer = true
        });

        if (flipped) cardActions.Reverse();

        return cardActions;
    }
}
