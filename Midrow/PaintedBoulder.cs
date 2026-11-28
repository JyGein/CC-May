using Nanoray.PluginManager;
using Nickel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JyGein.May.Midrow;

internal class PaintedBoulder : StuffBase, IRegisterable
{
    internal static ISpriteEntry PaintedBoulderObject = null!;
    internal static ISpriteEntry PaintedBoulderIcon = null!;
    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
    {
        PaintedBoulderObject = ModEntry.RegisterSprite(package, "Assets/Midrow/painted_boulder.png");
        PaintedBoulderIcon = ModEntry.RegisterSprite(package, "Assets/Icons/painted_boulder.png");
    }

    public override Spr? GetIcon()
    {
        return PaintedBoulderIcon.Sprite;
    }

    public override string GetDialogueTag()
    {
        return "paintedBoulder";
    }

    public override double GetWiggleAmount()
    {
        return 1.0;
    }

    public override double GetWiggleRate()
    {
        return 1.0;
    }

    public override List<Tooltip> GetTooltips()
    {
        List<Tooltip> list =
        [
            new GlossaryTooltip($"{ModEntry.Instance.Package.Manifest.UniqueName}::{GetType()}")
            {
                Icon = PaintedBoulderIcon.Sprite,
                TitleColor = Colors.midrow,
                Title = ModEntry.Instance.Localizations.Localize(["midrow", "paintedBoulder", "name"]),
                Description = ModEntry.Instance.Localizations.Localize(["midrow", "paintedBoulder", "desc"])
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
        DrawWithHilight(g, PaintedBoulderObject.Sprite, v + GetOffset(g), Mutil.Rand((double)x + 0.1) > 0.5, Mutil.Rand((double)x + 0.2) > 0.5);
    }

    public override List<CardAction>? GetActionsOnDestroyed(State s, Combat c, bool wasPlayer, int worldX)
    {
        foreach (Artifact item in s.EnumerateAllArtifacts())
        {
            item.OnAsteroidIsDestroyed(s, c, wasPlayer, worldX);
        }

        return [new AStatus
        {
            targetPlayer = true,
            status = ModEntry.Instance.KokoroApi.RedrawStatus.Status,
            statusAmount = 1,
            mode = AStatusMode.Add
        }];
    }
}
