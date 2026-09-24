using System;
using System.Collections.Generic;
using System.Linq;
using Verse;
using RimWorld;

namespace TorannMagic.ModCheck
{
    public class Validate
    {
        private static bool AnyActive(params string[] packageIds)
        {
            return packageIds.Any(id => ModsConfig.IsActive(id) || ModsConfig.IsActive(id + ModMetaData.SteamModPostfix));
        }

        private static bool AnyNamed(string name)
        {
            return LoadedModManager.RunningMods.Any(p => p.Name == name);
        }

        public static class PrisonLabor
        {
            private static readonly bool initialized = AnyActive("avius.prisonlabor");

            public static bool IsInitialized()
            {
                return initialized;
            }
        }

        public static class PrisonLaborOutdated
        {
            private static readonly bool initialized = AnyNamed("Prison Labor 0.9 (Outdated)");

            public static bool IsInitialized()
            {
                return initialized;
            }
        }

        public static class RimOfMadness_Vampires
        {
            private static readonly bool initialized = AnyActive("rimofmadness.vampires", "zal.romvampires") || AnyNamed("Rim of Madness - Vampires");

            public static bool IsInitialized()
            {
                return initialized;
            }
        }

        public static class ChildrenSchoolLearning
        {
            private static readonly bool initialized = AnyNamed("Children, school and learning");

            public static bool IsInitialized()
            {
                return initialized;
            }
        }

        public static class AlienHumanoidRaces
        {
            private static readonly bool initialized = AnyActive("erdelf.humanoidalienraces");

            public static bool IsInitialized()
            {
                return initialized;
            }
        }

        public static class GiddyUp
        {
            private static readonly bool core = AnyActive("owlchemist.giddyup", "memegoddess.giddyup");
            private static readonly bool battleMounts = AnyActive("roolo.giddyupbattlemounts");

            public static bool Core_IsInitialized()
            {
                return core;
            }

            public static bool BM_IsInitialized()
            {
                return battleMounts;
            }
        }

        public static class SRTS_Expanded
        {
            private static readonly bool initialized = AnyActive("smashphil.srtsexpanded", "smashphil.neceros.srtsexpanded");

            public static bool IsInitialized()
            {
                return initialized;
            }
        }

        public static class DualWield
        {
            private static readonly bool initialized = AnyActive("roolo.dualwield", "memegoddess.dualwield");

            public static bool IsInitialized()
            {
                return initialized;
            }
        }

        public static class SimpleSidearms
        {
            private static readonly bool initialized = AnyActive("petetimessix.simplesidearms");

            public static bool IsInitialized()
            {
                return initialized;
            }
        }

        public static class SOS2
        {
            private static readonly bool initialized = AnyActive("kentington.saveourship2");

            public static bool IsInitialized()
            {
                return initialized;
            }
        }

        public static class NoJobAuthors
        {
            private static readonly bool initialized = AnyActive("doug.nojobauthors");

            public static bool IsInitialized()
            {
                return initialized;
            }
        }
    }
}
