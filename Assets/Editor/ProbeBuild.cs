using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

public static class ProbeBuild
{
    public static void Export()
    {
        Directory.CreateDirectory("Builds");
        const string apk = "Builds/UnityAndroidProbe.apk";
        EditorUserBuildSettings.buildAppBundle = false;
        EditorUserBuildSettings.exportAsGoogleAndroidProject = false;
        PlayerSettings.Android.buildApkPerCpuArchitecture = false;
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARMv7 | AndroidArchitecture.ARM64;
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        var report = BuildPipeline.BuildPlayer(new[] { "Assets/Probe.unity" }, apk,
            BuildTarget.Android, BuildOptions.None);
        if (report.summary.result != BuildResult.Succeeded || !File.Exists(apk))
            throw new BuildFailedException("Android probe export failed");
        long bytes = new FileInfo(apk).Length;
        if (bytes <= 0 || bytes > 300000000)
            throw new BuildFailedException("Invalid APK size in bytes: " + bytes);
        UnityEngine.Debug.Log("Probe APK bytes: " + bytes);
    }
}
