using System;
using Hanafuda.View;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Hanafuda.EditorTools
{
    /// <summary>シーンとプロジェクト設定の作成、Windows 用のビルド。</summary>
    public static class ProjectBuilder
    {
        private const string ScenePath = "Assets/Scenes/Main.unity";
        private const string ExePath = "Builds/Windows/HanafudaMemory.exe";

        [MenuItem("花札/シーンと設定を作る")]
        public static void Setup()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var camera = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener)) { tag = "MainCamera" };
            var settings = camera.GetComponent<Camera>();
            settings.clearFlags = CameraClearFlags.SolidColor;
            settings.backgroundColor = new Color32(0x14, 0x0d, 0x08, 0xff);
            settings.cullingMask = 0;
            new GameObject("GameApp", typeof(GameApp));
            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };

            PlayerSettings.companyName = "KDT-Hora";
            PlayerSettings.productName = "花札神経衰弱";
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.defaultScreenWidth = 1600;
            PlayerSettings.defaultScreenHeight = 900;
            PlayerSettings.resizableWindow = true;
            QualitySettings.vSyncCount = 1;
            AssetDatabase.SaveAssets();
        }

        [MenuItem("花札/Windows 用にビルドする")]
        public static void Build()
        {
            var report = BuildPipeline.BuildPlayer(
                new[] { ScenePath }, ExePath, BuildTarget.StandaloneWindows64, BuildOptions.None);
            if (report.summary.result != BuildResult.Succeeded)
                throw new InvalidOperationException("ビルドに失敗しました: " + report.summary.result);
            Debug.Log($"ビルド完了: {ExePath}（{report.summary.totalSize / 1024 / 1024}MB）");
        }
    }
}
