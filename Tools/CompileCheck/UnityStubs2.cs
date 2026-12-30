// Minimal API stubs used ONLY to compile-check the project scripts outside Unity (dotnet build).
// This folder is outside Assets/ and is ignored by Unity. Signatures follow the real Unity 6 APIs.
#pragma warning disable 0067, 0108, 0114, 0626, 0649, 0660, 0661
using System;
using System.Collections;
using System.Collections.Generic;


namespace UnityEngine
{
    public class Renderer : Component
    {
        public Material material { get; set; }
        public Material sharedMaterial { get; set; }
        public Material[] sharedMaterials { get; set; }
        public bool enabled { get; set; }
        public bool receiveShadows { get; set; }
        public Rendering.ShadowCastingMode shadowCastingMode { get; set; }
    }
    public class MeshRenderer : Renderer { }
    public class MeshFilter : Component { public Mesh mesh { get; set; } public Mesh sharedMesh { get; set; } }
    public class Mesh : Object
    {
        public Rendering.IndexFormat indexFormat { get; set; }
        public Mesh() { }
        public Bounds bounds { get { return new Bounds(); } }
        public void SetVertices(List<Vector3> v) { }
        public void SetNormals(List<Vector3> n) { }
        public void SetUVs(int ch, List<Vector2> uv) { }
        public int subMeshCount { get; set; }
        public void SetTriangles(List<int> t, int submesh) { }
        public void SetTriangles(int[] t, int submesh) { }
        public void RecalculateBounds() { }
    }
    public class Shader : Object { public static Shader Find(string name) { return new Shader(); } }
    public class Texture : Object { public TextureWrapMode wrapMode { get; set; } public FilterMode filterMode { get; set; } public int anisoLevel { get; set; } }
    public class Texture2D : Texture
    {
        public static Texture2D whiteTexture { get { return new Texture2D(1, 1); } }
        public Texture2D(int w, int h) { }
        public Texture2D(int w, int h, TextureFormat f, bool mip, bool linear) { }
        public void SetPixels(Color[] c) { }
        public void Apply(bool updateMipmaps) { }
    }
    public enum TextureFormat { RGBA32 }
    public enum TextureWrapMode { Repeat, Clamp }
    public enum FilterMode { Point, Bilinear, Trilinear }
    public class Material : Object
    {
        public Material(Shader s) { }
        public Material(Material m) { }
        public Texture mainTexture { get; set; }
        public bool enableInstancing { get; set; }
        public Rendering.MaterialGlobalIlluminationFlags globalIlluminationFlags { get; set; }
        public void SetColor(string n, Color c) { }
        public void SetFloat(string n, float f) { }
        public void SetTextureScale(string n, Vector2 s) { }
        public void EnableKeyword(string k) { }
    }
    public class Font : Object { public Material material { get { return null; } } }
    public static class Resources
    {
        public static T Load<T>(string path) where T : Object { return null; }
        public static T GetBuiltinResource<T>(string path) where T : Object { return null; }
    }
    public class TextMesh : Component
    {
        public string text { get; set; }
        public Font font { get; set; }
        public int fontSize { get; set; }
        public float characterSize { get; set; }
        public TextAnchor anchor { get; set; }
        public TextAlignment alignment { get; set; }
        public Color color { get; set; }
        public bool richText { get; set; }
    }
    public enum TextAnchor { UpperLeft, UpperCenter, UpperRight, MiddleLeft, MiddleCenter, MiddleRight, LowerLeft, LowerCenter, LowerRight }
    public enum TextAlignment { Left, Center, Right }
    public class Light : Behaviour
    {
        public LightType type { get; set; }
        public Color color { get; set; }
        public float intensity { get; set; }
        public float range { get; set; }
        public float spotAngle { get; set; }
        public float innerSpotAngle { get; set; }
        public LightShadows shadows { get; set; }
        public float shadowStrength { get; set; }
        public float shadowBias { get; set; }
        public float shadowNormalBias { get; set; }
        public float shadowNearPlane { get; set; }
        public LightRenderMode renderMode { get; set; }
    }
    public enum LightType { Spot, Directional, Point, Area }
    public enum LightShadows { None, Hard, Soft }
    public enum LightRenderMode { Auto, ForcePixel, ForceVertex }
    public class Camera : Behaviour
    {
        public CameraClearFlags clearFlags { get; set; }
        public Color backgroundColor { get; set; }
        public float nearClipPlane { get; set; }
        public float farClipPlane { get; set; }
        public float fieldOfView { get; set; }
        public bool allowMSAA { get; set; }
        public static Camera main { get { return null; } }
    }
    public enum CameraClearFlags { Skybox = 1, SolidColor = 2, Depth = 3, Nothing = 4 }
    public class AudioClip : Object
    {
        public int samples { get { return 0; } }
        public int channels { get { return 1; } }
        public static AudioClip Create(string name, int lengthSamples, int channels, int frequency, bool stream) { return new AudioClip(); }
        public bool SetData(float[] data, int offsetSamples) { return true; }
        public bool GetData(float[] data, int offsetSamples) { return true; }
    }
    public class AudioSource : Behaviour
    {
        public bool playOnAwake { get; set; }
        public float spatialBlend { get; set; }
        public float dopplerLevel { get; set; }
        public AudioRolloffMode rolloffMode { get; set; }
        public float minDistance { get; set; }
        public float maxDistance { get; set; }
        public float spread { get; set; }
        public AudioClip clip { get; set; }
        public float volume { get; set; }
        public float pitch { get; set; }
        public void Play() { }
    }
    public class AudioListener : Behaviour { }
    public enum AudioRolloffMode { Logarithmic, Linear, Custom }
    public class LineRenderer : Renderer
    {
        public int positionCount { get; set; }
        public bool useWorldSpace { get; set; }
        public float startWidth { get; set; }
        public float endWidth { get; set; }
        public int numCapVertices { get; set; }
        public Color startColor { get; set; }
        public Color endColor { get; set; }
        public void SetPosition(int i, Vector3 p) { }
    }
    public enum ReflectionProbeMode { Baked, Realtime, Custom }
    public enum ReflectionProbeRefreshMode { OnAwake, EveryFrame, ViaScripting }
    public enum ReflectionProbeTimeSlicingMode { AllFacesAtOnce, IndividualFaces, NoTimeSlicing }
    public enum ReflectionProbeClearFlags { Skybox, SolidColor }
    public class ReflectionProbe : Behaviour
    {
        public ReflectionProbeMode mode { get; set; }
        public ReflectionProbeRefreshMode refreshMode { get; set; }
        public ReflectionProbeTimeSlicingMode timeSlicingMode { get; set; }
        public Vector3 size { get; set; }
        public Vector3 center { get; set; }
        public int resolution { get; set; }
        public bool hdr { get; set; }
        public float intensity { get; set; }
        public bool boxProjection { get; set; }
        public ReflectionProbeClearFlags clearFlags { get; set; }
        public Color backgroundColor { get; set; }
        public float nearClipPlane { get; set; }
        public float farClipPlane { get; set; }
        public int importance { get; set; }
        public int cullingMask { get; set; }
        public int RenderProbe() { return 0; }
    }
    public enum ShadowResolution { Low, Medium, High, VeryHigh }
    public static class QualitySettings
    {
        public static bool realtimeReflectionProbes { get; set; }
        public static int pixelLightCount { get; set; }
        public static float shadowDistance { get; set; }
        public static ShadowResolution shadowResolution { get; set; }
        public static int antiAliasing { get; set; }
        public static int vSyncCount { get; set; }
        public static string[] names { get { return new string[0]; } }
        public static int GetQualityLevel() { return 0; }
        public static void SetQualityLevel(int i, bool applyExpensiveChanges) { }
    }
    public static class RenderSettings
    {
        public static Rendering.AmbientMode ambientMode { get; set; }
        public static Color ambientLight { get; set; }
        public static bool fog { get; set; }
        public static Material skybox { get; set; }
    }
    [AttributeUsage(AttributeTargets.All)]
    public class HideInInspector : Attribute { }
    [AttributeUsage(AttributeTargets.All)]
    public class SerializeField : Attribute { }
    [AttributeUsage(AttributeTargets.All)]
    public class DisallowMultipleComponent : Attribute { }
    // subsystems
    public static class SubsystemManager
    {
        public static void GetSubsystems<T>(List<T> list) where T : class { }
    }
    namespace Rendering
    {
        public enum AmbientMode { Skybox, Trilight, Flat, Custom }
        public enum ShadowCastingMode { Off, On, TwoSided, ShadowsOnly }
        public enum IndexFormat { UInt16, UInt32 }
        public enum MaterialGlobalIlluminationFlags { None, RealtimeEmissive, BakedEmissive, EmissiveIsBlack }
        public enum GraphicsDeviceType { OpenGLES3 = 11, Vulkan = 21, OpenGLES2 = 8 }
    }
}

