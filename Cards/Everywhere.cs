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

internal class Everywhere : Card, IRegisterable
{
    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
    {
        helper.Content.Cards.RegisterCard("Everywhere", new()
        {
            CardType = MethodBase.GetCurrentMethod()!.DeclaringType!,
            Meta = new()
            {
                deck = ModEntry.Instance.MayDeck.Deck,
                rarity = Rarity.uncommon,
                upgradesTo = [Upgrade.A, Upgrade.B]
            },
            Name = ModEntry.Instance.AnyLocalizations.Bind(["card", "everywhere", "name"]).Localize
        });
    }

    public override CardData GetData(State state)
        => new()
        {
            art = ModEntry.Instance.DefaultCardBackground.Sprite,
            cost = 2
        };

    public override List<CardAction> GetActions(State s, Combat c)
        => [
            new AAttack {
                damage = GetDmg(s, upgrade == Upgrade.A ? 3 : 2),
                piercing = upgrade == Upgrade.B
            },
            upgrade == Upgrade.B ? ModEntry.Instance.BjornApi.NewASmartShield(1)
            : new AStatus {
                status = Status.tempShield,
                statusAmount = upgrade == Upgrade.A ? 2 : 1,
                targetPlayer = true
            },
            new AStatus {
                status = Status.droneShift,
                statusAmount = upgrade == Upgrade.A ? 2 : 1,
                targetPlayer = true
            },
            new AStatus {
                status = Status.shard,
                statusAmount = upgrade == Upgrade.B ? 2 : 1,
                targetPlayer = true
            }
        ];
}
