using System;
using HarmonyLib;
using QEthics;
using Verse;

namespace SurrogateMaintenance
{
    [StaticConstructorOnStartup]
    public static class HarmonyInitSM
    {
        static HarmonyInitSM()
        {
            new Harmony("heinrikdev.surrogatemaintenance").PatchAll();
            Log.Message("[SurrogateMaintenance] v3 carregado (mechEnabledWorkTypes + mech-safe finalizer).");
        }
    }

    // A execucao da manutencao do QEE (JobDriver_MaintainGrower, lambda b__5_2) aplica a
    // manutencao e DEPOIS faz pawn.skills.Learn(...). Em mecanoides pawn.skills e null,
    // entao isso lanca NullReferenceException a cada tick.
    //
    // A manutencao ja foi aplicada ANTES do Learn, entao engolimos a excecao quando o
    // pawn nao tem skills (mech). O mech mantem a cuba normal, so nao ganha xp de skill.
    [HarmonyPatch(typeof(JobDriver_MaintainGrower), "<MakeNewToils>b__5_2")]
    public static class Patch_MaintainToil_MechSafe
    {
        private static Exception Finalizer(Exception __exception, JobDriver_MaintainGrower __instance)
        {
            if (__exception != null && __instance != null && __instance.pawn != null && __instance.pawn.skills == null)
            {
                return null; // mech sem skill tracker: suprime a NRE do Learn
            }
            return __exception;
        }
    }
}
