using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

// 2026: command-line build of the twin for the agent study.
public static class AgentBuild
{
    public static void BuildWindows() => Build("Build/ur_Grenoble.exe");

    // E3 (docs/decisions.md): separate build, so that the campaign build (Build/) is not modified; the closer
    // standpoints are selected at run time with -viewpointscale or AGENT_VIEWPOINT_SCALE (default 1).
    public static void BuildWindowsE3() => Build("Build_E3/ur_Grenoble.exe");

    static void Build(string path)
    {
        var options = new BuildPlayerOptions
        {
            scenes = new[] { "Assets/Scene/main.unity" },
            locationPathName = path,
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None
        };
        BuildReport report = BuildPipeline.BuildPlayer(options);
        Debug.Log("AgentBuild: " + report.summary.result + " in " + report.summary.totalTime + ", " + report.summary.totalErrors + " error(s)");
        EditorApplication.Exit(report.summary.result == BuildResult.Succeeded ? 0 : 1);
    }
}
