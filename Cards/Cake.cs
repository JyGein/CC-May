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

internal class Cake : Card, IRegisterable
{
    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
    {
        helper.Content.Cards.RegisterCard("Cake", new()
        {
            CardType = MethodBase.GetCurrentMethod()!.DeclaringType!,
            Meta = new()
            {
                deck = ModEntry.Instance.MayDeck.Deck,
                rarity = Rarity.rare,
                upgradesTo = [Upgrade.A, Upgrade.B],
                dontOffer = true
            },
            Name = ModEntry.Instance.AnyLocalizations.Bind(["card", "cake", "name"]).Localize
        });
    }

    public override CardData GetData(State state)
        => new()
        {
            art = flipped ? StableSpr.cards_Adaptability_Bottom : StableSpr.cards_Adaptability_Top,
            cost = upgrade == Upgrade.A ? 0 : 1,
            floppable = true,
            exhaust = upgrade != Upgrade.B,
            singleUse = upgrade == Upgrade.B,
            temporary = upgrade != Upgrade.B
        };

    public override List<CardAction> GetActions(State s, Combat c)
        => upgrade switch {
            Upgrade.B => [
                new AStatus {
                    status = Status.overdrive,
                    statusAmount = 2,
                    targetPlayer = true,
                    disabled = flipped
                },
                new AHullMax {
                    amount = 2,
                    targetPlayer = true
                }.MakeDisableableCostAction(2).AsCardAction.SetDisabled(flipped),
                new ADummyAction(),
                new AShieldMax {
                    amount = 1,
                    targetPlayer = true,
                    disabled = !flipped
                },
                new AStatus {
                    status = Status.powerdrive,
                    statusAmount = 1,
                    targetPlayer = true
                }.MakeDisableableCostAction(2).AsCardAction.SetDisabled(!flipped)
            ],
            _ => [
                new AStatus {
                    status = Status.overdrive,
                    statusAmount = 1,
                    targetPlayer = true,
                    disabled = flipped
                },
                new AHeal {
                    healAmount = 1,
                    targetPlayer = true
                }.MakeDisableableCostAction(1).AsCardAction.SetDisabled(flipped),
                new ADummyAction(),
                new AStatus {
                    status = Status.shield,
                    statusAmount = 1,
                    targetPlayer = true,
                    disabled = !flipped
                },
                new AStatus {
                    status = Status.overdrive,
                    statusAmount = 2,
                    targetPlayer = true
                }.MakeDisableableCostAction(1).AsCardAction.SetDisabled(!flipped)
            ]
        };
}
