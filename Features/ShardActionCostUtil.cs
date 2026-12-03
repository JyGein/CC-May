using JyGein.May.External;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using static JyGein.May.External.IKokoroApi.IV2.IActionCostsApi;

namespace JyGein.May.Features;

internal static class ShardActionCostUtil
{
    private static IKokoroApi.IV2.IActionCostsApi ActionCostsApi => ModEntry.Instance.KokoroApi.ActionCosts;
    internal static IKokoroApi.IV2.IActionCostsApi.ICostAction MakeDisableableCostAction(this CardAction cardAction, int shardCost, DisabledCostActionVisualPaymentBehavior disabledBehavior = DisabledCostActionVisualPaymentBehavior.Unpaid)
    {
        return ActionCostsApi.MakeCostAction(ActionCostsApi.MakeResourceCost(ActionCostsApi.MakeStatusResource(Status.shard, true), shardCost), cardAction).SetDisabledVisualPaymentBehavior(disabledBehavior);
    }
    internal static CardAction SetDisabled(this CardAction cardAction, bool disabled)
    {
        cardAction.disabled = disabled;
        return cardAction;
    }
}
