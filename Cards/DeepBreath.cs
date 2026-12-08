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

internal class DeepBreath : Card, IRegisterable
{
    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
    {
        helper.Content.Cards.RegisterCard("DeepBreath", new()
        {
            CardType = MethodBase.GetCurrentMethod()!.DeclaringType!,
            Meta = new()
            {
                deck = ModEntry.Instance.MayDeck.Deck,
                rarity = Rarity.uncommon,
                upgradesTo = [Upgrade.A, Upgrade.B]
            },
            Name = ModEntry.Instance.AnyLocalizations.Bind(["card", "deepBreath", "name"]).Localize
        });

        SemiDualManager.IsSemiDualCardHook.Add(c => c.GetType() == typeof(DeepBreath) && c.upgrade == Upgrade.A);
    }

    public override CardData GetData(State state)
        => new()
        {
            art = upgrade != Upgrade.A ? ModEntry.Instance.DefaultCardBackground.Sprite : (flipped ? SemiDualManager.SemiDualAlwaysBottomBottomCardArt : SemiDualManager.SemiDualAlwaysBottomTopCardArt).Sprite,
            cost = 1,
            exhaust = true,
            floppable = upgrade == Upgrade.A
        };

    public override List<CardAction> GetActions(State s, Combat c)
        => upgrade switch
        {
            Upgrade.B => [
                new AAddCardUpgraded {
                    shardcost = 2,
                    amount = 3,
                    card = new Breath { upgrade = Upgrade.B, temporaryOverride = true },
                    destination = CardDestination.Deck,
                    upgrade = Upgrade.B
                }
            ],
            Upgrade.A => [
                new AAddCardUpgraded {
                    card = new Breath { upgrade = Upgrade.A, temporaryOverride = true },
                    destination = CardDestination.Hand,
                    upgrade = Upgrade.A
                }.MakeDisableableCostAction(1).AsCardAction.SetDisabled(flipped),
                new AAddCardUpgraded {
                    card = new Breath { upgrade = Upgrade.B, temporaryOverride = true },
                    destination = CardDestination.Hand,
                    upgrade = Upgrade.B
                }.MakeDisableableCostAction(1).AsCardAction.SetDisabled(!flipped),
                new AAddCard {
                    shardcost = 2,
                    amount = 2,
                    card = new Breath { upgrade = Upgrade.None, temporaryOverride = true },
                    destination = CardDestination.Hand
                }
            ],
            _ => [
                new AAddCard {
                    shardcost = 1,
                    amount = 1,
                    card = new Breath { upgrade = Upgrade.None, temporaryOverride = true },
                    destination = CardDestination.Hand
                },
                new AAddCard {
                    shardcost = 2,
                    amount = 2,
                    card = new Breath { upgrade = Upgrade.None, temporaryOverride = true },
                    destination = CardDestination.Hand,
                    omitFromTooltips = true
                }
            ]
        };
}
