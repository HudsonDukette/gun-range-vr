using UnityEngine;

namespace GunRange
{
    /// <summary>
    /// Procedural firearm models. Every part (frame, slide, barrel, trigger, hammer, magazine, sights,
    /// rails, stock, pump, shell tube, charging handle, ...) is built from code with real colliders and
    /// metallic PBR materials. Gun local space: +Z = muzzle direction, +Y = up, +X = right.
    /// </summary>
    public static partial class GunModels
    {
        static Font builtinFont;
        static bool fontTried;

        public static Font BuiltinFont
        {
            get
            {
                if (!fontTried)
                {
                    fontTried = true;
                    builtinFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                }
                return builtinFont;
            }
        }

        // ------------------------------------------------------------------ helpers

        public static Quaternion HandRot(Vector3 backOfHandZ, Vector3 fingersY)
        {
            return Quaternion.LookRotation(backOfHandZ.normalized, fingersY.normalized);
        }

        public static GunController NewGun(string name, GunSpec spec)
        {
            GameObject root = new GameObject(name);
            root.SetActive(false);
            GunController g = root.AddComponent<GunController>();
            g.spec = spec;
            return g;
        }

        public static void FinishGun(GunController g)
        {
            Rigidbody rb = g.transform.gameObject.AddComponent<Rigidbody>();
            rb.mass = g.spec.mass > 0f ? g.spec.mass : (g.spec.kind == GunKind.Pistol ? 1.0f : 3.3f);
            rb.drag = 0.05f;
            rb.angularDrag = 0.8f;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            rb.isKinematic = true;
            g.body = rb;
            PartFactory.SetLayer(g.gameObject, Layers.Gun);
            g.gameObject.SetActive(true);
        }

        public static MovingPart MakePart(Transform root, string name, PartMesh pm, Material mat, Vector3 axis, float travel, bool coat = true)
        {
            pm.useCoat = coat;
            GameObject go = PartFactory.Create(name, root, pm, mat, coat ? MatLib.Coat : null, true);
            MovingPart mp = go.AddComponent<MovingPart>();
            mp.axis = axis;
            mp.travel = travel;
            mp.Init();
            return mp;
        }

        public static GrabPoint AddGrab(Transform parent, string name, Vector3 localPos, GrabKind kind, GunController gun, float radius, int handMask = 3, float priority = 0f)
        {
            GameObject go = new GameObject("Grab_" + name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            GrabPoint gp = go.AddComponent<GrabPoint>();
            gp.kind = kind;
            gp.gun = gun;
            gp.radius = radius;
            gp.handMask = handMask;
            gp.priority = priority;
            if (gun != null) gp.followObject = gun.gameObject;
            return gp;
        }

        public static void DesignPose(GrabPoint gp, Vector3 posRight, Quaternion rotRight, Vector3 posLeft, Quaternion rotLeft)
        {
            gp.handPosRight = posRight; gp.handRotRight = rotRight;
            gp.handPosLeft = posLeft; gp.handRotLeft = rotLeft;
            gp.hasDesignedPose = true;
        }

        public static TextMesh MakeText(Transform parent, string name, Vector3 localPos, Vector3 euler, int fontSize, float charSize, Color color)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localRotation = Quaternion.Euler(euler);
            TextMesh tm = go.AddComponent<TextMesh>();
            tm.fontSize = fontSize;
            tm.characterSize = charSize;
            tm.anchor = TextAnchor.MiddleCenter;
            tm.alignment = TextAlignment.Center;
            tm.color = color;
            tm.richText = false;
            Font f = BuiltinFont;
            if (f != null)
            {
                tm.font = f;
                MeshRenderer mr = go.GetComponent<MeshRenderer>();
                if (mr != null)
                {
                    mr.sharedMaterial = f.material;
                    mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                    mr.receiveShadows = false;
                }
            }
            return tm;
        }

        public static Transform Marker(Transform parent, string name, Vector3 localPos)
        {
            return PartFactory.Marker(name, parent, localPos);
        }

