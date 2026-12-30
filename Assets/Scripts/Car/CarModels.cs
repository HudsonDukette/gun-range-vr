using System;
using UnityEngine;

namespace GunRange
{
    /// <summary>Materials for the sports car (all created at runtime, PBR + clear coat).</summary>
    public static class CarLib
    {
        public static Material Paint, Trim, Glass, Rim, RimDark, Tire, Tread, Disc, Caliper, Leather, Tan, Headlight, Taillight, Under, Screen, Mirror;
        static bool inited;

        public static void Init()
        {
            if (inited) return;
            inited = true;

            // Candy red metallic paint with a clear coat pass (MatLib.Coat) on top.
            Paint = MatLib.Pbr("CarPaint", new Color(0.62f, 0.035f, 0.030f), 0.78f, 0.86f);
            Trim = MatLib.Pbr("CarTrim", new Color(0.028f, 0.030f, 0.034f), 0.40f, 0.52f);
            Rim = MatLib.Pbr("CarRim", new Color(0.60f, 0.62f, 0.66f), 1.0f, 0.86f);
            RimDark = MatLib.Pbr("CarRimDark", new Color(0.075f, 0.08f, 0.09f), 0.90f, 0.66f);
            Tire = MatLib.Pbr("CarTire", new Color(0.032f, 0.032f, 0.035f), 0.0f, 0.22f);
            Tread = MatLib.Pbr("CarTread", new Color(0.018f, 0.018f, 0.020f), 0.0f, 0.12f);
            Disc = MatLib.Pbr("BrakeDisc", new Color(0.34f, 0.34f, 0.36f), 1.0f, 0.42f);
            Caliper = MatLib.Pbr("Caliper", new Color(0.92f, 0.74f, 0.04f), 0.3f, 0.64f);
            Leather = MatLib.Pbr("CarLeather", new Color(0.045f, 0.042f, 0.040f), 0.0f, 0.44f);
            Tan = MatLib.Pbr("CarTan", new Color(0.44f, 0.25f, 0.12f), 0.0f, 0.46f);
            Headlight = MatLib.Emissive("Headlight", new Color(0.86f, 0.93f, 1.0f), 4.2f);
            Taillight = MatLib.Emissive("Taillight", new Color(1.0f, 0.06f, 0.04f), 3.6f);
            Under = MatLib.Pbr("CarUnder", new Color(0.02f, 0.02f, 0.022f), 0.0f, 0.15f);
            Screen = MatLib.Emissive("CarScreen", new Color(0.15f, 0.55f, 1.0f), 1.9f);
            Mirror = MatLib.Pbr("CarMirror", new Color(0.75f, 0.78f, 0.82f), 1.0f, 0.90f);

            Shader glassShader = Resources.Load<Shader>("Shaders/CarGlass");
            if (glassShader == null) glassShader = Shader.Find("GunRange/CarGlass");
            if (glassShader != null)
            {
                Glass = new Material(glassShader);
                Glass.name = "CarGlass";
                Glass.SetColor("_Color", new Color(0.015f, 0.020f, 0.028f, 0.56f));
                Glass.SetFloat("_FresnelPower", 3.0f);
                Glass.SetFloat("_Reflectivity", 1.35f);
                Glass.SetFloat("_Alpha", 0.60f);
            }
            else
            {
                Glass = MatLib.Pbr("CarGlassFallback", new Color(0.02f, 0.025f, 0.03f), 0.6f, 0.92f);
            }
        }
    }

    /// <summary>
    /// Builds the sports car: sculpted coupe body loft, tinted greenhouse, roof, pillars, doors, hood,
    /// engine cover, lights, grille, diffuser, exhausts, splitter, mirrors, interior, wheels (tires with
    /// tread blocks, 10-spoke rims, brake discs and calipers) and the 4 WheelColliders.
    /// Car space: origin on the ground at the centre, +Z = front, +X = right, +Y = up.
    /// </summary>
    public static class CarModels
    {
        const float TrackF = 0.82f, TrackR = 0.82f;
        const float AxleF = 1.34f, AxleR = -1.32f;
        const float RadiusF = 0.345f, RadiusR = 0.355f;
        const float WidthF = 0.25f, WidthR = 0.30f;

        // ------------------------------------------------------------------ small helpers

        static GameObject AddSimple(string name, Transform parent, Material mat, Action<MB> build, bool collider = true)
        {
            MB mb = new MB();
            build(mb);
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            Mesh mesh = new Mesh();
            mesh.name = name;
            if (mb.v.Count > 65000) mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
            mesh.SetVertices(mb.v);
            mesh.SetNormals(mb.n);
            mesh.SetUVs(0, mb.uv);
            mesh.SetTriangles(mb.tri, 0);
            mesh.RecalculateBounds();
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            go.AddComponent<MeshRenderer>().sharedMaterials = new[] { mat };
            if (collider)
            {
                BoxCollider bc = go.AddComponent<BoxCollider>();
                bc.center = mesh.bounds.center;
                bc.size = mesh.bounds.size;
            }
            return go;
        }

