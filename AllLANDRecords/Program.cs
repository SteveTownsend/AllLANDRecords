using System.Diagnostics;
using Mutagen.Bethesda;
using Mutagen.Bethesda.Fallout3;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Synthesis;

namespace AllLANDRecords;

public class Program
{
    public static async Task<int> Main(string[] args)
    {
        return await SynthesisPipeline.Instance
            .AddPatch<IFallout3Mod, IFallout3ModGetter>(RunPatch)
            .SetTypicalOpen(GameRelease.Fallout3, "AllLANDRecords.esp")
            .Run(args);
    }

    public static void RunPatch(IPatcherState<IFallout3Mod, IFallout3ModGetter> state)
    {
        Console.WriteLine("Collates LANDscape records for use by xLODGen64");

        var landscapeRecords = 0;
        foreach (var landscape in state.LoadOrder.PriorityOrder.Landscape().WinningContextOverrides(state.LinkCache))
        {
            ++landscapeRecords;
            landscape.GetOrAddAsOverride(state.PatchMod);
        }

        Console.WriteLine("Total LAND records {0}", landscapeRecords);
    }
}