using MelonLoader;
using HarmonyLib;
using ScheduleOne.ObjectScripts;
using UnityEngine;
using System.IO;
using MelonLoader.Utils;
using System;
using System.Reflection;
using System.Globalization;
using System.Collections;
using System.Text;
using FishNet;
using ScheduleOne.NPCs.Behaviour;
using ScheduleOne.ItemFramework;
using System.Collections.Generic;

[assembly: MelonInfo(typeof(ExampleMod.ExampleMod),
                     ExampleMod.BuildInfo.Name,
                     ExampleMod.BuildInfo.Version,
                     ExampleMod.BuildInfo.Author,
                     ExampleMod.BuildInfo.DownloadLink)]
[assembly: MelonGame("TVGS", "Schedule I")]

namespace ExampleMod
{
    public static class BuildInfo
    {
        public const string Name         = "Configurable Chemistry AIO (Mono)";
        public const string Description  = "Configurable chemistry and chemist via .cfg (multiplier).";
        public const string Author       = "Aylo_98kr";
        public const string Company      = "";
        public const string Version      = "1.0.0";
        public const string DownloadLink = null;
    }

    public class ExampleMod : MelonMod
    {
        internal static readonly MelonPreferences_Category cfgCategory =
            MelonPreferences.CreateCategory("ConfigurableChemistryAIO", "Configurable Chemistry AIO");
        internal static readonly MelonPreferences_Entry<bool> cfgEnabled =
            cfgCategory.CreateEntry(
                "Enabled",
                true,
                description: "----- Mixing Station -----\nEnable/disable station mixing time scaling");
        internal static readonly MelonPreferences_Entry<float> cfgMixSeconds =
            cfgCategory.CreateEntry(
                "MixSeconds",
                0f,
                description: "Absolute seconds for total mixing time. Set to 0 to use the game's default for the current recipe.");
        internal static readonly MelonPreferences_Entry<bool> cfgOperateEnabled =
            cfgCategory.CreateEntry(
                "OperateEnabled",
                true,
                description: "----- Chemist Operation -----\nEnable/disable chemist per-ingredient operate-time scaling");
        internal static readonly MelonPreferences_Entry<float> cfgOperateTimeMultiplier =
            cfgCategory.CreateEntry(
                "OperateTimeMultiplier",
                1.0f,
                description: "Multiplier for chemist per-ingredient operate time (default=1.0). Values < 1.0 reduce time per ingredient (faster), > 1.0 increase time (slower).");

        // Chemistry Station cook-time (real seconds)
        internal static readonly MelonPreferences_Entry<float> cfgChemCookSeconds =
            cfgCategory.CreateEntry(
                "ChemCookSeconds",
                460f,
                description: "----- Chemistry Station -----\nReal-time seconds to complete cooking.");
        internal static readonly MelonPreferences_Entry<bool> cfgChemCookEnabled =
            cfgCategory.CreateEntry(
                "ChemCookEnabled",
                true,
                description: "Toggle overriding chemistry station cook time with ChemCookSeconds.");

        // Chemist start-up total time for starting the chemistry station (replaces 8/6/6s)
        internal static readonly MelonPreferences_Entry<float> cfgChemStartSeconds =
            cfgCategory.CreateEntry(
                "ChemStartSeconds",
                20f,
                description: "Total seconds the chemist spends starting the chemistry station (default 20). Replaces the default 8/6/6 steps proportionally.");
        internal static readonly MelonPreferences_Entry<bool> cfgChemStartEnabled =
            cfgCategory.CreateEntry(
                "ChemStartEnabled",
                true,
                description: "Toggle overriding chemist start-up timing with ChemStartSeconds.");

        // Lab Oven total time (real seconds)
        internal static readonly MelonPreferences_Entry<bool> cfgOvenCookEnabled =
            cfgCategory.CreateEntry(
                "OvenCookEnabled",
                true,
                description: "----- Lab Oven -----\nToggle overriding oven cook time with OvenCookSeconds.");
        internal static readonly MelonPreferences_Entry<float> cfgOvenCookSeconds =
            cfgCategory.CreateEntry(
                "OvenCookSeconds",
                300f,
                description: "Real-time seconds to complete a lab oven cook.");

