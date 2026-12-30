using AssetsTools.NET.Extra;
using HarmonyLib;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading;
using Verse;

namespace NefariousByte.RimWorld.PatchNBTApparelInsulation;

static class Log
{
    private const string _prefix = $"<color=#569CD6>[{Mod.Name}] </color>";

    public static void Error(string text) => Verse.Log.Error(_prefix + text);
    public static void ErrorOnce(string text, int key) => Verse.Log.ErrorOnce(_prefix + text, key);
    public static void Message(string text) => Verse.Log.Message(_prefix + text);
    public static void Warning(string text) => Verse.Log.Warning(_prefix + text);
    public static void WarningOnce(string text, int key) => Verse.Log.WarningOnce(_prefix + text, key);
}

[StaticConstructorOnStartup]
public static class Mod
{
    public const string PackageId = "NefariousByte.PatchNBTApparelInsulation";
    public const string Name = "Patch NiceBillTab's Apparel Insulation";

    static readonly string[] targetMods =
    [
        Patch_NiceBillTab_Insulation.targetModId,
        Patch_NiceInventoryTab_Insulation.targetModId
    ];

    static Mod()
    {
        Harmony h = new Harmony(PackageId);
        targetMods.DoIf((targetModId) => Verse.ModLister.CheckAnyExpansion(targetModId),
                        (targetModId) => h.PatchCategory(typeof(Mod).Assembly, targetModId));
        if ( Patch_Insulation.PatchesApplied == 0 )
            Log.Warning("No patches applied. You may no longer need this mod.");
    }
}

public static class Patch_Insulation
{
    private static int _patchesApplied = 0;
    public static int PatchesApplied
    {
        get => _patchesApplied;
    }

    public static void RecordPatch(int count)
    {
        Interlocked.Add(ref _patchesApplied, count);
    }


    public static IEnumerable<CodeInstruction> Transpiler(string targetModId, int expectedPatches, IEnumerable<CodeInstruction> instructions)
    {
        var from = AccessTools.Method(typeof(GenText), nameof(GenText.ToStringTemperature),
            [typeof(float), typeof(string)]);
        var to = AccessTools.Method(typeof(GenText), nameof(GenText.ToStringTemperatureOffset),
            [typeof(float), typeof(string)]);

        int replaced = 0;
        foreach (var ins in instructions)
        {
            if (ins.Calls(from))
            {
                ins.operand = to;
                replaced++;
            }
            yield return ins;
        }
        RecordPatch(replaced);
        if (replaced != expectedPatches)
            Log.Warning($"Expected {expectedPatches} replacement(s) in {targetModId}, made {replaced}.");
        else
            Log.Message($"Applied patch {replaced} time(s) in {targetModId}.");
    }
}

[HarmonyPatch]
[HarmonyPatchCategory(targetModId)]
public static class Patch_NiceBillTab_Insulation
{
    public const string targetModId = "Andromeda.NiceBillTab";
    const int expectedPatches = 2;

#pragma warning disable CS8603 // Possible null reference return.
    public static MethodBase TargetMethod() =>
        AccessTools.Method(
            "NiceBillTab.StatCache:CacheForInternal",
            [typeof(ThingDef), typeof(ThingDef), typeof(ThingDef)]);
#pragma warning restore CS8603 // Possible null reference return.

    // Skip patching if the mod isn't loaded or the method is renamed
    public static bool Prepare() => TargetMethod() != null;

    static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions) => Patch_Insulation.Transpiler(targetModId, expectedPatches, instructions);
}

[HarmonyPatch]
[HarmonyPatchCategory(targetModId)]
public static class Patch_NiceInventoryTab_Insulation
{
    public const string targetModId = "Andromeda.NiceInventoryTab";
    const int expectedPatches = 1;

#pragma warning disable CS8603 // Possible null reference return.
    public static MethodBase TargetMethod() => AccessTools.Method("NiceInventoryTab.StatDrawer:get_FinalValue", []);
#pragma warning restore CS8603 // Possible null reference return.

    // Skip patching if the mod isn't loaded or the method is renamed
    public static bool Prepare() => TargetMethod() != null;

    static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions) => Patch_Insulation.Transpiler(targetModId, expectedPatches, instructions);
}
