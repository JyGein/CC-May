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
using System.Runtime.InteropServices.Marshalling;
using System.Runtime.Intrinsics.Arm;
using System.Text;
using System.Threading.Tasks;
using static JyGein.May.External.IKokoroApi.IV2.IActionCostsApi.DisabledCostActionVisualPaymentBehavior;

namespace JyGein.May.Cards;

internal class ASingleExistenceCard : Card, IRegisterable
{
    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
    {
        helper.Content.Cards.RegisterCard("ASingleExistence", new()
        {
            CardType = MethodBase.GetCurrentMethod()!.DeclaringType!,
            Meta = new()
            {
                deck = ModEntry.Instance.MayDeck.Deck,
                rarity = Rarity.uncommon,
                upgradesTo = [Upgrade.A, Upgrade.B]
            },
            Name = ModEntry.Instance.AnyLocalizations.Bind(["card", "aSingleExistence", "name"]).Localize
        });

        TriadManager.IsTriadCardHook.Add(c => c.GetType() == typeof(ASingleExistenceCard));
    }

    public override CardData GetData(State state)
        => new()
        {
            art = TriadManager.TriadCardArts[TriadManager.GetFlipIndex(this)].Sprite,
            cost = upgrade == Upgrade.A ? 0 : 1,
            floppable = true
        };

    public override List<CardAction> GetActions(State s, Combat c)
        => upgrade switch
        {
            Upgrade.B => [
                new ASpawn
                {
                    thing = new Geode(),
                    disabled = TriadManager.GetFlipIndex(this) != 0
                },
                new ASpawn
                {
                    thing = ModEntry.Instance.EquilynxApi.FlowerStone
                },
                new ASpawn
                {
                    thing = ModEntry.Instance.EddieSudoApi.NewPowerCell
                }
            ],
            _ => [
                new ASpawn
                {
                    thing = new Geode(),
                    disabled = TriadManager.GetFlipIndex(this) != 0
                },
                new ASpawn
                {
                    thing = ModEntry.Instance.EquilynxApi.FlowerStone
                }.MakeDisableableCostAction(1, TriadManager.GetFlipIndex(this) == 0 ? Preview : Unpaid).AsCardAction.SetDisabled(TriadManager.GetFlipIndex(this) != 1),
                new ASpawn
                {
                    thing = ModEntry.Instance.EddieSudoApi.NewPowerCell
                }.MakeDisableableCostAction(1, TriadManager.GetFlipIndex(this) == 0 ? Preview : Unpaid).AsCardAction.SetDisabled(TriadManager.GetFlipIndex(this) != 2)
            ]
        };
}
