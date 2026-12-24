using System;
using System.Collections.Generic;
using System.Reflection;
using System.Xml;
using HarmonyLib;
using Verse;

namespace LWM.DeepStorage
{
    internal static class PerStorageThingFilterLoadScope
    {
        [ThreadStatic] private static int activeDepth;
        [ThreadStatic] private static HashSet<string> reportedMissingDefs;

        internal static bool IsActive => activeDepth > 0;

        internal static IDisposable Enter<T>() where T : class
        {
            if (typeof(T) != typeof(ThingFilter) || Scribe.mode != LoadSaveMode.LoadingVars)
                return EmptyScope.Instance;

            if (activeDepth == 0)
                reportedMissingDefs = new HashSet<string>(StringComparer.Ordinal);

            activeDepth++;
            return new ActiveScope();
        }

        internal static void ReportMissing(string defName)
        {
            if (!IsActive || string.IsNullOrWhiteSpace(defName))
                return;

            if (reportedMissingDefs == null)
                reportedMissingDefs = new HashSet<string>(StringComparer.Ordinal);

            if (reportedMissingDefs.Add(defName))
            {
                Log.Warning(
                    "LWM.DeepStorage: Ignoring missing ThingDef reference '" + defName +
                    "' in a saved per-storage-unit filter. This entry will be removed; " +
                    "the remaining filter entries will be preserved.");
            }
        }

        internal static void RemoveNullEntries(ThingFilter filter)
        {
            if (filter == null)
                return;

            // The current RimWorld implementation stores AllowedThingDefs as a HashSet.
            HashSet<ThingDef> allowedDefs = filter.AllowedThingDefs as HashSet<ThingDef>;
            allowedDefs?.RemoveWhere(def => def == null);
        }

        private sealed class ActiveScope : IDisposable
        {
            private bool disposed;

            public void Dispose()
            {
                if (disposed)
                    return;

                disposed = true;
                activeDepth = Math.Max(0, activeDepth - 1);
                if (activeDepth == 0)
                    reportedMissingDefs = null;
            }
        }

        private sealed class EmptyScope : IDisposable
        {
            internal static readonly EmptyScope Instance = new EmptyScope();
            public void Dispose() { }
        }
    }

    /// <summary>
    /// Skips unknown ThingDef nodes only while a per-DSU ThingFilter is loaded.
    /// Installed manually before Settings.DefsLoaded reads mod settings.
    /// </summary>
    internal static class Patch_ScribeExtractor_DefFromNode_ThingDef
    {
        internal static void Install(Harmony harmony)
        {
            MethodInfo target = AccessTools.Method(
                typeof(ScribeExtractor),
                "DefFromNode",
                new[] { typeof(XmlNode) });

            if (target != null && target.IsGenericMethodDefinition)
                target = target.MakeGenericMethod(typeof(ThingDef));

            MethodInfo prefix = AccessTools.Method(
                typeof(Patch_ScribeExtractor_DefFromNode_ThingDef),
                nameof(Prefix));

            if (harmony == null || target == null || prefix == null)
            {
                Log.Error("LWM.DeepStorage: Could not install safe ThingFilter Def reference loading.");
                return;
            }

            harmony.Patch(target, prefix: new HarmonyMethod(prefix));
        }

        private static bool Prefix(XmlNode subNode, ref ThingDef __result)
        {
            if (!PerStorageThingFilterLoadScope.IsActive || subNode == null)
                return true;

            string originalDefName = subNode.InnerText;
            if (string.IsNullOrWhiteSpace(originalDefName) || originalDefName == "null")
                return true;

            string compatibleDefName = BackCompatibility.BackCompatibleDefName(
                typeof(ThingDef), originalDefName, false, subNode);

            if (!string.IsNullOrEmpty(compatibleDefName) &&
                DefDatabase<ThingDef>.GetNamedSilentFail(compatibleDefName) != null)
                return true;

            // Preserve RimWorld's normal handling for explicitly removed defs.
            if (BackCompatibility.WasDefRemoved(originalDefName, typeof(ThingDef)))
                return true;

            PerStorageThingFilterLoadScope.ReportMissing(originalDefName);
            __result = null;
            return false;
        }
    }
}