        /// <summary>Painted part with a clear-coat second submesh (same geometry twice).</summary>
        static GameObject AddPainted(string name, Transform parent, Material mat, Action<MB> build, bool collider = true)
        {
            MB a = new MB();
            build(a);
            MB c = new MB();
            build(c);
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            Mesh mesh = new Mesh();
            mesh.name = name;
            var verts = new System.Collections.Generic.List<Vector3>(a.v);
            var norms = new System.Collections.Generic.List<Vector3>(a.n);
            var uvs = new System.Collections.Generic.List<Vector2>(a.uv);
            int off = verts.Count;
            verts.AddRange(c.v); norms.AddRange(c.n); uvs.AddRange(c.uv);
            var tris1 = new System.Collections.Generic.List<int>(c.tri.Count);
            for (int i = 0; i < c.tri.Count; i++) tris1.Add(c.tri[i] + off);
            if (verts.Count > 65000) mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
            mesh.SetVertices(verts);
            mesh.SetNormals(norms);
            mesh.SetUVs(0, uvs);
            mesh.subMeshCount = 2;
            mesh.SetTriangles(a.tri, 0);
            mesh.SetTriangles(tris1, 1);
            mesh.RecalculateBounds();
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            go.AddComponent<MeshRenderer>().sharedMaterials = new[] { mat, MatLib.Coat };
            if (collider)
            {
                BoxCollider bc = go.AddComponent<BoxCollider>();
                bc.center = mesh.bounds.center;
                bc.size = mesh.bounds.size;
            }
            return go;
        }

        static GameObject Group(string name, Transform parent, Vector3 localPos)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            return go;
        }

        static void OBox(MB mb, Vector3 center, Vector3 size, Vector3 euler)
        {
            mb.SetFrame(center, Quaternion.Euler(euler));
            mb.Box(Vector3.zero, size);
            mb.ResetFrame();
        }

        // ------------------------------------------------------------------ build

        public static CarController Build(Transform world, Vector3 position, Quaternion rotation)
        {
            CarLib.Init();

            GameObject root = new GameObject("SportsCar");
            root.transform.SetParent(world, false);
            root.transform.SetPositionAndRotation(position, rotation);
            Rigidbody rb = root.AddComponent<Rigidbody>();
            rb.mass = 1350f;
            rb.drag = 0.04f;
            rb.angularDrag = 0.5f;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode.Discrete;
            Transform car = root.transform;

            BuildBody(car);
            BuildGreenhouse(car);
            CarPanel[] panels = new CarPanel[4];
            panels[0] = BuildDoor(car, -1);
            panels[1] = BuildDoor(car, 1);
            panels[2] = BuildHood(car);
            panels[3] = BuildEngineCover(car);
            BuildTrim(car);
            BuildInterior(car);
            BuildArches(car);

            // ---------------- wheels + WheelColliders ----------------
            CarController cc = root.AddComponent<CarController>();
            cc.body = rb;
            cc.panels = panels;
            cc.wheels = new WheelCollider[4];
            cc.wheelVisuals = new Transform[4];
            cc.wheelBaseRot = new Quaternion[4];

            float[] xs = { -TrackF, TrackF, -TrackR, TrackR };
            float[] zs = { AxleF, AxleF, AxleR, AxleR };
            float[] rs = { RadiusF, RadiusF, RadiusR, RadiusR };
            float[] ws = { WidthF, WidthF, WidthR, WidthR };
            string[] names = { "FL", "FR", "RL", "RR" };
            for (int i = 0; i < 4; i++)
            {
                bool right = xs[i] > 0f;
                Transform visual = BuildWheel(car, "Wheel_" + names[i], new Vector3(xs[i], rs[i], zs[i]), right, rs[i], ws[i]);
                cc.wheelVisuals[i] = visual;
                cc.wheelBaseRot[i] = right ? Quaternion.identity : Quaternion.Euler(0f, 180f, 0f);

                GameObject wcGo = new GameObject("WheelCollider_" + names[i]);
                wcGo.transform.SetParent(car, false);
                wcGo.transform.localPosition = new Vector3(xs[i], rs[i] + 0.07f, zs[i]);
                WheelCollider wc = wcGo.AddComponent<WheelCollider>();
                wc.radius = rs[i];
                wc.suspensionDistance = 0.14f;
                wc.mass = 30f;
                wc.wheelDampingRate = 0.25f;
                JointSpring spring = wc.suspensionSpring;
                spring.spring = 52000f;
                spring.damper = 4200f;
                spring.targetPosition = 0.5f;
                wc.suspensionSpring = spring;
                WheelFrictionCurve ff = wc.forwardFriction;
                ff.stiffness = 1.45f;
                ff.extremumSlip = 0.42f;
                ff.extremumValue = 0.90f;
                ff.asymptoteSlip = 0.90f;
                ff.asymptoteValue = 0.72f;
                wc.forwardFriction = ff;
                WheelFrictionCurve sf = wc.sidewaysFriction;
                sf.stiffness = 1.55f;
                sf.extremumSlip = 0.26f;
                sf.extremumValue = 0.95f;
                sf.asymptoteSlip = 0.55f;
                sf.asymptoteValue = 0.78f;
                wc.sidewaysFriction = sf;
                cc.wheels[i] = wc;
            }

            PartFactory.SetLayer(root, Layers.Prop);
            // Wheel probes keep their bullet-only layer (this also removes them from the car's physics compound).
            for (int i = 0; i < 4; i++) PartFactory.SetLayer(cc.wheelVisuals[i].gameObject, Layers.CarProbe);
            cc.Init();
            return cc;
        }

        // ------------------------------------------------------------------ key fob (pickup item)

