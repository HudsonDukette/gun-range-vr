using System.Collections.Generic;
using UnityEngine;

namespace GunRange
{
    public enum CasingKind { PistolBrass, RifleBrass, SpentHull, LiveHull }

    /// <summary>Pool-free spawner for ejected brass and shotgun hulls (bounded by a live count).</summary>
    public static class Casings
    {
        static Transform root;
        static Mesh pistolMesh, rifleMesh, hullRedMesh, hullBrassMesh, bulletMesh;
        static readonly List<Casing> live = new List<Casing>();
        static bool inited;
        const int MaxLive = 48;

        public static void Init(Transform parent)
        {
            if (inited) return;
            inited = true;
            GameObject r = new GameObject("Casings");
            if (parent != null) r.transform.SetParent(parent, false);
            root = r.transform;

            // 9 mm case: 19 mm long, 9.9 mm base, slight rim.
            MB m = new MB();
            m.Cylinder(new Vector3(0, 0, -0.0095f), new Vector3(0, 0, 0.0095f), 0.0048f, Vector3.up, 12);
            m.Frustum(new Vector3(0, 0, -0.0108f), new Vector3(0, 0, -0.0095f), 0.0052f, 0.0052f, Vector3.up, 12);
            pistolMesh = BuildMesh(m, "PistolBrass");

            // 5.56 case: 44.7 mm long with a necked shoulder.
            m = new MB();
            m.Cylinder(new Vector3(0, 0, -0.0225f), new Vector3(0, 0, 0.006f), 0.0047f, Vector3.up, 12);
            m.Frustum(new Vector3(0, 0, 0.006f), new Vector3(0, 0, 0.012f), 0.0047f, 0.0032f, Vector3.up, 12);
            m.Cylinder(new Vector3(0, 0, 0.012f), new Vector3(0, 0, 0.0222f), 0.0032f, Vector3.up, 12);
            rifleMesh = BuildMesh(m, "RifleBrass");

            // 12 gauge hull (red) and brass base.
            m = new MB();
            m.Cylinder(new Vector3(0, 0, -0.008f), new Vector3(0, 0, 0.05f), 0.0102f, Vector3.up, 14);
            hullRedMesh = BuildMesh(m, "HullRed");

            m = new MB();
            m.Cylinder(new Vector3(0, 0, -0.018f), new Vector3(0, 0, -0.008f), 0.0112f, Vector3.up, 14);
            hullBrassMesh = BuildMesh(m, "HullBrass");

            // Soft lead slug / buckshot pellet seen in a live shell's crimp (used as tip decoration only).
            m = new MB();
            m.Sphere(Vector3.zero, 0.0085f, 10, 6);
            bulletMesh = BuildMesh(m, "Pellet");
        }

        static Mesh BuildMesh(MB mb, string name)
        {
            Mesh mesh = new Mesh();
            mesh.name = name;
            mesh.SetVertices(mb.v);
            mesh.SetNormals(mb.n);
            mesh.SetUVs(0, mb.uv);
            mesh.SetTriangles(mb.tri, 0);
            mesh.RecalculateBounds();
            return mesh;
        }

        static void FitBox(GameObject go, Mesh mesh, Vector3 offset)
        {
            BoxCollider bc = go.AddComponent<BoxCollider>();
            bc.center = mesh.bounds.center + offset;
            bc.size = mesh.bounds.size;
        }

        public static void Spawn(Vector3 pos, Quaternion rot, Vector3 vel, CasingKind kind)
        {
            if (!inited) return;
            // Recycle the oldest casing when the cap is reached.
            while (live.Count >= MaxLive)
            {
                Casing old = live[0];
                live.RemoveAt(0);
                if (old != null) Object.Destroy(old.gameObject);
            }

            GameObject go = new GameObject("Casing_" + kind);
            go.transform.SetParent(root, false);
            go.transform.SetPositionAndRotation(pos, rot);
            go.layer = Layers.Shell;
            Rigidbody rb = go.AddComponent<Rigidbody>();
            rb.mass = kind == CasingKind.PistolBrass || kind == CasingKind.RifleBrass ? 0.008f : 0.045f;
            rb.drag = 0.05f;
            rb.angularDrag = 0.6f;
            rb.collisionDetectionMode = CollisionDetectionMode.Discrete;
            rb.interpolation = RigidbodyInterpolation.Interpolate;

            if (kind == CasingKind.PistolBrass || kind == CasingKind.RifleBrass)
            {
                Mesh mesh = kind == CasingKind.PistolBrass ? pistolMesh : rifleMesh;
                MeshFilter mf = go.AddComponent<MeshFilter>(); mf.sharedMesh = mesh;
                MeshRenderer mr = go.AddComponent<MeshRenderer>(); mr.sharedMaterial = MatLib.Brass;
                mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                FitBox(go, mesh, Vector3.zero);
            }
            else
            {
                // Root carries the red hull, child carries the brass base.
                MeshFilter mf = go.AddComponent<MeshFilter>(); mf.sharedMesh = hullRedMesh;
                MeshRenderer mr = go.AddComponent<MeshRenderer>(); mr.sharedMaterial = kind == CasingKind.SpentHull ? MatLib.HullRed : MatLib.HullRed;
                mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                GameObject b = new GameObject("Base");
                b.transform.SetParent(go.transform, false);
                MeshFilter bmf = b.AddComponent<MeshFilter>(); bmf.sharedMesh = hullBrassMesh;
                MeshRenderer bmr = b.AddComponent<MeshRenderer>(); bmr.sharedMaterial = MatLib.HullBrass;
                bmr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                BoxCollider bc = go.AddComponent<BoxCollider>();
                bc.center = new Vector3(0f, 0f, 0.016f);
                bc.size = new Vector3(0.023f, 0.023f, 0.068f);
                rb.centerOfMass = new Vector3(0, 0, 0.008f);
            }

            Casing c = go.AddComponent<Casing>();
            live.Add(c);
            rb.velocity = vel;
            rb.angularVelocity = Random.insideUnitSphere * 9f;
        }

        public static void Remove(Casing c)
        {
            live.Remove(c);
            if (c != null) Object.Destroy(c.gameObject);
        }

        public static void ClearAll()
        {
            for (int i = 0; i < live.Count; i++) if (live[i] != null) Object.Destroy(live[i].gameObject);
            live.Clear();
        }
    }

    public class Casing : MonoBehaviour
    {
        float life = 22f;
        float tinkCooldown;

        void Update()
        {
            life -= Time.deltaTime;
            tinkCooldown -= Time.deltaTime;
            if (life <= 0f) Casings.Remove(this);
        }

        void OnCollisionEnter(Collision c)
        {
            if (tinkCooldown > 0f || c.contactCount == 0) return;
            float v = c.relativeVelocity.magnitude;
            if (v < 0.5f) return;
            tinkCooldown = 0.11f;
            Sfx.PlayVar(Sfx.CasingTink, transform.position, Mathf.Clamp01(0.2f + v * 0.12f), 1f, 0.14f);
        }
    }
}
