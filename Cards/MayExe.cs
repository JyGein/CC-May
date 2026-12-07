using JyGein.May;
using Nanoray.PluginManager;
using Nickel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace JyGein.Elestrals.Cards.Special;

internal class MayExe : Card, IRegisterable
{
    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
    {
        helper.Content.Cards.RegisterCard("MayExe", new()
        {
            CardType = MethodBase.GetCurrentMethod()!.DeclaringType!,
            Meta = new()
            {
                deck = Deck.colorless,
                rarity = Rarity.common,
                upgradesTo = [Upgrade.A, Upgrade.B]
            },
            Name = ModEntry.Instance.AnyLocalizations.Bind(["card", "mayExe", "name"]).Localize
        });
    }

    private int GetChoiceCount()
        => upgrade == Upgrade.B ? 3 : 2;

    public override CardData GetData(State state)
        => new()
        {
            artTint = ModEntry.Instance.MayDeck.Configuration.Definition.color.ToString(),
            cost = upgrade == Upgrade.A ? 0 : 1,
            exhaust = true,
            description = ModEntry.Instance.Localizations.Localize(["card", "mayExe", "description", upgrade.ToString()], new { Count = GetChoiceCount() })
        };

    public override List<CardAction> GetActions(State s, Combat c)
        => [
            new ACardOffering
            {
                amount = GetChoiceCount(),
                limitDeck = ModEntry.Instance.MayDeck.Deck,
                makeAllCardsTemporary = true,
                overrideUpgradeChances = false,
                canSkip = false,
                inCombat = true,
                discount = -1,
                dialogueSelector = $".summon{ModEntry.Instance.MayDeck.UniqueName}"
            }
        ];
}