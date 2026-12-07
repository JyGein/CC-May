using HarmonyLib;
using JyGein.May.Cards;
using JyGein.May.External;
using Microsoft.Extensions.Logging;
using Nanoray.PluginManager;
using Nanoray.Shrike;
using Nanoray.Shrike.Harmony;
using Nickel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;

namespace JyGein.May.Statuses;
internal sealed class BrittleChargeManager : IRegisterable, IKokoroApi.IV2.IStatusLogicApi.IHook
{
    internal static BrittleChargeManager Instance = null!;
    internal static IStatusEntry BrittleCharge = null!;
    internal static ISpriteEntry BrittleChargeIcon = null!;
    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
    {
        Instance = new BrittleChargeManager();

        BrittleChargeIcon = ModEntry.RegisterSprite(package, "Assets/Icons/brittle_charge.png");

        BrittleCharge = helper.Content.Statuses.RegisterStatus("BrittleCharge", new()
        {
            Definition = new()
            {
                affectedByTimestop = true,
                color = Colors.textMain,
                icon = BrittleChargeIcon.Sprite,
                isGood = true
            },
            Name = ModEntry.Instance.AnyLocalizations.Bind(["status", "brittleCharge", "name"]).Localize,
            Description = ModEntry.Instance.AnyLocalizations.Bind(["status", "brittleCharge", "desc"]).Localize
        });

        ModEntry.Instance.Harmony.Patch(
            original: AccessTools.DeclaredMethod(typeof(AAttack), nameof(AAttack.Begin)),
            transpiler: new HarmonyMethod(MethodBase.GetCurrentMethod()!.DeclaringType!, nameof(AAttack_Begin_Transpiler))
        );
        ModEntry.Instance.Harmony.Patch(
            original: AccessTools.DeclaredMethod(typeof(AAttack), nameof(AAttack.GetTooltips)),
            postfix: new HarmonyMethod(MethodBase.GetCurrentMethod()!.DeclaringType!, nameof(AAttack_GetTooltips_Postfix))
        );
        ModEntry.Instance.Harmony.Patch(
            original: AccessTools.DeclaredMethod(typeof(Card), nameof(Card.MakeAllActionIcons)),
            transpiler: new HarmonyMethod(MethodBase.GetCurrentMethod()!.DeclaringType!, nameof(Card_MakeAllActionIcons_Transpiler))
        );

        IKokoroApi.IV2 Kokoro = ModEntry.Instance.KokoroApi;
        Kokoro.StatusLogic.RegisterHook(Instance);
    }

    public static void ApplyPatches(Harmony harmony)
    {
    }

    private static IEnumerable<CodeInstruction> AAttack_Begin_Transpiler(IEnumerable<CodeInstruction> instructions, MethodBase originalMethod)
    {
        try
        {
            return new SequenceBlockMatcher<CodeInstruction>(instructions)
                .Find(
                    ILMatches.Ldarg(0),
                    ILMatches.Ldfld("stunEnemy"),
                    ILMatches.Brtrue
                )
                .Find(
                    ILMatches.LdcI4(1),
                    ILMatches.Stfld("stunEnemy"),
                    ILMatches.Ldarg(0)
                )
                .Insert(
                    SequenceMatcherPastBoundsDirection.After, SequenceMatcherInsertionResultingBounds.IncludingInsertion,
                    new CodeInstruction(OpCodes.Ldloc_1),
                    new CodeInstruction(OpCodes.Call, AccessTools.DeclaredMethod(MethodBase.GetCurrentMethod()!.DeclaringType!, nameof(AAttack_Begin_MakeAttackBrittle))),
                    new CodeInstruction(OpCodes.Ldarg_0)
                )
                .AllElements();
        }
        catch (Exception ex)
        {
            ModEntry.Instance.Logger.LogError("Could not patch method {DeclaringType}::{Method} - {Mod} probably won't work.\nReason: {Exception}", originalMethod.DeclaringType, originalMethod, ModEntry.Instance.Package.Manifest.GetDisplayName(@long: false), ex);
            return instructions;
        }
    }
    private static void AAttack_Begin_MakeAttackBrittle(AAttack attack, Ship ship)
    {
        if (!attack.brittle && !attack.weaken && !attack.armorize && ship.Get(BrittleCharge.Status) > 0 && !attack.fromDroneX.HasValue)
        {
            ship.Set(BrittleCharge.Status, ship.Get(BrittleCharge.Status) - 1);
            attack.brittle = true;
        }
    }

    private static void AAttack_GetTooltips_Postfix(AAttack __instance, State s, ref List<Tooltip> __result)
    {
        if(s.ship.Get(BrittleCharge.Status) > 0 && !__instance.brittle && !__instance.weaken && !__instance.armorize) __result.Add(new TTGlossary("parttrait.brittle"));
    }


    private static IEnumerable<CodeInstruction> Card_MakeAllActionIcons_Transpiler(IEnumerable<CodeInstruction> instructions, MethodBase originalMethod)
    {
        try
        {
            return new SequenceBlockMatcher<CodeInstruction>(instructions)
                .Find(
                    ILMatches.LdcI4((int) Status.bubbleJuice)
                )
                .Find(
                    ILMatches.Stloc(4)
                )
                .Insert(
                    SequenceMatcherPastBoundsDirection.After, SequenceMatcherInsertionResultingBounds.IncludingInsertion,
                    new CodeInstruction(OpCodes.Ldloc_0),
                    new CodeInstruction(OpCodes.Ldarg_2),
                    new CodeInstruction(OpCodes.Call, AccessTools.DeclaredMethod(MethodBase.GetCurrentMethod()!.DeclaringType!, nameof(Card_MakeAllActionIcons_MakeAttacksLookBrittle))),
                    new CodeInstruction(OpCodes.Stloc_0)
                )
                .AllElements();
        }
        catch (Exception ex)
        {
            ModEntry.Instance.Logger.LogError("Could not patch method {DeclaringType}::{Method} - {Mod} probably won't work.\nReason: {Exception}", originalMethod.DeclaringType, originalMethod, ModEntry.Instance.Package.Manifest.GetDisplayName(@long: false), ex);
            return instructions;
        }
    }

    private static List<CardAction> Card_MakeAllActionIcons_MakeAttacksLookBrittle(List<CardAction> actions, State s)
    {
        int num = s.ship.Get(BrittleCharge.Status);
        for (int i = 0; i < actions.Count; i++)
        {
            CardAction cardAction = actions[i];
            if (cardAction is AAttack aAttack && num > 0 && !aAttack.weaken && !aAttack.brittle && !aAttack.armorize && !aAttack.disabled)
            {
                aAttack.brittle = true;
                num--;
            }
        }
        return actions;
    }

    public List<Tooltip> OverrideStatusTooltips(Status status, int amount, Ship? ship, List<Tooltip> tooltips)
        => status == BrittleCharge.Status ? [.. tooltips, .. new List<Tooltip>([new TTGlossary("parttrait.brittle")])] : tooltips;

}