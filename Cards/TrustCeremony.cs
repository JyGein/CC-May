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

internal class TrustCeremony : Card, IRegisterable
{
    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
    {
        helper.Content.Cards.RegisterCard("TrustCeremony", new()
        {
            CardType = MethodBase.GetCurrentMethod()!.DeclaringType!,
            Meta = new()
            {
                deck = ModEntry.Instance.MayDeck.Deck,
                rarity = Rarity.rare,
                upgradesTo = [Upgrade.A, Upgrade.B]
            },
            Name = ModEntry.Instance.AnyLocalizations.Bind(["card", "trustCeremony", "name"]).Localize
        });

        ReversibleManager.IsReversibleCardHook.Add(c => c.GetType() == typeof(TrustCeremony));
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
        List<CardAction> actions = [
            new AStatus
            {
                status = Status.shard,
                statusAmount = 1,
                targetPlayer = true
            },
            new AStatus
            {
                status = upgrade == Upgrade.B ? BrittleChargeManager.BrittleCharge.Status : ModEntry.Instance.EquilynxApi.WeakenCharge.Status,
                statusAmount = 1,
                targetPlayer = true,
                shardcost = upgrade == Upgrade.B ? 5 : 4
            },
            new AStatus
            {
                status = Status.maxShard,
                statusAmount = 1,
                targetPlayer = true
            }
        ];

        if (upgrade == Upgrade.A)
        {
            actions.Add(new AStatus
            {
                status = ModEntry.Instance.KokoroApi.RedrawStatus.Status,
                statusAmount = 2,
                targetPlayer = true
            });
        }

        if (flipped) actions.Reverse();

        return actions;
    }
}
