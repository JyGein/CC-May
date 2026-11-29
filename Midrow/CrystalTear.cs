using Nanoray.PluginManager;
using Nickel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JyGein.May.Midrow;

internal class CrystalTear : StuffBase, IRegisterable
{
    internal static ISpriteEntry CrystalTearObject = null!;
    internal static ISpriteEntry CrystalTearIcon = null!;
    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
    {
        CrystalTearObject = ModEntry.RegisterSprite(package, "Assets/Midrow/crystal_tear.png");
        CrystalTearIcon = ModEntry.RegisterSprite(package, "Assets/Icons/crystal_tear.png");
    }

    public override Spr? GetIcon()
    {
        return CrystalTearIcon.Sprite;
    }

    public override string GetDialogueTag()
    {
        return "crystalTear";
    }

    public override double GetWiggleAmount()
    {
        return 0.5;
    }

    public override double GetWiggleRate()
    {
        return 0.5;
    }

    public override List<Tooltip> GetTooltips()
    {
        List<Tooltip> list =
        [
            new GlossaryTooltip($"{ModEntry.Instance.Package.Manifest.UniqueName}::{GetType()}")
            {
                Icon = CrystalTearIcon.Sprite,
                TitleColor = Colors.midrow,
                Title = ModEntry.Instance.Localizations.Localize(["midrow", "crystalTear", "name"]),
                Description = ModEntry.Instance.Localizations.Localize(["midrow", "crystalTear", "desc", targetPlayer ? "player" : "enemy"])
            }
        ];
        if (bubbleShield)
        {
            list.Add(new TTGlossary("midrow.bubbleShield"));
        }

        return list;
    }

    public override void Render(G g, Vec v)
    {
        DrawWithHilight(g, CrystalTearObject.Sprite, v + GetOffset(g), Mutil.Rand((double)x + 0.1) > 0.5, targetPlayer);
    }

    public override List<CardAction>? GetActionsOnDestroyed(State s, Combat c, bool wasPlayer, int worldX)
    {
        return [new AStatus
        {
            targetPlayer = targetPlayer,
            status = Status.shield,
            statusAmount = 1,
            mode = AStatusMode.Add
        }];
    }
}