        /// <summary>Small glossy key fob that the player grabs to remote-drive the car. Lies on the bench.</summary>
        public static CarKeyItem BuildKeyFob(Transform parent, Vector3 localPos, Quaternion localRot)
        {
            CarLib.Init();
            GameObject go = new GameObject("CarKeyFob");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localRotation = localRot;

            Rigidbody rb = go.AddComponent<Rigidbody>();
            rb.mass = 0.09f;
            rb.drag = 0.3f;
            rb.angularDrag = 0.8f;

            AddPainted("FobBody", go.transform, CarLib.RimDark, mb =>
            {
                mb.Box(new Vector3(0f, 0f, 0f), new Vector3(0.046f, 0.016f, 0.088f));
                mb.Box(new Vector3(0f, 0f, 0.048f), new Vector3(0.026f, 0.012f, 0.016f));
            });
            AddSimple("FobButton", go.transform, CarLib.Taillight, mb =>
            {
                mb.Box(new Vector3(0f, 0.009f, 0.018f), new Vector3(0.022f, 0.004f, 0.022f));
            }, false);
            AddSimple("FobStrip", go.transform, MatLib.Chrome, mb =>
            {
                mb.Box(new Vector3(0f, 0.0085f, -0.022f), new Vector3(0.030f, 0.003f, 0.006f));
            }, false);

            CarKeyItem key = go.AddComponent<CarKeyItem>();
            key.rb = rb;
            BoxCollider bc = go.AddComponent<BoxCollider>();
            bc.center = new Vector3(0f, 0f, 0.004f);
            bc.size = new Vector3(0.048f, 0.020f, 0.104f);

            GrabPoint gp = go.AddComponent<GrabPoint>();
            gp.kind = GrabKind.CarKey;
            gp.gun = null;
            gp.carKey = key;
            gp.followObject = go;
            gp.radius = 0.075f;
            gp.priority = 1.3f;
            gp.handMask = 3;
            key.grabPoint = gp;
            PartFactory.SetLayer(go, Layers.Item);
            return key;
        }

        // ------------------------------------------------------------------ body

        // Right-side profile of one body cross-section: 6 (x, y) pairs + top centre y.
        static Vector3[] BodySec(float z, float[] d)
        {
            Vector3[] p = new Vector3[13];
            for (int i = 0; i < 6; i++) p[i] = new Vector3(d[i * 2], d[i * 2 + 1], z);
            p[6] = new Vector3(0f, d[12], z);
            for (int i = 0; i < 6; i++) p[7 + i] = new Vector3(-d[(5 - i) * 2], d[(5 - i) * 2 + 1], z);
            return p;
        }

        static void BuildBody(Transform car)
        {
            float[][] data =
            {
                // z,     b0x,  b0y,   b1x,  b1y,   b2x,  b2y,   b3x,  b3y,   b4x,  b4y,   b5x,  b5y,   topC
                new float[] { -2.25f, 0.50f, 0.30f, 0.70f, 0.34f, 0.82f, 0.46f, 0.86f, 0.62f, 0.86f, 0.80f, 0.74f, 0.895f, 0.905f },
                new float[] { -2.10f, 0.62f, 0.18f, 0.82f, 0.24f, 0.92f, 0.42f, 0.94f, 0.62f, 0.93f, 0.85f, 0.80f, 0.925f, 0.945f },
                new float[] { -1.74f, 0.66f, 0.14f, 0.84f, 0.22f, 0.945f, 0.44f, 0.955f, 0.66f, 0.945f, 0.88f, 0.84f, 0.945f, 0.965f },
                new float[] { -1.66f, 0.65f, 0.14f, 0.70f, 0.22f, 0.72f, 0.44f, 0.74f, 0.68f, 0.965f, 0.80f, 0.85f, 0.948f, 0.968f },
                new float[] { -1.32f, 0.65f, 0.14f, 0.70f, 0.22f, 0.72f, 0.44f, 0.74f, 0.69f, 0.970f, 0.81f, 0.85f, 0.950f, 0.970f },
                new float[] { -0.98f, 0.65f, 0.14f, 0.70f, 0.22f, 0.72f, 0.44f, 0.74f, 0.68f, 0.965f, 0.80f, 0.85f, 0.948f, 0.968f },
                new float[] { -0.88f, 0.66f, 0.14f, 0.85f, 0.22f, 0.925f, 0.44f, 0.935f, 0.66f, 0.930f, 0.88f, 0.83f, 0.945f, 0.965f },
                new float[] { 0.00f, 0.70f, 0.13f, 0.875f, 0.22f, 0.910f, 0.46f, 0.905f, 0.70f, 0.890f, 0.885f, 0.80f, 0.935f, 0.955f },
                new float[] { 0.62f, 0.70f, 0.13f, 0.875f, 0.22f, 0.905f, 0.46f, 0.900f, 0.68f, 0.885f, 0.865f, 0.80f, 0.905f, 0.925f },
                new float[] { 0.90f, 0.67f, 0.14f, 0.86f, 0.22f, 0.945f, 0.44f, 0.950f, 0.64f, 0.925f, 0.83f, 0.82f, 0.86f, 0.875f },
                new float[] { 1.00f, 0.65f, 0.14f, 0.70f, 0.22f, 0.72f, 0.44f, 0.74f, 0.67f, 0.965f, 0.775f, 0.83f, 0.815f, 0.83f },
                new float[] { 1.34f, 0.65f, 0.14f, 0.70f, 0.22f, 0.72f, 0.44f, 0.74f, 0.67f, 0.975f, 0.78f, 0.83f, 0.82f, 0.835f },
                new float[] { 1.68f, 0.65f, 0.14f, 0.70f, 0.22f, 0.72f, 0.44f, 0.74f, 0.66f, 0.965f, 0.71f, 0.83f, 0.735f, 0.75f },
                new float[] { 1.80f, 0.64f, 0.15f, 0.82f, 0.22f, 0.930f, 0.42f, 0.935f, 0.58f, 0.900f, 0.70f, 0.78f, 0.70f, 0.715f },
                new float[] { 2.10f, 0.52f, 0.20f, 0.72f, 0.26f, 0.860f, 0.40f, 0.860f, 0.50f, 0.820f, 0.565f, 0.70f, 0.565f, 0.578f },
                new float[] { 2.25f, 0.42f, 0.28f, 0.60f, 0.32f, 0.740f, 0.38f, 0.740f, 0.44f, 0.700f, 0.465f, 0.58f, 0.465f, 0.475f },
            };
            Vector3[][] secs = new Vector3[data.Length][];
            for (int i = 0; i < data.Length; i++)
            {
                float[] row = data[i];
                float[] d = new float[13];
                Array.Copy(row, 1, d, 0, 13);
                secs[i] = BodySec(row[0], d);
            }

            // Main lower body (painted, clear coated). Colliders are added as boxes below so the
            // doors, hood and engine cover keep their own reachable colliders.
            GameObject body = AddPainted("Body", car, CarLib.Paint, mb =>
            {
                mb.Loft(secs, true, true, true, true);
            }, false);
            AddSimple("Underbody", car, CarLib.Under, mb =>
            {
                mb.Box(new Vector3(0f, 0.115f, 0f), new Vector3(1.56f, 0.030f, 3.86f));
            }, false);

            // Body colliders: nose, cabin core, tail. Doors sit outside the core in X.
            // The nose box top stays below the hood colliders so shots from above land on the hood.
            PartFactory.AddBox(body, new Vector3(0f, 0.42f, 1.47f), new Vector3(1.84f, 0.56f, 1.48f));
            PartFactory.AddBox(body, new Vector3(0f, 0.50f, 0.00f), new Vector3(1.70f, 0.80f, 1.36f));
            PartFactory.AddBox(body, new Vector3(0f, 0.50f, -1.46f), new Vector3(1.84f, 0.80f, 1.48f));
        }

