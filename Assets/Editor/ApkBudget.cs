using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

public sealed class ApkBudget : IPostprocessBuildWithReport
{
    public int callbackOrder => int.MaxValue;

    public void OnPostprocessBuild(BuildReport report)
    {
        if (report.summary.platform != BuildTarget.Android) return;
        string path = report.summary.outputPath;
        if (!path.EndsWith(".apk", StringComparison.OrdinalIgnoreCase) || !File.Exists(path))
            throw new BuildFailedException("Expected an Android APK at " + path);
        long bytes = new FileInfo(path).Length;
        UnityEngine.Debug.Log("APK bytes = " + bytes);
        if (bytes <= 0 || bytes > 300000000L)
            throw new BuildFailedException("APK size outside 1 to 300,000,000 bytes.");
    }
}
