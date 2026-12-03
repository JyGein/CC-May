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

internal class TriadManager : IRegisterable
{
    private static List<ISpriteEntry> TriadIcons = [];
    internal static List<ISpriteEntry> TriadCardArts = [];
    //Function returns true if the card is reversible
    public static List<Func<Card, bool>> IsTriadCardHook = [];
    public static bool CardIsTriad(Card card) => IsTriadCardHook.Any(h => h.Invoke(card));

    //moddata
    private const string FlipIndexKey = "TriadCardFlipIndex";
    private const string KnownFlippedKey = "TriadCardKnownFlipped";
    public static int GetFlipIndex(Card card) => ModEntry.Instance.Helper.ModData.GetModDataOrDefault(card, FlipIndexKey, 0);
    private static bool GetKnownFlipped(Card card) => ModEntry.Instance.Helper.ModData.GetModDataOrDefault(card, KnownFlippedKey, false);
    private static void SetFlipIndex(Card card, int index) => ModEntry.Instance.Helper.ModData.SetModData(card, FlipIndexKey, index);
    private static void SetKnownFlipped(Card card, bool knownFlipped) => ModEntry.Instance.Helper.ModData.SetModData(card, KnownFlippedKey, knownFlipped);

    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
    {
        TriadIcons = [..Enumerable.Range(0, 3).Select(i => helper.Content.Sprites.RegisterSprite(ModEntry.Instance.Package.PackageRoot.GetRelativeFile($"Assets/Icons/triad_{i}.png")))];
        TriadCardArts = [.. Enumerable.Range(0, 3).Select(i => helper.Content.Sprites.RegisterSprite(ModEntry.Instance.Package.PackageRoot.GetRelativeFile($"Assets/Card/Background/triad_{i}.png")))];

        ModEntry.Instance.Harmony.Patch(
            original: AccessTools.DeclaredMethod(typeof(Card), nameof(Card.Render)),
            transpiler: new HarmonyMethod(MethodBase.GetCurrentMethod()!.DeclaringType!, nameof(Card_Render_Transpiler))
        );
        ModEntry.Instance.Harmony.Patch(
            original: AccessTools.DeclaredMethod(typeof(Card), nameof(Card.GetAllTooltips)),
            postfix: new HarmonyMethod(MethodBase.GetCurrentMethod()!.DeclaringType!, nameof(Card_GetAllTooltips_Postfix))
        );
        ModEntry.Instance.Harmony.Patch(
            original: AccessTools.DeclaredMethod(typeof(Combat), nameof(Combat.FlipCardInHand)),
            postfix: new HarmonyMethod(MethodBase.GetCurrentMethod()!.DeclaringType!, nameof(Combat_FlipCardInHand_Postfix))
        );
        ModEntry.Instance.Harmony.Patch(
            original: AccessTools.DeclaredMethod(typeof(Card), nameof(Card.GetDataWithOverrides)),
            prefix: new HarmonyMethod(MethodBase.GetCurrentMethod()!.DeclaringType!, nameof(Card_GetDataWithOverrides_Prefix))
        );

        ModEntry.Instance.KokoroApi.CardRendering.RegisterHook(new TriadCardRenderingHook());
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
        if (CardIsTriad(card))
            return TriadIcons[GetFlipIndex(card) % TriadIcons.Count].Sprite;
        return sprite;
    }

    private static bool Card_Render_Transpiler_ReplaceFlipped(bool flipped, Card card)
        => !CardIsTriad(card) && flipped;

    private static void Card_GetAllTooltips_Postfix(Card __instance, bool showCardTraits, ref IEnumerable<Tooltip> __result)
    {
        if (!showCardTraits)
            return;
        if (!CardIsTriad(__instance))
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

                return new GlossaryTooltip("cardtrait.triad")
                {
                    Icon = TriadIcons[GetFlipIndex(__instance) % TriadIcons.Count].Sprite,
                    TitleColor = Colors.cardtrait,
                    Title = ModEntry.Instance.Localizations.Localize(["cardTrait", "triad", "name"]),
                    Description = ModEntry.Instance.Localizations.Localize([
                        "cardTrait",
                        "triad",
                        "description",
                        PlatformIcons.GetPlatform() == Platform.MouseKeyboard ? "m&k" : "controller"
                    ], new { Button = buttonText })
                };
            });
    }

    private static void Combat_FlipCardInHand_Postfix(Combat __instance, G g, Card card)
    {
        HandleFlip(card);
    }

    private static void Card_GetDataWithOverrides_Prefix(Card __instance, State state)
    {
        HandleFlip(__instance);
    }

    private static void HandleFlip(Card card)
    {
        if (!CardIsTriad(card)) return;
        if (GetKnownFlipped(card) == card.flipped)
            return;

        SetFlipIndex(card, (GetFlipIndex(card) + 1) % 3);
        SetKnownFlipped(card, card.flipped);
    }
}

internal class TriadCardRenderingHook : IKokoroApi.IV2.ICardRenderingApi.IHook
{
    public Matrix ModifyNonTextCardRenderMatrix(IModifyNonTextCardRenderMatrixArgs args)
    {
        if (TriadManager.CardIsTriad(args.Card)) return Matrix.CreateScale(1.6f);
        return Matrix.Identity;
    }
    public Matrix ModifyCardActionRenderMatrix(IModifyCardActionRenderMatrixArgs args)
    {
        if (TriadManager.CardIsTriad(args.Card)) return Matrix.CreateScale(1f / 1.6f);
        return Matrix.Identity;
    }
}
