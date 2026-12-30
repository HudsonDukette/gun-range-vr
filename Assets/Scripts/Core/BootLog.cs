using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR;
using UnityEngine.XR.Management;

namespace GunRange
{
    /// <summary>
    /// Writes a plain-text boot/crash log from the earliest possible moment so a crash loop on the
    /// headset leaves a record on disk. No adb needed:
    ///   Quest 3 > Internal shared storage > Android > data > com.hudson.gunrangevr > files > gunrange-log.txt
    ///   Quest 3 > Internal shared storage > Download > gunrange-log.txt
    /// The log is appended across launches and capped in size.
    /// </summary>
    public static class BootLog
    {
        public const string LogName = "gunrange-log.txt";
        const int MaxFileBytes = 2 * 1024 * 1024;      // trim each file when it grows past 2 MB
        const int MaxBytesPerLaunch = 1024 * 1024;     // never write more than 1 MB in one run

        static readonly object gate = new object();
        static bool inited;
        static FileStream fileStream;
        static StreamWriter fileWriter;
        static string filePath = "";
        static AndroidJavaObject downloadStream;
        static int bytesThisLaunch;
        static bool sizeStop;
        static float nextHeartbeat;
        static int framesSeen;
        static string currentScene = "(none)";
        static float launchTime;

        public static string LogFilePath { get { return filePath; } }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void OnSubsystemRegistration()
        {
            WriteLine("[BootLog] SubsystemRegistration (runtime start)");
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
        static void OnAfterAssemblies()
        {
            WriteLine("[BootLog] AfterAssembliesLoaded");
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSplashScreen)]
        static void OnBeforeSplash()
        {
            WriteLine("[BootLog] BeforeSplashScreen");
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void BeforeSceneLoad()
        {
            try
            {
                if (inited) return;
                inited = true;
                launchTime = Time.realtimeSinceStartup;
                InitStorage();
                Application.logMessageReceived += OnUnityLog;
                AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;
                SceneManager.sceneLoaded += OnSceneLoaded;
                SceneManager.sceneUnloaded += OnSceneUnloaded;
                Application.quitting += OnQuitting;

                WriteLine("=== LAUNCH " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " ===");
                WriteLine("[BootLog] BeforeSceneLoad; log file: " + filePath);
                LogEnvironment();

                GameObject go = new GameObject("GunRangeBootLog");
                go.hideFlags = HideFlags.HideInHierarchy;
                UnityEngine.Object.DontDestroyOnLoad(go);
                go.AddComponent<BootLogHeartbeat>();
            }
            catch (Exception e)
            {
                try { WriteLine("[BootLog] init error: " + e); } catch { }
            }
        }

        // ---------------------------------------------------------------- storage

        static void InitStorage()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                AndroidJavaClass up = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                AndroidJavaObject activity = up.GetStatic<AndroidJavaObject>("currentActivity");
                if (activity != null)
                {
                    AndroidJavaObject ctx = activity.Call<AndroidJavaObject>("getApplicationContext");
                    if (ctx == null) ctx = activity;
                    try
                    {
                        AndroidJavaObject dir = ctx.Call<AndroidJavaObject>("getExternalFilesDir", new object[] { null });
                        if (dir != null)
                        {
                            string basePath = dir.Call<string>("getAbsolutePath");
                            filePath = Path.Combine(basePath, LogName);
                        }
                    }
                    catch (Exception) { }
                    try { OpenDownloadsStream(ctx); }
                    catch (Exception) { downloadStream = null; }
                }
            }
            catch (Exception) { }
#endif
            if (string.IsNullOrEmpty(filePath))
            {
                try { filePath = Path.Combine(Application.persistentDataPath, LogName); }
                catch (Exception) { filePath = LogName; }
            }
            try
            {
                string dirName = Path.GetDirectoryName(filePath);
                if (!string.IsNullOrEmpty(dirName) && !Directory.Exists(dirName)) Directory.CreateDirectory(dirName);
                RotateDiskFile(filePath);
                fileStream = new FileStream(filePath, FileMode.Append, FileAccess.Write, FileShare.ReadWrite);
                fileWriter = new StreamWriter(fileStream, new UTF8Encoding(false));
                fileWriter.AutoFlush = true;
            }
            catch (Exception)
            {
                fileWriter = null;
                fileStream = null;
            }
        }

