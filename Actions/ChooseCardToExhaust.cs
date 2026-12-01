using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JyGein.May.Actions;

internal class ChooseCardToExhaust : CardAction
{
    public override void Begin(G g, State s, Combat c)
    {
        Card? card = selectedCard;
        if (card != null)
        {
            c.SendCardToExhaust(s, card);
        }
    }

    public override string? GetCardSelectText(State s)
    {
        return ModEntry.Instance.Localizations.Localize(["card", "chooseCardToExhaust", "desc"]);
    }
}
