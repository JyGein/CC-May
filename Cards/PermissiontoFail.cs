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

internal class PermissiontoFail : Card, IRegisterable
{
    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
    {
        helper.Content.Cards.RegisterCard("PermissiontoFail", new()
        {
            CardType = MethodBase.GetCurrentMethod()!.DeclaringType!,
            Meta = new()
            {
                deck = ModEntry.Instance.MayDeck.Deck,
                rarity = Rarity.common,
                upgradesTo = [Upgrade.A, Upgrade.B]
            },
            Name = ModEntry.Instance.AnyLocalizations.Bind(["card", "permissiontoFail", "name"]).Localize
        });
    }

    public override CardData GetData(State state)
        => new()
        {
            art = ModEntry.Instance.DefaultCardBackground.Sprite,
            cost = upgrade == Upgrade.B ? 1 : 2,
            exhaust = upgrade != Upgrade.B
        };

    public override List<CardAction> GetActions(State s, Combat c)
        => [
            new AStatus {
                status = Status.droneShift,
                statusAmount = upgrade == Upgrade.B ? 1 : 2,
                targetPlayer = true
            },
            new AStatus {
                status = ModEntry.Instance.KokoroApi.RedrawStatus.Status,
                statusAmount = upgrade == Upgrade.A ? 4 : 2,
                targetPlayer = true
            },
            new AStatus {
                status = Status.tempShield,
                statusAmount = upgrade == Upgrade.B ? 1 : 2,
                targetPlayer = true
            }

        ];
}