        static void BuildGreenhouse(Transform car)
        {
            // Tinted glass shell (open loft, no bottom).
            float[][] g =
            {
                // z,    wBase, yBase,  wMid,  yMid,   wRoof, yRoof,  topC
                new float[] { 0.70f, 0.800f, 0.905f, 0.755f, 0.915f, 0.700f, 0.925f, 0.930f },
                new float[] { 0.42f, 0.815f, 0.925f, 0.740f, 1.030f, 0.620f, 1.165f, 1.185f },
                new float[] { 0.08f, 0.825f, 0.940f, 0.730f, 1.090f, 0.600f, 1.235f, 1.262f },
                new float[] { -0.42f, 0.845f, 0.945f, 0.740f, 1.100f, 0.600f, 1.245f, 1.272f },
                new float[] { -0.86f, 0.865f, 0.945f, 0.755f, 1.080f, 0.565f, 1.205f, 1.225f },
                new float[] { -1.30f, 0.865f, 0.955f, 0.740f, 1.010f, 0.490f, 1.065f, 1.075f },
                new float[] { -1.72f, 0.830f, 0.965f, 0.660f, 0.975f, 0.420f, 0.975f, 0.980f },
            };
            Vector3[][] secs = new Vector3[g.Length][];
            for (int i = 0; i < g.Length; i++)
            {
                float[] r = g[i];
                float z = r[0];
                secs[i] = new[]
                {
                    new Vector3(r[1], r[2], z), new Vector3(r[3], r[4], z), new Vector3(r[5], r[6], z),
                    new Vector3(0f, r[7], z),
                    new Vector3(-r[5], r[6], z), new Vector3(-r[3], r[4], z), new Vector3(-r[1], r[2], z)
                };
            }
            AddSimple("Glass", car, CarLib.Glass, mb => mb.Loft(secs, false, false, false, true));

            // Painted roof skin over the glass.
            float[][] rf =
            {
                // z,    w,     yEdge,  top
                new float[] { 0.16f, 0.565f, 1.232f, 1.268f },
                new float[] { -0.20f, 0.590f, 1.248f, 1.284f },
                new float[] { -0.52f, 0.585f, 1.246f, 1.282f },
                new float[] { -0.84f, 0.540f, 1.205f, 1.238f },
            };
            Vector3[][] rsecs = new Vector3[rf.Length][];
            for (int i = 0; i < rf.Length; i++)
            {
                float[] r = rf[i];
                float z = r[0], w = r[1], y = r[2], top = r[3];
                rsecs[i] = new[]
                {
                    new Vector3(w, y - 0.010f, z), new Vector3(w * 0.75f, y + 0.008f, z), new Vector3(0f, top, z),
                    new Vector3(-w * 0.75f, y + 0.008f, z), new Vector3(-w, y - 0.010f, z), new Vector3(0f, y - 0.022f, z)
                };
            }
            AddPainted("Roof", car, CarLib.Paint, mb => mb.Loft(rsecs, true, true, true, true));

            // A-pillars, B-pillars, rear buttresses, rear view mirror.
            AddPainted("Pillars", car, CarLib.Paint, mb =>
            {
                for (int s = -1; s <= 1; s += 2)
                {
                    mb.Bar(new Vector3(s * 0.790f, 0.925f, 0.66f), new Vector3(s * 0.565f, 1.238f, 0.16f), 0.060f, 0.048f, 0.014f, Vector3.up);
                    mb.Bar(new Vector3(s * 0.862f, 0.945f, -0.86f), new Vector3(s * 0.575f, 1.215f, -0.85f), 0.080f, 0.055f, 0.016f, Vector3.forward);
                    mb.Bar(new Vector3(s * 0.550f, 1.205f, -0.86f), new Vector3(s * 0.800f, 0.975f, -1.70f), 0.090f, 0.058f, 0.018f, Vector3.up);
                }
            });
            AddSimple("RearViewMirror", car, CarLib.Trim, mb =>
            {
                mb.Box(new Vector3(0f, 1.172f, 0.07f), new Vector3(0.20f, 0.055f, 0.03f));
            }, false);
            Transform glass = car.Find("Glass");
            if (glass != null) PartFactory.SetShadows(glass.gameObject, false, false);
        }

        // ------------------------------------------------------------------ moving panels

