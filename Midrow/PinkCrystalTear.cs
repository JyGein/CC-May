using Nanoray.PluginManager;
using Nickel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JyGein.May.Midrow;

internal class PinkCrystalTear : StuffBase, IRegisterable
{
    internal static ISpriteEntry PinkCrystalTearObject = null!;
    internal static ISpriteEntry PinkCrystalTearIcon = null!;
    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
    {
        PinkCrystalTearObject = ModEntry.RegisterSprite(package, "Assets/Midrow/pink_crystal_tear.png");
        PinkCrystalTearIcon = ModEntry.RegisterSprite(package, "Assets/Icons/pink_crystal_tear.png");
    }

    public override Spr? GetIcon()
    {
        return PinkCrystalTearIcon.Sprite;
    }

    public override string GetDialogueTag()
    {
        return "pinkCrystalTear";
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
                Icon = PinkCrystalTearIcon.Sprite,
                TitleColor = Colors.midrow,
                Title = ModEntry.Instance.Localizations.Localize(["midrow", "pinkCrystalTear", "name"]),
                Description = ModEntry.Instance.Localizations.Localize(["midrow", "pinkCrystalTear", "desc", targetPlayer ? "player" : "enemy"])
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
        DrawWithHilight(g, PinkCrystalTearObject.Sprite, v + GetOffset(g), Mutil.Rand((double)x + 0.1) > 0.5, targetPlayer);
    }

    public override List<CardAction>? GetActionsOnDestroyed(State s, Combat c, bool wasPlayer, int worldX)
    {
        return [new AStatus
        {
            targetPlayer = targetPlayer,
            status = Status.tempShield,
            statusAmount = 1,
            mode = AStatusMode.Add
        }];
    }
}
