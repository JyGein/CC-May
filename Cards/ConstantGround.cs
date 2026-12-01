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

internal class ConstantGround : Card, IRegisterable
{
    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
    {
        helper.Content.Cards.RegisterCard("ConstantGround", new()
        {
            CardType = MethodBase.GetCurrentMethod()!.DeclaringType!,
            Meta = new()
            {
                deck = ModEntry.Instance.MayDeck.Deck,
                rarity = Rarity.common,
                upgradesTo = [Upgrade.A, Upgrade.B]
            },
            Name = ModEntry.Instance.AnyLocalizations.Bind(["card", "constantGround", "name"]).Localize
        });

        ReversibleManager.IsReversibleCardHook.Add(c => c.GetType() == typeof(ConstantGround) && c.upgrade == Upgrade.A);
    }

    public override CardData GetData(State state)
        => new()
        {
            art = ModEntry.Instance.DefaultCardBackground.Sprite,
            cost = upgrade == Upgrade.B ? 3 : 2,
            exhaust = upgrade == Upgrade.B,
            flippable = upgrade == Upgrade.A
        };

    public override List<CardAction> GetActions(State s, Combat c)
        => upgrade switch
        {
            Upgrade.B => [
                new AStatus {
                    status = ConstantGroundManager.ConstantGround.Status,
                    statusAmount = 1,
                    targetPlayer = true
                }
            ],
            Upgrade.A => [.. MaybeReverse(new List<CardAction> {
                new AEnergy {
                    changeAmount = 1,
                    shardcost = 1
                },
                new AStatus {
                    status = Status.tempShield,
                    statusAmount = 2,
                    targetPlayer = true
                },
                new AStatus {
                    status = ModEntry.Instance.KokoroApi.StatusNextTurn.TempShield,
                    statusAmount = 2,
                    targetPlayer = true
                },
                new AStatus {
                    status = Status.energyNextTurn,
                    statusAmount = 1,
                    targetPlayer = true,
                    shardcost = 1
                }
            })],
            _ => [
                new AStatus {
                    status = Status.tempShield,
                    statusAmount = 2,
                    targetPlayer = true
                },
                new AStatus {
                    status = ModEntry.Instance.KokoroApi.StatusNextTurn.TempShield,
                    statusAmount = 2,
                    targetPlayer = true
                }
            ]
        };

    private IEnumerable<T> MaybeReverse<T>(IEnumerable<T> list)
    {
        if (flipped) return list.Reverse();
        return list;
    }
}
