using HarmonyLib;
using Microsoft.Extensions.Logging;
using Nanoray.PluginManager;
using Nanoray.Shrike;
using Nanoray.Shrike.Harmony;
using Nickel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace JyGein.May.Features;

internal class OptionalManager : IRegisterable
{
    private static ISpriteEntry OptionalOnIcon = null!;
    private static ISpriteEntry OptionalOffIcon = null!;
    internal static ISpriteEntry HalfOptionalOnCardArt = null!;
    internal static ISpriteEntry HalfOptionalOffCardArt = null!;
    //Function returns true if the card is optional
    public static List<Func<Card, bool>> IsOptionalCardHook = [];
    public static bool CardIsOptional(Card card) => IsOptionalCardHook.Any(h => h.Invoke(card));

    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
    {
        OptionalOnIcon = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("Assets/Icons/optional_on.png"));
        OptionalOffIcon = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("Assets/Icons/optional_off.png"));
        HalfOptionalOnCardArt = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("Assets/Card/Background/half_optional_on.png"));
        HalfOptionalOffCardArt = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("Assets/Card/Background/half_optional_off.png"));

        ModEntry.Instance.Harmony.Patch(
            original: AccessTools.DeclaredMethod(typeof(Card), nameof(Card.Render)),
            transpiler: new HarmonyMethod(MethodBase.GetCurrentMethod()!.DeclaringType!, nameof(Card_Render_Transpiler))
        );
        ModEntry.Instance.Harmony.Patch(
            original: AccessTools.DeclaredMethod(typeof(Card), nameof(Card.GetAllTooltips)),
            postfix: new HarmonyMethod(MethodBase.GetCurrentMethod()!.DeclaringType!, nameof(Card_GetAllTooltips_Postfix))
        );
    }

    private static IEnumerable<CodeInstruction> Card_Render_Transpiler(IEnumerable<CodeInstruction> instructions, MethodBase originalMethod)
    {
        // ReSharper disable PossibleMultipleEnumeration
        try
        {
            return new SequenceBlockMatcher<CodeInstruction>(instructions)
                .Find(
                    ILMatches.Ldloc<CardData>(originalMethod),
                    ILMatches.Ldfld("floppable")
                )
                .Find(ILMatches.LdcI4((int)StableSpr.icons_floppable))
                .Insert(
                    SequenceMatcherPastBoundsDirection.After, SequenceMatcherInsertionResultingBounds.IncludingInsertion,
                    new CodeInstruction(OpCodes.Ldarg_0),
                    new CodeInstruction(OpCodes.Call, AccessTools.DeclaredMethod(MethodBase.GetCurrentMethod()!.DeclaringType!, nameof(Card_Render_Transpiler_ReplaceFloppableIcon)))
                )
                .Find(ILMatches.Ldfld("flipped"))
                .Insert(
                    SequenceMatcherPastBoundsDirection.After, SequenceMatcherInsertionResultingBounds.IncludingInsertion,
                    new CodeInstruction(OpCodes.Ldarg_0),
                    new CodeInstruction(OpCodes.Call, AccessTools.DeclaredMethod(MethodBase.GetCurrentMethod()!.DeclaringType!, nameof(Card_Render_Transpiler_ReplaceFlipped)))
                )
                .AllElements();
        }
        catch (Exception ex)
        {
            ModEntry.Instance.Logger.LogError("Could not patch method {DeclaringType}::{Method} - {Mod} probably won't work.\nReason: {Exception}", originalMethod.DeclaringType, originalMethod, ModEntry.Instance.Package.Manifest.GetDisplayName(@long: false), ex);
            return instructions;
        }
        // ReSharper restore PossibleMultipleEnumeration
    }

    private static Spr Card_Render_Transpiler_ReplaceFloppableIcon(Spr sprite, Card card)
    {
        if (CardIsOptional(card))
            return (card.flipped ? OptionalOnIcon : OptionalOffIcon).Sprite;
        return sprite;
    }

    private static bool Card_Render_Transpiler_ReplaceFlipped(bool flipped, Card card)
        => !CardIsOptional(card) && flipped;

    private static void Card_GetAllTooltips_Postfix(Card __instance, bool showCardTraits, ref IEnumerable<Tooltip> __result)
    {
        if (!showCardTraits)
            return;
        if (!CardIsOptional(__instance))
            return;

        __result = __result
            .Select(tooltip =>
            {
                if (tooltip is not TTGlossary { key: "cardtrait.floppable" })
                    return tooltip;

                var buttonText = PlatformIcons.GetPlatform() switch
                {
                    Platform.NX => Loc.T("controller.nx.b"),
                    Platform.PS => Loc.T("controller.ps.circle"),
                    _ => Loc.T("controller.xbox.b"),
                };

                return new GlossaryTooltip("cardtrait.optional")
                {
                    Icon = OptionalOffIcon.Sprite,
                    TitleColor = Colors.cardtrait,
                    Title = ModEntry.Instance.Localizations.Localize(["cardTrait", "optional", "name"]),
                    Description = ModEntry.Instance.Localizations.Localize([
                        "cardTrait",
                        "optional",
                        "description",
                        PlatformIcons.GetPlatform() == Platform.MouseKeyboard ? "m&k" : "controller"
                    ], new { Button = buttonText })
                };
            });
    }
}
