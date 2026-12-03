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

internal class Guillotine : Card, IRegisterable
{
    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
    {
        helper.Content.Cards.RegisterCard("Guillotine", new()
        {
            CardType = MethodBase.GetCurrentMethod()!.DeclaringType!,
            Meta = new()
            {
                deck = ModEntry.Instance.MayDeck.Deck,
                rarity = Rarity.common,
                upgradesTo = [Upgrade.A, Upgrade.B]
            },
            Name = ModEntry.Instance.AnyLocalizations.Bind(["card", "guillotine", "name"]).Localize
        });
    }

    public override CardData GetData(State state)
        => new()
        {
            art = ModEntry.Instance.DefaultCardBackground.Sprite,
            description = ModEntry.Instance.Localizations.Localize(["card", "guillotine", "desc", upgrade switch { Upgrade.B => "b", Upgrade.A => "a", _ => "none" }]), 
            cost = upgrade == Upgrade.A ? 0 : 1
        };

    public override List<CardAction> GetActions(State s, Combat c)
        => [
            new ADelay
            {
                time = -0.5
            },
            new ACardSelect
            {
                browseAction = new ChooseCardToExhaust(),
                browseSource = upgrade == Upgrade.B ? CardBrowse.Source.DrawOrDiscardPile : CardBrowse.Source.Hand,
                includeTemporaryCards = true,
                filterUUID = uuid
            },
            new AAddCard 
            {
                amount = 1,
                card = new OurBrokenNecks { upgrade = upgrade },
                destination = CardDestination.Hand
            }
        ];
}
