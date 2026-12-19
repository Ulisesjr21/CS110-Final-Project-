using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

// Called by build-macos.sh only after the automated tests pass.
public static class HorizonMacBuild
{
    public static void Build()
    {
        string[] args = Environment.GetCommandLineArgs();
        string output = ReadArg(args, "-horizonOutput");
        string version = ReadArg(args, "-horizonVersion");
        string[] scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
        if (scenes.Length == 0)
        {
            // GameBootstrap builds the arena at runtime. Create an empty entry scene
            // only if there isn't already an enabled scene in the project.
            const string path = "Assets/HorizonGeneratedEntry.unity";
            if (!File.Exists(path))
            {
                var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
                if (!EditorSceneManager.SaveScene(scene, path))
                    throw new Exception("Could not create Horizon entry scene.");
                EditorSceneManager.CloseScene(scene, true);
                AssetDatabase.SaveAssets();
            }
            scenes = new[] { path };
        }

        Directory.CreateDirectory(Path.GetDirectoryName(output));
        string originalVersion = PlayerSettings.bundleVersion;
        try
        {
            PlayerSettings.bundleVersion = version;
            var options = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = output,
                target = BuildTarget.StandaloneOSX,
                options = BuildOptions.None
            };
            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
                throw new Exception("Project Horizon build failed: " + report.summary.result);
            Debug.Log("HORIZON BUILD PASSED: " + output);
        }
        finally
        {
            PlayerSettings.bundleVersion = originalVersion;
        }
    }

    static string ReadArg(string[] args, string name)
    {
        int position = Array.IndexOf(args, name);
        if (position < 0 || position + 1 >= args.Length)
            throw new ArgumentException("Missing argument: " + name);
        return args[position + 1];
    }
}
