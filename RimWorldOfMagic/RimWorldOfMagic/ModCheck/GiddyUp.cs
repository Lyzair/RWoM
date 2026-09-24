using System;
using System.Collections.Generic;
using System.Linq;
using Verse;
using RimWorld;
using GiddyUp;

namespace TorannMagic.ModCheck
{
    public static class GiddyUp
    {
        public static void ForceDismount(Pawn pawn)
        {
            Pawn mount = MountOf(pawn);
            if (mount != null)
            {
                mount.jobs.EndCurrentJob(Verse.AI.JobCondition.InterruptForced, true);
            }
        }

        private static Pawn MountOf(Pawn rider)
        {
            if (ExtendedDataStorage.Singleton == null || !ExtendedDataStorage.isMounted.Contains(rider.thingIDNumber))
            {
                return null;
            }
            return ExtendedDataStorage.Singleton.GetExtendedPawnData(rider).Mount;
        }

        public static bool IsMount(Pawn pawn)
        {
            if (pawn.CurJobDef?.defName == "Mounted")
            {
                return true;
            }
            return false;
        }

        public static Pawn GetMount(Pawn rider)
        {
            Pawn mount = MountOf(rider);
            if (mount != null && mount.CurJobDef?.defName == "Mounted")
            {
                return mount;
            }
            return null;
        }
    }
}
