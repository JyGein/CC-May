using HarmonyLib;
using JyGein.May.External;
using Microsoft.Extensions.Logging;
using Microsoft.Xna.Framework;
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
using static JyGein.May.External.IKokoroApi.IV2.ICardRenderingApi.IHook;

namespace JyGein.May.Features;

internal class SemiDualManager : IRegisterable
{
    private static ISpriteEntry SemiDualTopIcon = null!;
    private static ISpriteEntry SemiDualBottomIcon = null!;
    internal static ISpriteEntry SemiDualAlwaysTopTopCardArt = null!;
    internal static ISpriteEntry SemiDualAlwaysTopBottomCardArt = null!;
    internal static ISpriteEntry SemiDualAlwaysBottomTopCardArt = null!;
    internal static ISpriteEntry SemiDualAlwaysBottomBottomCardArt = null!;
    //Function returns true if the card is reversible
    public static List<Func<Card, bool>> IsSemiDualCardHook = [];
    public static bool CardIsSemiDual(Card card) => IsSemiDualCardHook.Any(h => h.Invoke(card));

    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
    {
        SemiDualTopIcon = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("Assets/Icons/semi_dual_top.png"));
        SemiDualBottomIcon = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("Assets/Icons/semi_dual_bottom.png"));
        SemiDualAlwaysTopTopCardArt = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("Assets/Card/Background/semi_dual_always_top_top.png"));
        SemiDualAlwaysTopBottomCardArt = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("Assets/Card/Background/semi_dual_always_top_bottom.png"));
        SemiDualAlwaysBottomTopCardArt = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("Assets/Card/Background/semi_dual_always_bottom_top.png"));
        SemiDualAlwaysBottomBottomCardArt = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("Assets/Card/Background/semi_dual_always_bottom_bottom.png"));

        ModEntry.Instance.Harmony.Patch(
            original: AccessTools.DeclaredMethod(typeof(Card), nameof(Card.Render)),
            transpiler: new HarmonyMethod(MethodBase.GetCurrentMethod()!.DeclaringType!, nameof(Card_Render_Transpiler))
        );
        ModEntry.Instance.Harmony.Patch(
            original: AccessTools.DeclaredMethod(typeof(Card), nameof(Card.GetAllTooltips)),
            postfix: new HarmonyMethod(MethodBase.GetCurrentMethod()!.DeclaringType!, nameof(Card_GetAllTooltips_Postfix))
        );

        ModEntry.Instance.KokoroApi.CardRendering.RegisterHook(new SemiDualCardRenderingHook());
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
        if (CardIsSemiDual(card))
            return (card.flipped ? SemiDualBottomIcon : SemiDualTopIcon).Sprite;
        return sprite;
    }

    private static bool Card_Render_Transpiler_ReplaceFlipped(bool flipped, Card card)
        => !CardIsSemiDual(card) && flipped;

    private static void Card_GetAllTooltips_Postfix(Card __instance, bool showCardTraits, ref IEnumerable<Tooltip> __result)
    {
        if (!showCardTraits)
            return;
        if (!CardIsSemiDual(__instance))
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

                return new GlossaryTooltip("cardtrait.semiDual")
                {
                    Icon = (__instance.flipped ? SemiDualBottomIcon : SemiDualTopIcon).Sprite,
                    TitleColor = Colors.cardtrait,
                    Title = ModEntry.Instance.Localizations.Localize(["cardTrait", "semiDual", "name"]),
                    Description = ModEntry.Instance.Localizations.Localize([
                        "cardTrait",
                        "semiDual",
                        "description",
                        PlatformIcons.GetPlatform() == Platform.MouseKeyboard ? "m&k" : "controller"
                    ], new { Button = buttonText })
                };
            });
    }
}

internal class SemiDualCardRenderingHook : IKokoroApi.IV2.ICardRenderingApi.IHook
{
    public Matrix ModifyNonTextCardRenderMatrix(IModifyNonTextCardRenderMatrixArgs args)
    {
        if (SemiDualManager.CardIsSemiDual(args.Card)) return Matrix.CreateScale(1.5f);
        return Matrix.Identity;
    }
    public Matrix ModifyCardActionRenderMatrix(IModifyCardActionRenderMatrixArgs args)
    {
        if (SemiDualManager.CardIsSemiDual(args.Card)) return Matrix.CreateScale(1f / 1.5f);
        return Matrix.Identity;
    }
}