        static void RotateDiskFile(string path)
        {
            try
            {
                if (!File.Exists(path)) return;
                FileInfo fi = new FileInfo(path);
                if (fi.Length <= MaxFileBytes) return;
                byte[] all = File.ReadAllBytes(path);
                int keep = MaxFileBytes / 2;
                int start = all.Length - keep;
                while (start < all.Length && all[start] != (byte)'\n') start++;
                if (start >= all.Length) start = all.Length - keep;
                byte[] tail = new byte[all.Length - start];
                Buffer.BlockCopy(all, start, tail, 0, tail.Length);
                string head = "----- log trimmed, older lines removed -----\n";
                byte[] headBytes = Encoding.UTF8.GetBytes(head);
                using (FileStream fs = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.ReadWrite))
                {
                    fs.Write(headBytes, 0, headBytes.Length);
                    fs.Write(tail, 0, tail.Length);
                }
            }
            catch (Exception) { }
        }

#if UNITY_ANDROID && !UNITY_EDITOR
        // Public Downloads copy through MediaStore (works on Android 10+ without storage permissions).
        static void OpenDownloadsStream(AndroidJavaObject context)
        {
            AndroidJavaObject resolver = context.Call<AndroidJavaObject>("getContentResolver");
            AndroidJavaClass downloads = new AndroidJavaClass("android.provider.MediaStore$Downloads");
            AndroidJavaObject collection = downloads.GetStatic<AndroidJavaObject>("EXTERNAL_CONTENT_URI");
            AndroidJavaClass contentUris = new AndroidJavaClass("android.content.ContentUris");

            long id = -1;
            long size = 0;
            AndroidJavaObject cursor = resolver.Call<AndroidJavaObject>("query", collection, new string[] { "_id", "_size" }, "_display_name=?", new string[] { LogName }, null);
            if (cursor != null)
            {
                try
                {
                    if (cursor.Call<bool>("moveToFirst"))
                    {
                        id = cursor.Call<long>("getLong", 0);
                        if (!cursor.Call<bool>("isNull", 1)) size = cursor.Call<long>("getLong", 1);
                    }
                }
                finally { cursor.Call("close"); }
            }

            AndroidJavaObject uri = null;
            if (id >= 0)
            {
                uri = contentUris.CallStatic<AndroidJavaObject>("withAppendedId", collection, id);
            }
            else
            {
                AndroidJavaObject cv = new AndroidJavaObject("android.content.ContentValues");
                cv.Call("put", "_display_name", LogName);
                cv.Call("put", "mime_type", "text/plain");
                cv.Call("put", "_relative_path", "Download/");
                cv.Call("put", "is_pending", 1);
                uri = resolver.Call<AndroidJavaObject>("insert", collection, cv);
            }
            if (uri == null) return;

            bool append = true;
            if (size > MaxFileBytes)
            {
                // Keep only the tail of the old Downloads copy, then append from there.
                try
                {
                    byte[] tail = ReadStreamTail(resolver, uri, MaxFileBytes / 2);
                    AndroidJavaObject outStream = resolver.Call<AndroidJavaObject>("openOutputStream", uri, "wt");
                    if (outStream != null && tail != null)
                    {
                        outStream.Call("write", tail);
                        outStream.Call("flush");
                        outStream.Call("close");
                        outStream.Dispose();
                    }
                }
                catch (Exception) { }
            }

            try
            {
                downloadStream = resolver.Call<AndroidJavaObject>("openOutputStream", uri, append ? "wa" : "wt");
            }
            catch (Exception)
            {
                try { downloadStream = resolver.Call<AndroidJavaObject>("openOutputStream", uri, "wt"); }
                catch (Exception) { downloadStream = null; }
            }

            if (downloadStream != null)
            {
                try
                {
                    AndroidJavaObject cv = new AndroidJavaObject("android.content.ContentValues");
                    cv.Call("put", "is_pending", 0);
                    resolver.Call<int>("update", uri, cv, null, null);
                }
                catch (Exception) { }
            }
        }

        static byte[] ReadStreamTail(AndroidJavaObject resolver, AndroidJavaObject uri, int keep)
        {
            AndroidJavaObject input = resolver.Call<AndroidJavaObject>("openInputStream", uri);
            if (input == null) return null;
            try
            {
                MemoryStream ms = new MemoryStream();
                byte[] buf = new byte[8192];
                while (true)
                {
                    int n = input.Call<int>("read", buf);
                    if (n <= 0) break;
                    ms.Write(buf, 0, n);
                    if (ms.Length > MaxFileBytes * 2) break;
                }
                byte[] all = ms.ToArray();
                if (all.Length <= keep) return all;
                int start = all.Length - keep;
                int tries = 0;
                while (start < all.Length && all[start] != (byte)'\n' && tries < 4096) { start++; tries++; }
                if (start >= all.Length) start = all.Length - keep;
                byte[] tail = new byte[all.Length - start];
                Buffer.BlockCopy(all, start, tail, 0, tail.Length);
                return tail;
            }
            finally
            {
                try { input.Call("close"); input.Dispose(); } catch (Exception) { }
            }
        }
