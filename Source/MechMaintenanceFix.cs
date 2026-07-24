using System;
using System.Collections.Generic;
using HarmonyLib;
using QEthics;
using RimWorld;
using Verse;

namespace SurrogateMaintenance
{
    [StaticConstructorOnStartup]
    public static class HarmonyInitSM
    {
        static HarmonyInitSM()
        {
            new Harmony("heinrikdev.surrogatemaintenance").PatchAll();
            Log.Message("[SurrogateMaintenance] v4 carregado (mechEnabledWorkTypes + workSettings refresh + mech-safe finalizer).");
        }
    }

    // Os mechs que ja existiam no save cachearam o workSettings ANTES do QE_MaintainVat
    // ser adicionado ao mechEnabledWorkTypes deles. Este componente liga o work type
    // no workSettings de cada mech que o suporta - roda a cada load, entao e robusto.
    public class GameComponent_EnableMechMaintenance : GameComponent
    {
        private static WorkTypeDef maintDef;

        public GameComponent_EnableMechMaintenance(Game game) { }

        public override void GameComponentTick()
        {
            if (Find.TickManager.TicksGame % 1000 != 250)
            {
                return;
            }
            if (maintDef == null)
            {
                maintDef = DefDatabase<WorkTypeDef>.GetNamedSilentFail("QE_MaintainVat");
                if (maintDef == null) return;
            }

            List<Map> maps = Find.Maps;
            for (int m = 0; m < maps.Count; m++)
            {
                IReadOnlyList<Pawn> pawns = maps[m].mapPawns.AllPawnsSpawned;
                for (int i = 0; i < pawns.Count; i++)
                {
                    Pawn p = pawns[i];
                    if (p == null || p.RaceProps == null || !p.RaceProps.IsMechanoid) continue;
                    if (p.Faction == null || !p.Faction.IsPlayer) continue;
                    if (p.workSettings == null) continue;
                    List<WorkTypeDef> enabled = p.RaceProps.mechEnabledWorkTypes;
                    if (enabled == null || !enabled.Contains(maintDef)) continue;

                    if (!p.WorkTypeIsDisabled(maintDef) && p.workSettings.GetPriority(maintDef) == 0)
                    {
                        try
                        {
                            p.workSettings.SetPriority(maintDef, 3);
                            if (Prefs.DevMode) Log.Message("[SM] habilitou QE_MaintainVat em " + p.LabelShort + " (" + (p.kindDef != null ? p.kindDef.defName : "?") + ")");
                        }
                        catch (Exception e) { Log.Warning("[SM] falha ao habilitar em " + p.LabelShort + ": " + e.Message); }
                    }
                }
            }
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
