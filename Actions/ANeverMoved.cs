using JyGein.May.Statuses;
using Nanoray.PluginManager;
using Nickel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JyGein.May.Actions;

internal class ANeverMoved : AMove, IRegisterable
{
    internal static ISpriteEntry NeverMovedLeft = null!;
    internal static ISpriteEntry NeverMovedRight = null!;
    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
    {
        NeverMovedLeft = ModEntry.RegisterSprite(package, "Assets/Icons/never_moved_left.png");
        NeverMovedRight = ModEntry.RegisterSprite(package, "Assets/Icons/never_moved_right.png");
    }

    public override void Begin(G g, State s, Combat c)
    {
        base.Begin(g, s, c);
        Ship ship = targetPlayer ? s.ship : c.otherShip;
        HandleToBeReturnedApplication(ship, -dir);
    }

    internal void HandleToBeReturnedApplication(Ship ship, int dir)
    {
        dir -= ship.Get(ToBeReturnedManager.ToBeReturnedLeft.Status);
        dir += ship.Get(ToBeReturnedManager.ToBeReturnedRight.Status);
        int left = 0;
        int right = 0;
        if (dir < 0) left = -dir; else right = dir;
        ship.Set(ToBeReturnedManager.ToBeReturnedLeft.Status, left);
        ship.Set(ToBeReturnedManager.ToBeReturnedRight.Status, right);
    }

    public override List<Tooltip> GetTooltips(State s)
    {
        List<Tooltip> tooltips = [];
        int sign = ((dir != 0) ? Math.Sign(dir) : (preferRightWhenZero ? 1 : (-1)));
        int totalDir = dir;
        if (!ignoreHermes)
        {
            totalDir += s.ship.Get(Status.hermes) * sign;
        }
        totalDir = Math.Abs(totalDir);

        tooltips.Add(new GlossaryTooltip($"{ModEntry.Instance.Package.Manifest.UniqueName}::{GetType()}")
        {
            Icon = (totalDir == 0 && preferRightWhenZero) ? NeverMovedRight.Sprite : ((totalDir > 0) ? NeverMovedRight.Sprite : NeverMovedLeft.Sprite),
            TitleColor = Colors.action,
            Title = ModEntry.Instance.Localizations.Localize(["action", "neverMoved", "name"]),
            Description = ModEntry.Instance.Localizations.Localize(["action", "neverMoved", "desc", (totalDir == 0) ? "zero" : totalDir < 0 ? "left" : "right"], totalDir)
        });

        return tooltips;
    }

    public override Icon? GetIcon(State s)
    {
        int sign = ((dir != 0) ? Math.Sign(dir) : (preferRightWhenZero ? 1 : (-1)));
        int totalDir = dir;
        if (!ignoreHermes)
        {
            totalDir += s.ship.Get(Status.hermes) * sign;
        }

        return new Icon((totalDir == 0 && preferRightWhenZero) ? NeverMovedRight.Sprite : ((totalDir > 0) ? NeverMovedRight.Sprite : NeverMovedLeft.Sprite), totalDir, Colors.textMain);
    }
}