#endif

        // ---------------------------------------------------------------- writing

        public static void WriteLine(string line)
        {
            if (line == null) return;
            lock (gate)
            {
                try
                {
                    string stamped = "[" + DateTime.Now.ToString("HH:mm:ss.fff") + "] " + line + "\n";
                    byte[] bytes = Encoding.UTF8.GetBytes(stamped);
                    if (sizeStop) return;
                    if (bytesThisLaunch + bytes.Length > MaxBytesPerLaunch)
                    {
                        sizeStop = true;
                        return;
                    }
                    bytesThisLaunch += bytes.Length;

                    if (fileWriter != null)
                    {
                        try
                        {
                            fileWriter.Write(stamped);
                            fileWriter.Flush();
                            if (fileStream != null) fileStream.Flush();
                        }
                        catch (Exception) { }
                    }
#if UNITY_ANDROID && !UNITY_EDITOR
                    if (downloadStream != null)
                    {
                        try
                        {
                            downloadStream.Call("write", bytes);
                            downloadStream.Call("flush");
                        }
                        catch (Exception) { downloadStream = null; }
                    }
#endif
                }
                catch (Exception) { }
            }
        }

        static void Raw(string tag, string text)
        {
            WriteLine(tag + " " + text);
        }

        // ---------------------------------------------------------------- environment

        static void LogEnvironment()
        {
            try
            {
                Raw("[App]", "unity=" + Application.unityVersion + " version=" + Application.version + " package=" + Application.identifier + " platform=" + Application.platform);
                Raw("[Device]", "model=" + SystemInfo.deviceModel + " name=" + SystemInfo.deviceName + " os=" + SystemInfo.operatingSystem + " type=" + SystemInfo.deviceType);
                Raw("[Graphics]", "device=" + SystemInfo.graphicsDeviceName + " type=" + SystemInfo.graphicsDeviceType + " version=" + SystemInfo.graphicsDeviceVersion + " vendor=" + SystemInfo.graphicsDeviceVendor + " mem=" + SystemInfo.graphicsMemorySize + " shaderLevel=" + SystemInfo.graphicsShaderLevel + " maxTex=" + SystemInfo.maxTextureSize);
                Raw("[System]", "cpu=" + SystemInfo.processorType + " cores=" + SystemInfo.processorCount + " mem=" + SystemInfo.systemMemorySize + " colorSpace=" + QualitySettings.activeColorSpace);
                Raw("[Screen]", "w=" + Screen.width + " h=" + Screen.height + " dpi=" + Screen.dpi + " fullscreen=" + Screen.fullScreen + " orientation=" + Screen.orientation);
                Raw("[XR]", "XRSettings.enabled=" + XRSettings.enabled + " isDeviceActive=" + XRSettings.isDeviceActive + " loadedDeviceName='" + XRSettings.loadedDeviceName + "' stereoMode=" + XRSettings.stereoRenderingMode);
                LogXRState();
            }
            catch (Exception e)
            {
                WriteLine("[BootLog] LogEnvironment error: " + e.Message);
            }
        }

        static void LogXRState()
        {
            try
            {
                string mgr = "null";
                try
                {
                    XRGeneralSettings gs = XRGeneralSettings.Instance;
                    if (gs == null) mgr = "XRGeneralSettings.Instance=null";
                    else if (gs.Manager == null) mgr = "Manager=null";
                    else
                    {
                        if (gs.Manager.activeLoader != null)
                            mgr = "activeLoader=" + gs.Manager.activeLoader.GetType().FullName + " name=" + gs.Manager.activeLoader.name;
                        else mgr = "activeLoader=null";
                        if (gs.Manager.activeLoaders != null)
                            mgr += " loaders=" + gs.Manager.activeLoaders.Count;
                    }
                }
                catch (Exception e) { mgr = "XRManagement error: " + e.Message; }
                Raw("[XR]", "management: " + mgr);

                List<XRDisplaySubsystem> displays = new List<XRDisplaySubsystem>();
                SubsystemManager.GetSubsystems(displays);
                StringBuilder sb = new StringBuilder();
                sb.Append("displaySubsystems=").Append(displays.Count);
                for (int i = 0; i < displays.Count; i++)
                {
                    sb.Append(" #").Append(i).Append(" running=").Append(displays[i].running);
                    try
                    {
                        var desc = displays[i].subsystemDescriptor;
                        if (desc != null) sb.Append(" id=").Append(desc.id);
                    }
                    catch (Exception) { }
                }
                List<XRInputSubsystem> inputs = new List<XRInputSubsystem>();
                SubsystemManager.GetSubsystems(inputs);
                sb.Append(" inputSubsystems=").Append(inputs.Count);
                for (int i = 0; i < inputs.Count; i++) sb.Append(" #").Append(i).Append(" running=").Append(inputs[i].running);
                Raw("[XR]", sb.ToString());
            }
            catch (Exception e)
            {
                WriteLine("[BootLog] LogXRState error: " + e.Message);
            }
        }

        // ---------------------------------------------------------------- events

        static void OnUnityLog(string condition, string stackTrace, LogType type)
        {
            string tag = "[Unity " + type + "]";
            string msg = condition;
            if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert)
            {
                if (!string.IsNullOrEmpty(stackTrace)) msg += "\n--- stack ---\n" + stackTrace;
            }
            Raw(tag, msg);
        }

        static void OnUnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            Raw("[Unhandled]", "isTerminating=" + e.IsTerminating + " " + (e.ExceptionObject != null ? e.ExceptionObject.ToString() : "null"));
        }

        static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            currentScene = scene.name;
            Raw("[Scene]", "loaded name='" + scene.name + "' path='" + scene.path + "' mode=" + mode + " rootObjects=" + scene.rootCount);
            LogHierarchy(scene);
        }

        static void OnSceneUnloaded(Scene scene)
        {
            Raw("[Scene]", "unloaded name='" + scene.name + "'");
        }

        static void OnQuitting()
        {
            WriteLine("[BootLog] Application.quitting (frame " + Time.frameCount + ")");
        }

        static void LogHierarchy(Scene scene)
        {
            try
            {
                GameObject[] roots = scene.GetRootGameObjects();
                StringBuilder sb = new StringBuilder();
                sb.Append("roots(").Append(roots.Length).Append("): ");
                for (int i = 0; i < roots.Length && i < 30; i++)
                {
                    if (roots[i] == null) continue;
                    Transform t = roots[i].transform;
                    sb.Append(roots[i].name).Append("{children=").Append(t.childCount).Append(" comps=").Append(roots[i].GetComponents<Component>().Length).Append("} ");
                }
                Raw("[Hierarchy]", sb.ToString());
            }
            catch (Exception e)
            {
                WriteLine("[BootLog] LogHierarchy error: " + e.Message);
            }
        }

        // Called every frame by the heartbeat component.
        public static void Tick()
        {
            try
            {
                framesSeen++;
                if (framesSeen <= 20)
                {
                    Raw("[Frame]", "frame=" + Time.frameCount + " dt=" + Time.deltaTime.ToString("0.000") + " awake=" + Time.realtimeSinceStartup.ToString("0.000") + " scene='" + currentScene + "' xrActive=" + XRSettings.isDeviceActive + " roots=" + CountActiveRoots());
                }
                float now = Time.realtimeSinceStartup;
                if (now >= nextHeartbeat)
                {
                    nextHeartbeat = now + (now - launchTime < 30f ? 1f : 5f);
                    Raw("[Heartbeat]", "frame=" + Time.frameCount + " awake=" + now.ToString("0.00") + " scene='" + currentScene + "' roots=" + CountActiveRoots() + " xrActive=" + XRSettings.isDeviceActive);
                    if (framesSeen > 20 && now - launchTime < 10f && now - launchTime > 0f && framesSeen < 40)
                        LogXRState();
                }
            }
            catch (Exception e)
            {
                try { WriteLine("[BootLog] Tick error: " + e.Message); } catch (Exception) { }
            }
        }

        static int CountActiveRoots()
        {
            try
            {
                Scene s = SceneManager.GetActiveScene();
                if (!s.IsValid()) return -1;
                return s.rootCount;
            }
            catch (Exception) { return -2; }
        }
    }

    /// <summary>Drives the per-frame heartbeat and early XR state checks for BootLog.</summary>
    public class BootLogHeartbeat : MonoBehaviour
    {
        void Update()
        {
            BootLog.Tick();
        }

        void OnApplicationFocus(bool hasFocus)
        {
            BootLog.WriteLine("[BootLog] OnApplicationFocus hasFocus=" + hasFocus + " targetFrameRate=" + Application.targetFrameRate);
        }

        void OnApplicationPause(bool paused)
        {
            BootLog.WriteLine("[BootLog] OnApplicationPause paused=" + paused);
        }
    }
}
