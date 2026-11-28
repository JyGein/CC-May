using Nickel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JyGein.May.Actions;

internal class ANeverMoved : AMove
{
    public override void Begin(G g, State s, Combat c)
    {
        base.Begin(g, s, c);
        Ship ship = targetPlayer ? s.ship : c.otherShip;
        HandleToBeReturnedApplication(ship, -dir);
    }

    internal void HandleToBeReturnedApplication(Ship ship, int dir)
    {
        //dir -= 
    }

    public override List<Tooltip> GetTooltips(State s)
    {
        List<Tooltip> tooltips = [];
        int sign = ((dir != 0) ? Math.Sign(dir) : (preferRightWhenZero ? 1 : (-1)));
        int tempDir = dir;
        if (!ignoreHermes)
        {
            tempDir += s.ship.Get(Status.hermes) * sign;
        }
        tempDir = Math.Abs(tempDir);

        tooltips.Add(new GlossaryTooltip($"{ModEntry.Instance.Package.Manifest.UniqueName}::{GetType()}")
        {
            //Icon = offset == 0 ? RuptureManager.RuptureArrowIcon.Sprite : offset < 0 ? RuptureManager.RuptureOffsetLeftArrowIcon.Sprite : RuptureManager.RuptureOffsetRightArrowIcon.Sprite,
            TitleColor = Colors.action,
            Title = ModEntry.Instance.Localizations.Localize(["action", "neverMoved", "name"]),
            Description = ModEntry.Instance.Localizations.Localize(["action", "neverMoved", "desc", (tempDir == 0) ? "zero" : sign < 0 ? "left" : "right"], tempDir)
        });

        return tooltips;
    }

    public override Icon? GetIcon(State s)
    {
        return base.GetIcon(s);
    }
}
