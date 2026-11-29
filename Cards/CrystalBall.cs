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

internal class CrystalBall : Card, IRegisterable
{
    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
    {
        helper.Content.Cards.RegisterCard("CrystalBall", new()
        {
            CardType = MethodBase.GetCurrentMethod()!.DeclaringType!,
            Meta = new()
            {
                deck = ModEntry.Instance.MayDeck.Deck,
                rarity = Rarity.common,
                upgradesTo = [Upgrade.A, Upgrade.B],
                dontOffer = true
            },
            Art = OptionalManager.HalfOptionalOffCardArt.Sprite,
            Name = ModEntry.Instance.AnyLocalizations.Bind(["card", "crystalBall", "name"]).Localize
        });

        OptionalManager.IsOptionalCardHook.Add(c => c.GetType() == typeof(CrystalBall) && c.upgrade != Upgrade.B);
    }

    public override CardData GetData(State state)
        => upgrade == Upgrade.B ? new()
        {
            art = ModEntry.Instance.DefaultCardBackground.Sprite,
            cost = 0,
            floppable = false,
            recycle = true

        } : new()
        {
            art = (flipped ? OptionalManager.HalfOptionalOnCardArt : OptionalManager.HalfOptionalOffCardArt).Sprite,
            cost = 1,
            floppable = true,
            retain = true,
            infinite = true
        };

    public override List<CardAction> GetActions(State s, Combat c)
        => upgrade switch
        {
            Upgrade.B => [
                new AStatus {
                    targetPlayer = true,
                    status = Status.shard,
                    statusAmount = 1
                },
                new AStatus {
                    targetPlayer = true,
                    status = Status.tempShield,
                    statusAmount = 1
                }
            ],
            Upgrade.A => [
                new AStatus {
                    targetPlayer = true,
                    status = Status.shard,
                    statusAmount = 2
                },
                new AStatus {
                    targetPlayer = true,
                    status = Status.tempShield,
                    statusAmount = 1
                },
                new ADummyAction {
                   
                },
                new AEnergy {
                    changeAmount = 1,
                    disabled = !flipped
                },
                new ADiscardSelf {
                    cardToDiscard = this,
                    disabled = !flipped
                }
            ],
            _ => [
                new AStatus {
                    targetPlayer = true,
                    status = Status.shard,
                    statusAmount = 1
                },
                new AStatus {
                    targetPlayer = true,
                    status = Status.tempShield,
                    statusAmount = 1
                },
                new ADummyAction {

                },
                new AEnergy {
                    changeAmount = 1,
                    disabled = !flipped
                },
                new ADiscardSelf {
                    cardToDiscard = this,
                    disabled = !flipped
                }
            ]
        };
}
