using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace GunRange.EditorTools
{
    /// <summary>
    /// One-click project setup and Quest 3 APK build.
    /// Menu: GunRange > Setup Project, GunRange > Build Quest 3 APK.
    /// Batch mode: -executeMethod GunRange.EditorTools.GunRangeBuild.BuildFromCommandLine
    /// </summary>
    public static class GunRangeBuild
    {
        public const string ScenePath = "Assets/Scenes/GunRange.unity";
        public const string ApkPath = "Builds/GunRangeVR_Quest3.apk";
        public const string PackageId = "com.hudson.gunrangevr";

        static readonly string[] QuestFeatureIds =
        {
            "com.unity.openxr.feature.metaquest",
            "com.unity.openxr.feature.input.oculustouch",
            "com.unity.openxr.feature.input.metaquestplus",
            "com.unity.openxr.feature.input.handtrackingsubsystem",
            "com.unity.openxr.feature.input.metahandtrackingaim"
        };

        // ------------------------------------------------------------------ menu entries

        [MenuItem("GunRange/Setup Project (scene + Android + OpenXR)")]
        public static void SetupMenu()
        {
            string log;
            bool ok = SetupProject(out log);
            Debug.Log("[GunRange] Setup:\n" + log);
            EditorUtility.DisplayDialog("Gun Range VR - Setup", ok
                ? "Project setup finished.\n\nNext: GunRange > Build Quest 3 APK.\n\nDetails are in the Console."
                : "Setup finished with problems. Read the Console for the exact reason.", "OK");
        }

        [MenuItem("GunRange/Build Quest 3 APK (setup + build)")]
        public static void BuildMenu()
        {
            string log;
            bool ok = BuildAll(out log);
            Debug.Log("[GunRange] Build:\n" + log);
            EditorUtility.DisplayDialog("Gun Range VR - Build", ok
                ? "APK built:\n" + Path.GetFullPath(ApkPath) + "\n\nInstall it with SideQuest or adb install."
                : "The build did not succeed. Read the Console for the exact reason.", "OK");
        }

        /// <summary>Batch mode entry point. Exits with code 0 on success.</summary>
        public static void BuildFromCommandLine()
        {
            string log;
            bool ok = BuildAll(out log);
            Debug.Log("[GunRange] Batch build " + (ok ? "SUCCEEDED" : "FAILED") + ":\n" + log);
            EditorApplication.Exit(ok ? 0 : 1);
        }

        // ------------------------------------------------------------------ setup + build

        public static bool BuildAll(out string log)
        {
            string setupLog;
            bool ok = SetupProject(out setupLog);
            log = "SETUP:\n" + setupLog + "\nBUILD:\n";
            if (!ok)
            {
                log += "Stopped before the build because setup failed.";
                return false;
            }
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
            {
                log += "Active build target is not Android. Add Android Build Support (SDK/NDK/OpenJDK) in Unity Hub, reopen the project, then run this again.";
                return false;
            }
            Directory.CreateDirectory("Builds");
            BuildPlayerOptions opts = new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = ApkPath,
                target = BuildTarget.Android,
                options = BuildOptions.None
            };
            BuildReport report = BuildPipeline.BuildPlayer(opts);
            if (report == null)
            {
                log += "BuildPipeline returned no report.";
                return false;
            }
            log += "Result: " + report.summary.result + ", errors: " + report.summary.totalErrors + ", warnings: " + report.summary.totalWarnings
                   + ", size: " + (report.summary.totalSize / (1024f * 1024f)).ToString("0.0") + " MB\n";
            if (report.summary.result == BuildResult.Succeeded && File.Exists(ApkPath))
            {
                log += "APK: " + Path.GetFullPath(ApkPath);
                return true;
            }
            log += "No APK was produced. See the Console errors above.";
            return false;
        }

        public static bool SetupProject(out string log)
        {
            log = "";
            bool ok = true;

            try
            {
                string inLog;
                EnsureInputSystem();
                SetupPlayerSettings();
                SetupQuality();
                SetupScene();
                EnsureAndroidTarget(out inLog);
                log += inLog + "\n";
                string xrLog;
                bool xrOk = EnsureOpenXR(out xrLog);
                log += xrLog + "\n";
                if (!xrOk)
                {
                    ok = false;
                    log += "OpenXR could not be fully configured by the script. Do it by hand: Edit > Project Settings > XR Plug-in Management > enable 'OpenXR' on the Android tab (allow Unity to restart), then on the OpenXR tab enable: Meta Quest Support, Oculus Touch Controller Profile, Meta Quest Touch Plus Controller Profile, Hand Tracking Subsystem, Meta Hand Tracking Aim.\n";
                }
                AssetDatabase.SaveAssets();
            }
            catch (Exception e)
            {
                ok = false;
                log += "Setup exception: " + e;
            }
            return ok;
        }

        // ------------------------------------------------------------------ player settings

        static void EnsureInputSystem()
        {
            try
            {
                UnityEngine.Object[] objs = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset");
                if (objs == null || objs.Length == 0) return;
                SerializedObject so = new SerializedObject(objs[0]);
                SerializedProperty p = so.FindProperty("activeInputHandler");
                if (p != null && p.intValue != 1)
                {
                    p.intValue = 1; // Input System Package (New)
                    so.ApplyModifiedPropertiesWithoutUndo();
                    Debug.Log("[GunRange] Active Input Handling set to 'Input System Package (New)'. Restart the Unity Editor before pressing Play in the Editor (builds are not affected).");
                }
            }
            catch (Exception e)
            {
                Debug.LogWarning("[GunRange] Could not set the input handler: " + e.Message);
            }
        }

        static void SetupPlayerSettings()
        {
            PlayerSettings.companyName = "Hudson Dukette";
            PlayerSettings.productName = "Gun Range VR";
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, PackageId);
            PlayerSettings.bundleVersion = "1.0.0";
            PlayerSettings.Android.bundleVersionCode = 1;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel29;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { GraphicsDeviceType.Vulkan });
            PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.Android, ManagedStrippingLevel.Low);
            PlayerSettings.colorSpace = ColorSpace.Linear;
            PlayerSettings.gpuSkinning = true;
            PlayerSettings.MTRendering = true;
            PlayerSettings.Android.forceInternetPermission = false;
            PlayerSettings.Android.forceSDCardPermission = false;
            PlayerSettings.Android.minifyRelease = false;
            PlayerSettings.Android.minifyDebug = false;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.gcIncremental = true;
            AssetDatabase.SaveAssets();
        }

        static void SetupQuality()
        {
            int current = QualitySettings.GetQualityLevel();
            string[] names = QualitySettings.names;
            for (int i = 0; i < names.Length; i++)
            {
                QualitySettings.SetQualityLevel(i, false);
                QualitySettings.realtimeReflectionProbes = true;
                QualitySettings.pixelLightCount = Mathf.Max(QualitySettings.pixelLightCount, 6);
                QualitySettings.vSyncCount = 0;
                QualitySettings.antiAliasing = 2;
            }
            QualitySettings.SetQualityLevel(Mathf.Clamp(current, 0, names.Length - 1), false);
        }

        static void SetupScene()
        {
            if (!File.Exists(ScenePath))
            {
                Directory.CreateDirectory("Assets/Scenes");
                Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                GameObject go = new GameObject("GameBootstrap");
                go.AddComponent<GameBootstrap>();
                EditorSceneManager.SaveScene(scene, ScenePath);
                AssetDatabase.Refresh();
            }
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        }

        static void EnsureAndroidTarget(out string log)
        {
            if (EditorUserBuildSettings.activeBuildTarget == BuildTarget.Android)
            {
                log = "Build target is already Android.";
                return;
            }
            bool switched = EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
            log = switched
                ? "Switched build target to Android (ARM64, IL2CPP, Vulkan)."
                : "Could not switch to Android. Install 'Android Build Support' with its SDK, NDK and OpenJDK sub-modules in Unity Hub.";
        }

        // ------------------------------------------------------------------ OpenXR (reflection so the script compiles even before packages resolve)

        static Type FindType(string fullName)
        {
            Assembly[] asms = AppDomain.CurrentDomain.GetAssemblies();
            for (int i = 0; i < asms.Length; i++)
            {
                Type t = asms[i].GetType(fullName, false);
                if (t != null) return t;
            }
            return null;
        }

        static bool EnsureOpenXR(out string log)
        {
            log = "";
            try
            {
                Type perTargetType = FindType("UnityEditor.XR.Management.XRGeneralSettingsPerBuildTarget");
                Type storeType = FindType("UnityEditor.XR.Management.Metadata.XRPackageMetadataStore");
                if (perTargetType == null || storeType == null)
                {
                    log = "XR Plug-in Management editor assemblies are not loaded yet. Let Unity finish importing packages, then run Setup again.";
                    return false;
                }
                MethodInfo getOrCreate = perTargetType.GetMethod("GetOrCreate", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public);
                object perTarget = getOrCreate.Invoke(null, null);
                MethodInfo forTarget = perTargetType.GetMethod("XRGeneralSettingsForBuildTarget", BindingFlags.Static | BindingFlags.Public);
                object general = forTarget.Invoke(null, new object[] { BuildTargetGroup.Android });
                if (general == null)
                {
                    MethodInfo createDefault = perTargetType.GetMethod("CreateDefaultManagerSettingsForBuildTarget", BindingFlags.Instance | BindingFlags.Public);
                    createDefault.Invoke(perTarget, new object[] { BuildTargetGroup.Android });
                    general = forTarget.Invoke(null, new object[] { BuildTargetGroup.Android });
                }
                if (general == null)
                {
                    log = "Could not create Android XR settings.";
                    return false;
                }
                object manager = general.GetType().GetProperty("Manager").GetValue(general);
                if (manager == null)
                {
                    log = "No XRManagerSettings for Android.";
                    return false;
                }
                MethodInfo assign = storeType.GetMethod("AssignLoader", BindingFlags.Static | BindingFlags.Public);
                bool assigned = (bool)assign.Invoke(null, new object[] { manager, "UnityEngine.XR.OpenXR.OpenXRLoader", BuildTargetGroup.Android });
                log += "OpenXR loader assigned for Android: " + assigned + ". ";
                AssetDatabase.SaveAssets();

                // Enable the Quest feature set by feature id.
                Type fh = FindType("UnityEditor.XR.OpenXR.Features.FeatureHelpers");
                if (fh != null)
                {
                    MethodInfo refresh = fh.GetMethod("RefreshFeatures", BindingFlags.Static | BindingFlags.Public);
                    if (refresh != null) refresh.Invoke(null, new object[] { BuildTargetGroup.Android });
                    MethodInfo getAll = fh.GetMethod("GetAllFeatureInfo", BindingFlags.Static | BindingFlags.Public);
                    if (getAll != null)
                    {
                        object info = getAll.Invoke(null, new object[] { BuildTargetGroup.Android });
                        FieldInfo featuresField = info.GetType().GetField("Features");
                        IEnumerable list = featuresField != null ? featuresField.GetValue(info) as IEnumerable : null;
                        int enabledCount = 0;
                        string enabledIds = "";
                        if (list != null)
                        {
                            foreach (object fi in list)
                            {
                                if (fi == null) continue;
                                Type ft = fi.GetType();
                                FieldInfo attrField = ft.GetField("Attribute");
                                FieldInfo featField = ft.GetField("Feature");
                                if (attrField == null || featField == null) continue;
                                object attr = attrField.GetValue(fi);
                                object feature = featField.GetValue(fi);
                                if (attr == null || feature == null) continue;
                                FieldInfo idField = attr.GetType().GetField("FeatureId");
                                string id = idField != null ? idField.GetValue(attr) as string : null;
                                if (string.IsNullOrEmpty(id)) continue;
                                bool want = false;
                                for (int k = 0; k < QuestFeatureIds.Length; k++) if (QuestFeatureIds[k] == id) { want = true; break; }
                                if (!want) continue;
                                PropertyInfo en = feature.GetType().GetProperty("enabled");
                                if (en == null || !en.CanWrite) continue;
                                en.SetValue(feature, true, null);
                                enabledCount++;
                                enabledIds += id + " ";
                                UnityEngine.Object fo = feature as UnityEngine.Object;
                                if (fo != null) EditorUtility.SetDirty(fo);
                            }
                        }
                        log += "OpenXR features enabled (" + enabledCount + "): " + enabledIds + ". ";
                        if (enabledCount < 3) log += "(Expected at least Meta Quest Support, Oculus Touch and Hand Tracking. Enable the missing ones by hand in Project Settings > XR Plug-in Management > OpenXR.) ";
                    }
                }
                else
                {
                    log += "FeatureHelpers type not found; enable Quest features by hand in Project Settings > XR Plug-in Management > OpenXR. ";
                }

                // Multi-view (single pass instanced) is the fast render mode on Quest.
                Type settingsType = FindType("UnityEngine.XR.OpenXR.OpenXRSettings");
                if (settingsType != null)
                {
                    MethodInfo getSettings = settingsType.GetMethod("GetSettingsForBuildTargetGroup", BindingFlags.Static | BindingFlags.Public);
                    object settings = getSettings != null ? getSettings.Invoke(null, new object[] { BuildTargetGroup.Android }) : null;
                    if (settings != null)
                    {
                        PropertyInfo rm = settingsType.GetProperty("renderMode");
                        if (rm != null && rm.CanWrite && rm.PropertyType.IsEnum)
                        {
                            try { rm.SetValue(settings, Enum.Parse(rm.PropertyType, "SinglePassInstanced"), null); }
                            catch (Exception) { }
                        }
                        UnityEngine.Object so = settings as UnityEngine.Object;
                        if (so != null) EditorUtility.SetDirty(so);
                    }
                }
                AssetDatabase.SaveAssets();
                return assigned;
            }
            catch (Exception e)
            {
                log += "OpenXR setup exception: " + e.Message;
                return false;
            }
        }
    }
}
