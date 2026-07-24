using System;
using HarmonyLib;
using QEthics;
using RimWorld;
using Verse;
using Verse.AI;

namespace SurrogateMaintenance
{
    // DIAGNOSTICO (dev mode): quando um MECH e rejeitado de uma cuba por um bloqueio
    // real (nao consegue reservar/alcancar, ou proibido), loga o motivo. Assim vemos
    // exatamente por que o mech "vai em umas cubas e em outras nao".
    internal static class MaintDiag
    {
        public static void Log(bool result, Pawn pawn, Thing t, string tag)
        {
            if (!Prefs.DevMode || pawn == null || t == null) return;
            if (pawn.RaceProps == null || !pawn.RaceProps.IsMechanoid) return;

            bool canReserve = pawn.CanReserve(t);
            bool forbidden = t.IsForbidden(pawn);
            bool canReach = pawn.CanReach(t, PathEndMode.InteractionCell, Danger.Deadly);
            Pawn who = t.Map != null ? t.Map.reservationManager.FirstRespectedReserver(t, pawn) : null;

            // loga TODA avaliacao de mech (com o tipo), pra sabermos se ele avalia e o resultado
            Verse.Log.Message("[SM diag] " + (pawn.kindDef != null ? pawn.kindDef.defName : "?") + " " + pawn.LabelShort
                + " cuba " + t.ThingID + " (" + tag + "): HasJob=" + result
                + " reserve=" + canReserve + " forbid=" + forbidden + " reach=" + canReach
                + (who != null ? " resv-por:" + who.LabelShort : ""));
        }
    }

    [HarmonyPatch(typeof(WorkGiver_MaintainGrower), "HasJobOnThing")]
    public static class Diag_PawnVat
    {
        private static void Postfix(bool __result, Pawn pawn, Thing t) => MaintDiag.Log(__result, pawn, t, "cuba de clones");
    }

    [HarmonyPatch(typeof(WorkGiver_GrowerMaintenance), "HasJobOnThing")]
    public static class Diag_OrganVat
    {
        private static void Postfix(bool __result, Pawn pawn, Thing t) => MaintDiag.Log(__result, pawn, t, "cuba de orgaos");
    }

    [StaticConstructorOnStartup]
    public static class HarmonyInitSM
    {
        static HarmonyInitSM()
        {
            new Harmony("heinrikdev.surrogatemaintenance").PatchAll();
            Log.Message("[SurrogateMaintenance] patch mech-safe da manutencao QEE aplicado.");
        }
    }

    // O toil de manutencao do QEE (JobDriver_MaintainGrower, lambda b__5_2) aplica a
    // manutencao e DEPOIS faz pawn.skills.Learn(...). Em mecanoides pawn.skills e null,
    // entao isso lanca NullReferenceException a cada tick (surrogate, paramedic, etc.).
    //
    // A manutencao ja foi aplicada ANTES do Learn, entao basta engolir a excecao quando
    // o pawn nao tem skills (mech). Assim o mech mantem a cuba normalmente, so nao ganha
    // xp de skill (que mech nem tem).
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
