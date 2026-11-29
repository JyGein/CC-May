using FSPRO;
using Nanoray.PluginManager;
using Nickel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JyGein.May.Actions;

internal class ADiscardSelf : CardAction, IRegisterable
{
    internal static ISpriteEntry DiscardSelfIcon = null!;
    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
    {
        DiscardSelfIcon = ModEntry.RegisterSprite(package, "Assets/Icons/discard_self.png");
    }

    public required Card cardToDiscard;

    public override void Begin(G g, State s, Combat c)
    {
        if (!c.hand.Contains(cardToDiscard)) return;
        c.hand.Remove(cardToDiscard);
        cardToDiscard.OnDiscard(s, c);
        c.SendCardToDiscard(s, cardToDiscard);
        Audio.Play(Event.CardHandling);
    }

    public override List<Tooltip> GetTooltips(State s)
        => [new GlossaryTooltip($"{ModEntry.Instance.Package.Manifest.UniqueName}::{GetType()}")
        {
            Icon = DiscardSelfIcon.Sprite,
            TitleColor = Colors.action,
            Title = ModEntry.Instance.Localizations.Localize(["action", "discardSelf", "name"]),
            Description = ModEntry.Instance.Localizations.Localize(["action", "discardSelf", "desc"])
        }];

    public override Icon? GetIcon(State s)
        => new(DiscardSelfIcon.Sprite, null, Colors.textMain);
}
