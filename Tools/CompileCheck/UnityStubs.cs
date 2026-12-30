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
        public Vector3 center, size;
        public Bounds(Vector3 center, Vector3 size) { this.center = center; this.size = size; }
        public Vector3 extents { get { return size * 0.5f; } }
        public Vector3 min { get { return center - extents; } }
        public Vector3 max { get { return center + extents; } }
        public void Encapsulate(Vector3 p) { }
        public void Encapsulate(Bounds b) { }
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
        public Vector3 position { get; set; }
        public Quaternion rotation { get; set; }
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
}
