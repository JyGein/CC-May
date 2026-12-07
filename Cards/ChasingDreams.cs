using HarmonyLib;
using JyGein.May.Actions;
using JyGein.May.External;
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
using static JyGein.May.External.IKokoroApi.IV2;
using static JyGein.May.External.IKokoroApi.IV2.IActionCostsApi;

namespace JyGein.May.Cards;

internal class ChasingDreams : Card, IRegisterable, IHasCustomCardTraits
{
    private static IDestinyApi DestinyApi = null!;
    private static IActionCostsApi ActionCostsApi = null!;
    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
    {
        ICardEntry thisEntry = helper.Content.Cards.RegisterCard("ChasingDreams", new()
        {
            CardType = MethodBase.GetCurrentMethod()!.DeclaringType!,
            Meta = new()
            {
                deck = ModEntry.Instance.MayDeck.Deck,
                rarity = Rarity.common,
                upgradesTo = [Upgrade.A, Upgrade.B]
            },
            Name = ModEntry.Instance.AnyLocalizations.Bind(["card", "chasingDreams", "name"]).Localize
        });

        IStatusResource shardResource = ModEntry.Instance.KokoroApi.ActionCosts.MakeStatusResource(Status.shard);
        DestinyApi = ModEntry.Instance.DestinyApi;
        ActionCostsApi = ModEntry.Instance.KokoroApi.ActionCosts;
        DestinyApi.SetEnchantLevelCost(thisEntry.UniqueName, Upgrade.None, 1, ActionCostsApi.MakeResourceCost(shardResource, 2));
        DestinyApi.SetEnchantLevelCost(thisEntry.UniqueName, Upgrade.A, 1, ActionCostsApi.MakeResourceCost(shardResource, 2));
        DestinyApi.SetEnchantLevelCost(thisEntry.UniqueName, Upgrade.None, 2, ActionCostsApi.MakeResourceCost(shardResource, 1));
        DestinyApi.SetEnchantLevelCost(thisEntry.UniqueName, Upgrade.A, 2, ActionCostsApi.MakeResourceCost(shardResource, 1));
        ModEntry.Instance.KokoroApi.Finite.SetBaseFiniteUses(thisEntry.UniqueName, Upgrade.B, 5);
    }

    public override CardData GetData(State state)
        => new()
        {
            cost = upgrade == Upgrade.B ? 0 : 1,
            art = upgrade != Upgrade.B ? DestinyApi.GetEnchantedCardArt(this) : ModEntry.Instance.DefaultCardBackground.Sprite,
            artTint = "ffffff"
        };

    public IReadOnlySet<ICardTraitEntry> GetInnateTraits(State state)
        => (HashSet<ICardTraitEntry>)(upgrade switch
        {
            Upgrade.B => [ModEntry.Instance.KokoroApi.Finite.Trait],
            _ => [],
        });

    public override List<CardAction> GetActions(State s, Combat c)
        => upgrade switch {
            Upgrade.B => [
                new AAttack {
                    damage = GetDmg(s, 2),
                    shardcost = 1
                }
            ],
            _ => [
                new AAttack {
                    damage = GetDmg(s, upgrade == Upgrade.A ? 2 : 1)
                },
                DestinyApi.MakeEnchantGateAction(1).AsCardAction,
                DestinyApi.MakeEnchantedAction(uuid, 1, new AAttack {
                    damage = GetDmg(s, upgrade == Upgrade.A ? 2 : 1)
                }).AsCardAction,
                DestinyApi.MakeEnchantGateAction(2).AsCardAction,
                DestinyApi.MakeEnchantedAction(uuid, 1, new AAttack {
                    damage = GetDmg(s, 2)
                }).AsCardAction.MakeDisableableCostAction(1, DisabledCostActionVisualPaymentBehavior.Simulate).AsCardAction
            ]
        };
}