        // Chemist start-up total time for starting the Lab Oven (replaces 0.5/5/1s proportionally; initial 0.5s face unchanged)
        internal static readonly MelonPreferences_Entry<bool> cfgOvenStartEnabled =
            cfgCategory.CreateEntry(
                "OvenStartEnabled",
                true,
                description: "Toggle overriding chemist start timing for Lab Oven with OvenStartSeconds.");
        internal static readonly MelonPreferences_Entry<float> cfgOvenStartSeconds =
            cfgCategory.CreateEntry(
                "OvenStartSeconds",
                7f,
                description: "Total seconds chemist spends starting the Lab Oven (replaces 0.5/5/1 proportionally; initial 0.5s face unchanged).");

        // Cauldron: cook duration and chemist start timing
        internal static readonly MelonPreferences_Entry<bool> cfgCauldronEnabled =
            cfgCategory.CreateEntry(
                "CauldronEnabled",
                true,
                description: "----- Cauldron -----\nEnable/disable overriding cauldron cook duration.");
        internal static readonly MelonPreferences_Entry<float> cfgCauldronSeconds =
            cfgCategory.CreateEntry(
                "CauldronSeconds",
                360f,
                description: "Fixed cauldron cook duration in seconds (applied on fresh start).");
        internal static readonly MelonPreferences_Entry<bool> cfgCauldronStartEnabled =
            cfgCategory.CreateEntry(
                "CauldronStartEnabled",
                true,
                description: "Enable/disable overriding chemist start time for cauldron.");
        internal static readonly MelonPreferences_Entry<float> cfgCauldronStartSeconds =
            cfgCategory.CreateEntry(
                "CauldronStartSeconds",
                15f,
                description: "Total seconds the chemist spends starting the cauldron.");

        static ExampleMod()
        {
            cfgCategory.SetFilePath(
                Path.Combine(MelonEnvironment.UserDataDirectory, "Configurable Chemistry AIO.cfg"));
        }

        public override void OnInitializeMelon()
        {
            var harmony = new HarmonyLib.Harmony("schedule1.configurable.mixing.mono");
            harmony.PatchAll();
            MelonPreferences.Save();
            ConfigFormatter.Rewrite();
            MelonLogger.Msg($"Configurable Mixing (Mono) initialized. StationEnabled: {cfgEnabled.Value}, MixSeconds: {cfgMixSeconds.Value}, OperateEnabled: {cfgOperateEnabled.Value}, OperateTimeMultiplier: {cfgOperateTimeMultiplier.Value}, ChemCookEnabled: {cfgChemCookEnabled.Value}, ChemCookSeconds: {cfgChemCookSeconds.Value}, ChemStartEnabled: {cfgChemStartEnabled.Value}, ChemStartSeconds: {cfgChemStartSeconds.Value}, OvenCookEnabled: {cfgOvenCookEnabled.Value}, OvenCookSeconds: {cfgOvenCookSeconds.Value}, OvenStartEnabled: {cfgOvenStartEnabled.Value}, OvenStartSeconds: {cfgOvenStartSeconds.Value}, CauldronEnabled: {cfgCauldronEnabled.Value}, CauldronSeconds: {cfgCauldronSeconds.Value}, CauldronStartEnabled: {cfgCauldronStartEnabled.Value}, CauldronStartSeconds: {cfgCauldronStartSeconds.Value}");
        }
    }
}

public static class ConfigFormatter
{
    private static string FormatFloat(float v)
    {
        var ci = CultureInfo.InvariantCulture;
        double rd = Math.Round(v);
        if (Math.Abs(v - rd) < 1e-6)
            return ((int)rd).ToString(ci);
        return v.ToString("0.########", ci);
    }

