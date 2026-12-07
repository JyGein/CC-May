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

internal class StealingYourTeeth : Card, IRegisterable
{
    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
    {
        helper.Content.Cards.RegisterCard("StealingYourTeeth", new()
        {
            CardType = MethodBase.GetCurrentMethod()!.DeclaringType!,
            Meta = new()
            {
                deck = ModEntry.Instance.MayDeck.Deck,
                rarity = Rarity.rare,
                upgradesTo = [Upgrade.A, Upgrade.B]
            },
            Name = ModEntry.Instance.AnyLocalizations.Bind(["card", "stealingYourTeeth", "name"]).Localize
        });

        SemiDualManager.IsSemiDualCardHook.Add(c => c.GetType() == typeof(StealingYourTeeth) && c.upgrade == Upgrade.A);
    }

    public override CardData GetData(State state)
        => new()
        {
            art = upgrade != Upgrade.A ? ModEntry.Instance.DefaultCardBackground.Sprite : (flipped ? SemiDualManager.SemiDualAlwaysTopBottomCardArt : SemiDualManager.SemiDualAlwaysTopTopCardArt).Sprite,
            cost = upgrade == Upgrade.B ? 0 : 1,
            retain = true,
            floppable = upgrade == Upgrade.A,
            exhaust = upgrade == Upgrade.B
        };

    public override List<CardAction> GetActions(State s, Combat c)
    {
        List<CardAction> actions = [new AStatus
        {
            status = StealingTeethManager.StealingTeeth.Status,
            statusAmount = upgrade == Upgrade.B ? 2 : 1,
            targetPlayer = true
        }];

        if (upgrade == Upgrade.A)
        {
            actions.Add(new AAttack
            {
                damage = GetDmg(s, 1),
                disabled = flipped
            });
            actions.Add(new AEnergy
            {
                changeAmount = 1,
                disabled = !flipped
            });
        }

        return actions;
    }
}