        static CarPanel BuildDoor(Transform car, int side)
        {
            // Hinge at the front edge of the door.
            GameObject go = Group(side < 0 ? "DoorLeft" : "DoorRight", car, new Vector3(side * 0.905f, 0f, 0.60f));
            float th = side * 0.014f;   // slab sits slightly proud of the body skin
            AddPainted("DoorPanel", go.transform, CarLib.Paint, mb =>
            {
                mb.Box(new Vector3(th, 0.545f, -0.69f), new Vector3(0.028f, 0.680f, 1.370f));
                // shoulder crease line (dark) and a sculpted lower scallop edge
                mb.Box(new Vector3(th + side * 0.010f, 0.70f, -0.69f), new Vector3(0.010f, 0.022f, 1.30f));
                mb.Box(new Vector3(th + side * 0.004f, 0.245f, -0.69f), new Vector3(0.020f, 0.060f, 1.28f));
            });
            AddSimple("DoorHandle", go.transform, CarLib.Trim, mb =>
            {
                mb.Box(new Vector3(side * 0.044f, 0.745f, -1.00f), new Vector3(0.016f, 0.030f, 0.15f));
            }, false);
            // Mirror on the door
            AddPainted("MirrorHousing", go.transform, CarLib.Paint, mb =>
            {
                mb.Bar(new Vector3(side * 0.03f, 0.915f, -0.12f), new Vector3(side * 0.115f, 0.965f, -0.19f), 0.080f, 0.100f, 0.026f, Vector3.up);
            }, false);
            AddSimple("MirrorGlass", go.transform, CarLib.Mirror, mb =>
            {
                OBox(mb, new Vector3(side * 0.085f, 0.968f, -0.232f), new Vector3(0.090f, 0.072f, 0.008f), new Vector3(0f, side * 10f, 0f));
            }, false);

            CarPanel p = go.AddComponent<CarPanel>();
            p.label = side < 0 ? "Left door" : "Right door";
            // Right door (side +1) swings its rear edge toward +X -> negative yaw; left door positive yaw.
            p.openEuler = new Vector3(0f, side > 0 ? -62f : 62f, 0f);
            p.holdOpen = 6f;
            return p;
        }

        static CarPanel BuildHood(Transform car)
        {
            // Hinge at the front edge (z = 2.02, y = 0.585).
            GameObject go = Group("Hood", car, new Vector3(0f, 0.585f, 2.02f));
            float[][] h =
            {
                // worldZ, w,     worldY
                new float[] { 2.02f, 0.700f, 0.595f },
                new float[] { 1.80f, 0.776f, 0.727f },
                new float[] { 1.45f, 0.815f, 0.823f },
                new float[] { 1.05f, 0.825f, 0.882f },
                new float[] { 0.70f, 0.800f, 0.940f },
            };
            Vector3[][] secs = new Vector3[h.Length][];
            for (int i = 0; i < h.Length; i++)
            {
                float[] r = h[i];
                float z = r[0] - 2.02f, w = r[1], y = r[2] - 0.585f;
                secs[i] = new[]
                {
                    new Vector3(w, y - 0.024f, z), new Vector3(w * 0.62f, y + 0.004f, z), new Vector3(0f, y + 0.012f, z),
                    new Vector3(-w * 0.62f, y + 0.004f, z), new Vector3(-w, y - 0.024f, z), new Vector3(0f, y - 0.034f, z)
                };
            }
            GameObject hoodMesh = AddPainted("HoodPanel", go.transform, CarLib.Paint, mb => mb.Loft(secs, true, true, true, true), false);
            // Three boxes follow the slope of the hood (local space of the Hood group).
            PartFactory.AddBox(hoodMesh, new Vector3(0f, 0.300f, -1.16f), new Vector3(1.60f, 0.10f, 0.44f));
            PartFactory.AddBox(hoodMesh, new Vector3(0f, 0.215f, -0.69f), new Vector3(1.60f, 0.10f, 0.72f));
            PartFactory.AddBox(hoodMesh, new Vector3(0f, 0.085f, -0.19f), new Vector3(1.52f, 0.10f, 0.44f));
            AddSimple("HoodVents", go.transform, CarLib.Trim, mb =>
            {
                for (int s = -1; s <= 1; s += 2)
                {
                    OBox(mb, new Vector3(s * 0.34f, 0.268f, -0.70f), new Vector3(0.24f, 0.016f, 0.34f), new Vector3(9f, 0f, 0f));
                    OBox(mb, new Vector3(s * 0.34f, 0.272f, -0.70f), new Vector3(0.17f, 0.014f, 0.02f), new Vector3(9f, 0f, 0f));
                }
            }, false);

            CarPanel p = go.AddComponent<CarPanel>();
            p.label = "Hood";
            p.openEuler = new Vector3(46f, 0f, 0f);
            p.holdOpen = 6f;
            return p;
        }

        static CarPanel BuildEngineCover(Transform car)
        {
            // Hinge at the rear edge of the cover (z = -1.70), opens upward at the front.
            GameObject go = Group("EngineCover", car, new Vector3(0f, 0.972f, -1.70f));
            float[][] e =
            {
                // localZ, w
                new float[] { 0.02f, 0.400f },
                new float[] { 0.36f, 0.455f },
                new float[] { 0.70f, 0.420f },
            };
            Vector3[][] secs = new Vector3[e.Length][];
            for (int i = 0; i < e.Length; i++)
            {
                float z = e[i][0], w = e[i][1];
                float y = 0.012f + (z - 0.36f) * 0.01f;
                secs[i] = new[]
                {
                    new Vector3(w, y - 0.014f, z), new Vector3(w, y + 0.004f, z),
                    new Vector3(-w, y + 0.004f, z), new Vector3(-w, y - 0.014f, z)
                };
            }
            AddSimple("EngineGlass", go.transform, CarLib.Glass, mb => mb.Loft(secs, true, true, true, false));
            AddSimple("EngineLouvers", go.transform, CarLib.Trim, mb =>
            {
                for (int i = 0; i < 4; i++)
                    mb.Box(new Vector3(0f, 0.024f, 0.12f + i * 0.15f), new Vector3(0.74f, 0.010f, 0.028f));
            }, false);

            CarPanel p = go.AddComponent<CarPanel>();
            p.label = "Engine cover";
            p.openEuler = new Vector3(-58f, 0f, 0f);
            p.holdOpen = 6f;
            return p;
        }