namespace UnityEngine.SceneManagement
{
    public struct Scene { public string path { get { return ""; } } public bool isLoaded { get { return true; } } }
}

namespace UnityEngine.InputSystem
{
    public enum InputActionType { Value, Button, PassThrough }
    public class InputAction
    {
        public InputAction(string name = null, InputActionType type = InputActionType.Value, string binding = null, string interactions = null, string processors = null, string expectedControlType = null) { }
        public void Enable() { }
        public void Disable() { }
    }
    public struct InputActionProperty
    {
        public InputActionProperty(InputAction action) { }
        public InputAction action { get { return null; } }
    }
    public static class InputSystem { public static T GetDevice<T>(string usage = null) where T : InputDevice { return null; } }
    public class InputDevice { public bool added { get { return true; } } }
    namespace Controls
    {
        public class InputControl { }
        public class InputControl<T> : InputControl { public T ReadValue() { return default(T); } }
        public class AxisControl : InputControl<float> { }
        public class ButtonControl : InputControl<float> { public bool isPressed { get { return false; } } public bool wasPressedThisFrame { get { return false; } } public bool wasReleasedThisFrame { get { return false; } } }
        public class Vector2Control : InputControl<Vector2> { }
        public class Vector3Control : InputControl<Vector3> { }
        public class QuaternionControl : InputControl<Quaternion> { }
    }
    namespace XR
    {
        public class XRController : InputDevice
        {
            public static XRController leftHand { get { return null; } }
            public static XRController rightHand { get { return null; } }
            public T TryGetChildControl<T>(string name) where T : Controls.InputControl { return null; }
        }
        public class XRControllerWithRumble : XRController { public void SendImpulse(float amplitude, float duration) { } }
        public class TrackedPoseDriver : UnityEngine.MonoBehaviour
        {
            public enum TrackingType { RotationAndPosition, RotationOnly, PositionOnly }
            public enum UpdateType { UpdateAndBeforeRender, Update, BeforeRender }
            public TrackingType trackingType { get; set; }
            public UpdateType updateType { get; set; }
            public InputActionProperty positionInput { get; set; }
            public InputActionProperty rotationInput { get; set; }
        }
    }
}

