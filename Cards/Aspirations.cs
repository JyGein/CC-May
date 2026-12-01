using HarmonyLib;
using JyGein.May.Actions;
using JyGein.May.External;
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

internal class Aspirations : Card, IRegisterable
{
    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
    {
        helper.Content.Cards.RegisterCard("aspirations", new()
        {
            CardType = MethodBase.GetCurrentMethod()!.DeclaringType!,
            Meta = new()
            {
                deck = ModEntry.Instance.MayDeck.Deck,
                rarity = Rarity.common,
                upgradesTo = [Upgrade.A, Upgrade.B]
            },
            Name = ModEntry.Instance.AnyLocalizations.Bind(["card", "aspirations", "name"]).Localize
        });

        SemiDualManager.IsSemiDualCardHook.Add(c => c.GetType() == typeof(Aspirations) && c.upgrade == Upgrade.None);
        ReversibleManager.IsReversibleCardHook.Add(c => c.GetType() == typeof(Aspirations) && c.upgrade != Upgrade.None);
    }

    public override CardData GetData(State state)
        => new()
        {
            art = upgrade == Upgrade.None ? (flipped ? SemiDualManager.SemiDualAlwaysBottomBottomCardArt : SemiDualManager.SemiDualAlwaysBottomTopCardArt).Sprite : ModEntry.Instance.DefaultCardBackground.Sprite,
            cost = upgrade == Upgrade.B ? 2 : 1,
            floppable = upgrade == Upgrade.None,
            flippable = upgrade != Upgrade.None
        };

    public override List<CardAction> GetActions(State s, Combat c)
        => upgrade switch {
            Upgrade.None => [
                new AStatus {
                    status = Status.droneShift,
                    statusAmount = 1,
                    targetPlayer = true
                }.MakeDisableableCostAction(1).AsCardAction.SetDisabled(flipped),
                new AStatus {
                    status = ModEntry.Instance.KokoroApi.RedrawStatus.Status,
                    statusAmount = 1,
                    targetPlayer = true
                }.MakeDisableableCostAction(1).AsCardAction.SetDisabled(!flipped),
                new ASpawn {
                    thing = ModEntry.Instance.BjornApi.NewSmartShieldDrone.SetDroneTargetPlayer(true),
                    shardcost = 1
                }
            ],
            _ => new List<CardAction>
            {
                new AStatus {
                    status = Status.droneShift,
                    statusAmount = 1,
                    targetPlayer = true,
                    shardcost = 1
                },
                new ASpawn {
                    thing = ModEntry.Instance.BjornApi.NewSmartShieldDrone.SetDroneTargetPlayer(true),
                    shardcost = upgrade == Upgrade.A ? 1 : null
                },
                new AStatus {
                    status = ModEntry.Instance.KokoroApi.RedrawStatus.Status,
                    statusAmount = 1,
                    targetPlayer = true,
                    shardcost = 1
                }
            }.MaybeReverse(this)
        };
}
