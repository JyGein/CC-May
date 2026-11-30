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

internal class Belief : Card, IRegisterable
{
    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
    {
        helper.Content.Cards.RegisterCard("Belief", new()
        {
            CardType = MethodBase.GetCurrentMethod()!.DeclaringType!,
            Meta = new()
            {
                deck = ModEntry.Instance.MayDeck.Deck,
                rarity = Rarity.common,
                upgradesTo = [Upgrade.A, Upgrade.B]
            },
            Name = ModEntry.Instance.AnyLocalizations.Bind(["card", "belief", "name"]).Localize
        });

        TriadManager.IsTriadCardHook.Add(c => c.GetType() == typeof(Belief));
    }

    public override CardData GetData(State state)
        => new()
        {
            art = TriadManager.TriadCardArts[TriadManager.GetFlipIndex(this) % TriadManager.TriadCardArts.Count].Sprite,
            cost = 1,
            floppable = true
        };

    public override List<CardAction> GetActions(State s, Combat c)
        => upgrade switch
        {
            Upgrade.B => [
                new AAttack {
                    damage = GetDmg(s, 1),
                    stunEnemy = true,
                    targetPlayer = false,
                    disabled = TriadManager.GetFlipIndex(this) % 3 != 0
                },
                new ADummyAction(),
                new AStatus {
                    status = Status.shield,
                    statusAmount = 2,
                    targetPlayer = true,
                    disabled = TriadManager.GetFlipIndex(this) % 3 != 1
                },
                new ADummyAction(),
                new AStatus {
                    status = Status.evade,
                    statusAmount = 1,
                    targetPlayer = true,
                    disabled = TriadManager.GetFlipIndex(this) % 3 != 2
                }
            ],
            _ => [
                new AStatus {
                    status = Status.stunCharge,
                    statusAmount = upgrade == Upgrade.A ? 2 : 1,
                    targetPlayer = true,
                    disabled = TriadManager.GetFlipIndex(this) % 3 != 0
                },
                new ADummyAction(),
                new AStatus {
                    status = Status.tempShield,
                    statusAmount = upgrade == Upgrade.A ? 3 : 2,
                    targetPlayer = true,
                    disabled = TriadManager.GetFlipIndex(this) % 3 != 1
                },
                new ADummyAction(),
                new AStatus {
                    status = Status.droneShift,
                    statusAmount = upgrade == Upgrade.A ? 2 : 1,
                    targetPlayer = true,
                    disabled = TriadManager.GetFlipIndex(this) % 3 != 2
                }
            ]
        };
}