        // ------------------------------------------------------------------ magazines & shells (also used by the range)

        public static GunMagazine MakeMagazine(GunKind kind, int capacity, Transform parent, Vector3 localPos, Quaternion localRot, string name, int rounds = -1, string magId = "", bool straight = false)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localRotation = localRot;

            PartMesh body = new PartMesh();
            PartMesh extra = new PartMesh { useCoat = false };
            Vector3 com;

            if (kind == GunKind.Pistol)
            {
                body.Bar(new Vector3(0, -0.104f, 0.000f), new Vector3(0, -0.004f, 0.000f), 0.024f, 0.034f, 0.004f, Vector3.forward);
                // witness holes / rib
                body.Box(new Vector3(0.0125f, -0.060f, 0.000f), new Vector3(0.002f, 0.070f, 0.012f));
                body.Box(new Vector3(-0.0125f, -0.060f, 0.000f), new Vector3(0.002f, 0.070f, 0.012f));
                extra.Box(new Vector3(0, -0.109f, 0.000f), new Vector3(0.031f, 0.008f, 0.042f));
                // follower + top round
                extra.Box(new Vector3(0, -0.009f, 0.008f), new Vector3(0.018f, 0.005f, 0.014f));
                body.Cylinder(new Vector3(-0.010f, -0.004f, 0.008f), new Vector3(0.010f, -0.004f, 0.008f), 0.0044f, Vector3.forward, 10);
                com = new Vector3(0f, -0.055f, 0f);
            }
            else
            {
                if (straight)
                {
                    body.Bar(new Vector3(0, -0.004f, 0.000f), new Vector3(0, -0.070f, -0.004f), 0.025f, 0.058f, 0.005f, Vector3.forward);
                    body.Bar(new Vector3(0, -0.070f, -0.004f), new Vector3(0, -0.135f, -0.008f), 0.025f, 0.058f, 0.005f, Vector3.forward);
                    body.Bar(new Vector3(0, -0.135f, -0.008f), new Vector3(0, -0.190f, -0.012f), 0.025f, 0.058f, 0.005f, Vector3.forward);
                }
                else
                {
                    body.Bar(new Vector3(0, -0.004f, 0.000f), new Vector3(0, -0.070f, -0.012f), 0.025f, 0.058f, 0.005f, Vector3.forward);
                    body.Bar(new Vector3(0, -0.070f, -0.012f), new Vector3(0, -0.135f, -0.034f), 0.025f, 0.058f, 0.005f, Vector3.forward);
                    body.Bar(new Vector3(0, -0.135f, -0.034f), new Vector3(0, -0.190f, -0.062f), 0.025f, 0.058f, 0.005f, Vector3.forward);
                }
                // ribs and floor plate
                extra.Box(new Vector3(0, -0.198f, -0.067f), new Vector3(0.029f, 0.014f, 0.066f));
                extra.Box(new Vector3(0, -0.006f, 0.010f), new Vector3(0.020f, 0.004f, 0.016f));
                body.Cylinder(new Vector3(-0.011f, -0.003f, 0.014f), new Vector3(0.011f, -0.003f, 0.014f), 0.0045f, Vector3.forward, 10);
                com = new Vector3(0f, -0.090f, -0.030f);
            }

            body.useCoat = true;
            GameObject meshGo = PartFactory.Create("MagBody", go.transform, body, MatLib.DarkSteel, MatLib.Coat, false);
            GameObject extraGo = PartFactory.Create("MagTrim", go.transform, extra, MatLib.Polymer, null, false);

            // one convex box collider over the whole magazine (kept simple so it never clips)
            BoxCollider bc = go.AddComponent<BoxCollider>();
            if (kind == GunKind.Pistol)
            {
                bc.center = new Vector3(0f, -0.055f, 0f);
                bc.size = new Vector3(0.030f, 0.112f, 0.042f);
            }
            else
            {
                bc.center = new Vector3(0f, -0.100f, -0.033f);
                bc.size = new Vector3(0.030f, 0.206f, 0.070f);
            }

