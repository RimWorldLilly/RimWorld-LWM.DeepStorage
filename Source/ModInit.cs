using System;
using System.Reflection;
using Verse;
using RimWorld;
using HarmonyLib;

namespace LWM.DeepStorage {
    [StaticConstructorOnStartup]
    public static class ModInit {
        static ModInit() {
            Log.Message("LWM Deep Storage: initializing RimWorld 1.7 build.");

            // This must run before DefsLoaded reads LWM.DeepStorage settings.
            var harmony = new Harmony("net.littlewhitemouse.LWM.DeepStorage");
            Patch_ScribeExtractor_DefFromNode_ThingDef.Install(harmony);

            // All defs should be loaded by StaticConstructorOnStartup.
            RemoveAnyMultipleCompProps();
            LWM.DeepStorage.Settings.DefsLoaded();

            if (ModLister.GetActiveModWithIdentifier("rwmt.Multiplayer") != null)
                Settings.multiplayerIsActive = true;

            // Apply the general patch set after settings initialization.
            harmony.PatchAll(Assembly.GetExecutingAssembly());
        }

        public static void RemoveAnyMultipleCompProps()
        {
            foreach (var d in DefDatabase<ThingDef>.AllDefs) {
                if (d.thingClass != null && typeof(Building_Storage).IsAssignableFrom(d.thingClass)) {
                    var cmps = d.comps;
                    for (int i = cmps.Count - 1; i >= 0; i--) {
                        if (cmps[i] is LWM.DeepStorage.Properties && i > 0) {
                            for (i--; i >= 0; i--) {
                                if (cmps[i] is LWM.DeepStorage.Properties)
                                    cmps.RemoveAt(i);
                            }
                            break;
                        }
                    }
                }
            }
        }
    }
}