        // ------------------------------------------------------------------ trim, lights, intakes

        static void BuildTrim(Transform car)
        {
            // Front splitter + side fins
            AddSimple("Splitter", car, CarLib.Trim, mb =>
            {
                mb.Box(new Vector3(0f, 0.105f, 1.99f), new Vector3(1.66f, 0.032f, 0.44f));
                mb.Bar(new Vector3(-0.84f, 0.11f, 2.10f), new Vector3(-0.80f, 0.20f, 2.24f), 0.030f, 0.11f, 0.010f, Vector3.up);
                mb.Bar(new Vector3(0.84f, 0.11f, 2.10f), new Vector3(0.80f, 0.20f, 2.24f), 0.030f, 0.11f, 0.010f, Vector3.up);
            });

            // Grille + side intakes
            AddSimple("Grille", car, CarLib.Trim, mb =>
            {
                mb.Box(new Vector3(0f, 0.305f, 2.240f), new Vector3(0.82f, 0.160f, 0.060f));
                for (int s = -1; s <= 1; s += 2)
                {
                    OBox(mb, new Vector3(s * 0.58f, 0.315f, 2.185f), new Vector3(0.34f, 0.150f, 0.090f), new Vector3(0f, s * 24f, 0f));
                }
            });
            AddSimple("GrilleSlats", car, CarLib.RimDark, mb =>
            {
                for (int i = 0; i < 3; i++)
                    mb.Box(new Vector3(0f, 0.262f + i * 0.043f, 2.272f), new Vector3(0.80f, 0.016f, 0.016f));
                for (int s = -1; s <= 1; s += 2)
                {
                    OBox(mb, new Vector3(s * 0.592f, 0.315f, 2.232f), new Vector3(0.020f, 0.150f, 0.020f), new Vector3(0f, s * 24f, 0f));
                    OBox(mb, new Vector3(s * 0.568f, 0.315f, 2.190f), new Vector3(0.020f, 0.150f, 0.020f), new Vector3(0f, s * 24f, 0f));
                }
            }, false);

            // Headlights: dark housing with two LED strips each
            for (int s = -1; s <= 1; s += 2)
            {
                int side = s;
                AddSimple("HeadlightHousing" + (s < 0 ? "L" : "R"), car, CarLib.Trim, mb =>
                {
                    OBox(mb, new Vector3(side * 0.60f, 0.565f, 2.075f), new Vector3(0.36f, 0.070f, 0.19f), new Vector3(-12f, side * 16f, 0f));
                }, false);
                AddSimple("HeadlightLED" + (s < 0 ? "L" : "R"), car, CarLib.Headlight, mb =>
                {
                    OBox(mb, new Vector3(side * 0.60f, 0.592f, 2.060f), new Vector3(0.33f, 0.020f, 0.15f), new Vector3(-12f, side * 16f, 0f));
                    OBox(mb, new Vector3(side * 0.625f, 0.545f, 2.105f), new Vector3(0.26f, 0.014f, 0.10f), new Vector3(-12f, side * 16f, 0f));
                }, false);
            }

            // Taillight bar + rear accents, diffuser, exhausts, ducktail lip
            AddSimple("TaillightBar", car, CarLib.Taillight, mb =>
            {
                mb.Box(new Vector3(0f, 0.815f, -2.258f), new Vector3(1.56f, 0.050f, 0.030f));
                mb.Box(new Vector3(-0.79f, 0.70f, -2.262f), new Vector3(0.070f, 0.16f, 0.026f));
                mb.Box(new Vector3(0.79f, 0.70f, -2.262f), new Vector3(0.070f, 0.16f, 0.026f));
            }, false);
            AddPainted("Ducktail", car, CarLib.Paint, mb =>
            {
                OBox(mb, new Vector3(0f, 0.930f, -2.185f), new Vector3(1.44f, 0.024f, 0.15f), new Vector3(-12f, 0f, 0f));
            }, false);
            AddSimple("RearValance", car, CarLib.Trim, mb =>
            {
                mb.Box(new Vector3(0f, 0.285f, -2.16f), new Vector3(1.50f, 0.20f, 0.20f));
                for (int i = -2; i <= 2; i++)
                    mb.Box(new Vector3(i * 0.22f, 0.25f, -2.245f), new Vector3(0.022f, 0.15f, 0.16f));
                OBox(mb, new Vector3(-0.60f, 0.50f, -2.24f), new Vector3(0.26f, 0.11f, 0.06f), new Vector3(0f, 0f, 8f));
                OBox(mb, new Vector3(0.60f, 0.50f, -2.24f), new Vector3(0.26f, 0.11f, 0.06f), new Vector3(0f, 0f, -8f));
            });
            AddSimple("Exhaust", car, MatLib.Chrome, mb =>
            {
                float[] ex = { -0.47f, -0.35f, 0.35f, 0.47f };
                for (int i = 0; i < ex.Length; i++)
                {
                    mb.Cylinder(new Vector3(ex[i], 0.345f, -2.19f), new Vector3(ex[i], 0.345f, -2.305f), 0.050f, Vector3.up, 14);
                }
            }, false);
            AddSimple("ExhaustBore", car, MatLib.BlackMatte, mb =>
            {
                float[] ex = { -0.47f, -0.35f, 0.35f, 0.47f };
                for (int i = 0; i < ex.Length; i++)
                    mb.Cylinder(new Vector3(ex[i], 0.345f, -2.305f), new Vector3(ex[i], 0.345f, -2.312f), 0.042f, Vector3.up, 12);
            }, false);

            // Side skirts and rear-haunch scoops
            AddSimple("Skirts", car, CarLib.Trim, mb =>
            {
                for (int s = -1; s <= 1; s += 2)
                {
                    mb.Box(new Vector3(s * 0.885f, 0.155f, -0.08f), new Vector3(0.050f, 0.060f, 1.42f));
                    OBox(mb, new Vector3(s * 0.935f, 0.70f, -1.83f), new Vector3(0.040f, 0.16f, 0.28f), new Vector3(0f, s * 10f, 0f));
                }
            });
            AddSimple("ScoopFins", car, CarLib.RimDark, mb =>
            {
                for (int s = -1; s <= 1; s += 2)
                {
                    OBox(mb, new Vector3(s * 0.955f, 0.70f, -1.78f), new Vector3(0.018f, 0.16f, 0.018f), new Vector3(0f, s * 10f, 0f));
                    OBox(mb, new Vector3(s * 0.948f, 0.70f, -1.86f), new Vector3(0.018f, 0.16f, 0.018f), new Vector3(0f, s * 10f, 0f));
                }
            }, false);
        }