namespace UnityEngine.XR
{
    public enum TrackingOriginModeFlags { Unknown, Device, Floor, TrackingReference }
    public class XRInputSubsystem
    {
        public bool running { get { return true; } }
        public bool TrySetTrackingOriginMode(TrackingOriginModeFlags mode) { return true; }
    }
}

namespace UnityEngine.XR.Hands
{
    public struct Pose
    {
        public Vector3 position { get; set; }
        public Quaternion rotation { get; set; }
    }
    public enum XRHandJointID
    {
        BeginMarker, Wrist, Palm, ThumbMetacarpal, ThumbProximal, ThumbDistal, ThumbTip,
        IndexMetacarpal, IndexProximal, IndexIntermediate, IndexDistal, IndexTip,
        MiddleMetacarpal, MiddleProximal, MiddleIntermediate, MiddleDistal, MiddleTip,
        RingMetacarpal, RingProximal, RingIntermediate, RingDistal, RingTip,
        LittleMetacarpal, LittleProximal, LittleIntermediate, LittleDistal, LittleTip, EndMarker
    }
    public struct XRHandJoint
    {
        public bool TryGetPose(out Pose pose) { pose = new Pose(); return true; }
        public bool TryGetRadius(out float radius) { radius = 0.01f; return true; }
    }
    public struct XRHand
    {
        public bool isTracked { get { return true; } }
        public XRHandJoint GetJoint(XRHandJointID id) { return new XRHandJoint(); }
    }
    public class XRHandSubsystem
    {
        public enum UpdateSuccessFlags { None = 0, LeftHandRootPose = 1, LeftHandJoints = 2, RightHandRootPose = 4, RightHandJoints = 8, All = 15 }
        public enum UpdateType { Dynamic, BeforeRender }
        public XRHand leftHand { get { return new XRHand(); } }
        public XRHand rightHand { get { return new XRHand(); } }
        public bool running { get { return true; } }
        public Action<XRHandSubsystem, UpdateSuccessFlags, UpdateType> updatedHands;
    }
}

