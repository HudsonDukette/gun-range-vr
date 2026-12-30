using UnityEngine;

namespace GunRange
{
    /// <summary>
    /// Procedural firearm models. Every part (frame, slide, barrel, trigger, hammer, magazine, sights,
    /// rails, stock, pump, shell tube, charging handle, ...) is built from code with real colliders and
    /// metallic PBR materials. Gun local space: +Z = muzzle direction, +Y = up, +X = right.
    /// </summary>
    public static class GunModels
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

        static Quaternion HandRot(Vector3 backOfHandZ, Vector3 fingersY)
        {
            return Quaternion.LookRotation(backOfHandZ.normalized, fingersY.normalized);
        }

        static GunController NewGun(string name, GunSpec spec)
        {
            GameObject root = new GameObject(name);
            root.SetActive(false);
            GunController g = root.AddComponent<GunController>();
            g.spec = spec;
            return g;
        }

        static void FinishGun(GunController g)
        {
            Rigidbody rb = g.transform.gameObject.AddComponent<Rigidbody>();
            rb.mass = g.spec.kind == GunKind.Pistol ? 1.0f : 3.3f;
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

        static GrabPoint AddGrab(Transform parent, string name, Vector3 localPos, GrabKind kind, GunController gun, float radius, int handMask = 3, float priority = 0f)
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

        static void DesignPose(GrabPoint gp, Vector3 posRight, Quaternion rotRight, Vector3 posLeft, Quaternion rotLeft)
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

        static Transform Marker(Transform parent, string name, Vector3 localPos)
        {
            return PartFactory.Marker(name, parent, localPos);
        }

        // ------------------------------------------------------------------ magazines & shells (also used by the range)

        public static GunMagazine MakeMagazine(GunKind kind, int capacity, Transform parent, Vector3 localPos, Quaternion localRot, string name, int rounds = -1)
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
                body.Bar(new Vector3(0, -0.004f, 0.000f), new Vector3(0, -0.070f, -0.012f), 0.025f, 0.058f, 0.005f, Vector3.forward);
                body.Bar(new Vector3(0, -0.070f, -0.012f), new Vector3(0, -0.135f, -0.034f), 0.025f, 0.058f, 0.005f, Vector3.forward);
                body.Bar(new Vector3(0, -0.135f, -0.034f), new Vector3(0, -0.190f, -0.062f), 0.025f, 0.058f, 0.005f, Vector3.forward);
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

        public static GunController BuildPistol()
        {
            GunSpec spec = new GunSpec
            {
                kind = GunKind.Pistol,
                displayName = "M9 9MM",
                caliber = "9x19",
                fireMode = FireMode.Semi,
                rpm = 420f,
                pellets = 1,
                spreadDeg = 0.30f,
                recoilRot = 6.5f,
                recoilPos = 0.016f,
                recoilYaw = 1.0f,
                recoilRoll = 2.6f,
                haptic = 0.65f,
                muzzleSize = 1.0f,
                bigFlash = false,
                magazineCapacity = 15,
                shotClip = Sfx.ShotPistol
            };
            GunController g = NewGun("Pistol_M9", spec);
            Transform root = g.transform;
            Vector3 gTop = new Vector3(0, -0.030f, 0.006f), gBot = new Vector3(0, -0.118f, -0.020f);
            Vector3 gripDir = (gTop - gBot).normalized;

            // ---------------- Frame ----------------
            PartMesh frame = new PartMesh();
            frame.Bar(new Vector3(0, -0.006f, 0.020f), new Vector3(0, -0.006f, 0.168f), 0.026f, 0.024f, 0.004f, Vector3.up);
            frame.Bar(new Vector3(0, -0.004f, -0.088f), new Vector3(0, -0.004f, 0.020f), 0.028f, 0.020f, 0.004f, Vector3.up);
            frame.Bar(new Vector3(0, 0.002f, -0.112f), new Vector3(0, 0.000f, -0.080f), 0.022f, 0.010f, 0.003f, Vector3.up);
            frame.Bar(new Vector3(0, -0.0185f, 0.040f), new Vector3(0, -0.0185f, 0.158f), 0.020f, 0.008f, 0.002f, Vector3.up);
            for (int i = 0; i < 5; i++) frame.Box(new Vector3(0, -0.0245f, 0.055f + i * 0.021f), new Vector3(0.021f, 0.005f, 0.008f));
            // trigger guard
            frame.Bar(new Vector3(0, -0.014f, 0.070f), new Vector3(0, -0.046f, 0.062f), 0.013f, 0.006f, 0.002f, Vector3.forward);
            frame.Bar(new Vector3(0, -0.046f, 0.062f), new Vector3(0, -0.046f, -0.002f), 0.013f, 0.006f, 0.002f, Vector3.forward);
            // grip core
            frame.Bar(gBot, gTop, 0.046f, 0.036f, 0.009f, Vector3.forward);
            // slide stop lever, takedown lever (left side), lanyard loop
            frame.Box(new Vector3(-0.0148f, 0.001f, -0.004f), new Vector3(0.003f, 0.006f, 0.032f));
            frame.Box(new Vector3(-0.0148f, -0.011f, 0.020f), new Vector3(0.003f, 0.007f, 0.016f));
            frame.Cylinder(new Vector3(0f, -0.128f, -0.020f), new Vector3(0f, -0.128f, -0.028f), 0.006f, Vector3.up, 10);
            PartFactory.Create("Frame", root, frame, MatLib.DarkSteel, MatLib.Coat);

            PartMesh panels = new PartMesh { useCoat = false };
            panels.Bar(gBot + gripDir * 0.014f + Vector3.right * 0.0245f, gTop - gripDir * 0.014f + Vector3.right * 0.0245f, 0.006f, 0.030f, 0.003f, Vector3.forward);
            panels.Bar(gBot + gripDir * 0.014f - Vector3.right * 0.0245f, gTop - gripDir * 0.014f - Vector3.right * 0.0245f, 0.006f, 0.030f, 0.003f, Vector3.forward);
            // front strap and back strap checkering
            for (int i = 0; i < 6; i++)
            {
                Vector3 c = Vector3.Lerp(gBot, gTop, 0.18f + i * 0.13f);
                panels.Box(c + new Vector3(0, 0, 0.0195f), new Vector3(0.020f, 0.004f, 0.004f));
                panels.Box(c - new Vector3(0, 0, 0.0195f), new Vector3(0.020f, 0.004f, 0.004f));
            }
            PartFactory.Create("GripPanels", root, panels, MatLib.GripRubber, null);

            // ---------------- Barrel + recoil spring guide ----------------
            PartMesh barrel = new PartMesh();
            barrel.Cylinder(new Vector3(0f, 0.0155f, -0.020f), new Vector3(0f, 0.0155f, 0.192f), 0.0082f, Vector3.up, 18);
            barrel.Frustum(new Vector3(0f, 0.0155f, 0.186f), new Vector3(0f, 0.0155f, 0.196f), 0.0094f, 0.0090f, Vector3.up, 18);
            PartFactory.Create("Barrel", root, barrel, MatLib.Chrome, MatLib.Coat);
            PartMesh guide = new PartMesh { useCoat = true };
            guide.Cylinder(new Vector3(0f, 0.0025f, -0.005f), new Vector3(0f, 0.0025f, 0.152f), 0.0042f, Vector3.up, 12);
            PartFactory.Create("GuideRod", root, guide, MatLib.StainlessSteel, MatLib.Coat);
            PartMesh bore = new PartMesh { useCoat = false };
            bore.Cylinder(new Vector3(0f, 0.0155f, 0.1955f), new Vector3(0f, 0.0155f, 0.1985f), 0.0045f, Vector3.up, 12);
            PartFactory.Create("Bore", root, bore, MatLib.BlackMatte, null, false);
            // chamber block (visible through the open top)
            PartMesh chamber = new PartMesh();
            chamber.Box(new Vector3(0f, 0.0165f, 0.000f), new Vector3(0.0185f, 0.015f, 0.060f));
            PartFactory.Create("Chamber", root, chamber, MatLib.StainlessSteel, MatLib.Coat);

            // ---------------- Slide (moving) ----------------
            PartMesh slide = new PartMesh();
            slide.Bar(new Vector3(0, 0.007f, -0.085f), new Vector3(0, 0.007f, 0.186f), 0.028f, 0.012f, 0.003f, Vector3.up);
            slide.Bar(new Vector3(0, 0.020f, -0.085f), new Vector3(0, 0.020f, -0.030f), 0.028f, 0.016f, 0.005f, Vector3.up);
            slide.Bar(new Vector3(0, 0.020f, 0.112f), new Vector3(0, 0.020f, 0.186f), 0.028f, 0.016f, 0.005f, Vector3.up);
            slide.BoxBetween(new Vector3(0.0075f, 0.012f, -0.031f), new Vector3(0.0115f, 0.0285f, 0.113f));
            slide.BoxBetween(new Vector3(-0.0115f, 0.012f, -0.031f), new Vector3(-0.0075f, 0.0285f, 0.113f));
            // rear sight (notch)
            slide.Box(new Vector3(0f, 0.0315f, -0.078f), new Vector3(0.021f, 0.007f, 0.014f));
            slide.Box(new Vector3(0.0078f, 0.0365f, -0.078f), new Vector3(0.0045f, 0.007f, 0.012f));
            slide.Box(new Vector3(-0.0078f, 0.0365f, -0.078f), new Vector3(0.0045f, 0.007f, 0.012f));
            // front sight
            slide.Box(new Vector3(0f, 0.0335f, 0.178f), new Vector3(0.004f, 0.010f, 0.014f));
            // cocking serrations
            for (int i = 0; i < 6; i++)
            {
                float z = -0.076f + i * 0.0085f;
                slide.Box(new Vector3(0.0142f, 0.0165f, z), new Vector3(0.0018f, 0.015f, 0.0032f));
                slide.Box(new Vector3(-0.0142f, 0.0165f, z), new Vector3(0.0018f, 0.015f, 0.0032f));
            }
            // safety levers
            slide.Box(new Vector3(0.0164f, 0.0225f, -0.062f), new Vector3(0.004f, 0.007f, 0.018f));
            slide.Box(new Vector3(-0.0164f, 0.0225f, -0.062f), new Vector3(0.004f, 0.007f, 0.018f));
            // extractor
            slide.Box(new Vector3(0.0142f, 0.024f, 0.000f), new Vector3(0.0018f, 0.006f, 0.022f));
            g.slide = MakePart(root, "Slide", slide, MatLib.BluedSteel, Vector3.back, 0.048f);

            // sight dots (glow), children of the slide
            PartMesh dots = new PartMesh { useCoat = false };
            dots.Sphere(new Vector3(0f, 0.0345f, -0.0855f), 0.0017f, 8, 6);
            PartFactory.Create("SightDot_Front", g.slide.transform, dots, MatLib.SightOrange, null, false);
            PartMesh dots2 = new PartMesh { useCoat = false };
            dots2.Sphere(new Vector3(0.0078f, 0.0355f, -0.0855f), 0.0015f, 8, 6);
            dots2.Sphere(new Vector3(-0.0078f, 0.0355f, -0.0855f), 0.0015f, 8, 6);
            PartFactory.Create("SightDots_Rear", g.slide.transform, dots2, MatLib.SightGreen, null, false);

            // ---------------- Trigger (moving) & Hammer (moving) ----------------
            PartMesh trig = new PartMesh();
            trig.Bar(new Vector3(0, -0.008f, 0.028f), new Vector3(0, -0.031f, 0.021f), 0.007f, 0.006f, 0.002f, Vector3.forward);
            g.triggerPart = MakePart(root, "Trigger", trig, MatLib.StainlessSteel, Vector3.back, 0.010f);

            PartMesh ham = new PartMesh();
            ham.Bar(new Vector3(0, 0.016f, -0.094f), new Vector3(0, 0.032f, -0.106f), 0.008f, 0.007f, 0.002f, Vector3.forward);
            ham.Box(new Vector3(0, 0.010f, -0.094f), new Vector3(0.010f, 0.010f, 0.012f));
            g.hammer = MakePart(root, "Hammer", ham, MatLib.DarkSteel, new Vector3(0f, -1f, 0.45f), 0.016f);

            // ---------------- Magazine well + seated magazine ----------------
            g.magWell = Marker(root, "MagWell", new Vector3(0f, -0.040f, 0.002f));
            g.magWell.localRotation = Quaternion.FromToRotation(Vector3.up, gripDir);
            GunMagazine mag = MakeMagazine(GunKind.Pistol, 15, g.magWell, Vector3.zero, Quaternion.identity, "Magazine_Pistol");
            mag.rb.isKinematic = true;
            g.magazine = mag;

            // ---------------- Markers ----------------
            g.muzzle = Marker(root, "Muzzle", new Vector3(0f, 0.0155f, 0.200f));
            g.ejectionPort = Marker(root, "EjectionPort", new Vector3(0.015f, 0.027f, 0.020f));
            g.supportAnchor = Marker(root, "SupportAnchor", new Vector3(-0.02f, -0.070f, 0.006f));

            // ---------------- Grab points ----------------
            g.grip = AddGrab(root, "Grip", new Vector3(0f, -0.072f, -0.006f), GrabKind.Grip, g, 0.085f, 3, 2f);
            DesignPose(g.grip,
                new Vector3(0.010f, -0.070f, -0.006f), HandRot(Vector3.right, Vector3.forward),
                new Vector3(-0.010f, -0.070f, -0.006f), HandRot(Vector3.left, Vector3.forward));
            g.support = AddGrab(root, "Support", new Vector3(-0.022f, -0.075f, 0.004f), GrabKind.SupportGrip, g, 0.085f, 3, 1.5f);
            DesignPose(g.support,
                new Vector3(0.030f, -0.070f, 0.006f), HandRot(Vector3.right, Vector3.forward),
                new Vector3(-0.030f, -0.070f, 0.006f), HandRot(Vector3.left, Vector3.forward));
            g.slideGrab = AddGrab(root, "SlideGrab", new Vector3(0f, 0.026f, -0.066f), GrabKind.Slide, g, 0.070f, 3, 1.0f);
            g.slideGrab.followObject = null;
            g.slideGrab.drivePart = g.slide;
            g.magReleaseBtn = AddGrab(root, "MagRelease", new Vector3(-0.030f, -0.046f, 0.002f), GrabKind.ButtonMagRelease, g, 0.040f, 3, 0.8f);
            g.magReleaseBtn.followObject = null;
            g.actionReleaseBtn = AddGrab(root, "SlideRelease", new Vector3(-0.021f, 0.001f, -0.002f), GrabKind.ButtonActionRelease, g, 0.042f, 3, 0.8f);
            g.actionReleaseBtn.followObject = null;

            // ---------------- Ammo display ----------------
            g.displayText = MakeText(root, "AmmoDisplay", new Vector3(-0.050f, 0.048f, -0.072f), new Vector3(0f, 180f, 0f), 60, 0.0017f, new Color(1f, 0.82f, 0.42f));

            FinishGun(g);
            return g;
        }

        // ------------------------------------------------------------------ SHOTGUN (Remington 870 style pump)

        public static GunController BuildShotgun()
        {
            GunSpec spec = new GunSpec
            {
                kind = GunKind.Shotgun,
                displayName = "M870 12GA",
                caliber = "12 gauge",
                fireMode = FireMode.Semi,
                rpm = 70f,
                pellets = 8,
                spreadDeg = 2.6f,
                recoilRot = 11f,
                recoilPos = 0.034f,
                recoilYaw = 1.8f,
                recoilRoll = 4.2f,
                haptic = 0.95f,
                muzzleSize = 1.7f,
                bigFlash = true,
                magazineCapacity = 0,
                tubeCapacity = 6,
                shotClip = Sfx.ShotShotgun
            };
            GunController g = NewGun("Shotgun_M870", spec);
            Transform root = g.transform;

            // ---------------- Receiver ----------------
            PartMesh rec = new PartMesh();
            rec.Bar(new Vector3(0, 0.020f, -0.020f), new Vector3(0, 0.020f, 0.200f), 0.038f, 0.076f, 0.007f, Vector3.up);
            rec.Box(new Vector3(0.0188f, 0.032f, 0.090f), new Vector3(0.004f, 0.020f, 0.078f));       // ejection port (dark recess)
            // trigger guard
            rec.Bar(new Vector3(0, -0.058f, 0.004f), new Vector3(0, -0.058f, 0.062f), 0.014f, 0.006f, 0.002f, Vector3.up);
            rec.Bar(new Vector3(0, -0.058f, 0.062f), new Vector3(0, -0.020f, 0.072f), 0.014f, 0.006f, 0.002f, Vector3.up);
            rec.Bar(new Vector3(0, -0.030f, -0.018f), new Vector3(0, -0.020f, 0.004f), 0.020f, 0.022f, 0.005f, Vector3.up); // guard rear web
            // pins on the left side
            rec.Cylinder(new Vector3(-0.019f, 0.038f, 0.160f), new Vector3(-0.0205f, 0.038f, 0.160f), 0.004f, Vector3.up, 10);
            rec.Cylinder(new Vector3(-0.019f, 0.005f, 0.150f), new Vector3(-0.0205f, 0.005f, 0.150f), 0.004f, Vector3.up, 10);
            PartFactory.Create("Receiver", root, rec, MatLib.BluedSteel, MatLib.Coat);

            PartMesh ports = new PartMesh { useCoat = false };
            ports.Box(new Vector3(0f, -0.0195f, 0.080f), new Vector3(0.024f, 0.004f, 0.062f));          // loading port
            ports.Box(new Vector3(0.0202f, 0.032f, 0.090f), new Vector3(0.003f, 0.017f, 0.074f));        // dark inside port
            PartFactory.Create("Ports", root, ports, MatLib.BlackMatte, null, false);
            PartMesh lifter = new PartMesh();
            lifter.Box(new Vector3(0f, -0.0245f, 0.080f), new Vector3(0.020f, 0.003f, 0.056f));
            lifter.Box(new Vector3(-0.0195f, 0.032f, 0.090f), new Vector3(0.003f, 0.022f, 0.090f));
            PartFactory.Create("ShellLifter", root, lifter, MatLib.StainlessSteel, MatLib.Coat, false);

            // ---------------- Trigger ----------------
            PartMesh trig = new PartMesh();
            trig.Bar(new Vector3(0, -0.030f, 0.036f), new Vector3(0, -0.052f, 0.029f), 0.007f, 0.006f, 0.002f, Vector3.forward);
            g.triggerPart = MakePart(root, "Trigger", trig, MatLib.StainlessSteel, Vector3.back, 0.010f);

            // ---------------- Barrel, rib, bead, shell tube ----------------
            PartMesh barrel = new PartMesh();
            barrel.Cylinder(new Vector3(0f, 0.052f, 0.190f), new Vector3(0f, 0.052f, 0.752f), 0.0118f, Vector3.up, 18);
            barrel.Frustum(new Vector3(0f, 0.052f, 0.744f), new Vector3(0f, 0.052f, 0.760f), 0.0132f, 0.0126f, Vector3.up, 18);
            barrel.Bar(new Vector3(0f, 0.0665f, 0.200f), new Vector3(0f, 0.0665f, 0.742f), 0.010f, 0.007f, 0.002f, Vector3.up); // vent rib
            PartFactory.Create("Barrel", root, barrel, MatLib.BluedSteel, MatLib.Coat);
            PartMesh bore = new PartMesh { useCoat = false };
            bore.Cylinder(new Vector3(0f, 0.052f, 0.7585f), new Vector3(0f, 0.052f, 0.7615f), 0.0086f, Vector3.up, 14);
            PartFactory.Create("Bore", root, bore, MatLib.BlackMatte, null, false);
            PartMesh bead = new PartMesh { useCoat = false };
            bead.Sphere(new Vector3(0f, 0.0735f, 0.730f), 0.0036f, 10, 6);
            PartFactory.Create("BeadSight", root, bead, MatLib.Brass, null, false);

            PartMesh tube = new PartMesh();
            tube.Cylinder(new Vector3(0f, 0.022f, 0.190f), new Vector3(0f, 0.022f, 0.696f), 0.0135f, Vector3.up, 16);
            tube.Cylinder(new Vector3(0f, 0.022f, 0.696f), new Vector3(0f, 0.022f, 0.716f), 0.0165f, Vector3.up, 16);
            tube.Box(new Vector3(0f, 0.037f, 0.700f), new Vector3(0.030f, 0.042f, 0.016f)); // barrel clamp
            PartFactory.Create("ShellTube", root, tube, MatLib.DarkSteel, MatLib.Coat);

            // ---------------- Wood stock ----------------
            PartMesh stock = new PartMesh();
            stock.Bar(new Vector3(0f, 0.000f, 0.010f), new Vector3(0f, 0.006f, -0.070f), 0.038f, 0.050f, 0.010f, Vector3.up);   // wrist
            stock.Bar(new Vector3(0f, 0.006f, -0.070f), new Vector3(0f, -0.022f, -0.372f), 0.040f, 0.072f, 0.014f, Vector3.up); // butt stock
            stock.Bar(new Vector3(0f, 0.040f, -0.070f), new Vector3(0f, 0.022f, -0.330f), 0.030f, 0.016f, 0.006f, Vector3.up);   // comb
            PartFactory.Create("Stock", root, stock, MatLib.Wood, MatLib.Coat);
            PartMesh pad = new PartMesh { useCoat = false };
            pad.Box(new Vector3(0f, -0.020f, -0.380f), new Vector3(0.042f, 0.104f, 0.016f));
            PartFactory.Create("ButtPad", root, pad, MatLib.GripRubber, null);
            PartMesh check = new PartMesh { useCoat = false };
            check.Bar(new Vector3(0.0195f, 0.000f, -0.004f), new Vector3(0.0195f, 0.004f, -0.060f), 0.003f, 0.034f, 0.002f, Vector3.up);
            check.Bar(new Vector3(-0.0195f, 0.000f, -0.004f), new Vector3(-0.0195f, 0.004f, -0.060f), 0.003f, 0.034f, 0.002f, Vector3.up);
            PartFactory.Create("GripCheckering", root, check, MatLib.GripRubber, null, false);

            // ---------------- Pump fore-end (moving) ----------------
            PartMesh pump = new PartMesh { useCoat = false };
            pump.Bar(new Vector3(0f, 0.021f, 0.385f), new Vector3(0f, 0.021f, 0.538f), 0.048f, 0.044f, 0.014f, Vector3.up);
            for (int i = 0; i < 7; i++)
                pump.Box(new Vector3(0f, 0.021f, 0.395f + i * 0.0215f), new Vector3(0.052f, 0.046f, 0.009f));
            PartFactory.Create("PumpBody", root, pump, MatLib.GripRubber, null, true);
            PartMesh bars = new PartMesh();
            bars.BoxBetween(new Vector3(0.0165f, 0.012f, 0.190f), new Vector3(0.0195f, 0.030f, 0.392f));
            bars.BoxBetween(new Vector3(-0.0195f, 0.012f, 0.190f), new Vector3(-0.0165f, 0.030f, 0.392f));
            bars.Cylinder(new Vector3(0, 0.021f, 0.380f), new Vector3(0, 0.021f, 0.390f), 0.0185f, Vector3.up, 14); // collar
            g.pump = MakePart(root, "Pump", bars, MatLib.DarkSteel, Vector3.back, 0.085f);
            // pump body is merged into the same moving part as a child so the whole slide moves together
            GameObject pumpBody = PartFactory.Create("PumpGrip", g.pump.transform, pump, MatLib.GripRubber, null, true);
            pumpBody.transform.localPosition = Vector3.zero;

            // ---------------- Markers ----------------
            g.muzzle = Marker(root, "Muzzle", new Vector3(0f, 0.052f, 0.764f));
            g.ejectionPort = Marker(root, "EjectionPort", new Vector3(0.026f, 0.034f, 0.090f));
            g.loadPort = Marker(root, "LoadPort", new Vector3(0f, -0.030f, 0.082f));

            // ---------------- Grab points ----------------
            g.grip = AddGrab(root, "Grip", new Vector3(0f, -0.006f, -0.022f), GrabKind.Grip, g, 0.090f, 3, 2f);
            DesignPose(g.grip,
                new Vector3(0.010f, -0.004f, -0.024f), HandRot(Vector3.right, Vector3.forward),
                new Vector3(-0.010f, -0.004f, -0.024f), HandRot(Vector3.left, Vector3.forward));
            g.pumpGrab = AddGrab(g.pump.transform, "PumpGrab", new Vector3(0f, 0.014f, 0.462f), GrabKind.Pump, g, 0.105f, 3, 1.6f);
            g.pumpGrab.followObject = null;
            g.pumpGrab.drivePart = g.pump;

            // ---------------- Ammo display ----------------
            g.displayText = MakeText(root, "AmmoDisplay", new Vector3(-0.052f, 0.072f, 0.130f), new Vector3(0f, 180f, 0f), 60, 0.0017f, new Color(1f, 0.82f, 0.42f));

            FinishGun(g);
            return g;
        }

        // ------------------------------------------------------------------ RIFLE (AR-15 / M4 style, 5.56, 30 rounds)

        public static GunController BuildRifle()
        {
            GunSpec spec = new GunSpec
            {
                kind = GunKind.Rifle,
                displayName = "M4 5.56",
                caliber = "5.56x45",
                fireMode = FireMode.Auto,
                rpm = 700f,
                pellets = 1,
                spreadDeg = 0.42f,
                recoilRot = 4.2f,
                recoilPos = 0.012f,
                recoilYaw = 0.9f,
                recoilRoll = 2.3f,
                haptic = 0.6f,
                muzzleSize = 1.15f,
                bigFlash = false,
                magazineCapacity = 30,
                shotClip = Sfx.ShotRifle
            };
            GunController g = NewGun("Rifle_M4", spec);
            Transform root = g.transform;

            // ---------------- Lower receiver ----------------
            PartMesh lower = new PartMesh();
            lower.Bar(new Vector3(0f, -0.010f, -0.085f), new Vector3(0f, -0.010f, 0.052f), 0.036f, 0.044f, 0.006f, Vector3.up);
            lower.Bar(new Vector3(0f, -0.020f, 0.048f), new Vector3(0f, -0.076f, 0.048f), 0.036f, 0.062f, 0.006f, Vector3.forward); // mag well
            lower.Bar(new Vector3(0f, -0.050f, 0.000f), new Vector3(0f, -0.050f, 0.060f), 0.014f, 0.006f, 0.002f, Vector3.up);      // trigger guard bottom
            lower.Bar(new Vector3(0f, -0.050f, 0.060f), new Vector3(0f, -0.030f, 0.070f), 0.014f, 0.006f, 0.002f, Vector3.up);      // trigger guard front
            // takedown pins
            lower.Cylinder(new Vector3(-0.019f, -0.022f, -0.060f), new Vector3(0.019f, -0.022f, -0.060f), 0.0045f, Vector3.up, 10);
            lower.Cylinder(new Vector3(-0.019f, -0.022f, 0.046f), new Vector3(0.019f, -0.022f, 0.046f), 0.0045f, Vector3.up, 10);
            PartFactory.Create("LowerReceiver", root, lower, MatLib.BlackAnodized, MatLib.Coat);

            // controls (bright steel so they read as separate parts)
            PartMesh ctrl = new PartMesh();
            ctrl.Box(new Vector3(0.0195f, -0.022f, 0.030f), new Vector3(0.005f, 0.012f, 0.014f));     // magazine release button (right)
            ctrl.Box(new Vector3(-0.0195f, 0.000f, 0.042f), new Vector3(0.005f, 0.024f, 0.014f));     // bolt catch (left)
            ctrl.Box(new Vector3(0.0195f, 0.002f, 0.042f), new Vector3(0.004f, 0.014f, 0.022f));      // bolt catch paddle
            ctrl.Box(new Vector3(0.024f, 0.038f, -0.032f), new Vector3(0.010f, 0.010f, 0.022f));      // forward assist
            PartFactory.Create("Controls", root, ctrl, MatLib.StainlessSteel, MatLib.Coat, false);

            // fire selector lever (moving part)
            PartMesh sel = new PartMesh();
            sel.Cylinder(new Vector3(-0.0185f, -0.012f, -0.030f), new Vector3(-0.030f, -0.012f, -0.030f), 0.0065f, Vector3.up, 12);
            sel.Bar(new Vector3(-0.028f, -0.012f, -0.028f), new Vector3(-0.028f, -0.012f, -0.056f), 0.007f, 0.005f, 0.002f, Vector3.up);
            g.selector = MakePart(root, "FireSelector", sel, MatLib.StainlessSteel, Vector3.forward, 0.014f);

            // pistol grip
            PartMesh grip = new PartMesh { useCoat = false };
            grip.Bar(new Vector3(0f, -0.118f, -0.030f), new Vector3(0f, -0.026f, 0.000f), 0.040f, 0.034f, 0.010f, Vector3.forward);
            PartFactory.Create("PistolGrip", root, grip, MatLib.Polymer, null);
            PartMesh gripPad = new PartMesh { useCoat = false };
            gripPad.Bar(new Vector3(0.0210f, -0.110f, -0.027f), new Vector3(0.0210f, -0.034f, -0.003f), 0.004f, 0.028f, 0.003f, Vector3.forward);
            gripPad.Bar(new Vector3(-0.0210f, -0.110f, -0.027f), new Vector3(-0.0210f, -0.034f, -0.003f), 0.004f, 0.028f, 0.003f, Vector3.forward);
            for (int i = 0; i < 5; i++)
                gripPad.Box(new Vector3(0f, -0.098f + i * 0.014f, -0.012f + i * 0.0058f), new Vector3(0.030f, 0.005f, 0.004f));
            PartFactory.Create("GripPanels", root, gripPad, MatLib.GripRubber, null, false);

            // ---------------- Trigger ----------------
            PartMesh trig = new PartMesh();
            trig.Bar(new Vector3(0f, -0.026f, 0.030f), new Vector3(0f, -0.047f, 0.023f), 0.007f, 0.006f, 0.002f, Vector3.forward);
            g.triggerPart = MakePart(root, "Trigger", trig, MatLib.StainlessSteel, Vector3.back, 0.010f);

            // ---------------- Upper receiver ----------------
            PartMesh upper = new PartMesh();
            upper.Bar(new Vector3(0f, 0.036f, -0.090f), new Vector3(0f, 0.036f, 0.130f), 0.036f, 0.050f, 0.007f, Vector3.up);
            upper.Bar(new Vector3(0f, 0.064f, -0.086f), new Vector3(0f, 0.064f, 0.126f), 0.021f, 0.008f, 0.002f, Vector3.up);  // top rail
            for (int i = 0; i < 14; i++)
                upper.Box(new Vector3(0f, 0.0695f, -0.080f + i * 0.015f), new Vector3(0.022f, 0.004f, 0.0075f));
            upper.Box(new Vector3(0.0185f, 0.046f, 0.012f), new Vector3(0.007f, 0.020f, 0.016f));      // brass deflector
            upper.Box(new Vector3(0.0185f, 0.026f, 0.050f), new Vector3(0.005f, 0.014f, 0.054f));      // closed dust cover
            // A2 style front sight base is separate; rear sight on the rail below
            upper.Box(new Vector3(0f, 0.076f, -0.070f), new Vector3(0.024f, 0.010f, 0.018f));          // rear sight base
            upper.Box(new Vector3(0.007f, 0.086f, -0.074f), new Vector3(0.004f, 0.012f, 0.007f));      // aperture ears
            upper.Box(new Vector3(-0.007f, 0.086f, -0.074f), new Vector3(0.004f, 0.012f, 0.007f));
            PartFactory.Create("UpperReceiver", root, upper, MatLib.BlackAnodized, MatLib.Coat);
            PartMesh rearDot = new PartMesh { useCoat = false };
            rearDot.Sphere(new Vector3(0f, 0.085f, -0.078f), 0.0016f, 8, 6);
            PartFactory.Create("RearDot", root, rearDot, MatLib.SightGreen, null, false);

            // ejection port recess (dark) -- bolt carrier rides over it
            PartMesh port = new PartMesh { useCoat = false };
            port.Box(new Vector3(0.0188f, 0.046f, 0.050f), new Vector3(0.004f, 0.016f, 0.050f));
            PartFactory.Create("EjectionPort", root, port, MatLib.BlackMatte, null, false);

            // bolt carrier (moving part "slide")
            PartMesh bolt = new PartMesh();
            bolt.Box(new Vector3(0.0205f, 0.046f, 0.050f), new Vector3(0.006f, 0.013f, 0.044f));
            bolt.Box(new Vector3(0.0205f, 0.050f, 0.040f), new Vector3(0.006f, 0.005f, 0.012f)); // serration block
            g.slide = MakePart(root, "BoltCarrier", bolt, MatLib.Chrome, Vector3.back, 0.052f);

            // charging handle (moving part)
            PartMesh ch = new PartMesh();
            ch.Box(new Vector3(0f, 0.058f, -0.098f), new Vector3(0.056f, 0.010f, 0.014f));
            ch.Box(new Vector3(0.027f, 0.058f, -0.102f), new Vector3(0.012f, 0.014f, 0.018f));
            ch.Box(new Vector3(-0.027f, 0.058f, -0.102f), new Vector3(0.012f, 0.014f, 0.018f));
            ch.Box(new Vector3(0f, 0.058f, -0.070f), new Vector3(0.026f, 0.010f, 0.050f));
            g.chargingHandle = MakePart(root, "ChargingHandle", ch, MatLib.DarkSteel, Vector3.back, 0.085f);

            // ---------------- Handguard + barrel + gas system ----------------
            PartMesh hg = new PartMesh();
            hg.Bar(new Vector3(0f, 0.036f, 0.134f), new Vector3(0f, 0.036f, 0.420f), 0.048f, 0.050f, 0.016f, Vector3.up);
            for (int i = 0; i < 6; i++)
            {
                float z = 0.160f + i * 0.044f;
                hg.Box(new Vector3(0.0238f, 0.040f, z), new Vector3(0.004f, 0.010f, 0.028f));
                hg.Box(new Vector3(-0.0238f, 0.040f, z), new Vector3(0.004f, 0.010f, 0.028f));
            }
            PartFactory.Create("Handguard", root, hg, MatLib.BlackAnodized, MatLib.Coat);
            PartMesh hgRail = new PartMesh();
            hgRail.Bar(new Vector3(0f, 0.008f, 0.140f), new Vector3(0f, 0.008f, 0.415f), 0.020f, 0.008f, 0.002f, Vector3.up);
            for (int i = 0; i < 13; i++) hgRail.Box(new Vector3(0f, 0.0025f, 0.150f + i * 0.021f), new Vector3(0.021f, 0.004f, 0.008f));
            PartFactory.Create("HandguardRail", root, hgRail, MatLib.DarkSteel, MatLib.Coat, false);
            PartMesh nut = new PartMesh();
            nut.Cylinder(new Vector3(0f, 0.036f, 0.128f), new Vector3(0f, 0.036f, 0.142f), 0.017f, Vector3.up, 14);
            PartFactory.Create("BarrelNut", root, nut, MatLib.DarkSteel, MatLib.Coat, false);

            PartMesh barrel = new PartMesh();
            barrel.Cylinder(new Vector3(0f, 0.038f, 0.120f), new Vector3(0f, 0.038f, 0.556f), 0.0084f, Vector3.up, 16);
            barrel.Box(new Vector3(0f, 0.042f, 0.398f), new Vector3(0.018f, 0.028f, 0.026f));            // gas block
            barrel.Cylinder(new Vector3(0f, 0.058f, 0.398f), new Vector3(0f, 0.058f, 0.180f), 0.0032f, Vector3.up, 10); // gas tube
            PartFactory.Create("Barrel", root, barrel, MatLib.MuzzleSteel, MatLib.Coat);
            PartMesh fh = new PartMesh();
            fh.Frustum(new Vector3(0f, 0.038f, 0.552f), new Vector3(0f, 0.038f, 0.606f), 0.0105f, 0.0135f, Vector3.up, 16);
            fh.Cylinder(new Vector3(0f, 0.038f, 0.590f), new Vector3(0f, 0.038f, 0.596f), 0.0145f, Vector3.up, 16);
            PartFactory.Create("FlashHider", root, fh, MatLib.MuzzleSteel, MatLib.Coat);
            PartMesh bore2 = new PartMesh { useCoat = false };
            bore2.Cylinder(new Vector3(0f, 0.038f, 0.6035f), new Vector3(0f, 0.038f, 0.6075f), 0.0042f, Vector3.up, 12);
            PartFactory.Create("Bore", root, bore2, MatLib.BlackMatte, null, false);

            // front sight tower
            PartMesh fs = new PartMesh();
            fs.Box(new Vector3(0f, 0.072f, 0.400f), new Vector3(0.016f, 0.032f, 0.022f));
            fs.Box(new Vector3(0f, 0.094f, 0.400f), new Vector3(0.003f, 0.018f, 0.007f));
            fs.Box(new Vector3(0.006f, 0.092f, 0.400f), new Vector3(0.003f, 0.014f, 0.007f));
            fs.Box(new Vector3(-0.006f, 0.092f, 0.400f), new Vector3(0.003f, 0.014f, 0.007f));
            PartFactory.Create("FrontSight", root, fs, MatLib.DarkSteel, MatLib.Coat, false);
            PartMesh fsDot = new PartMesh { useCoat = false };
            fsDot.Sphere(new Vector3(0f, 0.104f, 0.397f), 0.0016f, 8, 6);
            PartFactory.Create("FrontDot", root, fsDot, MatLib.SightOrange, null, false);

            // ---------------- Buffer tube + stock ----------------
            PartMesh tube = new PartMesh();
            tube.Cylinder(new Vector3(0f, 0.038f, -0.090f), new Vector3(0f, 0.038f, -0.300f), 0.0145f, Vector3.up, 16);
            tube.Cylinder(new Vector3(0f, 0.038f, -0.090f), new Vector3(0f, 0.038f, -0.108f), 0.0195f, Vector3.up, 16); // castle nut
            PartFactory.Create("BufferTube", root, tube, MatLib.DarkSteel, MatLib.Coat);
            PartMesh stock = new PartMesh { useCoat = false };
            stock.Bar(new Vector3(0f, 0.032f, -0.180f), new Vector3(0f, 0.030f, -0.360f), 0.044f, 0.076f, 0.016f, Vector3.up);
            stock.Bar(new Vector3(0f, -0.006f, -0.190f), new Vector3(0f, -0.004f, -0.356f), 0.036f, 0.032f, 0.010f, Vector3.up);
            stock.Box(new Vector3(0f, 0.070f, -0.265f), new Vector3(0.030f, 0.008f, 0.150f)); // cheek rest
            PartFactory.Create("Stock", root, stock, MatLib.Polymer, null);
            PartMesh butt = new PartMesh { useCoat = false };
            butt.Box(new Vector3(0f, 0.025f, -0.369f), new Vector3(0.044f, 0.118f, 0.016f));
            PartFactory.Create("ButtPad", root, butt, MatLib.GripRubber, null);

            // ---------------- Magazine ----------------
            g.magWell = Marker(root, "MagWell", new Vector3(0f, -0.070f, 0.048f));
            GunMagazine mag = MakeMagazine(GunKind.Rifle, 30, g.magWell, Vector3.zero, Quaternion.identity, "Magazine_Rifle");
            mag.rb.isKinematic = true;
            g.magazine = mag;

            // ---------------- Markers ----------------
            g.muzzle = Marker(root, "Muzzle", new Vector3(0f, 0.038f, 0.612f));
            g.ejectionPort = Marker(root, "EjectionPort", new Vector3(0.028f, 0.048f, 0.050f));
            g.supportAnchor = Marker(root, "SupportAnchor", new Vector3(0f, 0.010f, 0.240f));

            // ---------------- Grab points ----------------
            g.grip = AddGrab(root, "Grip", new Vector3(0f, -0.068f, -0.010f), GrabKind.Grip, g, 0.085f, 3, 2f);
            DesignPose(g.grip,
                new Vector3(0.010f, -0.066f, -0.012f), HandRot(Vector3.right, Vector3.forward),
                new Vector3(-0.010f, -0.066f, -0.012f), HandRot(Vector3.left, Vector3.forward));

            g.support = AddGrab(root, "HandguardHold", new Vector3(0f, 0.006f, 0.240f), GrabKind.SupportGrip, g, 0.115f, 3, 1.5f);
            DesignPose(g.support,
                new Vector3(0.006f, 0.004f, 0.240f), HandRot(new Vector3(0.55f, -0.83f, 0f), Vector3.forward),
                new Vector3(-0.006f, 0.004f, 0.240f), HandRot(new Vector3(-0.55f, -0.83f, 0f), Vector3.forward));

            g.chargeGrab = AddGrab(g.chargingHandle.transform, "ChargeGrab", new Vector3(0f, 0.068f, -0.102f), GrabKind.ChargingHandle, g, 0.080f, 3, 1.6f);
            g.chargeGrab.followObject = null;
            g.chargeGrab.drivePart = g.chargingHandle;

            g.slideGrab = AddGrab(root, "BoltGrab", new Vector3(0.034f, 0.046f, 0.044f), GrabKind.Slide, g, 0.050f, 3, 1.0f);
            g.slideGrab.followObject = null;
            g.slideGrab.drivePart = g.slide;

            g.magReleaseBtn = AddGrab(root, "MagRelease", new Vector3(0.030f, -0.022f, 0.030f), GrabKind.ButtonMagRelease, g, 0.040f, 3, 0.8f);
            g.magReleaseBtn.followObject = null;
            g.actionReleaseBtn = AddGrab(root, "BoltCatch", new Vector3(-0.030f, 0.000f, 0.043f), GrabKind.ButtonActionRelease, g, 0.042f, 3, 0.8f);
            g.actionReleaseBtn.followObject = null;
            g.selectorBtn = AddGrab(root, "Selector", new Vector3(-0.036f, -0.012f, -0.044f), GrabKind.ButtonSelector, g, 0.038f, 3, 0.8f);
            g.selectorBtn.followObject = null;

            // ---------------- Ammo display ----------------
            g.displayText = MakeText(root, "AmmoDisplay", new Vector3(-0.060f, 0.078f, -0.070f), new Vector3(0f, 180f, 0f), 60, 0.0017f, new Color(1f, 0.82f, 0.42f));

            FinishGun(g);
            return g;
        }
    }
}
