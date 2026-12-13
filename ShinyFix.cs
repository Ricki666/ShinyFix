// ============================================================
//  ShinyFix  ·  Crab Game (BepInEx 6 IL2CPP)
//  Shows Shiny % correctly (60% instead of 500%) when Windows
//  uses a comma as the decimal separator (e.g. Spanish region).
//  Visual fix only: does not touch your items or the server.
// ============================================================

using System;
using BepInEx;
using BepInEx.IL2CPP;
using CI = Il2CppSystem.Globalization.CultureInfo;
using NFI = Il2CppSystem.Globalization.NumberFormatInfo;

namespace ShinyFix
{
    [BepInPlugin(Guid, Name, Version)]
    public class ShinyFixPlugin : BasePlugin
    {
        public const string Guid = "ricki.shinyfix";
        public const string Name = "ShinyFix";
        public const string Version = "1.0.0";

        public override void Load()
        {
            Log.LogInfo("[*] ShinyFix " + Version + " - making your shinies shine right [*]");

            // 1) Game side (IL2CPP): force '.' as decimal separator on the current culture
            Safe("current culture", () => PatchCulture(CI.CurrentCulture));
            Safe("user default culture", () => PatchCulture(CI.UserDefaultCulture));
            Safe("current number format", () => PatchNumberFormat(NFI.CurrentInfo));

            // 2) Game side: use the invariant culture as the default for every thread
            Safe("default culture", () =>
            {
                CI.s_DefaultThreadCurrentCulture = CI.InvariantCulture;
                CI.default_current_culture = CI.InvariantCulture;
            });
            Safe("thread culture", () => Il2CppSystem.Threading.Thread.m_CurrentCulture = CI.InvariantCulture);

            // 3) Mod side (Mono): same thing, so other mods read numbers correctly too
            Safe("mono culture", () =>
            {
                var invariant = System.Globalization.CultureInfo.InvariantCulture;
                System.Globalization.CultureInfo.DefaultThreadCurrentCulture = invariant;
                System.Threading.Thread.CurrentThread.CurrentCulture = invariant;
            });

            // Quick self-check in BepInEx/LogOutput.log
            Safe("self-check", () =>
            {
                string sep = NFI.CurrentInfo.NumberDecimalSeparator;
                string test = Il2CppSystem.Single.Parse("0.6").ToString();
                if (sep == ".") Log.LogInfo("OK: decimal separator is '.' - 0.6 reads as " + test + ". Shinies fixed!");
                else Log.LogWarning("WARNING: decimal separator is still '" + sep + "' - shinies may look wrong.");
            });
        }

        private static void PatchCulture(CI culture)
        {
            if (culture != null) PatchNumberFormat(culture.NumberFormat);
        }

        private static void PatchNumberFormat(NFI nf)
        {
            if (nf == null) return;
            nf.isReadOnly = false;
            nf.numberDecimalSeparator = ".";
            nf.numberGroupSeparator = ",";
            nf.currencyDecimalSeparator = ".";
            nf.currencyGroupSeparator = ",";
            nf.percentDecimalSeparator = ".";
            nf.percentGroupSeparator = ",";
        }

        private void Safe(string step, Action action)
        {
            try { action(); }
            catch (Exception e) { Log.LogWarning("ShinyFix: couldn't patch " + step + " (" + e.Message + ")"); }
        }
    }
}
