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
using System.Xml;

namespace JyGein.May.Cards;

internal class CloakofStone : Card, IRegisterable
{
    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
    {
        helper.Content.Cards.RegisterCard("CloakofStone", new()
        {
            CardType = MethodBase.GetCurrentMethod()!.DeclaringType!,
            Meta = new()
            {
                deck = ModEntry.Instance.MayDeck.Deck,
                rarity = Rarity.common,
                upgradesTo = [Upgrade.A, Upgrade.B]
            },
            Name = ModEntry.Instance.AnyLocalizations.Bind(["card", "cloakofStone", "name"]).Localize
        });

        SemiDualManager.IsSemiDualCardHook.Add(c => c.GetType() == typeof(CloakofStone) && c.upgrade == Upgrade.A);
    }

    public override CardData GetData(State state)
        => new()
        {
            art = upgrade == Upgrade.B ? ModEntry.Instance.DefaultCardBackground.Sprite 
                : upgrade == Upgrade.A ? (flipped ? SemiDualManager.SemiDualAlwaysTopBottomCardArt : SemiDualManager.SemiDualAlwaysTopTopCardArt).Sprite 
                : (flipped ? StableSpr.cards_Adaptability_Bottom : StableSpr.cards_Adaptability_Top),
            cost = upgrade == Upgrade.B ? 2 : 1,
            floppable = upgrade != Upgrade.B,
            flippable = upgrade == Upgrade.B
        };

    public override List<CardAction> GetActions(State s, Combat c)
        => upgrade switch
        {
            Upgrade.B => [
                new ASpawn {
                    thing = new Geode()
                },
                new ASpawn {
                    thing = new AttackDrone { targetPlayer = false },
                    offset = 1,
                    shardcost = 1
                }
            ],
            Upgrade.A => [
                new AAttack {
                    damage = 1
                },
                new ADummyAction(),
                new ASpawn {
                    thing = new Geode(),
                    disabled = flipped
                },
                new ADummyAction(),
                new ASpawn {
                    thing = new AttackDrone { targetPlayer = false },
                    shardcost = 1,
                    disabled = !flipped
                }
            ],
            _ => [
                new ASpawn {
                    thing = new Geode(),
                    disabled = flipped
                },
                new ADummyAction(),
                new ASpawn {
                    thing = new AttackDrone { targetPlayer = false },
                    shardcost = 1,
                    disabled = !flipped
                }
            ]
        };
}
