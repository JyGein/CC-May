using Nanoray.PluginManager;
using Nickel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JyGein.May.Actions;
public class AAddCardUpgraded : AAddCard
{
    internal static ISpriteEntry AUpgradeIcon = null!;
    internal static ISpriteEntry BUpgradeIcon = null!;
    public Upgrade upgrade;
    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
    {
        AUpgradeIcon = ModEntry.RegisterSprite(package, "Assets/Icons/add_a_upgraded_card.png");
        BUpgradeIcon = ModEntry.RegisterSprite(package, "Assets/Icons/add_b_upgraded_card.png");
    }
    public override Icon? GetIcon(State s)
    {
        return new Icon(upgrade == Upgrade.None ? StableSpr.icons_addCard : (upgrade == Upgrade.A ? AUpgradeIcon : BUpgradeIcon).Sprite, base.amount, Colors.textBold);
    }
}
