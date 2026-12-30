using UnityEngine;
using UnityEngine.Rendering;

namespace GunRange
{
    /// <summary>Builds the indoor shooting range: room, bench, guns, ammo, targets, lights, probe, HUD.</summary>
    public static class RangeBuilder
    {
        public static RangeButton ResetPad;
        public static ReflectionProbe Probe;

        const float BenchTopY = 0.95f;

        // ------------------------------------------------------------------ small helpers

        static GameObject BoxPrim(Transform parent, string name, Vector3 pos, Vector3 size, Material mat, int layer, bool collider = true, Vector3? euler = null)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localRotation = euler.HasValue ? Quaternion.Euler(euler.Value) : Quaternion.identity;
            go.transform.localScale = size;
            go.layer = layer;
            Renderer r = go.GetComponent<Renderer>();
            if (r != null) r.sharedMaterial = mat;
            if (!collider)
            {
                Collider c = go.GetComponent<Collider>();
                if (c != null) Object.Destroy(c);
            }
            return go;
        }

        static Light AddLight(Transform parent, string name, LightType type, Vector3 pos, Vector3 euler, Color color, float intensity, float range, float spotAngle, bool shadows)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localRotation = Quaternion.Euler(euler);
            Light l = go.AddComponent<Light>();
            l.type = type;
            l.color = color;
            l.intensity = intensity;
            l.range = range;
            if (type == LightType.Spot) { l.spotAngle = spotAngle; l.innerSpotAngle = spotAngle * 0.6f; }
            l.shadows = shadows ? LightShadows.Soft : LightShadows.None;
            l.shadowStrength = 0.72f;
            l.shadowBias = 0.05f;
            l.shadowNormalBias = 0.4f;
            l.shadowNearPlane = 0.3f;
            l.renderMode = LightRenderMode.ForcePixel;
            return l;
        }

        // ------------------------------------------------------------------ build

        public static RangeButton Build(Transform world)
        {
            GameObject env = new GameObject("Range");
            env.transform.SetParent(world, false);
            Transform t = env.transform;

            // ---------------- room shell (x -10.7..5.3, z -3.6..20.6, y 0..3.4) ----------------
            // The left half is an open car bay: walk into it, walk around the car and drive down the hall.
            BoxPrim(t, "Floor", new Vector3(-2.7f, -0.1f, 8.5f), new Vector3(16.0f, 0.2f, 24.2f), MatLib.Floor, Layers.Env);
            BoxPrim(t, "Ceiling", new Vector3(-2.7f, 3.45f, 8.5f), new Vector3(16.0f, 0.2f, 24.2f), MatLib.Ceiling, Layers.Env);
            BoxPrim(t, "WallLeft", new Vector3(-10.7f, 1.65f, 8.5f), new Vector3(0.2f, 3.4f, 24.2f), MatLib.Wall, Layers.Env);
            BoxPrim(t, "WallRight", new Vector3(5.2f, 1.65f, 8.5f), new Vector3(0.2f, 3.4f, 24.2f), MatLib.Wall, Layers.Env);
            BoxPrim(t, "WallBack", new Vector3(-2.7f, 1.65f, -3.6f), new Vector3(16.0f, 3.4f, 0.2f), MatLib.Wall, Layers.Env);
            BoxPrim(t, "WallDownrange", new Vector3(-2.7f, 1.65f, 20.6f), new Vector3(16.0f, 3.4f, 0.2f), MatLib.WallDark, Layers.Env);
            // steel backstop plate in front of the downrange wall
            BoxPrim(t, "Backstop", new Vector3(-2.7f, 1.5f, 20.44f), new Vector3(15.4f, 2.9f, 0.10f), MatLib.TargetSteel, Layers.Env);
            // car bay floor markings (x -10.0..-3.3, z 0.1..11.1)
            BoxPrim(t, "BayLineL", new Vector3(-10.0f, 0.004f, 5.6f), new Vector3(0.12f, 0.008f, 11.0f), MatLib.LaneLine, Layers.Env, false);
            BoxPrim(t, "BayLineR", new Vector3(-3.3f, 0.004f, 5.6f), new Vector3(0.12f, 0.008f, 11.0f), MatLib.LaneLine, Layers.Env, false);
            BoxPrim(t, "BayLineEnd", new Vector3(-6.65f, 0.004f, 11.1f), new Vector3(6.8f, 0.008f, 0.12f), MatLib.LaneLine, Layers.Env, false);

            // shooting line + lane dividers
            BoxPrim(t, "ShootingLine", new Vector3(0f, 0.004f, 1.28f), new Vector3(10.0f, 0.008f, 0.10f), MatLib.LaneLine, Layers.Env, false);
            BoxPrim(t, "DividerL", new Vector3(-1.0f, 0.55f, 11.2f), new Vector3(0.10f, 1.10f, 15.6f), MatLib.WallDark, Layers.Env);
            BoxPrim(t, "DividerR", new Vector3(1.0f, 0.55f, 11.2f), new Vector3(0.10f, 1.10f, 15.6f), MatLib.WallDark, Layers.Env);
            // lane number strips on the floor
            for (int i = 0; i < 3; i++)
            {
                float x = (i - 1) * 2.0f;
                BoxPrim(t, "LaneStrip" + i, new Vector3(x, 0.005f, 2.2f), new Vector3(0.12f, 0.008f, 1.8f), MatLib.LaneLine, Layers.Env, false);
            }

            // ceiling light panels (emissive; create bright shapes for the reflection probe)
            for (int i = 0; i < 6; i++)
            {
                BoxPrim(t, "LightPanel" + i, new Vector3(0f, 3.30f, 0.8f + i * 3.4f), new Vector3(5.6f, 0.06f, 0.55f), MatLib.LightPanel, Layers.Env, false);
                BoxPrim(t, "LightPanelBay" + i, new Vector3(-7.4f, 3.30f, 0.8f + i * 3.4f), new Vector3(3.6f, 0.06f, 0.55f), MatLib.LightPanel, Layers.Env, false);
            }

            // ---------------- shooting bench (3.6 m wide, 0.68 m deep: room for three guns lying side by side) ----------------
            // Top surface is at y = 0.95. Front edge z = 0.42, back edge z = 1.10.
            BoxPrim(t, "BenchTop", new Vector3(0f, 0.92f, 0.76f), new Vector3(3.60f, 0.06f, 0.68f), MatLib.BenchTop, Layers.Prop);
            BoxPrim(t, "BenchApron", new Vector3(0f, 0.84f, 0.43f), new Vector3(3.50f, 0.10f, 0.03f), MatLib.BenchFrame, Layers.Prop);
            for (int ix = 0; ix < 2; ix++)
                for (int iz = 0; iz < 2; iz++)
                    BoxPrim(t, "BenchLeg", new Vector3(ix == 0 ? -1.66f : 1.66f, 0.45f, iz == 0 ? 0.49f : 1.03f), new Vector3(0.07f, 0.90f, 0.07f), MatLib.BenchFrame, Layers.Prop);
            // low rail at the back of the bench so loose items stay on it
            BoxPrim(t, "BenchRail", new Vector3(0f, 0.975f, 1.085f), new Vector3(3.50f, 0.05f, 0.025f), MatLib.BenchFrame, Layers.Prop);

            // ---------------- lights ----------------
            AddLight(t, "KeyLight", LightType.Directional, new Vector3(0f, 3f, 2f), new Vector3(52f, -28f, 0f), new Color(1f, 0.96f, 0.90f), 0.55f, 0f, 0f, true);
            AddLight(t, "LaneSpotL", LightType.Spot, new Vector3(-2.0f, 3.15f, 8.5f), new Vector3(74f, 0f, 0f), new Color(1f, 0.95f, 0.86f), 2.9f, 26f, 92f, false);
            AddLight(t, "LaneSpotC", LightType.Spot, new Vector3(0f, 3.15f, 8.5f), new Vector3(74f, 0f, 0f), new Color(1f, 0.95f, 0.86f), 2.9f, 26f, 92f, true);
            AddLight(t, "LaneSpotR", LightType.Spot, new Vector3(2.0f, 3.15f, 8.5f), new Vector3(74f, 0f, 0f), new Color(1f, 0.95f, 0.86f), 2.9f, 26f, 92f, false);
            AddLight(t, "BenchSpot", LightType.Spot, new Vector3(0f, 2.95f, 0.80f), new Vector3(90f, 0f, 0f), new Color(1f, 0.93f, 0.82f), 2.6f, 7.5f, 112f, false);
            AddLight(t, "FillLight", LightType.Point, new Vector3(0f, 2.6f, -1.6f), Vector3.zero, new Color(0.80f, 0.88f, 1.0f), 0.9f, 9f, 0f, false);
            AddLight(t, "CarSpot", LightType.Spot, new Vector3(-6.7f, 3.15f, 1.6f), new Vector3(70f, 0f, 0f), new Color(1f, 0.96f, 0.90f), 2.8f, 16f, 100f, false);
            AddLight(t, "CarFill", LightType.Point, new Vector3(-9.2f, 2.5f, 6.5f), Vector3.zero, new Color(0.82f, 0.90f, 1.0f), 0.9f, 12f, 0f, false);

            // ---------------- guns lying on the bench at start ----------------
            // All three lie on their right sides with the top (sights) toward the player and the muzzle to the right.
            // Local axes under 'lying': gun +Z (muzzle) -> world +X, gun +Y (top) -> world -Z, gun +X (right side) -> world -Y.
            Quaternion lying = Quaternion.AngleAxis(180f, Vector3.right) * Quaternion.Euler(0f, 90f, 0f) * Quaternion.Euler(0f, 0f, 90f);

            // Shotgun on the left, pistol in the middle, rifle on the right. Free bodies so they rest on the bench top.
            GunController shotgun = GunModels.BuildShotgun();
            shotgun.transform.SetParent(world, true);
            shotgun.transform.SetPositionAndRotation(new Vector3(-1.15f, 0.976f, 0.97f), lying);
            PutGunOnBench(shotgun);

            GunController pistol = GunModels.BuildPistol();
            pistol.transform.SetParent(world, true);
            pistol.transform.SetPositionAndRotation(new Vector3(-0.15f, 0.9775f, 0.90f), lying);
            PutGunOnBench(pistol);

            GunController rifle = GunModels.BuildRifle();
            rifle.transform.SetParent(world, true);
            rifle.transform.SetPositionAndRotation(new Vector3(0.75f, 0.983f, 0.64f), lying);
            PutGunOnBench(rifle);

            // ---------------- spare magazines (front left and the right strip, clear of the guns) ----------------
            SpareMag(GunKind.Pistol, 15, t, new Vector3(-1.22f, 0.971f, 0.54f), Quaternion.Euler(90f, 18f, 0f));
            SpareMag(GunKind.Pistol, 15, t, new Vector3(-1.13f, 0.971f, 0.68f), Quaternion.Euler(90f, -12f, 0f));
            SpareMag(GunKind.Pistol, 15, t, new Vector3(-1.06f, 0.971f, 0.56f), Quaternion.Euler(90f, 35f, 0f));
            SpareMag(GunKind.Rifle, 30, t, new Vector3(1.48f, 0.971f, 0.70f), Quaternion.Euler(90f, 4f, 0f));
            SpareMag(GunKind.Rifle, 30, t, new Vector3(1.56f, 0.971f, 0.70f), Quaternion.Euler(90f, -3f, 0f));
            SpareMag(GunKind.Rifle, 30, t, new Vector3(1.64f, 0.971f, 0.70f), Quaternion.Euler(90f, 5f, 0f));
            SpareMag(GunKind.Rifle, 30, t, new Vector3(1.72f, 0.971f, 0.70f), Quaternion.Euler(90f, -4f, 0f));

            // ---------------- shell tray (front left corner) ----------------
            BoxPrim(t, "ShellTray", new Vector3(-1.45f, 0.957f, 0.60f), new Vector3(0.32f, 0.014f, 0.21f), MatLib.RangeYellow, Layers.Prop);
            for (int row = 0; row < 4; row++)
            {
                for (int col = 0; col < 7; col++)
                {
                    Vector3 sp = new Vector3(-1.575f + col * 0.042f, 0.976f, 0.53f + row * 0.045f);
                    ShellItem shell = GunModels.MakeShell(t, sp, Quaternion.Euler(0f, 90f, 0f));
                    shell.SetPhysics(true);
                    PartFactory.SetLayer(shell.gameObject, Layers.Item);
                }
            }

            // ---------------- reset pad ----------------
            Material resetMat = MatLib.Emissive("ResetBlue", new Color(0.12f, 0.50f, 1.0f), 1.35f);
            BoxPrim(t, "ResetBase", new Vector3(-0.80f, 0.966f, 0.56f), new Vector3(0.13f, 0.032f, 0.13f), MatLib.BenchFrame, Layers.Prop);
            GameObject btn = BoxPrim(t, "ResetButton", new Vector3(-0.80f, 0.986f, 0.56f), new Vector3(0.095f, 0.014f, 0.095f), resetMat, Layers.Prop, false);
            RangeButton rb = btn.AddComponent<RangeButton>();
            rb.SetMaterial(resetMat);
            ResetPad = rb;
            GrabPoint rp = btn.AddComponent<GrabPoint>();
            rp.kind = GrabKind.ButtonRangeReset;
            rp.gun = null;
            rp.radius = 0.075f;
            rp.priority = 0.9f;
            rp.handMask = 3;
            rp.rangeButton = rb;
            GunModels.MakeText(t, "ResetLabel", new Vector3(-0.80f, 0.9535f, 0.655f), new Vector3(90f, 0f, 0f), 60, 0.0022f, new Color(0.55f, 0.82f, 1f));

            // ---------------- car key fob on the bench ----------------
            CarKeyItem key = CarModels.BuildKeyFob(t, new Vector3(-0.58f, 0.975f, 0.56f), Quaternion.Euler(0f, -18f, 0f));
            key.SetPhysics(true);
            GunModels.MakeText(t, "CarKeyLabel", new Vector3(-0.58f, 0.9535f, 0.625f), new Vector3(90f, 0f, 0f), 60, 0.0020f, new Color(1f, 0.72f, 0.62f)).text = "CAR KEY";

            // ---------------- the sports car in the open bay on the left ----------------
            CarModels.Build(t, new Vector3(-6.7f, 0.03f, 3.3f), Quaternion.Euler(0f, 8f, 0f));

            // ---------------- targets ----------------
            SteelPopper.Create(t, new Vector3(-2.25f, 0f, 5.6f), 100);
            SteelPopper.Create(t, new Vector3(-1.75f, 0f, 7.6f), 125);
            SteelPopper.Create(t, new Vector3(-2.05f, 0f, 9.6f), 150);

            PaperTarget.Create(t, new Vector3(0f, 1.65f, 8.0f), 0.62f, 100);
            BoxPrim(t, "PaperStandPost", new Vector3(0f, 0.66f, 8.04f), new Vector3(0.07f, 1.32f, 0.06f), MatLib.BenchFrame, Layers.Env);
            BoxPrim(t, "PaperStandBase", new Vector3(0f, 0.03f, 8.04f), new Vector3(0.60f, 0.06f, 0.50f), MatLib.TargetSteel, Layers.Env);

            // gong frame in the right lane
            BoxPrim(t, "GongPostA", new Vector3(1.12f, 1.45f, 12.9f), new Vector3(0.08f, 2.90f, 0.08f), MatLib.BenchFrame, Layers.Env);
            BoxPrim(t, "GongPostB", new Vector3(3.40f, 1.45f, 12.9f), new Vector3(0.08f, 2.90f, 0.08f), MatLib.BenchFrame, Layers.Env);
            BoxPrim(t, "GongBar", new Vector3(2.26f, 2.90f, 12.9f), new Vector3(2.40f, 0.08f, 0.08f), MatLib.BenchFrame, Layers.Env);
            SwingingGong.Create(t, new Vector3(2.00f, 2.86f, 11.6f), 0.15f, 150, 0.55f);
            SwingingGong.Create(t, new Vector3(2.20f, 2.86f, 15.2f), 0.22f, 200, 0.50f);

            // ---------------- lane signs ----------------
            GunModels.MakeText(t, "SignLane1", new Vector3(-2.0f, 2.95f, 3.2f), new Vector3(0f, 180f, 0f), 64, 0.006f, new Color(1f, 0.80f, 0.25f)).text = "LANE 1  STEEL";
            GunModels.MakeText(t, "SignLane2", new Vector3(0f, 2.55f, 3.2f), new Vector3(0f, 180f, 0f), 64, 0.006f, new Color(1f, 0.80f, 0.25f)).text = "LANE 2  PAPER";
            GunModels.MakeText(t, "SignLane3", new Vector3(2.0f, 2.95f, 3.2f), new Vector3(0f, 180f, 0f), 64, 0.006f, new Color(1f, 0.80f, 0.25f)).text = "LANE 3  GONGS";
            GunModels.MakeText(t, "SignCarBay", new Vector3(-6.7f, 2.85f, 1.2f), new Vector3(0f, 180f, 0f), 72, 0.008f, new Color(1f, 0.80f, 0.25f)).text = "CAR BAY";

            // ---------------- HUD board above the shooting line ----------------
            GameObject hudRoot = new GameObject("Hud");
            hudRoot.transform.SetParent(t, false);
            hudRoot.transform.position = new Vector3(0f, 2.46f, 1.55f);
            hudRoot.transform.rotation = Quaternion.Euler(-26f, 0f, 0f);
            BoxPrim(hudRoot.transform, "HudPanel", Vector3.zero, new Vector3(1.80f, 0.44f, 0.03f), MatLib.BlackMatte, Layers.Prop);
            RangeHud hud = hudRoot.AddComponent<RangeHud>();
            hud.stats = GunModels.MakeText(hudRoot.transform, "Stats", new Vector3(0f, 0.085f, -0.03f), Vector3.zero, 64, 0.0042f, new Color(1f, 0.86f, 0.45f));
            hud.info = GunModels.MakeText(hudRoot.transform, "Controls", new Vector3(0f, -0.105f, -0.03f), Vector3.zero, 56, 0.0021f, new Color(0.82f, 0.90f, 1f));
            hud.info.text = "L stick: walk   R stick: turn   L menu: smooth / snap turn   TRIGGER: fire   A/X: mag out, slide\nGRIP near a gun: pick it up and hold it   GRIP again or B/Y: drop it\nCAR KEY: L trigger gas, R trigger / R stick steer   Blue pad: reset targets, score, holes, car";

            // ---------------- reflection probe (gives the metal its shine) ----------------
            GameObject pgo = new GameObject("ReflectionProbe");
            pgo.transform.SetParent(t, false);
            pgo.transform.position = new Vector3(-2.7f, 1.75f, 5.5f);
            ReflectionProbe probe = pgo.AddComponent<ReflectionProbe>();
            probe.mode = ReflectionProbeMode.Realtime;
            probe.refreshMode = ReflectionProbeRefreshMode.ViaScripting;
            probe.timeSlicingMode = ReflectionProbeTimeSlicingMode.NoTimeSlicing;
            probe.size = new Vector3(18.5f, 8.5f, 32f);
            probe.center = Vector3.zero;
            probe.resolution = 128;
            probe.hdr = false;
            probe.intensity = 1.35f;
            probe.boxProjection = true;
            probe.clearFlags = ReflectionProbeClearFlags.SolidColor;
            probe.backgroundColor = new Color(0.045f, 0.05f, 0.065f);
            probe.nearClipPlane = 0.1f;
            probe.farClipPlane = 60f;
            probe.importance = 1;
            probe.cullingMask = ~(1 << Layers.Hand);
            Probe = probe;
            probe.RenderProbe();

            return rb;
        }

        /// <summary>Lets a gun rest on the bench as a free physics body (it is kinematic while it is held).</summary>
        static void PutGunOnBench(GunController gun)
        {
            if (gun.body != null)
            {
                gun.body.isKinematic = false;
                gun.body.WakeUp();
            }
        }

        static void SpareMag(GunKind kind, int capacity, Transform parent, Vector3 pos, Quaternion rot)
        {
            GunMagazine mag = GunModels.MakeMagazine(kind, capacity, parent, pos, rot, kind == GunKind.Pistol ? "SpareMag_Pistol" : "SpareMag_Rifle");
            mag.SetPhysics(true);
            PartFactory.SetLayer(mag.gameObject, Layers.Item);
        }

        /// <summary>Renders the reflection probe again (used after the first frames once everything has settled).</summary>
        public static void ReRenderProbe()
        {
            if (Probe != null) Probe.RenderProbe();
        }
    }
}
