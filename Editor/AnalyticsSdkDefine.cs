using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;

[InitializeOnLoad]
public static class AnalyticsSdkDefine
{
    static AnalyticsSdkDefine()
    {
        Apply(NamedBuildTarget.Android);
        Apply(NamedBuildTarget.iOS);
    }

    public static string[] GetDefines(string[] defines, Func<string, bool> exists)
    {
        string[] updated = defines;
        updated = Update(updated, "ONEUP_FIREBASE", exists(AnalyticsManifestEditor.FirebaseFolder) && exists(AnalyticsManifestEditor.FirebaseAnalyticsFile));
        updated = Update(updated, "ONEUP_GAMEANALYTICS", exists(AnalyticsManifestEditor.GameAnalyticsFolder));
        updated = Update(updated, "ONEUP_APPMETRICA", exists(AnalyticsManifestEditor.AppMetricaFolder));
        return updated;
    }

    private static void Apply(NamedBuildTarget target)
    {
        string[] defines = PlayerSettings.GetScriptingDefineSymbols(target)
            .Split(';')
            .Where(x => !string.IsNullOrEmpty(x))
            .ToArray();

        string[] updated = GetDefines(defines, x => Directory.Exists(x) || File.Exists(x));

        if (!updated.SequenceEqual(defines))
            PlayerSettings.SetScriptingDefineSymbols(target, string.Join(";", updated));
    }

    private static string[] Update(string[] defines, string define, bool installed)
    {
        if (installed == defines.Contains(define))
            return defines;

        return installed ? defines.Append(define).ToArray() : defines.Where(x => x != define).ToArray();
    }
}
