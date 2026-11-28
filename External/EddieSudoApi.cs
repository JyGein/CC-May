using HarmonyLib;
using Nickel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JyGein.May.External;

internal class EddieSudoApi
{
    internal Type PowerCell = null!;
    internal StuffBase NewPowerCell => (StuffBase)PowerCell.CreateInstance();
    internal EddieSudoApi(IEddieApi eddieApi) //parameter only to verify that eddie has been loaded before calling this constructor
    {
        PowerCell = AccessTools.AllAssemblies().First(a => a.FullName?.Contains("Eddie") ?? false).GetTypes().First(t => t.Name == "PowerCell");
    }
}