    public static void Rewrite()
    {
        try
        {
            var path = Path.Combine(MelonEnvironment.UserDataDirectory, "Configurable Chemistry AIO.cfg");
            try { Directory.CreateDirectory(MelonEnvironment.UserDataDirectory); } catch { }
            var ci = CultureInfo.InvariantCulture;
            var sb = new StringBuilder();
            sb.AppendLine("[ConfigurableChemistryAIO]");
            sb.AppendLine();
            sb.AppendLine("[Chemist Operation]");
            sb.AppendLine();
            sb.AppendLine("# Enable/disable overriding chemist start time for the mixing station.");
            sb.Append("OperateEnabled = ").AppendLine(ExampleMod.ExampleMod.cfgOperateEnabled.Value ? "true" : "false");
            sb.AppendLine();
            sb.AppendLine("# Multiplier for chemist mixing start-up time (default=1.0). Values < 1.0 reduce time (faster), > 1.0 increase time (slower).");
            sb.Append("OperateTimeMultiplier = ").AppendLine(FormatFloat(ExampleMod.ExampleMod.cfgOperateTimeMultiplier.Value));
            sb.AppendLine();
            sb.AppendLine("# Enable/disable overriding chemist start time for the chemistry station.");
            sb.Append("ChemStartEnabled = ").AppendLine(ExampleMod.ExampleMod.cfgChemStartEnabled.Value ? "true" : "false");
            sb.AppendLine();
            sb.AppendLine("# Total seconds the chemist spends starting the chemistry station.");
            sb.Append("ChemStartSeconds = ").AppendLine(FormatFloat(ExampleMod.ExampleMod.cfgChemStartSeconds.Value));
            sb.AppendLine();
            sb.AppendLine("# Enable/disable overriding chemist start time for the Lab Oven.");
            sb.Append("OvenStartEnabled = ").AppendLine(ExampleMod.ExampleMod.cfgOvenStartEnabled.Value ? "true" : "false");
            sb.AppendLine();
            sb.AppendLine("# Total seconds the chemist spends starting the Lab Oven (replaces 0.5/5/1 proportionally; initial 0.5s face unchanged)");
            sb.Append("OvenStartSeconds = ").AppendLine(FormatFloat(ExampleMod.ExampleMod.cfgOvenStartSeconds.Value));
            sb.AppendLine();
            sb.AppendLine("# Enable/disable overriding chemist start time for the cauldron.");
            sb.Append("CauldronStartEnabled = ").AppendLine(ExampleMod.ExampleMod.cfgCauldronStartEnabled.Value ? "true" : "false");
            sb.AppendLine();
            sb.AppendLine("# Total seconds the chemist spends starting the cauldron.");
            sb.Append("CauldronStartSeconds = ").AppendLine(FormatFloat(ExampleMod.ExampleMod.cfgCauldronStartSeconds.Value));
            sb.AppendLine();
            sb.AppendLine();
            sb.AppendLine("[Mixing Station]");
            sb.AppendLine();
            sb.AppendLine("# Enable/disable overriding mixing station mix time.");
            sb.Append("Enabled = ").AppendLine(ExampleMod.ExampleMod.cfgEnabled.Value ? "true" : "false");
            sb.AppendLine();
            sb.AppendLine("# Real-time seconds to complete a mix.");
            sb.Append("MixSeconds = ").AppendLine(FormatFloat(ExampleMod.ExampleMod.cfgMixSeconds.Value));
            sb.AppendLine();
            sb.AppendLine();
            sb.AppendLine("[Chemistry Station]");
            sb.AppendLine();
            sb.AppendLine("# Enable/disable overriding chemistry station cook time.");
            sb.Append("ChemCookEnabled = ").AppendLine(ExampleMod.ExampleMod.cfgChemCookEnabled.Value ? "true" : "false");
            sb.AppendLine();
            sb.AppendLine("# Real-time seconds to complete a chemistry cook.");
            sb.Append("ChemCookSeconds = ").AppendLine(FormatFloat(ExampleMod.ExampleMod.cfgChemCookSeconds.Value));
            sb.AppendLine();
            sb.AppendLine();
            sb.AppendLine("[Lab Oven]");
            sb.AppendLine();
            sb.AppendLine("# Enable/disable overriding lab oven cook duration.");
            sb.Append("OvenCookEnabled = ").AppendLine(ExampleMod.ExampleMod.cfgOvenCookEnabled.Value ? "true" : "false");
            sb.AppendLine();
            sb.AppendLine("# Real-time seconds to complete a lab oven cook.");
            sb.Append("OvenCookSeconds = ").AppendLine(FormatFloat(ExampleMod.ExampleMod.cfgOvenCookSeconds.Value));
            sb.AppendLine();
            sb.AppendLine();
            sb.AppendLine("[Cauldron]");
            sb.AppendLine();
            sb.AppendLine("# Enable/disable overriding cauldron cook duration.");
            sb.Append("CauldronEnabled = ").AppendLine(ExampleMod.ExampleMod.cfgCauldronEnabled.Value ? "true" : "false");
            sb.AppendLine();
            sb.AppendLine("# Real-time seconds to complete a cauldron cook.");
            sb.Append("CauldronSeconds = ").AppendLine(FormatFloat(ExampleMod.ExampleMod.cfgCauldronSeconds.Value));
            sb.AppendLine();
            File.WriteAllText(path, sb.ToString());
            MelonLogger.Msg($"Configurable Chemistry AIO: wrote config file to '{path}'");
        }
        catch (Exception ex)
        {
            MelonLogger.Warning($"Config reformat failed: {ex.Message}");
        }
    }
}
// Mixing Station: allow absolute seconds override for total mixing time
[HarmonyPatch(typeof(MixingStation), nameof(MixingStation.GetMixTimeForCurrentOperation))]
public static class MixingStation_GetMixTimeForCurrentOperation_Patch
{
    static void Postfix(MixingStation __instance, ref int __result)
    {
        if (__result <= 0)
            return;

        if (!ExampleMod.ExampleMod.cfgEnabled.Value)
            return;

        float seconds = ExampleMod.ExampleMod.cfgMixSeconds.Value;
        if (!float.IsNaN(seconds) && seconds > 0f)
        {
            __result = Mathf.Max(1, Mathf.RoundToInt(seconds));
        }
    }
}