namespace UnityEditor
{
    using UnityEngine;
    [AttributeUsage(AttributeTargets.Method)]
    public class MenuItem : Attribute { public MenuItem(string itemName) { } }
    public static class EditorUtility
    {
        public static void SetDirty(UnityEngine.Object o) { }
        public static bool DisplayDialog(string title, string message, string ok) { return true; }
    }
    public static class AssetDatabase
    {
        public static void SaveAssets() { }
        public static void Refresh() { }
        public static UnityEngine.Object[] LoadAllAssetsAtPath(string path) { return new UnityEngine.Object[1]; }
    }
    public class SerializedProperty { public int intValue { get; set; } public bool boolValue { get; set; } public string stringValue { get; set; } }
    public class SerializedObject
    {
        public SerializedObject(UnityEngine.Object o) { }
        public SerializedProperty FindProperty(string name) { return new SerializedProperty(); }
        public bool ApplyModifiedPropertiesWithoutUndo() { return true; }
    }
    public class EditorBuildSettingsScene { public EditorBuildSettingsScene(string path, bool enabled) { } }
    public static class EditorBuildSettings { public static EditorBuildSettingsScene[] scenes { get; set; } }
    public static class EditorApplication
    {
        public static void Exit(int code) { }
        public static Action delayCall;
    }
    public enum BuildTarget { StandaloneWindows64, Android }
    public enum BuildTargetGroup { Unknown, Standalone, Android }
    public enum ScriptingImplementation { Mono2x, IL2CPP, CoreCLR }
    public enum AndroidArchitecture { None = 0, ARMv7 = 1, ARM64 = 2, X86 = 4, X86_64 = 8, All = 15 }
    public enum AndroidSdkVersions { AndroidApiLevelAuto = 0, AndroidApiLevel29 = 29, AndroidApiLevel32 = 32 }
    public enum UIOrientation { Portrait, PortraitUpsideDown, LandscapeRight, LandscapeLeft, AutoRotation }
    public enum ManagedStrippingLevel { Disabled, Low, Medium, High, Minimal }
    public static class EditorUserBuildSettings
    {
        public static BuildTarget activeBuildTarget { get { return BuildTarget.Android; } }
        public static bool SwitchActiveBuildTarget(BuildTargetGroup g, BuildTarget t) { return true; }
    }
    public static class PlayerSettings
    {
        public static string companyName { get; set; }
        public static string productName { get; set; }
        public static string bundleVersion { get; set; }
        public static ColorSpace colorSpace { get; set; }
        public static bool gpuSkinning { get; set; }
        public static bool MTRendering { get; set; }
        public static UIOrientation defaultInterfaceOrientation { get; set; }
        public static bool gcIncremental { get; set; }
        public static AndroidSettings Android = new AndroidSettings();
        public class AndroidSettings
        {
            public int bundleVersionCode { get; set; }
            public AndroidSdkVersions minSdkVersion { get; set; }
            public AndroidSdkVersions targetSdkVersion { get; set; }
            public AndroidArchitecture targetArchitectures { get; set; }
            public bool forceInternetPermission { get; set; }
            public bool forceSDCardPermission { get; set; }
            public bool minifyRelease { get; set; }
            public bool minifyDebug { get; set; }
        }
        public static void SetApplicationIdentifier(Build.NamedBuildTarget t, string id) { }
        public static void SetScriptingBackend(Build.NamedBuildTarget t, ScriptingImplementation impl) { }
        public static void SetManagedStrippingLevel(Build.NamedBuildTarget t, ManagedStrippingLevel level) { }
        public static void SetGraphicsAPIs(BuildTarget t, UnityEngine.Rendering.GraphicsDeviceType[] apis) { }
        public static void SetUseDefaultGraphicsAPIs(BuildTarget t, bool b) { }
    }
    public enum ColorSpace { Gamma, Linear }
    namespace Build
    {
        public struct NamedBuildTarget { public static NamedBuildTarget Android { get { return new NamedBuildTarget(); } } }
    }
    namespace Build.Reporting
    {
        public enum BuildResult { Unknown, Succeeded, Failed, Cancelled }
        public class BuildSummary { public BuildResult result { get { return BuildResult.Succeeded; } } public int totalErrors { get { return 0; } } public int totalWarnings { get { return 0; } } public ulong totalSize { get { return 0; } } }
        public class BuildReport : UnityEngine.Object { public BuildSummary summary { get { return new BuildSummary(); } } }
    }
    namespace SceneManagement
    {
        public enum NewSceneSetup { EmptyScene, DefaultGameObjects }
        public enum NewSceneMode { Single, Additive }
        public static class EditorSceneManager
        {
            public static UnityEngine.SceneManagement.Scene NewScene(NewSceneSetup s, NewSceneMode m) { return new UnityEngine.SceneManagement.Scene(); }
            public static bool SaveScene(UnityEngine.SceneManagement.Scene s, string path) { return true; }
        }
    }
}

namespace UnityEditor.Build
{
    public struct BuildPlayerOptions
    {
        public string[] scenes { get; set; }
        public string locationPathName { get; set; }
        public UnityEditor.BuildTarget target { get; set; }
        public UnityEditor.BuildOptions options { get; set; }
    }
}

namespace UnityEditor
{
    [Flags]
    public enum BuildOptions { None = 0, Development = 1, AutoRunPlayer = 4 }
    public static class BuildPipeline
    {
        public static Build.Reporting.BuildReport BuildPlayer(Build.BuildPlayerOptions options) { return new Build.Reporting.BuildReport(); }
    }
}
