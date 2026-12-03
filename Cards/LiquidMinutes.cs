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

internal class LiquidMinutes : Card, IRegisterable
{
    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
    {
        helper.Content.Cards.RegisterCard("LiquidMinutes", new()
        {
            CardType = MethodBase.GetCurrentMethod()!.DeclaringType!,
            Meta = new()
            {
                deck = ModEntry.Instance.MayDeck.Deck,
                rarity = Rarity.uncommon,
                upgradesTo = [Upgrade.A, Upgrade.B]
            },
            Name = ModEntry.Instance.AnyLocalizations.Bind(["card", "liquidMinutes", "name"]).Localize
        });

        KaleidoscopeManager.IsKaleidoscopeCardHook.Add(c => c.GetType() == typeof(LiquidMinutes) && c.upgrade == Upgrade.A ? 3 : null);
    }

    public override CardData GetData(State state)
        => new()
        {
            art = ModEntry.Instance.DefaultCardBackground.Sprite,
            cost = upgrade == Upgrade.B ? 1 : upgrade == Upgrade.None ? 2 : KaleidoscopeManager.GetFlipIndex(this),
            exhaust = upgrade == Upgrade.B,
            flippable = upgrade == Upgrade.A
        };

    public override List<CardAction> GetActions(State s, Combat c)
    {
        int flipIndex = KaleidoscopeManager.GetFlipIndex(this);
        return [
            new ADiscard {
                count = upgrade != Upgrade.A ? 4 : (2 + flipIndex)
            },
            new AStatus {
                status = Status.energyNextTurn,
                statusAmount = upgrade != Upgrade.A ? 3 : (1 + flipIndex),
                targetPlayer = true
            },
            new AStatus {
                status = Status.drawNextTurn,
                statusAmount = upgrade != Upgrade.A ? 5 : (3 + flipIndex),
                targetPlayer = true
            }
        ];
    }
}