// Chemistry Station: override cook time based on real seconds (in shared config)
[HarmonyPatch(typeof(ChemistryStation), nameof(ChemistryStation.RpcLogic___SetCookOperation_1024887225))]
public static class ChemistryStation_RpcLogic_SetCookOperation_Patch
{
    private static MethodInfo _miUpdateClock;

    static void Postfix(ChemistryStation __instance, object conn, object operation)
    {
        try
        {
            if (!ExampleMod.ExampleMod.cfgChemCookEnabled.Value)
                return;
            if (operation == null) return;

            var opType = operation.GetType();
            var recipeProp = opType.GetProperty("Recipe");
            var recipe = recipeProp?.GetValue(operation);
            if (recipe == null) return;

            // Use configured real seconds directly; station increments each tick as 1 unit
            int seconds = Mathf.Max(1, Mathf.RoundToInt(ExampleMod.ExampleMod.cfgChemCookSeconds.Value));

            var cookMember = (MemberInfo)recipe.GetType().GetProperty("CookTime_Mins") ??
                             (MemberInfo)recipe.GetType().GetField("CookTime_Mins", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);

            if (cookMember is PropertyInfo pi)
                pi.SetValue(recipe, seconds);
            else if (cookMember is FieldInfo fi)
                fi.SetValue(recipe, seconds);
            else
                MelonLogger.Warning("ChemistryStation: Could not set Recipe.CookTime_Mins (no field/property found)");

            _miUpdateClock ??= typeof(ChemistryStation).GetMethod("UpdateClock", BindingFlags.Instance | BindingFlags.NonPublic);
            _miUpdateClock?.Invoke(__instance, null);
        }
        catch (Exception e)
        {
            MelonLogger.Error($"Chemistry cook-time patch failed: {e}");
        }
    }
}

// Lab Oven: override total duration using real seconds
[HarmonyPatch(typeof(OvenCookOperation), nameof(OvenCookOperation.GetCookDuration))]
public static class OvenCookOperation_GetCookDuration_Patch
{
    static void Postfix(ref int __result)
    {
        if (!ExampleMod.ExampleMod.cfgOvenCookEnabled.Value)
            return;
        int seconds = Mathf.Max(1, Mathf.RoundToInt(ExampleMod.ExampleMod.cfgOvenCookSeconds.Value));
        __result = seconds;
    }
}

