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

internal class ShardofStrength : Card, IRegisterable
{
    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
    {
        helper.Content.Cards.RegisterCard("ShardofStrength", new()
        {
            CardType = MethodBase.GetCurrentMethod()!.DeclaringType!,
            Meta = new()
            {
                deck = ModEntry.Instance.MayDeck.Deck,
                rarity = Rarity.uncommon,
                upgradesTo = [Upgrade.A, Upgrade.B]
            },
            Name = ModEntry.Instance.AnyLocalizations.Bind(["card", "shardofStrength", "name"]).Localize
        });
    }

    public override CardData GetData(State state)
        => new()
        {
            art = upgrade == Upgrade.A ? (flipped ? StableSpr.cards_Adaptability_Bottom : StableSpr.cards_Adaptability_Top) : ModEntry.Instance.DefaultCardBackground.Sprite,
            cost = 0,
            floppable = upgrade == Upgrade.A
        };

    public override List<CardAction> GetActions(State s, Combat c)
        => upgrade switch {
            Upgrade.A => [
                new AStatus {
                    status = Status.overdrive,
                    statusAmount = 1,
                    targetPlayer = true
                }.MakeDisableableCostAction(1).AsCardAction.SetDisabled(flipped),
                new ADummyAction(),
                new AAttack {
                    damage = GetDmg(s, 1)
                }.MakeDisableableCostAction(1).AsCardAction.SetDisabled(!flipped)
            ],
            _ => [
                new AStatus {
                    status = Status.overdrive,
                    statusAmount = 1,
                    targetPlayer = true,
                    shardcost = upgrade == Upgrade.B ? null : 1
                },
            ]
        };
}
