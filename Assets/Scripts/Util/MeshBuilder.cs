using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace GunRange
{
    /// <summary>Raw triangle buffer with a few procedural primitives. All coordinates are final.</summary>
    public class MB
    {
        public readonly List<Vector3> v = new List<Vector3>();
        public readonly List<Vector3> n = new List<Vector3>();
        public readonly List<Vector2> uv = new List<Vector2>();
        public readonly List<int> tri = new List<int>();

        static Vector2 DefaultUV(Vector3 p) { return new Vector2(p.x + p.z, p.y + p.z); }

        // Optional local frame: all primitives added while it is set are rotated and moved by it.
        public Quaternion frameRot = Quaternion.identity;
        public Vector3 framePos = Vector3.zero;

        public void SetFrame(Vector3 pos, Quaternion rot) { framePos = pos; frameRot = rot; }
        public void ResetFrame() { framePos = Vector3.zero; frameRot = Quaternion.identity; }

        int Vert(Vector3 p, Vector3 nrm, Vector2 t)
        {
            v.Add(framePos + frameRot * p); n.Add(frameRot * nrm); uv.Add(t);
            return v.Count - 1;
        }

        void AddTri(int a, int b, int c)
        {
            Vector3 cr = Vector3.Cross(v[b] - v[a], v[c] - v[a]);
            if (cr.sqrMagnitude < 1e-14f) return;
            tri.Add(a); tri.Add(b); tri.Add(c);
        }

        /// <summary>Adds a convex flat polygon. Winding is fixed automatically so it faces 'outward'.</summary>
        public void Polygon(Vector3[] pts, Vector3 outward)
        {
            if (pts == null || pts.Length < 3) return;
            outward = outward.sqrMagnitude > 1e-12f ? outward.normalized : Vector3.up;
            Vector3 nn = Vector3.zero;
            for (int i = 0; i < pts.Length; i++) nn += Vector3.Cross(pts[i], pts[(i + 1) % pts.Length]);
            bool reversed = Vector3.Dot(nn, outward) < 0f;
            int b = v.Count;
            for (int i = 0; i < pts.Length; i++) Vert(pts[i], outward, DefaultUV(pts[i]));
            for (int i = 1; i < pts.Length - 1; i++)
            {
                if (!reversed) AddTri(b, b + i, b + i + 1);
                else AddTri(b, b + i + 1, b + i);
            }
        }

        public void SmoothTri(Vector3 p0, Vector3 n0, Vector3 p1, Vector3 n1, Vector3 p2, Vector3 n2, Vector3 outward)
        {
            Vector3 cr = Vector3.Cross(p1 - p0, p2 - p0);
            if (cr.sqrMagnitude < 1e-14f) return;
            int i0 = Vert(p0, n0.normalized, DefaultUV(p0));
            int i1 = Vert(p1, n1.normalized, DefaultUV(p1));
            int i2 = Vert(p2, n2.normalized, DefaultUV(p2));
            if (Vector3.Dot(cr, outward) >= 0f) AddTri(i0, i1, i2);
            else AddTri(i0, i2, i1);
        }

        public void SmoothQuad(Vector3 p0, Vector3 n0, Vector3 p1, Vector3 n1, Vector3 p2, Vector3 n2, Vector3 p3, Vector3 n3, Vector3 outward)
        {
            SmoothTri(p0, n0, p1, n1, p2, n2, outward);
            SmoothTri(p0, n0, p2, n2, p3, n3, outward);
        }

        public void Box(Vector3 c, Vector3 size)
        {
            Vector3 e = size * 0.5f;
            Vector3[] P = new Vector3[8];
            for (int i = 0; i < 8; i++)
                P[i] = c + new Vector3((i & 1) != 0 ? e.x : -e.x, (i & 2) != 0 ? e.y : -e.y, (i & 4) != 0 ? e.z : -e.z);
            Polygon(new[] { P[0], P[4], P[6], P[2] }, Vector3.left);
            Polygon(new[] { P[1], P[3], P[7], P[5] }, Vector3.right);
            Polygon(new[] { P[0], P[1], P[5], P[4] }, Vector3.down);
            Polygon(new[] { P[2], P[6], P[7], P[3] }, Vector3.up);
            Polygon(new[] { P[0], P[2], P[3], P[1] }, Vector3.back);
            Polygon(new[] { P[4], P[5], P[7], P[6] }, Vector3.forward);
        }

        /// <summary>Extrudes a convex 2D loop (local right/up plane) from a to b. Sections must have equal length.</summary>
        public void Extrude(Vector3 a, Vector3 b, Vector2[] secA, Vector2[] secB, bool smooth, Vector3 upHint)
        {
            Vector3 axis = b - a;
            float len = axis.magnitude;
            if (len < 1e-6f) return;
            axis /= len;
            Vector3 up = upHint - axis * Vector3.Dot(upHint, axis);
            if (up.sqrMagnitude < 1e-6f)
            {
                up = Vector3.up - axis * axis.y;
                if (up.sqrMagnitude < 1e-6f) up = Vector3.right - axis * axis.x;
            }
            up.Normalize();
            Vector3 right = Vector3.Cross(up, axis).normalized;

            int cnt = secA.Length;
            Vector3[] w0 = new Vector3[cnt], w1 = new Vector3[cnt];
            Vector2 cA = Vector2.zero, cB = Vector2.zero;
            for (int i = 0; i < cnt; i++)
            {
                w0[i] = a + right * secA[i].x + up * secA[i].y;
                w1[i] = b + right * secB[i].x + up * secB[i].y;
                cA += secA[i]; cB += secB[i];
            }
            cA /= cnt; cB /= cnt;
            Vector3 ctrA = a + right * cA.x + up * cA.y;
            Vector3 ctrB = b + right * cB.x + up * cB.y;

            // End caps (skip if the loop is collapsed to a point, e.g. a cone tip).
            bool aOk = false, bOk = false;
            for (int i = 0; i < cnt; i++)
            {
                if ((w0[i] - ctrA).sqrMagnitude > 1e-10f) aOk = true;
                if ((w1[i] - ctrB).sqrMagnitude > 1e-10f) bOk = true;
            }
            if (aOk) Polygon(w0, -axis);
            if (bOk) Polygon(w1, axis);

            for (int i = 0; i < cnt; i++)
            {
                int j = (i + 1) % cnt;
                Vector3 mid = (w0[i] + w0[j] + w1[i] + w1[j]) * 0.25f;
                Vector3 ctr = (ctrA + ctrB) * 0.5f;
                Vector3 outward = mid - ctr;
                if (outward.sqrMagnitude < 1e-12f) outward = (w0[i] + w0[j]) * 0.5f - ctrA;
                if (smooth)
                {
                    Vector3 n0 = (w0[i] - ctrA).normalized, n1 = (w0[j] - ctrA).normalized;
                    Vector3 n2 = (w1[j] - ctrB).normalized, n3 = (w1[i] - ctrB).normalized;
                    SmoothQuad(w0[i], n0, w0[j], n1, w1[j], n2, w1[i], n3, outward);
                }
                else
                {
                    Polygon(new[] { w0[i], w1[i], w1[j], w0[j] }, outward);
                }
            }
        }

        public static Vector2[] RectSection(float w, float h, float chamfer)
        {
            float hw = w * 0.5f, hh = h * 0.5f;
            float c = Mathf.Clamp(chamfer, 0f, Mathf.Min(hw, hh) * 0.92f);
            if (c <= 0.0002f)
                return new[] { new Vector2(hw, -hh), new Vector2(hw, hh), new Vector2(-hw, hh), new Vector2(-hw, -hh) };
            return new[]
            {
                new Vector2(hw, -hh + c), new Vector2(hw, hh - c), new Vector2(hw - c, hh), new Vector2(-hw + c, hh),
                new Vector2(-hw, hh - c), new Vector2(-hw, -hh + c), new Vector2(-hw + c, -hh), new Vector2(hw - c, -hh)
            };
        }

        public static Vector2[] CircleSection(float r, int seg)
        {
            Vector2[] s = new Vector2[seg];
            for (int i = 0; i < seg; i++)
            {
                float a = Mathf.PI * 2f * i / seg;
                s[i] = new Vector2(Mathf.Cos(a) * r, Mathf.Sin(a) * r);
            }
            return s;
        }

        /// <summary>Chamfered rectangular bar from a to b. upHint gives the 'height' direction.</summary>
        public void Bar(Vector3 a, Vector3 b, float width, float height, float chamfer, Vector3 upHint)
        {
            Vector2[] s = RectSection(width, height, chamfer);
            Extrude(a, b, s, s, false, upHint);
        }

        public void Cylinder(Vector3 a, Vector3 b, float r, Vector3 upHint, int seg = 16)
        {
            Vector2[] s = CircleSection(r, seg);
            Extrude(a, b, s, s, true, upHint);
        }

        public void Frustum(Vector3 a, Vector3 b, float ra, float rb, Vector3 upHint, int seg = 16)
        {
            Extrude(a, b, CircleSection(ra, seg), CircleSection(rb, seg), true, upHint);
        }

        public void Sphere(Vector3 c, float r, int seg = 12, int rings = 8)
        {
            int cols = seg + 1;
            Vector3[,] dirs = new Vector3[rings + 1, cols];
            for (int iy = 0; iy <= rings; iy++)
            {
                float theta = Mathf.PI * iy / rings;
                for (int ix = 0; ix <= seg; ix++)
                {
                    float phi = Mathf.PI * 2f * ix / seg;
                    dirs[iy, ix] = new Vector3(Mathf.Sin(theta) * Mathf.Cos(phi), Mathf.Cos(theta), Mathf.Sin(theta) * Mathf.Sin(phi));
                }
            }
            for (int iy = 0; iy < rings; iy++)
            {
                for (int ix = 0; ix < seg; ix++)
                {
                    Vector3 d00 = dirs[iy, ix], d01 = dirs[iy, ix + 1], d10 = dirs[iy + 1, ix], d11 = dirs[iy + 1, ix + 1];
                    Vector3 outward = d00 + d01 + d10 + d11;
                    if (iy > 0) SmoothTri(c + d00 * r, d00, c + d01 * r, d01, c + d11 * r, d11, outward);
                    if (iy < rings - 1) SmoothTri(c + d00 * r, d00, c + d11 * r, d11, c + d10 * r, d10, outward);
                }
            }
        }

        /// <summary>Unit-style quad in the XY plane centred at c, facing -Z, with 0..1 UVs.</summary>
        public void QuadXY(Vector3 c, float w, float h)
        {
            float hw = w * 0.5f, hh = h * 0.5f;
            Vector3 p0 = c + new Vector3(-hw, -hh, 0f), p1 = c + new Vector3(hw, -hh, 0f), p2 = c + new Vector3(hw, hh, 0f), p3 = c + new Vector3(-hw, hh, 0f);
            int b = v.Count;
            Vert(p0, Vector3.back, new Vector2(0f, 0f));
            Vert(p1, Vector3.back, new Vector2(1f, 0f));
            Vert(p2, Vector3.back, new Vector2(1f, 1f));
            Vert(p3, Vector3.back, new Vector2(0f, 1f));
            AddTri(b, b + 2, b + 1);
            AddTri(b, b + 3, b + 2);
        }

        /// <summary>
        /// Surface of revolution around the X axis through c. The profile is a closed loop of
        /// (x offset along the axis, radius) pairs and is swept through 'seg' steps with smooth normals.
        /// </summary>
        public void Revolve(Vector3 c, float[] px, float[] pr, int seg)
        {
            int m = px.Length;
            float cx = 0f, cr = 0f;
            for (int k = 0; k < m; k++) { cx += px[k]; cr += pr[k]; }
            cx /= m; cr /= m;
            float[] nx = new float[m], nr = new float[m];
            for (int k = 0; k < m; k++)
            {
                int a = (k - 1 + m) % m, b = (k + 1) % m;
                float tx = px[b] - px[a], tr = pr[b] - pr[a];
                float len = Mathf.Sqrt(tx * tx + tr * tr);
                if (len < 1e-9f) len = 1f;
                tx /= len; tr /= len;
                float ox = tr, or = -tx;
                if (ox * (px[k] - cx) + or * (pr[k] - cr) < 0f) { ox = -ox; or = -or; }
                nx[k] = ox; nr[k] = or;
            }
            Vector3 X = Vector3.right;
            for (int i = 0; i < seg; i++)
            {
                float a0 = Mathf.PI * 2f * i / seg, a1 = Mathf.PI * 2f * (i + 1) / seg;
                Vector3 rad0 = new Vector3(0f, Mathf.Cos(a0), Mathf.Sin(a0));
                Vector3 rad1 = new Vector3(0f, Mathf.Cos(a1), Mathf.Sin(a1));
                Vector3 midR = (rad0 + rad1).normalized;
                for (int k = 0; k < m; k++)
                {
                    int k2 = (k + 1) % m;
                    Vector3 p00 = c + X * px[k] + rad0 * pr[k];
                    Vector3 n00 = (X * nx[k] + rad0 * nr[k]).normalized;
                    Vector3 p01 = c + X * px[k] + rad1 * pr[k];
                    Vector3 n01 = (X * nx[k] + rad1 * nr[k]).normalized;
                    Vector3 p11 = c + X * px[k2] + rad1 * pr[k2];
                    Vector3 n11 = (X * nx[k2] + rad1 * nr[k2]).normalized;
                    Vector3 p10 = c + X * px[k2] + rad0 * pr[k2];
                    Vector3 n10 = (X * nx[k2] + rad0 * nr[k2]).normalized;
                    Vector3 outward = X * ((px[k] + px[k2]) * 0.5f - cx) + midR * ((pr[k] + pr[k2]) * 0.5f - cr);
                    SmoothQuad(p00, n00, p10, n10, p11, n11, p01, n01, outward);
                }
            }
        }

        /// <summary>Loft through a list of cross-section loops (all the same length). Great for car bodies.</summary>
        public void Loft(Vector3[][] sections, bool closedLoop, bool capStart, bool capEnd, bool smooth)
        {
            int n = sections.Length;
            if (n < 2) return;
            int m = sections[0].Length;
            int edges = closedLoop ? m : m - 1;
            Vector3[] centers = new Vector3[n];
            for (int i = 0; i < n; i++)
            {
                Vector3 sum = Vector3.zero;
                for (int j = 0; j < m; j++) sum += sections[i][j];
                centers[i] = sum / m;
            }
            // Accumulated smooth normals per (section, point).
            Vector3[][] normals = null;
            if (smooth)
            {
                normals = new Vector3[n][];
                for (int i = 0; i < n; i++) normals[i] = new Vector3[m];
                for (int i = 0; i < n - 1; i++)
                {
                    for (int j = 0; j < edges; j++)
                    {
                        int j2 = (j + 1) % m;
                        Vector3 p00 = sections[i][j], p01 = sections[i][j2], p10 = sections[i + 1][j], p11 = sections[i + 1][j2];
                        Vector3 nn = Vector3.Cross(p11 - p00, p01 - p10);
                        normals[i][j] += nn; normals[i][j2] += nn; normals[i + 1][j] += nn; normals[i + 1][j2] += nn;
                    }
                }
            }
            for (int i = 0; i < n - 1; i++)
            {
                Vector3 ctr = (centers[i] + centers[i + 1]) * 0.5f;
                for (int j = 0; j < edges; j++)
                {
                    int j2 = (j + 1) % m;
                    Vector3 p00 = sections[i][j], p01 = sections[i][j2], p10 = sections[i + 1][j], p11 = sections[i + 1][j2];
                    Vector3 mid = (p00 + p01 + p10 + p11) * 0.25f;
                    Vector3 outward = mid - (centers[i] + centers[i + 1]) * 0.5f;
                    // use a per-point outward direction so non-convex loops still orient correctly
                    Vector3 out0 = mid - (centers[i] + centers[i + 1]) * 0.5f;
                    if (smooth)
                    {
                        Vector3 n00 = normals[i][j].normalized, n01 = normals[i][j2].normalized, n10 = normals[i + 1][j].normalized, n11 = normals[i + 1][j2].normalized;
                        Vector3 avg = n00 + n01 + n10 + n11;
                        if (Vector3.Dot(avg, outward) < 0f) { n00 = -n00; n01 = -n01; n10 = -n10; n11 = -n11; }
                        SmoothQuad(p00, n00, p10, n10, p11, n11, p01, n01, outward.sqrMagnitude > 1e-12f ? outward : out0);
                    }
                    else
                    {
                        Polygon(new[] { p00, p10, p11, p01 }, outward);
                    }
                }
            }
            if (closedLoop)
            {
                if (capStart) Polygon(sections[0], centers[0] - centers[1]);
                if (capEnd) Polygon(sections[n - 1], centers[n - 1] - centers[n - 2]);
            }
        }

        public void Append(MB other, int vertexOffset)
        {
            v.AddRange(other.v); n.AddRange(other.n); uv.AddRange(other.uv);
            for (int i = 0; i < other.tri.Count; i++) tri.Add(other.tri[i] + vertexOffset);
        }
    }

    /// <summary>
    /// A gun / hand / car part built from primitives. Geometry goes into a main submesh and,
    /// optionally, a duplicated "clear coat" submesh that adds the glossy reflection layer.
    /// Coordinates are in the part's local space. Set mirrored=true to mirror across X (left hand).
    /// </summary>
    public class PartMesh
    {
        public readonly MB main = new MB();
        public readonly MB coat = new MB();
        public bool useCoat = true;
        public bool mirrored;

        public void Box(Vector3 c, Vector3 size)
        {
            if (mirrored) { c.x = -c.x; }
            main.Box(c, size);
            if (useCoat) coat.Box(c, size);
        }

        public void Bar(Vector3 a, Vector3 b, float width, float height, float chamfer, Vector3 upHint)
        {
            if (mirrored) { a.x = -a.x; b.x = -b.x; upHint.x = -upHint.x; }
            main.Bar(a, b, width, height, chamfer, upHint);
            if (useCoat) coat.Bar(a, b, width, height, chamfer, upHint);
        }

        public void Cylinder(Vector3 a, Vector3 b, float r, Vector3 upHint, int seg = 16)
        {
            if (mirrored) { a.x = -a.x; b.x = -b.x; upHint.x = -upHint.x; }
            main.Cylinder(a, b, r, upHint, seg);
            if (useCoat) coat.Cylinder(a, b, r, upHint, seg);
        }

        public void Frustum(Vector3 a, Vector3 b, float ra, float rb, Vector3 upHint, int seg = 16)
        {
            if (mirrored) { a.x = -a.x; b.x = -b.x; upHint.x = -upHint.x; }
            main.Frustum(a, b, ra, rb, upHint, seg);
            if (useCoat) coat.Frustum(a, b, ra, rb, upHint, seg);
        }

        public void Sphere(Vector3 c, float r, int seg = 12, int rings = 8)
        {
            if (mirrored) { c.x = -c.x; }
            main.Sphere(c, r, seg, rings);
            if (useCoat) coat.Sphere(c, r, seg, rings);
        }

        /// <summary>Textured quad in the XY plane, facing -Z (used for target faces).</summary>
        public void QuadXY(Vector3 c, float w, float h)
        {
            main.QuadXY(c, w, h);
        }

        /// <summary>Axis aligned box between two corner points.</summary>
        public void BoxBetween(Vector3 min, Vector3 max)
        {
            Vector3 c = (min + max) * 0.5f;
            Vector3 s = max - min;
            Box(c, s);
        }

        public Bounds MainBounds()
        {
            if (main.v.Count == 0) return new Bounds(Vector3.zero, Vector3.zero);
            Bounds b = new Bounds(main.v[0], Vector3.zero);
            for (int i = 1; i < main.v.Count; i++) b.Encapsulate(main.v[i]);
            return b;
        }

        public Mesh Build(string name)
        {
            Mesh mesh = new Mesh();
            mesh.name = name;
            var verts = new List<Vector3>(main.v);
            var norms = new List<Vector3>(main.n);
            var uvs = new List<Vector2>(main.uv);
            bool hasCoat = useCoat && coat.v.Count > 0;
            var tris0 = new List<int>(main.tri);
            List<int> tris1 = null;
            if (hasCoat)
            {
                int off = verts.Count;
                verts.AddRange(coat.v); norms.AddRange(coat.n); uvs.AddRange(coat.uv);
                tris1 = new List<int>(coat.tri.Count);
                for (int i = 0; i < coat.tri.Count; i++) tris1.Add(coat.tri[i] + off);
            }
            if (verts.Count > 65000) mesh.indexFormat = IndexFormat.UInt32;
            mesh.SetVertices(verts);
            mesh.SetNormals(norms);
            mesh.SetUVs(0, uvs);
            mesh.subMeshCount = hasCoat ? 2 : 1;
            mesh.SetTriangles(tris0, 0);
            if (hasCoat) mesh.SetTriangles(tris1, 1);
            mesh.RecalculateBounds();
            return mesh;
        }
    }

    /// <summary>Helpers that turn PartMesh buffers into GameObjects.</summary>
    public static class PartFactory
    {
        /// <summary>
        /// Creates a mesh object under parent. Returns the GameObject.
        /// If addCollider is true a BoxCollider fitted to the mesh bounds is added (in local space).
        /// </summary>
        public static GameObject Create(string name, Transform parent, PartMesh pm, Material mainMat, Material coatMat, bool addCollider = true)
        {
            GameObject go = new GameObject(name);
            if (parent != null) go.transform.SetParent(parent, false);
            Mesh mesh = pm.Build(name);
            MeshFilter mf = go.AddComponent<MeshFilter>();
            mf.sharedMesh = mesh;
            MeshRenderer mr = go.AddComponent<MeshRenderer>();
            if (mesh.subMeshCount > 1 && coatMat != null) mr.sharedMaterials = new[] { mainMat, coatMat };
            else mr.sharedMaterials = new[] { mainMat };
            if (addCollider)
            {
                Bounds b = mesh.bounds;
                BoxCollider bc = go.AddComponent<BoxCollider>();
                bc.center = b.center;
                bc.size = b.size;
            }
            return go;
        }

        public static BoxCollider AddBox(GameObject go, Vector3 center, Vector3 size)
        {
            BoxCollider bc = go.AddComponent<BoxCollider>();
            bc.center = center;
            bc.size = size;
            return bc;
        }

        /// <summary>Creates a child transform marker (no renderer, no collider).</summary>
        public static Transform Marker(string name, Transform parent, Vector3 localPos, Quaternion? localRot = null)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localRotation = localRot ?? Quaternion.identity;
            return go.transform;
        }

        /// <summary>Layer helper: sets the layer on a hierarchy.</summary>
        public static void SetLayer(GameObject go, int layer)
        {
            go.layer = layer;
            foreach (Transform t in go.transform) SetLayer(t.gameObject, layer);
        }

        public static void SetShadows(GameObject go, bool cast, bool receive)
        {
            foreach (Renderer r in go.GetComponentsInChildren<Renderer>(true))
            {
                r.shadowCastingMode = cast ? ShadowCastingMode.On : ShadowCastingMode.Off;
                r.receiveShadows = receive;
            }
        }
    }
}