// Add chemist operate-time scaling without transpilers
[HarmonyPatch(typeof(StartMixingStationBehaviour), "RpcLogic___StartCook_2166136261")]
public static class StartMixingStationBehaviour_RpcLogic_Patch
{
    static bool Prefix(StartMixingStationBehaviour __instance)
    {
        // If disabled or no target station, let original run
        if (!ExampleMod.ExampleMod.cfgOperateEnabled.Value || __instance == null || __instance.targetStation == null)
            return true;

        // Start our own coroutine and assign to the private startRoutine field
        var routine = CustomCookRoutine(__instance);
        var coroutine = __instance.StartCoroutine(routine);
        TrySetStartRoutine(__instance, coroutine);
        return false; // skip original
    }

    private static IEnumerator CustomCookRoutine(StartMixingStationBehaviour inst)
    {
        var station = inst.targetStation;
        var npc = GetNpc(inst);

        // Face station and initial settle delay (unchanged)
        TryFacePoint(npc, station.transform.position, 0.5f);
        yield return new WaitForSeconds(0.5f);

        if (!TryCallCanCookStart(inst))
        {
            DoCookCleanup(inst, npc, callEndNetworked: true);
            yield break;
        }

        // Begin using station and play animation
        var netObj = GetNetworkObject(npc);
        station.SetNPCUser(netObj);
        SetAnimationBool(npc, "UseChemistryStation", true);

        // Resolve items and quantity
        var product = station.ProductSlot.ItemInstance as QualityItemInstance;
        var mixer = station.MixerSlot.ItemInstance;
        int mixQuantity = station.GetMixQuantity();

        // Scale per-ingredient wait by operate-time factor (clamped)
        float factor = ExampleMod.ExampleMod.cfgOperateTimeMultiplier.Value;
        if (float.IsNaN(factor) || factor <= 0f)
            factor = 1f;
        factor = Mathf.Max(0.1f, factor);

        for (int i = 0; i < mixQuantity; i++)
            yield return new WaitForSeconds(1f * factor);

        // Server-side finalize mixing and send operation
        if (InstanceFinder.IsServer)
        {
            station.ProductSlot.ChangeQuantity(-mixQuantity, false);
            station.MixerSlot.ChangeQuantity(-mixQuantity, false);
            if (product != null && mixer != null)
            {
                var op = new MixOperation(product.ID, product.Quality, mixer.ID, mixQuantity);
                station.SendMixingOperation(op, 0);
            }
        }

        DoCookCleanup(inst, npc, callEndNetworked: true);
    }