        // ------------------------------------------------------------------ interior (seen through the glass)

        static void BuildInterior(Transform car)
        {
            AddSimple("Dashboard", car, CarLib.Leather, mb =>
            {
                OBox(mb, new Vector3(0f, 0.972f, 0.50f), new Vector3(1.52f, 0.060f, 0.32f), new Vector3(-10f, 0f, 0f));
                OBox(mb, new Vector3(-0.36f, 1.000f, 0.42f), new Vector3(0.36f, 0.070f, 0.16f), new Vector3(-14f, 0f, 0f));
                mb.Box(new Vector3(0f, 0.995f, -0.30f), new Vector3(0.22f, 0.100f, 0.72f));
                for (int s = -1; s <= 1; s += 2)
                {
                    mb.Bar(new Vector3(s * 0.36f, 0.975f, -0.50f), new Vector3(s * 0.36f, 1.085f, -0.66f), 0.44f, 0.11f, 0.040f, Vector3.forward);
                }
            });
            AddSimple("Screen", car, CarLib.Screen, mb =>
            {
                OBox(mb, new Vector3(0f, 1.012f, 0.435f), new Vector3(0.24f, 0.100f, 0.012f), new Vector3(-14f, 0f, 0f));
            }, false);
            AddSimple("SeatInserts", car, CarLib.Tan, mb =>
            {
                for (int s = -1; s <= 1; s += 2)
                {
                    mb.Bar(new Vector3(s * 0.36f, 0.985f, -0.495f), new Vector3(s * 0.36f, 1.085f, -0.645f), 0.22f, 0.125f, 0.030f, Vector3.forward);
                    OBox(mb, new Vector3(s * 0.36f, 1.150f, -0.705f), new Vector3(0.26f, 0.125f, 0.085f), new Vector3(-14f, 0f, 0f));
                }
            }, false);

            // Steering wheel: leather ring, alloy spokes and hub, tilted toward the driver.
            Vector3 wheelCenter = new Vector3(-0.36f, 0.985f, 0.30f);
            Vector3 axis = new Vector3(0f, 0.36f, 0.93f).normalized;
            Quaternion wrot = Quaternion.FromToRotation(Vector3.right, axis);
            AddSimple("SteeringRing", car, CarLib.Leather, mb =>
            {
                mb.SetFrame(wheelCenter, wrot);
                float[] px = new float[8];
                float[] pr = new float[8];
                for (int k = 0; k < 8; k++)
                {
                    float a = Mathf.PI * 2f * k / 8f;
                    px[k] = 0.021f * Mathf.Cos(a);
                    pr[k] = 0.175f + 0.021f * Mathf.Sin(a);
                }
                mb.Revolve(Vector3.zero, px, pr, 28);
                mb.ResetFrame();
            }, false);
            AddSimple("SteeringSpokes", car, CarLib.RimDark, mb =>
            {
                mb.SetFrame(wheelCenter, wrot);
                mb.Cylinder(new Vector3(0.02f, 0f, 0f), new Vector3(0.075f, 0f, 0f), 0.052f, Vector3.up, 12);
                mb.Box(new Vector3(0f, 0.092f, 0f), new Vector3(0.028f, 0.135f, 0.036f));
                mb.Box(new Vector3(0f, -0.092f, 0f), new Vector3(0.028f, 0.135f, 0.036f));
                mb.Box(new Vector3(0f, 0f, 0.092f), new Vector3(0.028f, 0.036f, 0.135f));
                mb.ResetFrame();
            }, false);
            AddSimple("SeatBelt", car, CarLib.Tan, mb =>
            {
                OBox(mb, new Vector3(-0.36f, 1.01f, 0.05f), new Vector3(0.05f, 0.11f, 0.68f), new Vector3(18f, 0f, 0f));
            }, false);
        }

        // ------------------------------------------------------------------ wheel arches