            Rigidbody rb = go.AddComponent<Rigidbody>();
            rb.mass = kind == GunKind.Pistol ? 0.30f : 0.45f;
            rb.drag = 0.05f;
            rb.angularDrag = 0.6f;
            rb.isKinematic = true;
            rb.centerOfMass = com;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

            GunMagazine mag = go.AddComponent<GunMagazine>();
            mag.kind = kind;
            mag.magId = magId ?? "";
            mag.capacity = capacity;
            mag.rounds = rounds < 0 ? capacity : Mathf.Clamp(rounds, 0, capacity);
            mag.rb = rb;
            mag.colliders = new[] { (Collider)bc };
            mag.centerOfMassLocal = com;

            GameObject gpGo = new GameObject("Grab_Mag");
            gpGo.transform.SetParent(go.transform, false);
            gpGo.transform.localPosition = kind == GunKind.Pistol ? new Vector3(0f, -0.072f, 0f) : new Vector3(0f, -0.120f, -0.028f);
            GrabPoint gp = gpGo.AddComponent<GrabPoint>();
            gp.kind = GrabKind.Magazine;
            gp.gun = null;
            gp.radius = 0.085f;
            gp.priority = 1f;
            gp.handMask = 3;
            gp.followObject = go;
            gp.magItem = mag;
            mag.grabPoint = gp;
            return mag;
        }

        public static ShellItem MakeShell(Transform parent, Vector3 localPos, Quaternion localRot, string name = "Shell_12ga")
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localRotation = localRot;

            PartMesh hull = new PartMesh { useCoat = false };
            hull.Cylinder(new Vector3(0, 0, 0.0f), new Vector3(0, 0, 0.050f), 0.0102f, Vector3.forward, 14);
            PartFactory.Create("Hull", go.transform, hull, MatLib.HullRed, null, false);

            PartMesh brass = new PartMesh();
            brass.Cylinder(new Vector3(0, 0, -0.010f), new Vector3(0, 0, 0.0f), 0.0112f, Vector3.forward, 14);
            PartFactory.Create("Base", go.transform, brass, MatLib.HullBrass, MatLib.Coat, false);

            PartMesh crimp = new PartMesh { useCoat = false };
            crimp.Frustum(new Vector3(0, 0, 0.048f), new Vector3(0, 0, 0.056f), 0.0102f, 0.0075f, Vector3.forward, 14);
            PartFactory.Create("Crimp", go.transform, crimp, MatLib.HullRed, null, false);

            BoxCollider bc = go.AddComponent<BoxCollider>();
            bc.center = new Vector3(0f, 0f, 0.023f);
            bc.size = new Vector3(0.023f, 0.023f, 0.068f);

            Rigidbody rb = go.AddComponent<Rigidbody>();
            rb.mass = 0.045f;
            rb.drag = 0.05f;
            rb.angularDrag = 0.6f;
            rb.isKinematic = true;
            rb.centerOfMass = new Vector3(0f, 0f, 0.022f);
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

            ShellItem si = go.AddComponent<ShellItem>();
            si.rb = rb;
            si.length = 0.056f;

            GameObject gpGo = new GameObject("Grab_Shell");
            gpGo.transform.SetParent(go.transform, false);
            gpGo.transform.localPosition = new Vector3(0f, 0f, 0.022f);
            GrabPoint gp = gpGo.AddComponent<GrabPoint>();
            gp.kind = GrabKind.Shell;
            gp.gun = null;
            gp.radius = 0.055f;
            gp.priority = 1.2f;
            gp.handMask = 3;
            gp.followObject = go;
            gp.shellItem = si;
            si.grabPoint = gp;
            return si;
        }

        // ------------------------------------------------------------------ PISTOL (Beretta M9 / 92FS style)

    }
}
