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

internal class Reimagine : Card, IRegisterable
{
    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
    {
        helper.Content.Cards.RegisterCard("Reimagine", new()
        {
            CardType = MethodBase.GetCurrentMethod()!.DeclaringType!,
            Meta = new()
            {
                deck = ModEntry.Instance.MayDeck.Deck,
                rarity = Rarity.rare,
                upgradesTo = [Upgrade.A, Upgrade.B]
            },
            Name = ModEntry.Instance.AnyLocalizations.Bind(["card", "reimagine", "name"]).Localize
        });
    }

    public override CardData GetData(State state)
        => new()
        {
            art = ModEntry.Instance.DefaultCardBackground.Sprite,
            cost = upgrade == Upgrade.A ? 1 : 2,
            exhaust = true
        };

    public override List<CardAction> GetActions(State s, Combat c)
    {
        List<CardAction> actions = [
            new AStatus {
                status = ReimagineManager.Reimagine.Status,
                statusAmount = 1,
                targetPlayer = true
            }
        ];

        if (upgrade == Upgrade.B) actions.Add(new ASpawn
        {
            thing = new PaintedBoulder()            
        });

        return actions;
    }
}
