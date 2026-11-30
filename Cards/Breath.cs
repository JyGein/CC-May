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

internal class Breath : Card, IRegisterable
{
    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
    {
        helper.Content.Cards.RegisterCard("Breath", new()
        {
            CardType = MethodBase.GetCurrentMethod()!.DeclaringType!,
            Meta = new()
            {
                deck = ModEntry.Instance.MayDeck.Deck,
                rarity = Rarity.common,
                upgradesTo = [Upgrade.A, Upgrade.B]
            },
            Name = ModEntry.Instance.AnyLocalizations.Bind(["card", "breath", "name"]).Localize
        });

        TriadManager.IsTriadCardHook.Add(c => c.GetType() == typeof(Breath) && c.upgrade != Upgrade.A);
        SemiDualManager.IsSemiDualCardHook.Add(c => c.GetType() == typeof(Breath) && c.upgrade == Upgrade.A);
    }

    public override CardData GetData(State state)
        => new()
        {
            art = upgrade == Upgrade.A ? 
                (flipped ? SemiDualManager.SemiDualAlwaysBottomBottomCardArt : SemiDualManager.SemiDualAlwaysBottomTopCardArt).Sprite :
                TriadManager.TriadCardArts[TriadManager.GetFlipIndex(this) % TriadManager.TriadCardArts.Count].Sprite,
            cost = 0,
            floppable = true,
            exhaust = upgrade == Upgrade.B
        };

    public override List<CardAction> GetActions(State s, Combat c)
        => [
            new AEnergy {
                changeAmount = upgrade == Upgrade.B ? 2 : 1,
                shardcost = 1,
                disabled = upgrade == Upgrade.A ? flipped : TriadManager.GetFlipIndex(this) % 3 != 0
            },
            new ADummyAction(),
            new ADrawCard {
                count = upgrade == Upgrade.B ? 2 : 1,
                disabled = upgrade == Upgrade.A ? !flipped : TriadManager.GetFlipIndex(this) % 3 != 1
            },
            new ADummyAction(),
            new AStatus {
                status = Status.shard,
                statusAmount = upgrade == Upgrade.B ? 2 : 1,
                targetPlayer = true,
                disabled = upgrade != Upgrade.A && TriadManager.GetFlipIndex(this) % 3 != 2
            }
        ];
}
