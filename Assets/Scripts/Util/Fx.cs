using System.Collections.Generic;
using UnityEngine;

namespace GunRange
{
    /// <summary>Muzzle flashes, flash light, tracers and bullet-hole decals.</summary>
    public static class Fx
    {
        static Transform root;
        static Mesh quadMesh;              // unit quad facing -Z, centred at origin
        static readonly List<FlashInstance> flashes = new List<FlashInstance>();
        static Light flashLight;
        static float lightUntil;
        static readonly List<HoleInstance> holes = new List<HoleInstance>();
        static readonly List<LineRenderer> tracers = new List<LineRenderer>();
        static readonly List<float> tracerUntil = new List<float>();
        static int tracerNext;
        static Mesh[] tracerMeshes;        // not used, kept simple
        static bool inited;
        const int MaxHoles = 80;
        const float HoleLife = 25f;

        class FlashInstance
        {
            public Transform t;
            public float until;
        }

        class HoleInstance
        {
            public Transform t;
            public float until;
        }

        static Mesh MakeQuad()
        {
            MB mb = new MB();
            Vector3[] p = { new Vector3(-0.5f, -0.5f, 0), new Vector3(0.5f, -0.5f, 0), new Vector3(0.5f, 0.5f, 0), new Vector3(-0.5f, 0.5f, 0) };
            Vector3[] n = { Vector3.back, Vector3.back, Vector3.back, Vector3.back };
            // triangles with UVs
            AddQuad(mb, p, n);
            Mesh m = new Mesh();
            m.SetVertices(mb.v); m.SetNormals(mb.n); m.SetUVs(0, mb.uv); m.SetTriangles(mb.tri, 0);
            m.RecalculateBounds();
            return m;
        }

        static void AddQuad(MB mb, Vector3[] p, Vector3[] n)
        {
            for (int i = 0; i < 4; i++)
            {
                mb.v.Add(p[i]); mb.n.Add(n[i]);
                mb.uv.Add(new Vector2(i == 1 || i == 2 ? 1f : 0f, i < 2 ? 0f : 1f));
            }
            mb.tri.Add(0); mb.tri.Add(2); mb.tri.Add(1);
            mb.tri.Add(0); mb.tri.Add(3); mb.tri.Add(2);
        }

        public static void Init(Transform parent)
        {
            if (inited) return;
            inited = true;
            GameObject r = new GameObject("FxRoot");
            if (parent != null) r.transform.SetParent(parent, false);
            root = r.transform;
            quadMesh = MakeQuad();

            GameObject lgo = new GameObject("MuzzleLight");
            lgo.transform.SetParent(root, false);
            flashLight = lgo.AddComponent<Light>();
            flashLight.type = LightType.Point;
            flashLight.range = 9f;
            flashLight.intensity = 0f;
            flashLight.color = new Color(1f, 0.72f, 0.38f);
            flashLight.shadows = LightShadows.None;
            flashLight.enabled = false;

            for (int i = 0; i < 8; i++)
            {
                GameObject tgo = new GameObject("Tracer" + i);
                tgo.transform.SetParent(root, false);
                LineRenderer lr = tgo.AddComponent<LineRenderer>();
                lr.positionCount = 2;
                lr.useWorldSpace = true;
                lr.startWidth = 0.014f;
                lr.endWidth = 0.009f;
                lr.numCapVertices = 0;
                lr.sharedMaterial = MatLib.Tracer;
                lr.startColor = new Color(1f, 0.85f, 0.55f, 1f);
                lr.endColor = new Color(1f, 0.6f, 0.3f, 0.4f);
                lr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                lr.receiveShadows = false;
                lr.enabled = false;
                tracers.Add(lr);
                tracerUntil.Add(0f);
            }
        }

