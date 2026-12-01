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
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace JyGein.May.Features;

internal class ReversibleManager : IRegisterable
{
    private static ISpriteEntry ReversibleIcon = null!;
    private static ISpriteEntry ReversibleIconReversed = null!;
    //Function returns true if the card is reversible
    public static List<Func<Card, bool>> IsReversibleCardHook = [];
    public static bool CardIsReversible(Card card) => IsReversibleCardHook.Any(h => h.Invoke(card));

    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
    {
        ReversibleIcon = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("Assets/Icons/reversible.png"));
        ReversibleIconReversed = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("Assets/Icons/reversible_reversed.png"));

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
                    ILMatches.Ldfld("flippable")
                )
                .Find(ILMatches.LdcI4((int)StableSpr.icons_flippable))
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
        if (CardIsReversible(card))
            return (card.flipped ? ReversibleIconReversed : ReversibleIcon).Sprite;
        return sprite;
    }

    private static bool Card_Render_Transpiler_ReplaceFlipped(bool flipped, Card card)
        => !CardIsReversible(card) && flipped;

    private static void Card_GetAllTooltips_Postfix(Card __instance, bool showCardTraits, ref IEnumerable<Tooltip> __result)
    {
        if (!showCardTraits)
            return;
        if (!CardIsReversible(__instance))
            return;

        __result = __result
            .Select(tooltip =>
            {
                if (tooltip is not TTGlossary { key: "cardtrait.flippable" })
                    return tooltip;

                var buttonText = PlatformIcons.GetPlatform() switch
                {
                    Platform.NX => Loc.T("controller.nx.b"),
                    Platform.PS => Loc.T("controller.ps.circle"),
                    _ => Loc.T("controller.xbox.b"),
                };

                return new GlossaryTooltip("cardtrait.reversible")
                {
                    Icon = ReversibleIcon.Sprite,
                    TitleColor = Colors.cardtrait,
                    Title = ModEntry.Instance.Localizations.Localize(["cardTrait", "reversible", "name"]),
                    Description = ModEntry.Instance.Localizations.Localize([
                        "cardTrait",
                        "reversible",
                        "description",
                        PlatformIcons.GetPlatform() == Platform.MouseKeyboard ? "m&k" : "controller"
                    ], new { Button = buttonText })
                };
            });
    }
}

internal static class ReversibleExtensions
{
    public static List<CardAction> MaybeReverse(this List<CardAction> list, Card card)
    {
        if (card.flipped) return [.. list.Reverse<CardAction>()];
        return list;
    }
}
