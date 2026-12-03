using HarmonyLib;
using JyGein.May.Actions;
using JyGein.May.Features;
using JyGein.May.Midrow;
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

internal class HappyTears : Card, IRegisterable
{
    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
    {
        helper.Content.Cards.RegisterCard("HappyTears", new()
        {
            CardType = MethodBase.GetCurrentMethod()!.DeclaringType!,
            Meta = new()
            {
                deck = ModEntry.Instance.MayDeck.Deck,
                rarity = Rarity.uncommon,
                upgradesTo = [Upgrade.A, Upgrade.B]
            },
            Name = ModEntry.Instance.AnyLocalizations.Bind(["card", "happyTears", "name"]).Localize
        });

        ReversibleManager.IsReversibleCardHook.Add(c => c.GetType() == typeof(HappyTears) && c.upgrade == Upgrade.None);
    }

    public override CardData GetData(State state)
        => new()
        {
            art = ModEntry.Instance.DefaultCardBackground.Sprite,
            cost = 1,
            flippable = upgrade == Upgrade.None
        };

    public override List<CardAction> GetActions(State s, Combat c)
    {
        CardAction continueAction = ModEntry.Instance.KokoroApi.ContinueStop.MakeTriggerAction(External.IKokoroApi.IV2.IContinueStopApi.ActionType.Continue, out Guid id).AsCardAction;
        continueAction.shardcost = 1;
        List<CardAction> actions = [
            new ASpawn {
                thing = upgrade == Upgrade.B ?
                new PinkCrystalTear {
                    targetPlayer = true
                } :
                new CrystalTear {
                    targetPlayer = true
                },
                offset = 1
            }
        ];
        if (upgrade == Upgrade.None)
        {
            actions.Add(continueAction);
            actions.Add(ModEntry.Instance.KokoroApi.ContinueStop.MakeFlaggedAction(External.IKokoroApi.IV2.IContinueStopApi.ActionType.Continue, id, new ASpawn
            {
                thing = upgrade == Upgrade.B ?
                new PinkCrystalTear
                {
                    targetPlayer = true
                } :
                new CrystalTear
                {
                    targetPlayer = true
                },
                offset = -1
            }).AsCardAction);
        }
        else
        {
            actions.Add(new ASpawn
            {
                thing = upgrade == Upgrade.B ?
                new PinkCrystalTear
                {
                    targetPlayer = true
                } :
                new CrystalTear
                {
                    targetPlayer = true
                },
                offset = -1
            });
        }

        return actions;
    }
}
