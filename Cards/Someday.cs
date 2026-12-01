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

internal class Someday : Card, IRegisterable
{
    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
    {
        helper.Content.Cards.RegisterCard("Someday", new()
        {
            CardType = MethodBase.GetCurrentMethod()!.DeclaringType!,
            Meta = new()
            {
                deck = ModEntry.Instance.MayDeck.Deck,
                rarity = Rarity.common,
                upgradesTo = [Upgrade.A, Upgrade.B]
            },
            Name = ModEntry.Instance.AnyLocalizations.Bind(["card", "someday", "name"]).Localize
        });

        SemiDualManager.IsSemiDualCardHook.Add(c => c.GetType() == typeof(Someday) && c.upgrade == Upgrade.A);
    }

    public override CardData GetData(State state)
        => new()
        {
            art = upgrade == Upgrade.A ? (flipped ? SemiDualManager.SemiDualAlwaysTopBottomCardArt : SemiDualManager.SemiDualAlwaysTopTopCardArt).Sprite : ModEntry.Instance.DefaultCardBackground.Sprite,
            cost = upgrade == Upgrade.B ? 3 : 1,
            floppable = upgrade == Upgrade.A
        };

    public override List<CardAction> GetActions(State s, Combat c)
    {
        List<CardAction> list = [new AStatus {
                status = Status.libra,
                statusAmount = upgrade == Upgrade.B ? 2 : 1,
                targetPlayer = true
            },
            new AStatus {
                status = ModEntry.Instance.KokoroApi.RedrawStatus.Status,
                statusAmount = 1,
                targetPlayer = true,
                disabled = upgrade == Upgrade.A && flipped
            }
        ];
        if (upgrade != Upgrade.None) list.Add(new AStatus
        {
            status = Status.overdrive,
            shardcost = upgrade == Upgrade.A ? 1 : null,
            statusAmount = 1,
            targetPlayer = true,
            disabled = upgrade == Upgrade.A && !flipped
        });

        return list;
    }
}
