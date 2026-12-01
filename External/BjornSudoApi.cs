using HarmonyLib;
using Nickel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace JyGein.May.External;

internal class BjornSudoApi
{
    internal Type SmartShieldDrone = null!;
    internal StuffBase NewSmartShieldDrone => (StuffBase)SmartShieldDrone.CreateInstance();
    internal Type ASmartShield = null!;
    internal CardAction NewASmartShield(int Amount) 
    {
        CardAction aSmartShield = (CardAction)ASmartShield.CreateInstance();
        ASmartShield.Field("Amount").SetValue(aSmartShield, Amount);
        return aSmartShield;
    }
    internal BjornSudoApi(IBjornApi bjornApi) //parameter only to verify that eddie has been loaded before calling this constructor
    {
        SmartShieldDrone = AccessTools.AllAssemblies().First(a => a.FullName?.Contains("Bjorn") ?? false).GetTypes().First(t => t.Name == "SmartShieldDrone");
        ASmartShield = AccessTools.AllAssemblies().First(a => a.FullName?.Contains("Bjorn") ?? false).GetTypes().First(t => t.Name == "SmartShieldAction");
    }
}

internal static class BjornSudoApiExtensions
{
    internal static StuffBase SetDroneTargetPlayer(this StuffBase drone, bool targetPlayer)
    {
        drone.targetPlayer = targetPlayer;
        return drone;
    }
}