        public static void MuzzleFlash(Vector3 pos, Quaternion rot, float size, bool big)
        {
            if (!inited) return;
            FlashInstance fi = null;
            for (int i = 0; i < flashes.Count; i++)
            {
                if (flashes[i].until <= Time.time) { fi = flashes[i]; break; }
            }
            if (fi == null)
            {
                if (flashes.Count >= 6) fi = flashes[0];
                else
                {
                    GameObject go = new GameObject("Flash");
                    go.transform.SetParent(root, false);
                    fi = new FlashInstance { t = go.transform };
                    flashes.Add(fi);
                    // three crossed quads give a volumetric star from any view angle
                    for (int i = 0; i < 3; i++)
                    {
                        GameObject q = new GameObject("q" + i);
                        q.transform.SetParent(go.transform, false);
                        q.transform.localRotation = Quaternion.Euler(0f, 0f, i * 60f);
                        q.transform.localPosition = Vector3.zero;
                        MeshFilter mf = q.AddComponent<MeshFilter>();
                        mf.sharedMesh = quadMesh;
                        MeshRenderer mr = q.AddComponent<MeshRenderer>();
                        mr.sharedMaterial = MatLib.Flash;
                        mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                        mr.receiveShadows = false;
                    }
                }
            }
            float s = size * (big ? 0.42f : 0.24f) * Random.Range(0.85f, 1.2f);
            fi.t.position = pos + rot * new Vector3(0f, 0f, big ? 0.10f : 0.055f);
            fi.t.rotation = rot * Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
            fi.t.localScale = new Vector3(s, s, s);
            fi.until = Time.time + 0.045f;
            fi.t.gameObject.SetActive(true);

            flashLight.transform.position = pos + rot * Vector3.forward * 0.15f;
            flashLight.intensity = big ? 6.5f : 4.5f;
            flashLight.range = big ? 11f : 7f;
            flashLight.enabled = true;
            lightUntil = Time.time + 0.05f;
        }

        public static void Tracer(Vector3 from, Vector3 to)
        {
            if (!inited || tracers.Count == 0) return;
            int i = tracerNext;
            tracerNext = (tracerNext + 1) % tracers.Count;
            LineRenderer lr = tracers[i];
            lr.SetPosition(0, from);
            lr.SetPosition(1, to);
            lr.enabled = true;
            tracerUntil[i] = Time.time + 0.035f;
        }

        public static void BulletHole(RaycastHit hit)
        {
            if (!inited) return;
            HoleInstance hi = null;
            for (int i = 0; i < holes.Count; i++)
            {
                if (holes[i].until <= Time.time) { hi = holes[i]; break; }
            }
            if (hi == null)
            {
                if (holes.Count >= MaxHoles) { hi = holes[0]; }
                else
                {
                    GameObject go = new GameObject("BulletHole");
                    go.transform.SetParent(root, false);
                    MeshFilter mf = go.AddComponent<MeshFilter>();
                    mf.sharedMesh = quadMesh;
                    MeshRenderer mr = go.AddComponent<MeshRenderer>();
                    mr.sharedMaterial = MatLib.Hole;
                    mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                    mr.receiveShadows = false;
                    hi = new HoleInstance { t = go.transform };
                    holes.Add(hi);
                }
            }
            hi.t.SetParent(hit.collider.transform, true);
            hi.t.position = hit.point + hit.normal * 0.004f;
            hi.t.rotation = Quaternion.LookRotation(-hit.normal) * Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
            float s = Random.Range(0.022f, 0.034f);
            hi.t.localScale = new Vector3(s, s, s);
            hi.until = Time.time + HoleLife;
            hi.t.gameObject.SetActive(true);
        }

        public static void ClearHoles()
        {
            for (int i = 0; i < holes.Count; i++)
            {
                if (holes[i].t != null) holes[i].t.gameObject.SetActive(false);
                holes[i].until = 0f;
            }
        }

        public static void Update()
        {
            if (!inited) return;
            float now = Time.time;
            for (int i = 0; i < flashes.Count; i++)
            {
                if (flashes[i].until <= now && flashes[i].t.gameObject.activeSelf) flashes[i].t.gameObject.SetActive(false);
            }
            if (flashLight.enabled && lightUntil <= now) flashLight.enabled = false;
            for (int i = 0; i < holes.Count; i++)
            {
                if (holes[i].until <= now && holes[i].t != null && holes[i].t.gameObject.activeSelf && holes[i].until != 0f)
                {
                    holes[i].t.gameObject.SetActive(false);
                    holes[i].t.SetParent(root, false);
                }
            }
            for (int i = 0; i < tracers.Count; i++)
            {
                if (tracers[i].enabled && tracerUntil[i] <= now) tracers[i].enabled = false;
            }
        }
    }
}
