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

//currently i presume theres a glitch where if you upgrade a card with kaleidoscope into a card with a lower kaleidoscope count it could like be over that amount but im not fixing it prolly just edit handle flip or smth
internal class KaleidoscopeManager : IRegisterable
{
    private static ISpriteEntry KaleidoscopeIcon = null!;
    private static readonly Dictionary<int, Spr> Icons = [];
    internal static Spr ObtainKaleidoscopeIcon(int amount)
    {
        amount = Math.Clamp(amount, 0, 10);
        if (Icons.TryGetValue(amount, out var icon))
            return icon;

        icon = ModEntry.Instance.Helper.Content.Sprites.RegisterSprite($"Finite{amount}", () =>
        {
            var infiniteIcon = SpriteLoader.Get(KaleidoscopeIcon.Sprite)!;
            return TextureUtils.CreateTexture(new(infiniteIcon.Width, infiniteIcon.Height)
            {
                Actions = _ =>
                {
                    Draw.Sprite(infiniteIcon, 0, 0);

                    var text = amount > 9 ? "+" : amount.ToString();
                    var textRect = Draw.Text(text, 0, 0, outline: Colors.black, dontDraw: true, dontSubstituteLocFont: true);
                    Draw.Text(text, infiniteIcon.Width - textRect.w, infiniteIcon.Height - textRect.h - 1, color: Colors.white, outline: Colors.black, dontSubstituteLocFont: true);
                },
            });
        }).Sprite;

        Icons[amount] = icon;
        return icon;
    }

    //Function returns the kaleidoscope limit if the card is kaleidoscopable otherwise null
    public static List<Func<Card, int?>> IsKaleidoscopeCardHook = [];
    public static int? CardIsKaleidoscope(Card card)
    {
        foreach (Func<Card, int?> hook in IsKaleidoscopeCardHook)
        {
            int? kaleidoscopeCount = hook.Invoke(card);
            if (kaleidoscopeCount != null) return kaleidoscopeCount;
        }
        return null;
    }

    //moddata
    private const string KaleidoscopeIndexKey = "KaleidoscopeCardFlippedIndex";
    private const string KnownFlippedKey = "KaleidoscopeCardKnownFlipped";
    public static int GetFlipIndex(Card card) => ModEntry.Instance.Helper.ModData.GetModDataOrDefault(card, KaleidoscopeIndexKey, 0);
    private static bool GetKnownFlipped(Card card) => ModEntry.Instance.Helper.ModData.GetModDataOrDefault(card, KnownFlippedKey, false);
    private static void SetFlipIndex(Card card, int index) => ModEntry.Instance.Helper.ModData.SetModData(card, KaleidoscopeIndexKey, index);
    private static void SetKnownFlipped(Card card, bool knownFlipped) => ModEntry.Instance.Helper.ModData.SetModData(card, KnownFlippedKey, knownFlipped);
    public static void ResetKaleidoscopeUses(Card card) => SetFlipIndex(card, 0);
    public static int? GetFlipsLeft(Card card) => CardIsKaleidoscope(card) is int notNull ? notNull - GetFlipIndex(card) : null;

    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
    {
        KaleidoscopeIcon = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("Assets/Icons/kaleidoscope.png"));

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

        ModEntry.Instance.Helper.Events.RegisterBeforeArtifactsHook(nameof(Artifact.OnCombatEnd), (State state) =>
        {
            foreach (var card in state.deck)
                ResetKaleidoscopeUses(card);
        });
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
                    new CodeInstruction(OpCodes.Ldloc_0),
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

    private static Spr Card_Render_Transpiler_ReplaceFloppableIcon(Spr sprite, Card card, State s)
    {
        int? amount = CardIsKaleidoscope(card);
        if (amount != null)
        {
            amount = s.route is Combat ? amount - GetFlipIndex(card) : amount;
            return ObtainKaleidoscopeIcon((int)amount!);
        }
        return sprite;
    }

    private static bool Card_Render_Transpiler_ReplaceFlipped(bool flipped, Card card)
        => (CardIsKaleidoscope(card) == null) && flipped;

    private static void Card_GetAllTooltips_Postfix(Card __instance, State s, bool showCardTraits, ref IEnumerable<Tooltip> __result)
    {
        if (!showCardTraits)
            return;
        int? potentialAmount = CardIsKaleidoscope(__instance);
        if (potentialAmount == null)
            return;
        int amount = (int)potentialAmount;
        amount = s.route is Combat ? amount - GetFlipIndex(__instance) : amount;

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

                return new GlossaryTooltip("cardtrait.kaleidoscope")
                {
                    Icon = ObtainKaleidoscopeIcon(amount),
                    TitleColor = Colors.cardtrait,
                    Title = ModEntry.Instance.Localizations.Localize(["cardTrait", "kaleidoscope", "name"]),
                    Description = ModEntry.Instance.Localizations.Localize([
                        "cardTrait",
                        "kaleidoscope",
                        "description",
                        "withCard",
                        PlatformIcons.GetPlatform() == Platform.MouseKeyboard ? "m&k" : "controller"
                    ], new { Button = buttonText, Count = amount })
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
        int? maybeAmount = CardIsKaleidoscope(card);
        if (maybeAmount is not int amount) return;
        if (GetKnownFlipped(card) == card.flipped)
            return;

        SetFlipIndex(card, (GetFlipIndex(card) + 1) % (amount + 1));
        SetKnownFlipped(card, card.flipped);
    }
}