    private static bool TryCallCanCookStart(StartMixingStationBehaviour inst)
    {
        try
        {
            var m = inst.GetType().GetMethod("CanCookStart", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            if (m != null)
                return (bool)m.Invoke(inst, null);
        }
        catch { }
        return false;
    }
    private static void DoCookCleanup(StartMixingStationBehaviour inst, object npc, bool callEndNetworked)
    {
        try
        {
            if (inst.targetStation != null)
                inst.targetStation.SetNPCUser(null);
            SetAnimationBool(npc, "UseChemistryStation", false);
        }
        catch { }

        // startRoutine = null
        TrySetStartRoutine(inst, null);

        if (callEndNetworked)
            TryCallEndNetworked(inst);
    }

    // Reflection helpers
    private static object GetNpc(StartMixingStationBehaviour inst)
    {
        var t = inst.GetType();
        while (t != null)
        {
            var prop = t.GetProperty("Npc", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            if (prop != null)
                return prop.GetValue(inst);
            t = t.BaseType;
        }
        return null;
    }

    private static void TryFacePoint(object npc, Vector3 pos, float speed)
    {
        if (npc == null) return;
        var movementProp = npc.GetType().GetProperty("Movement", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        var movement = movementProp?.GetValue(npc);
        if (movement == null) return;
        var m = movement.GetType().GetMethod("FacePoint", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[] { typeof(Vector3), typeof(float) }, null);
        m?.Invoke(movement, new object[] { pos, speed });
    }

    private static void SetAnimationBool(object npc, string name, bool value)
    {
        if (npc == null) return;
        var m = npc.GetType().GetMethod("SetAnimationBool_Networked", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        if (m != null)
            m.Invoke(npc, new object[] { null, name, value });
    }

    private static FishNet.Object.NetworkObject GetNetworkObject(object npc)
    {
        if (npc == null) return null;
        var prop = npc.GetType().GetProperty("NetworkObject", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        return prop?.GetValue(npc) as FishNet.Object.NetworkObject;
    }

    private static void TrySetStartRoutine(StartMixingStationBehaviour inst, Coroutine coroutine)
    {
        var f = inst.GetType().GetField("startRoutine", BindingFlags.Instance | BindingFlags.NonPublic);
        if (f != null)
            f.SetValue(inst, coroutine);
    }

    private static void TryCallEndNetworked(StartMixingStationBehaviour inst)
    {
        var m = inst.GetType().GetMethod("End_Networked", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        m?.Invoke(inst, new object[] { null });
    }
}

// Lab Oven chemist start: replace 0.5/5/1 waits proportionally; keep initial 0.5s face unchanged
[HarmonyPatch(typeof(StartLabOvenBehaviour), "RpcLogic___StartCook_2166136261")]
public static class StartLabOvenBehaviour_RpcLogic_Patch
{
    private static MethodInfo _miRoutine;
    private static FieldInfo _fiCookRoutine;

    static bool Prefix(StartLabOvenBehaviour __instance)
    {
        if (__instance == null || __instance.targetOven == null)
            return true;
        if (!ExampleMod.ExampleMod.cfgOvenStartEnabled.Value)
            return true;

        try
        {
            _fiCookRoutine ??= AccessTools.Field(typeof(StartLabOvenBehaviour), "cookRoutine");
            var current = (Coroutine)_fiCookRoutine?.GetValue(__instance);
            if (current != null)
                return false;

            _miRoutine ??= AccessTools.Method(typeof(StartLabOvenBehaviour), "<StartCook>g__CookRoutine|11_0");
            if (_miRoutine == null)
                return true;

            var original = _miRoutine.Invoke(__instance, null) as IEnumerator;
            if (original == null)
                return true;

            float total = ExampleMod.ExampleMod.cfgOvenStartSeconds.Value;
            if (float.IsNaN(total) || total < 0f) total = 0f;

            var adjusted = AdjustLabOvenStartRoutine(original, total);
            var co = __instance.StartCoroutine(adjusted);
            _fiCookRoutine?.SetValue(__instance, co);
            return false;
        }
        catch (Exception ex)
        {
            MelonLogger.Error($"Lab Oven start-up patch failed: {ex}");
            return true;
        }
    }
    private static IEnumerator AdjustLabOvenStartRoutine(IEnumerator original, float totalSeconds)
    {
        // Map the three waits (0.5, 5, 1) to proportional pieces of totalSeconds
        const float baseTotal = 6.5f;
        float p1 = 0.5f / baseTotal;
        float p2 = 5f   / baseTotal;
        float p3 = 1f   / baseTotal;

        float s1 = totalSeconds * p1;
        float s2 = totalSeconds * p2;
        float s3 = totalSeconds * p3;

        int waitIdx = 0; // 0:0.5(face), 1:0.5, 2:5, 3:1
        while (original.MoveNext())
        {
            object yielded = original.Current;
            if (yielded is WaitForSeconds)
            {
                if (waitIdx == 1) yielded = new WaitForSeconds(Mathf.Max(0f, s1));
                else if (waitIdx == 2) yielded = new WaitForSeconds(Mathf.Max(0f, s2));
                else if (waitIdx == 3) yielded = new WaitForSeconds(Mathf.Max(0f, s3));
                waitIdx++;
            }
            yield return yielded;
        }
    }
}

// Chemist: configurable start-up time when starting Chemistry Station (replaces 8/6/6s waits)
[HarmonyPatch(typeof(StartChemistryStationBehaviour), "RpcLogic___StartCook_2166136261")]
public static class StartChemistryStationBehaviour_RpcLogic_Patch
{
    private static MethodInfo _miLocalRoutine;
    private static FieldInfo _fiCookRoutine;

    static bool Prefix(StartChemistryStationBehaviour __instance)
    {
        if (__instance == null || __instance.targetStation == null)
            return true; // let original handle
        if (!ExampleMod.ExampleMod.cfgChemStartEnabled.Value)
            return true; // disabled; use original timings

        try
        {
            _fiCookRoutine ??= AccessTools.Field(typeof(StartChemistryStationBehaviour), "cookRoutine");
            var current = (Coroutine)_fiCookRoutine?.GetValue(__instance);
            if (current != null)
                return false; // already running

            _miLocalRoutine ??= AccessTools.Method(typeof(StartChemistryStationBehaviour), "<StartCook>g__CookRoutine|15_0");
            if (_miLocalRoutine == null)
                return true; // fallback

            var original = _miLocalRoutine.Invoke(__instance, null) as IEnumerator;
            if (original == null)
                return true;

            float total = ExampleMod.ExampleMod.cfgChemStartSeconds.Value;
            if (float.IsNaN(total) || total < 0f) total = 0f;

            var adjusted = AdjustChemistryStartRoutine(original, total);
            var co = __instance.StartCoroutine(adjusted);
            _fiCookRoutine?.SetValue(__instance, co);
            return false;
        }
        catch (Exception ex)
        {
            MelonLogger.Error($"Chemist start-up patch failed: {ex}");
            return true;
        }
    }

    // Replace only the three core steps: 8s, 6s, 6s with 40/30/30% of total
    private static IEnumerator AdjustChemistryStartRoutine(IEnumerator original, float totalStartSeconds)
    {
        float a = totalStartSeconds * 0.4f;
        float b = totalStartSeconds * 0.3f;
        float c = totalStartSeconds * 0.3f;

        int waitIdx = 0; // 0:0.5, 1:1.0, 2:8.0, 3:6.0, 4:6.0
        while (original.MoveNext())
        {
            object yielded = original.Current;
            if (yielded is WaitForSeconds)
            {
                if (waitIdx == 2) yielded = new WaitForSeconds(Mathf.Max(0f, a));
                else if (waitIdx == 3) yielded = new WaitForSeconds(Mathf.Max(0f, b));
                else if (waitIdx == 4) yielded = new WaitForSeconds(Mathf.Max(0f, c));
                waitIdx++;
            }
            yield return yielded;
        }
    }
}

// Cauldron: override cook duration on fresh start
[HarmonyPatch(typeof(Cauldron), nameof(Cauldron.RpcLogic___StartCookOperation_4210838825))]
public static class Cauldron_RpcLogic_StartCookOperation_FromAIO
{
    static void Postfix(Cauldron __instance, object conn, int remainingCookTime, EQuality quality)
    {
        try
        {
            if (!ExampleMod.ExampleMod.cfgCauldronEnabled.Value)
                return;

            int baseCook = __instance.CookTime;
            bool freshStart = remainingCookTime >= baseCook - 1;
            if (!freshStart)
                return;

            int seconds = Mathf.Max(1, Mathf.RoundToInt(ExampleMod.ExampleMod.cfgCauldronSeconds.Value));
            __instance.RemainingCookTime = seconds;
        }
        catch (Exception ex)
        {
            MelonLogger.Warning($"Cauldron cook-time (AIO) patch failed: {ex.Message}");
        }
    }
}

// Cauldron chemist start: replace duration with configured seconds
[HarmonyPatch(typeof(StartCauldronBehaviour), "RpcLogic___BeginCauldron_2166136261")]
public static class StartCauldronBehaviour_RpcLogic_FromAIO
{
    private static System.Reflection.FieldInfo _fiWorkRoutine;
    private static System.Reflection.PropertyInfo _piWorkInProgress;

    static bool Prefix(StartCauldronBehaviour __instance)
    {
        if (__instance == null)
            return true;
        if (!ExampleMod.ExampleMod.cfgCauldronStartEnabled.Value)
            return true;

        try
        {
            var station = __instance.Station;
            if (station == null)
                return false;

            _piWorkInProgress ??= typeof(StartCauldronBehaviour).GetProperty("WorkInProgress", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            _piWorkInProgress?.SetValue(__instance, true);

            var npc = GetNpc(__instance);
            TryFaceDirection(npc, station.StandPoint.forward, 0.5f);

            var routine = AdjustedStartRoutine(__instance, ExampleMod.ExampleMod.cfgCauldronStartSeconds.Value);
            var co = __instance.StartCoroutine(routine);
            _fiWorkRoutine ??= typeof(StartCauldronBehaviour).GetField("workRoutine", BindingFlags.Instance | BindingFlags.NonPublic);
            _fiWorkRoutine?.SetValue(__instance, co);
            return false;
        }
        catch (Exception ex)
        {
            MelonLogger.Warning($"Cauldron start-time (AIO) patch failed: {ex.Message}");
            return true;
        }
    }

    private static IEnumerator AdjustedStartRoutine(StartCauldronBehaviour inst, float totalSeconds)
    {
        yield return new WaitForEndOfFrame();
        var npc = GetNpc(inst);
        SetAnimationBool(npc, "UseChemistryStation", true);

        if (float.IsNaN(totalSeconds) || totalSeconds < 0f) totalSeconds = 0f;
        float elapsed = 0f;
        while (elapsed < totalSeconds)
        {
            TryOverrideLook(npc, inst.Station.LinkOrigin.position, 0, false);
            yield return new WaitForEndOfFrame();
            elapsed += Time.deltaTime;
        }

        SetAnimationBool(npc, "UseChemistryStation", false);
        if (InstanceFinder.IsServer)
        {
            EQuality quality = inst.Station.RemoveIngredients();
            inst.Station.StartCookOperation(null, inst.Station.CookTime, quality);
        }

        _piWorkInProgress?.SetValue(inst, false);
        _fiWorkRoutine?.SetValue(inst, null);
    }

    private static object GetNpc(object behaviour)
    {
        var t = behaviour.GetType();
        while (t != null)
        {
            var prop = t.GetProperty("Npc", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            if (prop != null)
                return prop.GetValue(behaviour);
            t = t.BaseType;
        }
        return null;
    }

    private static void TryFaceDirection(object npc, Vector3 dir, float speed)
    {
        if (npc == null) return;
        var movementProp = npc.GetType().GetProperty("Movement", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        var movement = movementProp?.GetValue(npc);
        if (movement == null) return;
        var m = movement.GetType().GetMethod("FaceDirection", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[] { typeof(Vector3), typeof(float) }, null);
        m?.Invoke(movement, new object[] { dir, speed });
    }

    private static void SetAnimationBool(object npc, string name, bool value)
    {
        if (npc == null) return;
        var m = npc.GetType().GetMethod("SetAnimationBool_Networked", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        if (m != null)
        {
            m.Invoke(npc, new object[] { null, name, value });
            return;
        }

        var avatarProp = npc.GetType().GetProperty("Avatar", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        var avatar = avatarProp?.GetValue(npc);
        var animProp = avatar?.GetType().GetProperty("Anim", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        var animObj = animProp?.GetValue(avatar);
        var setBool = animObj?.GetType().GetMethod("SetBool", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[] { typeof(string), typeof(bool) }, null);
        setBool?.Invoke(animObj, new object[] { name, value });
    }

    private static void TryOverrideLook(object npc, Vector3 pos, int layer, bool clamp)
    {
        if (npc == null) return;
        var avatarProp = npc.GetType().GetProperty("Avatar", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        var avatar = avatarProp?.GetValue(npc);
        var lcProp = avatar?.GetType().GetProperty("LookController", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        var lc = lcProp?.GetValue(avatar);
        if (lc == null) return;
        var m = lc.GetType().GetMethod("OverrideLookTarget", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[] { typeof(Vector3), typeof(int), typeof(bool) }, null);
        m?.Invoke(lc, new object[] { pos, layer, clamp });
    }
}
