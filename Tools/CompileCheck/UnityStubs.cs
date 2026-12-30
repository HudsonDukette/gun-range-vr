// Minimal API stubs used ONLY to compile-check the project scripts outside Unity (dotnet build).
// This folder is outside Assets/ and is ignored by Unity. Signatures follow the real Unity 6 APIs.
#pragma warning disable 0067, 0108, 0114, 0626, 0649, 0660, 0661
using System;
using System.Collections;
using System.Collections.Generic;

namespace UnityEngine
{
    public class Object
    {
        public string name { get; set; }
        public HideFlags hideFlags { get; set; }
        public static void Destroy(Object obj) { }
        public static implicit operator bool(Object o) { return !ReferenceEquals(o, null); }
        public static bool operator ==(Object a, Object b) { return ReferenceEquals(a, b); }
        public static bool operator !=(Object a, Object b) { return !ReferenceEquals(a, b); }
        public override bool Equals(object o) { return ReferenceEquals(this, o); }
        public override int GetHashCode() { return 0; }
    }
    public enum HideFlags { None }
    public class ScriptableObject : Object { public static T CreateInstance<T>() where T : ScriptableObject, new() { return new T(); } }
    public class Component : Object
    {
        public GameObject gameObject { get { return null; } }
        public Transform transform { get { return null; } }
        public T GetComponent<T>() { return default(T); }
        public T GetComponentInParent<T>() { return default(T); }
        public T GetComponentInChildren<T>() { return default(T); }
        public T GetComponentInChildren<T>(bool includeInactive) { return default(T); }
        public T[] GetComponentsInChildren<T>() { return new T[0]; }
        public T[] GetComponentsInChildren<T>(bool includeInactive) { return new T[0]; }
    }
    public class Behaviour : Component { public bool enabled { get; set; } public bool isActiveAndEnabled { get { return true; } } }
    public class YieldInstruction { }
    public class Coroutine : YieldInstruction { }
    public class MonoBehaviour : Behaviour
    {
        public Coroutine StartCoroutine(IEnumerator r) { return null; }
        public void StopAllCoroutines() { }
    }
    public class Transform : Component, IEnumerable
    {
        public Vector3 position { get; set; }
        public Quaternion rotation { get; set; }
        public Vector3 localPosition { get; set; }
        public Quaternion localRotation { get; set; }
        public Vector3 localScale { get; set; }
        public Vector3 localEulerAngles { get; set; }
        public Vector3 eulerAngles { get; set; }
        public Transform parent { get; set; }
        public Vector3 forward { get { return Vector3.forward; } }
        public Vector3 right { get { return Vector3.right; } }
        public Vector3 up { get { return Vector3.up; } }
        public Vector3 up2 { get { return Vector3.up; } }
        public int childCount { get { return 0; } }
        public void SetParent(Transform p) { }
        public void SetParent(Transform p, bool worldPositionStays) { }
        public Vector3 InverseTransformPoint(Vector3 p) { return p; }
        public Vector3 TransformPoint(Vector3 p) { return p; }
        public void RotateAround(Vector3 point, Vector3 axis, float angle) { }
        public Transform Find(string name) { return null; }
        public Vector3 TransformDirection(Vector3 p) { return p; }
        public Vector3 InverseTransformDirection(Vector3 p) { return p; }
        public bool IsChildOf(Transform t) { return false; }
        public void SetPositionAndRotation(Vector3 p, Quaternion r) { }
        public Transform GetChild(int i) { return null; }
        public IEnumerator GetEnumerator() { yield break; }
    }
    public class GameObject : Object
    {
        public GameObject() { }
        public GameObject(string name) { this.name = name; }
        public Transform transform { get { return null; } }
        public int layer { get; set; }
        public string tag { get; set; }
        public bool activeSelf { get { return true; } }
        public bool activeInHierarchy { get { return true; } }
        public void SetActive(bool v) { }
        public T AddComponent<T>() where T : Component, new() { return new T(); }
        public T GetComponent<T>() { return default(T); }
        public T[] GetComponentsInChildren<T>(bool includeInactive = false) { return new T[0]; }
        public static GameObject CreatePrimitive(PrimitiveType type) { return new GameObject(); }
        public static void Destroy(Object o) { }
        public static void Destroy(Object o, float t) { }
    }
    public enum PrimitiveType { Sphere, Capsule, Cylinder, Cube, Plane, Quad }
    public enum Space { World, Self }
    public struct Vector2
    {
        public float x, y;
        public Vector2(float x, float y) { this.x = x; this.y = y; }
        public static Vector2 zero { get { return new Vector2(0, 0); } }
        public static Vector2 one { get { return new Vector2(1, 1); } }
        public float magnitude { get { return 0f; } }
        public float sqrMagnitude { get { return 0f; } }
        public static Vector2 operator +(Vector2 a, Vector2 b) { return a; }
        public static Vector2 operator -(Vector2 a, Vector2 b) { return a; }
        public static Vector2 operator *(Vector2 a, float b) { return a; }
        public static Vector2 operator /(Vector2 a, float b) { return a; }
        public static Vector2 operator -(Vector2 a) { return a; }
    }
    public struct Vector3
    {
        public float x, y, z;
        public Vector3(float x, float y, float z) { this.x = x; this.y = y; this.z = z; }
        public static Vector3 zero { get { return new Vector3(); } }
        public static Vector3 one { get { return new Vector3(1, 1, 1); } }
        public static Vector3 up { get { return new Vector3(0, 1, 0); } }
        public static Vector3 down { get { return new Vector3(0, -1, 0); } }
        public static Vector3 left { get { return new Vector3(-1, 0, 0); } }
        public static Vector3 right { get { return new Vector3(1, 0, 0); } }
        public static Vector3 forward { get { return new Vector3(0, 0, 1); } }
        public static Vector3 back { get { return new Vector3(0, 0, -1); } }
        public float magnitude { get { return 0f; } }
        public float sqrMagnitude { get { return 0f; } }
        public Vector3 normalized { get { return this; } }
        public void Normalize() { }
        public static float Dot(Vector3 a, Vector3 b) { return 0f; }
        public static Vector3 Cross(Vector3 a, Vector3 b) { return a; }
        public static Vector3 Lerp(Vector3 a, Vector3 b, float t) { return a; }
        public static Vector3 ProjectOnPlane(Vector3 v, Vector3 n) { return v; }
        public static float Distance(Vector3 a, Vector3 b) { return 0f; }
        public static Vector3 operator +(Vector3 a, Vector3 b) { return a; }
        public static Vector3 operator -(Vector3 a, Vector3 b) { return a; }
        public static Vector3 operator -(Vector3 a) { return a; }
        public static Vector3 operator *(Vector3 a, float b) { return a; }
        public static Vector3 operator *(float b, Vector3 a) { return a; }
        public static Vector3 operator /(Vector3 a, float b) { return a; }
    }
    public struct Vector4 { public float x, y, z, w; }
    public struct Quaternion
    {
        public float x, y, z, w;
        public Quaternion(float x, float y, float z, float w) { this.x = x; this.y = y; this.z = z; this.w = w; }
        public static Quaternion identity { get { return new Quaternion(0, 0, 0, 1); } }
        public Vector3 eulerAngles { get { return Vector3.zero; } }
        public static Quaternion AngleAxis(float angle, Vector3 axis) { return identity; }
        public static Quaternion Euler(float x, float y, float z) { return identity; }
        public static Quaternion Euler(Vector3 v) { return identity; }
        public static Quaternion LookRotation(Vector3 forward) { return identity; }
        public static Quaternion LookRotation(Vector3 forward, Vector3 upwards) { return identity; }
        public static Quaternion Inverse(Quaternion q) { return q; }
        public static Quaternion Slerp(Quaternion a, Quaternion b, float t) { return a; }
        public static Quaternion RotateTowards(Quaternion from, Quaternion to, float maxDegreesDelta) { return to; }
        public static Quaternion FromToRotation(Vector3 from, Vector3 to) { return identity; }
        public static float Angle(Quaternion a, Quaternion b) { return 0f; }
        public static Quaternion operator *(Quaternion a, Quaternion b) { return a; }
        public static Vector3 operator *(Quaternion a, Vector3 b) { return b; }
    }
    public struct Color
    {
        public float r, g, b, a;
        public Color(float r, float g, float b) { this.r = r; this.g = g; this.b = b; this.a = 1f; }
        public Color(float r, float g, float b, float a) { this.r = r; this.g = g; this.b = b; this.a = a; }
        public static Color white { get { return new Color(1, 1, 1, 1); } }
        public static Color black { get { return new Color(0, 0, 0, 1); } }
        public static Color Lerp(Color a, Color b, float t) { return a; }
        public static Color operator *(Color a, float b) { return a; }
        public static Color operator *(Color a, Color b) { return a; }
    }
    public static class Mathf
    {
        public const float PI = 3.14159265f;
        public const float Rad2Deg = 57.29578f;
        public const float Deg2Rad = 0.0174532924f;
        public static float Abs(float v) { return 0; }
        public static float Min(float a, float b) { return a; }
        public static int Min(int a, int b) { return a; }
        public static float Max(float a, float b) { return a; }
        public static int Max(int a, int b) { return a; }
        public static float Clamp(float v, float a, float b) { return v; }
        public static int Clamp(int v, int a, int b) { return v; }
        public static float Clamp01(float v) { return v; }
        public static float Lerp(float a, float b, float t) { return a; }
        public static float MoveTowards(float cur, float target, float maxDelta) { return target; }
        public static float Sqrt(float v) { return 0; }
        public static float Sin(float v) { return 0; }
        public static float Cos(float v) { return 0; }
        public static float Atan2(float y, float x) { return 0; }
        public static float Tan(float v) { return 0; }
        public static float Pow(float a, float b) { return 0; }
        public static float Exp(float v) { return 0; }
        public static float Floor(float v) { return 0; }
        public static int FloorToInt(float v) { return 0; }
        public static int RoundToInt(float v) { return 0; }
        public static float DeltaAngle(float a, float b) { return 0; }
    }
    public static class Random
    {
        public static float value { get { return 0.5f; } }
        public static float Range(float a, float b) { return a; }
        public static int Range(int a, int b) { return a; }
        public static Vector3 insideUnitSphere { get { return Vector3.zero; } }
    }
    public static class Time
    {
        public static float time { get { return 0f; } }
        public static float deltaTime { get { return 0.016f; } }
        public static float fixedDeltaTime { get { return 0.02f; } }
        public static int frameCount { get { return 0; } }
    }
    public static class Debug
    {
        public static void Log(object o) { }
        public static void LogWarning(object o) { }
        public static void LogError(object o) { }
    }
    public static class Application { public static int targetFrameRate { get; set; } }
    public struct Bounds
    {
        public Bounds(Vector3 center, Vector3 size) { this.center = center; this.size = size; }
        public Vector3 center { get; set; }
        public Vector3 size { get; set; }
        public void Encapsulate(Vector3 p) { }
    }
    public struct RaycastHit
    {
        public Collider collider { get { return null; } }
        public Vector3 point { get { return Vector3.zero; } }
        public Vector3 normal { get { return Vector3.zero; } }
        public float distance { get { return 0f; } }
        public Vector3 barycentricCoordinate { get { return Vector3.zero; } }
        public Transform transform { get { return null; } }
    }
    public struct ContactPoint { public Vector3 point { get { return Vector3.zero; } } public Vector3 normal { get { return Vector3.zero; } } }
    public class Collision
    {
        public int contactCount { get { return 0; } }
        public ContactPoint[] contacts { get { return new ContactPoint[1]; } }
        public Vector3 relativeVelocity { get { return Vector3.zero; } }
        public Collider collider { get { return null; } }
    }
    public enum QueryTriggerInteraction { UseGlobal, Ignore, Collide }
    public enum ForceMode { Force, Impulse, VelocityChange, Acceleration }
    public enum RigidbodyConstraints { None = 0, FreezePositionX = 2, FreezePositionY = 4, FreezePositionZ = 8, FreezeRotationX = 16, FreezeRotationY = 32, FreezeRotationZ = 64 }
    public enum RigidbodyInterpolation { None, Interpolate, Extrapolate }
    public enum CollisionDetectionMode { Discrete, Continuous, ContinuousDynamic, ContinuousSpeculative }
    public static class Physics
    {
        public static bool Raycast(Vector3 o, Vector3 d, out RaycastHit hit, float max, int mask) { hit = default(RaycastHit); return false; }
        public static RaycastHit[] RaycastAll(Vector3 o, Vector3 d, float max, int mask, QueryTriggerInteraction q) { return new RaycastHit[0]; }
        public static void IgnoreLayerCollision(int a, int b, bool ignore) { }
        public static void IgnoreCollision(Collider a, Collider b) { }
        public static int RaycastNonAlloc(Vector3 o, Vector3 d, RaycastHit[] buf, float max, int mask, QueryTriggerInteraction q) { return 0; }
    }
    public class Collider : Component { public bool enabled { get; set; } public Vector3 ClosestPoint(Vector3 position) { return position; } }
    public class BoxCollider : Collider { public Vector3 center { get; set; } public Vector3 size { get; set; } }
    public class CapsuleCollider : Collider { public Vector3 center { get; set; } public float radius { get; set; } public float height { get; set; } public int direction { get; set; } }
    public class SphereCollider : Collider { public Vector3 center { get; set; } public float radius { get; set; } }
    public class MeshCollider : Collider { public Mesh sharedMesh { get; set; } public bool convex { get; set; } }
    public enum CollisionFlags { None = 0, Sides = 1, Above = 2, Below = 4 }
    public class CharacterController : Collider
    {
        public Vector3 center { get; set; }
        public float height { get; set; }
        public float radius { get; set; }
        public float stepOffset { get; set; }
        public float slopeLimit { get; set; }
        public float skinWidth { get; set; }
        public CollisionFlags Move(Vector3 motion) { return CollisionFlags.None; }
        public bool isGrounded { get { return true; } }
    }
    public struct WheelFrictionCurve { public float extremumSlip, extremumValue, asymptoteSlip, asymptoteValue, stiffness; }
    public struct JointSpring { public float spring, damper, targetPosition; }
    public class WheelCollider : Collider
    {
        public float radius { get; set; }
        public float suspensionDistance { get; set; }
        public float mass { get; set; }
        public float wheelDampingRate { get; set; }
        public JointSpring suspensionSpring { get; set; }
        public WheelFrictionCurve forwardFriction { get; set; }
        public WheelFrictionCurve sidewaysFriction { get; set; }
        public float motorTorque { get; set; }
        public float brakeTorque { get; set; }
        public float steerAngle { get; set; }
        public bool isGrounded { get { return true; } }
        public void GetWorldPose(out Vector3 pos, out Quaternion quat) { pos = Vector3.zero; quat = Quaternion.identity; }
        public float rpm { get { return 0f; } }
    }
    public class Rigidbody : Component
    {
        public bool isKinematic { get; set; }
        public bool useGravity { get; set; }
        public float mass { get; set; }
        public float drag { get; set; }
        public float angularDrag { get; set; }
        public Vector3 velocity { get; set; }
        public Vector3 angularVelocity { get; set; }
        public Vector3 centerOfMass { get; set; }
        public float maxAngularVelocity { get; set; }
        public RigidbodyConstraints constraints { get; set; }
        public RigidbodyInterpolation interpolation { get; set; }
        public CollisionDetectionMode collisionDetectionMode { get; set; }
        public void AddForceAtPosition(Vector3 force, Vector3 pos, ForceMode mode) { }
        public void AddTorque(Vector3 torque, ForceMode mode) { }
        public void AddForce(Vector3 force, ForceMode mode) { }
        public void AddRelativeTorque(Vector3 torque, ForceMode mode) { }
        public void WakeUp() { }
    }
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