        static void BuildArches(Transform car)
        {
            for (int w = 0; w < 4; w++)
            {
                float zc = w < 2 ? AxleF : AxleR;
                float R = w < 2 ? RadiusF : RadiusR;
                for (int s = -1; s <= 1; s += 2)
                {
                    int side = s;
                    float rIn = R + 0.028f, rOut = R + 0.074f;
                    float xa = side * 0.900f, xb = side * 0.994f;
                    int n = 13;
                    Vector3[][] secs = new Vector3[n][];
                    for (int k = 0; k < n; k++)
                    {
                        float a = Mathf.Deg2Rad * (-10f + k * 200f / (n - 1));
                        float sy = Mathf.Sin(a), cz = Mathf.Cos(a);
                        float yIn = 0.345f + sy * rIn, zIn = zc + cz * rIn;
                        float yOut = 0.345f + sy * rOut, zOut = zc + cz * rOut;
                        secs[k] = new[]
                        {
                            new Vector3(xa, yIn, zIn), new Vector3(xb, yIn, zIn),
                            new Vector3(xb, yOut, zOut), new Vector3(xa, yOut, zOut)
                        };
                    }
                    AddPainted("Arch_" + w + "_" + (side < 0 ? "L" : "R"), car, CarLib.Paint, mb => mb.Loft(secs, true, true, true, false));
                }
            }
        }

        // ------------------------------------------------------------------ wheels

        static Transform BuildWheel(Transform car, string name, Vector3 pos, bool right, float R, float w)
        {
            float rimR = R * 0.70f;
            GameObject root = Group(name, car, pos);

            // Tire: surface of revolution (smooth).
            float[] tpx =
            {
                -0.31f * w, -0.475f * w, -0.50f * w, -0.495f * w, -0.45f * w, -0.36f * w, 0f,
                0.36f * w, 0.45f * w, 0.495f * w, 0.50f * w, 0.475f * w, 0.31f * w, 0.30f * w, -0.30f * w
            };
            float[] tpr =
            {
                rimR, rimR + 0.020f, rimR + 0.048f, R - 0.052f, R - 0.020f, R - 0.004f, R + 0.002f,
                R - 0.004f, R - 0.020f, R - 0.052f, rimR + 0.048f, rimR + 0.020f, rimR, rimR - 0.004f, rimR - 0.004f
            };
            AddSimple("Tire", root.transform, CarLib.Tire, mb => mb.Revolve(Vector3.zero, tpx, tpr, 28), false);

            // Tread blocks (2 rows, center groove between them, 30 around).
            AddSimple("Tread", root.transform, CarLib.Tread, mb =>
            {
                int count = 30;
                for (int i = 0; i < count; i++)
                {
                    float rad = Mathf.PI * 2f * i / count;
                    float aDeg = rad * Mathf.Rad2Deg;
                    Vector3 d = new Vector3(0f, Mathf.Cos(rad), Mathf.Sin(rad));
                    mb.SetFrame(d * (R + 0.002f), Quaternion.Euler(aDeg, 0f, 0f));
                    mb.Box(new Vector3(-w * 0.25f, 0f, 0f), new Vector3(w * 0.44f, 0.016f, 0.064f));
                    mb.Box(new Vector3(w * 0.25f, 0f, 0f), new Vector3(w * 0.44f, 0.016f, 0.064f));
                    mb.ResetFrame();
                }
            }, false);

            // Rim: lip ring, hub, 10 twisted spokes, centre cap (polished alloy + clear coat).
            AddPainted("Rim", root.transform, CarLib.Rim, mb =>
            {
                float[] lpx = { -0.30f * w, 0.36f * w, 0.36f * w, -0.30f * w };
                float[] lpr = { rimR - 0.030f, rimR - 0.030f, rimR + 0.004f, rimR + 0.004f };
                mb.Revolve(Vector3.zero, lpx, lpr, 28);
                mb.Cylinder(new Vector3(0.020f, 0f, 0f), new Vector3(0.36f * w, 0f, 0f), 0.070f, Vector3.up, 16);
                for (int k = 0; k < 10; k++)
                {
                    float a = Mathf.PI * 2f * k / 10f + 0.31f;
                    float b = a + 0.24f;
                    Vector3 d = new Vector3(0f, Mathf.Cos(a), Mathf.Sin(a));
                    Vector3 c = new Vector3(0.30f * w, d.y * 0.143f, d.z * 0.143f);
                    mb.SetFrame(c, Quaternion.Euler(b * Mathf.Rad2Deg, 0f, 0f));
                    mb.Box(Vector3.zero, new Vector3(0.034f, 0.172f, 0.030f));
                    mb.ResetFrame();
                }
                mb.Cylinder(new Vector3(0.36f * w, 0f, 0f), new Vector3(0.36f * w + 0.011f, 0f, 0f), 0.034f, Vector3.up, 12);
            }, false);

            // Brake disc + caliper.
            AddSimple("BrakeDisc", root.transform, CarLib.Disc, mb =>
            {
                mb.Cylinder(new Vector3(-0.015f, 0f, 0f), new Vector3(0.022f, 0f, 0f), 0.165f, Vector3.up, 20);
            }, false);
            AddSimple("Caliper", root.transform, CarLib.Caliper, mb =>
            {
                float a = Mathf.Deg2Rad * 140f;
                Vector3 d = new Vector3(0f, Mathf.Cos(a), Mathf.Sin(a));
                mb.SetFrame(new Vector3(0.036f, d.y * 0.140f, d.z * 0.140f), Quaternion.Euler(140f, 0f, 0f));
                mb.Box(Vector3.zero, new Vector3(0.062f, 0.072f, 0.150f));
                mb.ResetFrame();
            }, false);

            // Bullet probe for the wheel (ignores all physics contacts; raycasts still hit it).
            SphereCollider probe = root.AddComponent<SphereCollider>();
            probe.center = Vector3.zero;
            probe.radius = R * 0.985f;
            PartFactory.SetLayer(root, Layers.CarProbe);
            return root.transform;
        }
    }
}
