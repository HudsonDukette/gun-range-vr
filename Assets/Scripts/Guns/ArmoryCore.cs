using System.Collections.Generic;
using UnityEngine;
using static GunRange.ArmoryKit;

namespace GunRange
{
    /// <summary>Shared helpers for the armory gun builders.</summary>
    public static class ArmoryKit
    {
        public static GameObject Solid(Transform root, string name, PartMesh pm, Material mat, bool coat = true, bool collider = true)
        {
            return PartFactory.Create(name, root, pm, mat, coat ? MatLib.Coat : null, collider);
        }

        public static MovingPart Mov(Transform root, string name, PartMesh pm, Material mat, Vector3 axis, float travel)
        {
            return GunModels.MakePart(root, name, pm, mat, axis, travel);
        }

        public static GrabPoint Grab(Transform parent, string name, Vector3 localPos, GrabKind kind, GunController gun, float radius, float priority)
        {
            return GunModels.AddGrab(parent, name, localPos, kind, gun, radius, 3, priority);
        }

        public static Quaternion HR(Vector3 backOfHandZ, Vector3 fingersY)
        {
            return Quaternion.LookRotation(backOfHandZ.normalized, fingersY.normalized);
        }

        /// <summary>Designed right-hand pose; the left-hand pose is its mirror across X.</summary>
        public static void Pose(GrabPoint gp, Vector3 posR, Quaternion rotR)
        {
            Vector3 f = rotR * Vector3.forward;
            Quaternion rotL = Quaternion.LookRotation(new Vector3(-f.x, f.y, f.z), rotR * Vector3.up);
            GunModels.DesignPose(gp, posR, rotR, new Vector3(-posR.x, posR.y, posR.z), rotL);
        }

        public static void GripAt(GunController g, Vector3 pos, float radius = 0.085f)
        {
            g.grip = Grab(g.transform, "Grip", pos, GrabKind.Grip, g, radius, 2f);
            Pose(g.grip, pos + new Vector3(0.010f, 0f, 0f), HR(Vector3.right, Vector3.forward));
        }

        public static void PistolSupport(GunController g, Vector3 pos, float radius = 0.085f)
        {
            g.support = Grab(g.transform, "Support", pos, GrabKind.SupportGrip, g, radius, 1.5f);
            Pose(g.support, pos + new Vector3(0.045f, 0f, 0.004f), HR(Vector3.right, Vector3.forward));
        }

        public static void SupportAt(GunController g, Vector3 pos, float radius = 0.11f)
        {
            g.support = Grab(g.transform, "Support", pos, GrabKind.SupportGrip, g, radius, 1.5f);
            Pose(g.support, new Vector3(0.006f, pos.y, pos.z), HR(new Vector3(0.55f, -0.83f, 0f), Vector3.forward));
        }

        public static void Display(GunController g, float x, float y, float z)
        {
            g.displayText = GunModels.MakeText(g.transform, "AmmoDisplay", new Vector3(x, y, z), new Vector3(0f, 180f, 0f), 60, 0.0017f, new Color(1f, 0.82f, 0.42f));
        }

        public static GunSpec Spec(GunKind kind, GunClass cls, string id, string display, string caliber, AudioClip clip, int capacity, float rpm)
        {
            return new GunSpec
            {
                kind = kind,
                gunClass = cls,
                magId = id,
                displayName = display,
                caliber = caliber,
                shotClip = clip,
                magazineCapacity = capacity,
                rpm = rpm,
                fireMode = FireMode.Semi,
                modes = new[] { FireMode.Semi },
                pellets = 1,
                spreadDeg = 0.35f,
                recoilRot = 5f,
                recoilPos = 0.014f,
                recoilYaw = 1f,
                recoilRoll = 2.5f,
                haptic = 0.6f,
                muzzleSize = 1f,
                bigFlash = false,
                tubeCapacity = 0
            };
        }

        /// <summary>Trigger guard and moving trigger for a long gun. topY is the receiver bottom line.</summary>
        public static void TriggerAt(GunController g, Transform root, float topY, float zRear, float guardDrop, Material guardMat)
        {
            PartMesh guard = new PartMesh();
            guard.Bar(new Vector3(0f, topY - guardDrop, zRear + 0.058f), new Vector3(0f, topY - guardDrop, zRear), 0.016f, 0.006f, 0.002f, Vector3.up);
            guard.Bar(new Vector3(0f, topY - guardDrop, zRear + 0.058f), new Vector3(0f, topY + 0.004f, zRear + 0.066f), 0.016f, 0.006f, 0.002f, Vector3.up);
            ArmoryKit.Solid(root, "TriggerGuard", guard, guardMat);
            PartMesh t = new PartMesh();
            t.Bar(new Vector3(0f, topY - 0.008f, zRear + 0.034f), new Vector3(0f, topY - 0.032f, zRear + 0.027f), 0.007f, 0.006f, 0.002f, Vector3.forward);
            g.triggerPart = Mov(root, "Trigger", t, MatLib.StainlessSteel, Vector3.back, 0.010f);
        }

        /// <summary>Pistol grip from a top point down to a bottom point (rear of trigger guard).</summary>
        public static void LongGrip(GunController g, Vector3 top, Vector3 bot, Material mat, float width = 0.040f, float thick = 0.034f, bool coat = false)
        {
            PartMesh grip = new PartMesh { useCoat = coat };
            grip.Bar(bot, top, width, thick, 0.012f, Vector3.forward);
            ArmoryKit.Solid(g.transform, "PistolGrip", grip, mat, coat);
            PartMesh pads = new PartMesh { useCoat = false };
            for (int s = -1; s <= 1; s += 2)
            {
                float x = s * (width * 0.5f + 0.001f);
                pads.Bar(Vector3.Lerp(bot, top, 0.12f) + Vector3.right * x, Vector3.Lerp(bot, top, 0.90f) + Vector3.right * x, 0.004f, thick * 0.82f, 0.002f, Vector3.forward);
            }
            ArmoryKit.Solid(g.transform, "GripPads", pads, MatLib.GripRubber, false, false);
            GripAt(g, Vector3.Lerp(bot, top, 0.45f), 0.085f);
        }

        /// <summary>Fire selector lever on the left side of the gun.</summary>
        public static void Selector(GunController g, Vector3 pivot, float len)
        {
            Transform root = g.transform;
            PartMesh sel = new PartMesh();
            sel.Cylinder(new Vector3(pivot.x + 0.006f, pivot.y, pivot.z), new Vector3(pivot.x - 0.008f, pivot.y, pivot.z), 0.0065f, Vector3.up, 12);
            sel.Bar(new Vector3(pivot.x - 0.008f, pivot.y, pivot.z), new Vector3(pivot.x - 0.008f, pivot.y, pivot.z - len), 0.006f, 0.005f, 0.002f, Vector3.up);
            g.selector = GunModels.MakePart(root, "FireSelector", sel, MatLib.StainlessSteel, Vector3.forward, 0.012f);
            g.selectorBtn = Grab(root, "Selector", new Vector3(pivot.x - 0.010f, pivot.y, pivot.z - len), GrabKind.ButtonSelector, g, 0.040f, 0.8f);
            g.selectorBtn.followObject = null;
        }

        /// <summary>Seated detachable magazine in a magazine well marker.</summary>
        public static void Mag(GunController g, int capacity, Vector3 wellPos, Quaternion wellRot, string magId, bool straight = false, Vector3? scale = null)
        {
            g.magWell = GunModels.Marker(g.transform, "MagWell", wellPos);
            g.magWell.localRotation = wellRot;
            GunMagazine m = GunModels.MakeMagazine(GunKind.Rifle, capacity, g.magWell, Vector3.zero, Quaternion.identity, "Magazine", -1, magId, straight);
            m.rb.isKinematic = true;
            if (scale.HasValue) m.transform.localScale = scale.Value;
            g.magazine = m;
        }

        public static GrabPoint MoveGrab(GunController g, MovingPart part, Transform parent, string name, Vector3 localPos, GrabKind kind, float radius, float priority)
        {
            GrabPoint gp = Grab(parent, name, localPos, kind, g, radius, priority);
            gp.followObject = null;
            gp.drivePart = part;
            return gp;
        }

        /// <summary>Rifle scope with two mounts and dark lenses, built along Z. y is the scope axis height.</summary>
        public static void AddScope(Transform root, float y, float zCenter, float len, float tubeR, float bellR)
        {
            float z0 = zCenter - len * 0.5f, z1 = zCenter + len * 0.5f;
            PartMesh sc = new PartMesh();
            sc.Cylinder(new Vector3(0, y, z0), new Vector3(0, y, z1), tubeR, Vector3.up, 14);
            sc.Frustum(new Vector3(0, y, z1), new Vector3(0, y, z1 + len * 0.16f), tubeR, bellR, Vector3.up, 14);
            sc.Frustum(new Vector3(0, y, z0 - len * 0.12f), new Vector3(0, y, z0), bellR * 0.9f, tubeR, Vector3.up, 14);
            sc.Cylinder(new Vector3(0, y + tubeR * 0.4f, zCenter), new Vector3(0, y + tubeR * 1.6f, zCenter), tubeR * 0.55f, Vector3.up, 10);
            sc.Cylinder(new Vector3(tubeR * 0.4f, y, zCenter), new Vector3(tubeR * 1.6f, y, zCenter), tubeR * 0.55f, Vector3.up, 10);
            ArmoryKit.Solid(root, "Scope", sc, MatLib.BlackAnodized);
            PartMesh mnt = new PartMesh();
            mnt.Box(new Vector3(0, y - tubeR - 0.008f, zCenter - len * 0.22f), new Vector3(0.024f, 0.026f, 0.016f));
            mnt.Box(new Vector3(0, y - tubeR - 0.008f, zCenter + len * 0.22f), new Vector3(0.024f, 0.026f, 0.016f));
            ArmoryKit.Solid(root, "ScopeMount", mnt, MatLib.DarkSteel);
            PartMesh lens = new PartMesh { useCoat = false };
            lens.Cylinder(new Vector3(0, y, z1 + len * 0.158f), new Vector3(0, y, z1 + len * 0.163f), bellR * 0.82f, Vector3.up, 14);
            lens.Cylinder(new Vector3(0, y, z0 - len * 0.118f), new Vector3(0, y, z0 - len * 0.113f), bellR * 0.72f, Vector3.up, 14);
            ArmoryKit.Solid(root, "ScopeLens", lens, MatLib.BlackMatte, false, false);
        }

        /// <summary>Folded bipod under the barrel at z, legs pointing back and down.</summary>
        public static void AddBipod(Transform root, float y, float z, float legLen)
        {
            PartMesh bp = new PartMesh();
            bp.Box(new Vector3(0, y, z), new Vector3(0.036f, 0.024f, 0.030f));
            for (int s = -1; s <= 1; s += 2)
            {
                bp.Cylinder(new Vector3(s * 0.016f, y - 0.006f, z - 0.006f), new Vector3(s * 0.030f, y - 0.006f - legLen * 0.55f, z - legLen * 0.45f), 0.006f, Vector3.up, 10);
                bp.Cylinder(new Vector3(s * 0.030f, y - 0.006f - legLen * 0.55f, z - legLen * 0.45f), new Vector3(s * 0.034f, y - 0.006f - legLen, z - legLen * 0.60f), 0.005f, Vector3.up, 10);
                bp.Sphere(new Vector3(s * 0.034f, y - 0.006f - legLen, z - legLen * 0.60f), 0.009f, 8, 6);
            }
            ArmoryKit.Solid(root, "Bipod", bp, MatLib.DarkSteel);
        }

        /// <summary>Slotted muzzle brake / flash hider around the barrel end.</summary>
        public static void AddBrake(Transform root, float y, float z0, float z1, float r, Material mat, int ports = 3)
        {
            PartMesh br = new PartMesh();
            br.Cylinder(new Vector3(0, y, z0), new Vector3(0, y, z1), r, Vector3.up, 16);
            br.Box(new Vector3(0, y + r * 0.5f, (z0 + z1) * 0.5f), new Vector3(r * 1.4f, r * 0.8f, z1 - z0));
            ArmoryKit.Solid(root, "MuzzleBrake", br, mat);
            PartMesh slots = new PartMesh { useCoat = false };
            float span = (z1 - z0) * 0.68f;
            for (int i = 0; i < ports; i++)
            {
                float z = z0 + (z1 - z0) * 0.14f + span * (i + 0.5f) / ports;
                slots.Box(new Vector3(0, y + r * 0.5f, z), new Vector3(r * 2.2f, r * 1.1f, (z1 - z0) * 0.07f));
            }
            ArmoryKit.Solid(root, "BrakePorts", slots, MatLib.BlackMatte, false, false);
        }

        /// <summary>Top rail (picatinny style) from z0 to z1 at height y.</summary>
        public static void TopRail(Transform root, float y, float z0, float z1, float width = 0.022f)
        {
            PartMesh rail = new PartMesh();
            rail.Bar(new Vector3(0, y, z0), new Vector3(0, y, z1), width, 0.008f, 0.002f, Vector3.up);
            int n = Mathf.Max(2, (int)((z1 - z0) / 0.016f));
            for (int i = 0; i < n; i++)
                rail.Box(new Vector3(0, y + 0.0055f, z0 + 0.008f + i * (z1 - z0 - 0.016f) / Mathf.Max(1, n - 1)), new Vector3(width * 0.95f, 0.004f, 0.008f));
            ArmoryKit.Solid(root, "TopRail", rail, MatLib.DarkSteel, true, false);
        }
    }

    public class PistolCfg
    {
        public string id, display, caliber;
        public int capacity;
        public AudioClip clip;
        public float length = 0.24f, gripLen = 0.088f, width = 0.030f, rpm = 400f;
        public float recoilRot = 6f, recoilPos = 0.015f, haptic = 0.65f, muzzleSize = 1f;
        public bool boxy, woodGrip, rail, hasHammer = true, spurHammer, bigFlash;
        public Material frameMat, slideMat, gripMat;
        public float barrelR = 0.0082f, barrelY = 0.016f, slideH = 0.016f;
    }

    public class RevolverCfg
    {
        public string id, display, caliber;
        public int capacity = 6;
        public AudioClip clip;
        public float barrelLen = 0.17f, barrelR = 0.011f, rpm = 250f, recoilRot = 9f, recoilPos = 0.022f, haptic = 0.85f, muzzleSize = 1.25f;
        public bool rib, fullLug;
        public Material frameMat, gripMat, cylinderMat;
    }

    /// <summary>Pistols (slide action, detachable magazine) and revolvers (cylinder, reload with A/X).</summary>
    public static partial class ArmoryPistols
    {
        public static GunController BuildPistol(PistolCfg c)
        {
            GunSpec spec = ArmoryKit.Spec(GunKind.Pistol, GunClass.Pistol, c.id, c.display, c.caliber, c.clip, c.capacity, c.rpm);
            spec.recoilRot = c.recoilRot;
            spec.recoilPos = c.recoilPos;
            spec.haptic = c.haptic;
            spec.muzzleSize = c.muzzleSize;
            spec.bigFlash = c.bigFlash;
            spec.spreadDeg = 0.30f;
            spec.mass = c.boxy ? 0.9f : 1.1f;
            GunController g = GunModels.NewGun("Pistol_" + c.id, spec);
            Transform root = g.transform;
            float L = c.length, w = c.width, yB = c.barrelY, sh = c.slideH;
            float z0 = -L * 0.42f, z1 = L * 0.58f;
            float yS0 = yB - 0.009f;
            float gTopY = yB - 0.046f;
            Vector3 gTop = new Vector3(0, gTopY, 0.004f);
            Vector3 gBot = new Vector3(0, gTopY - c.gripLen, 0.004f - c.gripLen * 0.42f);
            Vector3 gripDir = (gTop - gBot).normalized;
            float gripW = w + 0.016f;

            // ---- frame ----
            PartMesh frame = new PartMesh();
            frame.Bar(new Vector3(0, gTopY + 0.008f, z0 * 0.80f), new Vector3(0, gTopY + 0.008f, z1 - 0.028f), w, 0.024f, 0.004f, Vector3.up);
            frame.Bar(new Vector3(0, gTopY + 0.010f, z0 * 0.88f), new Vector3(0, gTopY + 0.010f, z0 * 0.25f), w + 0.004f, 0.014f, 0.003f, Vector3.up);
            if (c.rail)
            {
                frame.Bar(new Vector3(0, yS0 - 0.024f, 0.022f), new Vector3(0, yS0 - 0.024f, z1 - 0.030f), w - 0.004f, 0.008f, 0.002f, Vector3.up);
                for (int i = 0; i < 4; i++) frame.Box(new Vector3(0, yS0 - 0.020f, 0.034f + i * 0.018f), new Vector3(w - 0.006f, 0.006f, 0.008f));
            }
            if (c.boxy)
            {
                frame.Bar(new Vector3(0, yB - 0.032f, 0.050f), new Vector3(0, yB - 0.064f, 0.050f), 0.014f, 0.006f, 0.002f, Vector3.up);
                frame.Bar(new Vector3(0, yB - 0.064f, 0.047f), new Vector3(0, yB - 0.064f, -0.018f), 0.014f, 0.006f, 0.002f, Vector3.up);
                frame.Bar(new Vector3(0, yB - 0.036f, -0.022f), new Vector3(0, yB - 0.062f, -0.020f), 0.014f, 0.006f, 0.002f, Vector3.up);
            }
            else
            {
                frame.Bar(new Vector3(0, yB - 0.032f, 0.050f), new Vector3(0, yB - 0.062f, 0.042f), 0.013f, 0.006f, 0.002f, Vector3.forward);
                frame.Bar(new Vector3(0, yB - 0.062f, 0.042f), new Vector3(0, yB - 0.062f, -0.020f), 0.013f, 0.006f, 0.002f, Vector3.forward);
            }
            frame.Bar(gBot, gTop, gripW, 0.036f, 0.009f, Vector3.forward);
            PartFactory.Create("Frame", root, frame, c.frameMat, MatLib.Coat);

            // ---- grip panels + checkering ----
            PartMesh panels = new PartMesh { useCoat = c.woodGrip };
            for (int s = -1; s <= 1; s += 2)
            {
                float x = s * (gripW * 0.5f + 0.001f);
                panels.Bar(gBot + gripDir * 0.012f + Vector3.right * x, gTop - gripDir * 0.010f + Vector3.right * x, 0.006f, 0.032f, 0.003f, Vector3.forward);
                for (int i = 0; i < 5; i++)
                {
                    Vector3 p = Vector3.Lerp(gBot, gTop, 0.22f + i * 0.14f) + Vector3.right * (x + s * 0.0032f);
                    panels.Box(p, new Vector3(0.002f, 0.010f, 0.028f));
                }
            }
            Solid(root, "GripPanels", panels, c.gripMat, c.woodGrip);

            // ---- barrel, guide rod, bore ----
            PartMesh barrel = new PartMesh();
            barrel.Cylinder(new Vector3(0, yB, z0 + 0.020f), new Vector3(0, yB, z1), c.barrelR, Vector3.up, 18);
            barrel.Frustum(new Vector3(0, yB, z1 - 0.006f), new Vector3(0, yB, z1 + 0.003f), c.barrelR + 0.0012f, c.barrelR + 0.0008f, Vector3.up, 18);
            PartFactory.Create("Barrel", root, barrel, MatLib.Chrome, MatLib.Coat);
            PartMesh guide = new PartMesh();
            guide.Cylinder(new Vector3(0, yB - 0.013f, z0 + 0.035f), new Vector3(0, yB - 0.013f, z1 - 0.020f), 0.0042f, Vector3.up, 12);
            PartFactory.Create("GuideRod", root, guide, MatLib.StainlessSteel, MatLib.Coat);
            PartMesh bore = new PartMesh { useCoat = false };
            bore.Cylinder(new Vector3(0, yB, z1 + 0.0010f), new Vector3(0, yB, z1 + 0.0038f), c.barrelR * 0.56f, Vector3.up, 12);
            PartFactory.Create("Bore", root, bore, MatLib.BlackMatte, null, false);

            // ---- slide ----
            float sTop = yB + sh;
            float sMid = (yS0 + sTop) * 0.5f;
            float sHt = sh + 0.009f;
            PartMesh slide = new PartMesh();
            slide.Bar(new Vector3(0, sMid, z0), new Vector3(0, sMid, z1 - (c.boxy ? 0.006f : 0.010f)), w, sHt, 0.004f, Vector3.up);
            slide.Box(new Vector3(0, sTop + 0.001f, z0 + 0.010f), new Vector3(w * 0.86f, 0.006f, 0.012f));
            slide.Box(new Vector3(w * 0.30f, sTop + 0.005f, z0 + 0.010f), new Vector3(w * 0.26f, 0.006f, 0.010f));
            slide.Box(new Vector3(-w * 0.30f, sTop + 0.005f, z0 + 0.010f), new Vector3(w * 0.26f, 0.006f, 0.010f));
            slide.Box(new Vector3(0, sTop + 0.006f, z1 - 0.022f), new Vector3(0.004f, 0.010f, 0.012f));
            for (int i = 0; i < 6; i++)
            {
                float z = z0 + 0.024f + i * 0.0085f;
                slide.Box(new Vector3(w * 0.5f + 0.0008f, yB + 0.002f, z), new Vector3(0.0018f, sh * 0.85f, 0.0032f));
                slide.Box(new Vector3(-w * 0.5f - 0.0008f, yB + 0.002f, z), new Vector3(0.0018f, sh * 0.85f, 0.0032f));
            }
            g.slide = GunModels.MakePart(root, "Slide", slide, c.slideMat, Vector3.back, L * 0.21f);

            // ejection port recess and sight dots move with the slide
            PartMesh port = new PartMesh { useCoat = false };
            port.Box(new Vector3(w * 0.5f + 0.0012f, yB + 0.004f, z0 + 0.085f), new Vector3(0.002f, sh * 0.55f, 0.026f));
            PartFactory.Create("EjectionPortRecess", g.slide.transform, port, MatLib.BlackMatte, null, false);
            PartMesh dotF = new PartMesh { useCoat = false };
            dotF.Sphere(new Vector3(0, sTop + 0.012f, z1 - 0.022f), 0.0016f, 8, 6);
            PartFactory.Create("SightDot_Front", g.slide.transform, dotF, MatLib.SightOrange, null, false);
            PartMesh dotR = new PartMesh { useCoat = false };
            dotR.Sphere(new Vector3(w * 0.30f, sTop + 0.009f, z0 + 0.010f), 0.0014f, 8, 6);
            dotR.Sphere(new Vector3(-w * 0.30f, sTop + 0.009f, z0 + 0.010f), 0.0014f, 8, 6);
            PartFactory.Create("SightDots_Rear", g.slide.transform, dotR, MatLib.SightGreen, null, false);

            // ---- trigger, hammer, levers ----
            PartMesh trig = new PartMesh();
            trig.Bar(new Vector3(0, yB - 0.024f, 0.004f), new Vector3(0, yB - 0.050f, -0.003f), 0.007f, 0.006f, 0.002f, Vector3.forward);
            g.triggerPart = GunModels.MakePart(root, "Trigger", trig, MatLib.StainlessSteel, Vector3.back, 0.010f);

            if (c.hasHammer)
            {
                PartMesh ham = new PartMesh();
                if (c.spurHammer)
                {
                    ham.Bar(new Vector3(0, yB + 0.002f, z0 + 0.004f), new Vector3(0, yB + 0.024f, z0 - 0.010f), 0.008f, 0.007f, 0.002f, Vector3.forward);
                    ham.Box(new Vector3(0, yB + 0.026f, z0 - 0.012f), new Vector3(0.012f, 0.006f, 0.014f));
                }
                else
                {
                    ham.Box(new Vector3(0, yB + 0.008f, z0 - 0.002f), new Vector3(0.010f, 0.014f, 0.012f));
                }
                g.hammer = GunModels.MakePart(root, "Hammer", ham, MatLib.DarkSteel, new Vector3(0f, -1f, 0.45f), 0.016f);
            }

            PartMesh levers = new PartMesh();
            levers.Box(new Vector3(-w * 0.5f - 0.002f, yB - 0.014f, z0 + 0.052f), new Vector3(0.004f, 0.007f, 0.028f));
            levers.Cylinder(new Vector3(-w * 0.5f - 0.003f, yB - 0.004f, z0 + 0.082f), new Vector3(w * 0.5f + 0.003f, yB - 0.004f, z0 + 0.082f), 0.0032f, Vector3.up, 10);
            levers.Box(new Vector3(0, yB + sHt * 0.55f, z0 - 0.001f), new Vector3(w * 0.7f, 0.012f, 0.004f));
            PartFactory.Create("Levers", root, levers, MatLib.StainlessSteel, MatLib.Coat, false);

            // ---- magazine ----
            g.magWell = GunModels.Marker(root, "MagWell", new Vector3(0f, yB - 0.038f, 0.000f));
            g.magWell.localRotation = Quaternion.FromToRotation(Vector3.up, gripDir);
            GunMagazine mag = GunModels.MakeMagazine(GunKind.Pistol, c.capacity, g.magWell, Vector3.zero, Quaternion.identity, "Magazine_Pistol", -1, c.id);
            mag.rb.isKinematic = true;
            g.magazine = mag;

            g.muzzle = GunModels.Marker(root, "Muzzle", new Vector3(0, yB, z1 + 0.006f));
            g.ejectionPort = GunModels.Marker(root, "EjectionPort", new Vector3(w * 0.5f + 0.004f, yB + 0.010f, z0 + 0.085f));
            g.supportAnchor = GunModels.Marker(root, "SupportAnchor", new Vector3(-0.02f, gTopY - 0.040f, 0.004f));

            ArmoryKit.GripAt(g, Vector3.Lerp(gBot, gTop, 0.50f), 0.085f);
            ArmoryKit.PistolSupport(g, new Vector3(-0.022f, gTopY - 0.045f, 0.002f), 0.085f);
            g.slideGrab = ArmoryKit.Grab(root, "SlideGrab", new Vector3(0f, sTop + 0.010f, z0 + 0.020f), GrabKind.Slide, g, 0.070f, 1.0f);
            g.slideGrab.followObject = null;
            g.slideGrab.drivePart = g.slide;
            g.magReleaseBtn = ArmoryKit.Grab(root, "MagRelease", new Vector3(-gripW * 0.5f - 0.008f, yB - 0.044f, 0.002f), GrabKind.ButtonMagRelease, g, 0.040f, 0.8f);
            g.magReleaseBtn.followObject = null;
            g.actionReleaseBtn = ArmoryKit.Grab(root, "SlideRelease", new Vector3(-w * 0.5f - 0.006f, yB - 0.014f, z0 + 0.052f), GrabKind.ButtonActionRelease, g, 0.042f, 0.8f);
            g.actionReleaseBtn.followObject = null;

            ArmoryKit.Display(g, -0.050f, yB + 0.036f, z0 + 0.012f);
            GunModels.FinishGun(g);
            return g;
        }

        public static GunController BuildRevolver(RevolverCfg c)
        {
            GunSpec spec = ArmoryKit.Spec(GunKind.Pistol, GunClass.Revolver, c.id, c.display, c.caliber, c.clip, c.capacity, c.rpm);
            spec.revolver = true;
            spec.recoilRot = c.recoilRot;
            spec.recoilPos = c.recoilPos;
            spec.haptic = c.haptic;
            spec.muzzleSize = c.muzzleSize;
            spec.spreadDeg = 0.30f;
            spec.mass = 1.2f;
            GunController g = GunModels.NewGun("Revolver_" + c.id, spec);
            Transform root = g.transform;
            float yC = 0.012f, zC0 = 0.008f, zC1 = 0.056f, cr = 0.026f;

            // ---- frame ----
            PartMesh frame = new PartMesh();
            frame.Bar(new Vector3(0, yC + cr + 0.008f, -0.040f), new Vector3(0, yC + cr + 0.008f, 0.062f), 0.028f, 0.014f, 0.003f, Vector3.up);
            frame.Box(new Vector3(0, yC, -0.006f), new Vector3(0.030f, 0.060f, 0.016f));
            frame.Bar(new Vector3(0, -0.020f, -0.046f), new Vector3(0, -0.020f, 0.062f), 0.028f, 0.022f, 0.005f, Vector3.up);
            frame.Box(new Vector3(0, yC + 0.004f, 0.058f), new Vector3(0.028f, 0.052f, 0.014f));
            frame.Bar(new Vector3(0, -0.024f, 0.012f), new Vector3(0, -0.056f, 0.004f), 0.013f, 0.006f, 0.002f, Vector3.forward);
            frame.Bar(new Vector3(0, -0.056f, 0.004f), new Vector3(0, -0.056f, -0.040f), 0.013f, 0.006f, 0.002f, Vector3.forward);
            PartFactory.Create("Frame", root, frame, c.frameMat, MatLib.Coat);

            // ---- cylinder ----
            PartMesh cyl = new PartMesh();
            cyl.Cylinder(new Vector3(0, yC, zC0), new Vector3(0, yC, zC1), cr, Vector3.up, 22);
            cyl.Cylinder(new Vector3(0, yC, zC1 - 0.002f), new Vector3(0, yC, zC1 + 0.002f), cr + 0.001f, Vector3.up, 22);
            cyl.Cylinder(new Vector3(0, yC, zC0 - 0.004f), new Vector3(0, yC, zC0 + 0.004f), 0.010f, Vector3.up, 14);
            PartFactory.Create("Cylinder", root, cyl, c.cylinderMat, MatLib.Coat);
            PartMesh flutes = new PartMesh { useCoat = false };
            for (int i = 0; i < 6; i++)
            {
                float a = i * Mathf.PI / 3f + 0.3f;
                flutes.Box(new Vector3(Mathf.Cos(a) * (cr - 0.002f), yC + Mathf.Sin(a) * (cr - 0.002f), (zC0 + zC1) * 0.5f + 0.004f), new Vector3(0.006f, 0.006f, 0.030f));
            }
            Solid(root, "CylinderFlutes", flutes, MatLib.BlackMatte, false, false);
            PartMesh chambers = new PartMesh { useCoat = false };
            for (int i = 0; i < 6; i++)
            {
                float a = i * Mathf.PI / 3f;
                Vector3 p = new Vector3(Mathf.Cos(a) * 0.016f, yC + Mathf.Sin(a) * 0.016f, zC1 - 0.002f);
                chambers.Cylinder(p, p + new Vector3(0, 0, 0.006f), 0.0058f, Vector3.up, 12);
            }
            Solid(root, "CylinderChambers", chambers, MatLib.BlackMatte, false, false);

            // ---- barrel, rib, underlug ----
            float zM = zC1 + c.barrelLen;
            PartMesh barrel = new PartMesh();
            barrel.Cylinder(new Vector3(0, yC, zC1 - 0.004f), new Vector3(0, yC, zM), c.barrelR, Vector3.up, 18);
            barrel.Frustum(new Vector3(0, yC, zM - 0.008f), new Vector3(0, yC, zM + 0.003f), c.barrelR + 0.0015f, c.barrelR + 0.001f, Vector3.up, 18);
            if (c.rib)
            {
                barrel.Bar(new Vector3(0, yC + c.barrelR + 0.005f, zC1 + 0.004f), new Vector3(0, yC + c.barrelR + 0.005f, zM - 0.006f), 0.018f, 0.008f, 0.002f, Vector3.up);
                for (int i = 0; i < 7; i++)
                    barrel.Box(new Vector3(0, yC + c.barrelR + 0.0095f, zC1 + 0.024f + i * (c.barrelLen - 0.040f) / 7f), new Vector3(0.010f, 0.004f, 0.012f));
            }
            if (c.fullLug)
            {
                barrel.Bar(new Vector3(0, yC - c.barrelR - 0.006f, zC1 + 0.004f), new Vector3(0, yC - c.barrelR - 0.006f, zM - 0.004f), 0.022f, 0.014f, 0.003f, Vector3.up);
                barrel.Cylinder(new Vector3(0, yC - c.barrelR - 0.010f, zM - 0.030f), new Vector3(0, yC - c.barrelR - 0.010f, zM - 0.004f), 0.004f, Vector3.up, 10);
            }
            PartFactory.Create("Barrel", root, barrel, c.frameMat, MatLib.Coat);
            PartMesh bore = new PartMesh { useCoat = false };
            bore.Cylinder(new Vector3(0, yC, zM + 0.001f), new Vector3(0, yC, zM + 0.004f), c.barrelR * 0.62f, Vector3.up, 12);
            PartFactory.Create("Bore", root, bore, MatLib.BlackMatte, null, false);

            float sBase = yC + cr + 0.015f;
            PartMesh sights = new PartMesh();
            sights.Box(new Vector3(0, sBase, -0.030f), new Vector3(0.022f, 0.010f, 0.018f));
            sights.Box(new Vector3(0.007f, sBase + 0.007f, -0.030f), new Vector3(0.004f, 0.008f, 0.010f));
            sights.Box(new Vector3(-0.007f, sBase + 0.007f, -0.030f), new Vector3(0.004f, 0.008f, 0.010f));
            sights.Box(new Vector3(0, yC + c.barrelR + 0.017f, zM - 0.020f), new Vector3(0.005f, 0.016f, 0.024f));
            Solid(root, "Sights", sights, MatLib.DarkSteel, true, false);

            // ---- trigger + hammer + latch ----
            PartMesh trig = new PartMesh();
            trig.Bar(new Vector3(0, -0.024f, 0.006f), new Vector3(0, -0.050f, -0.002f), 0.007f, 0.006f, 0.002f, Vector3.forward);
            g.triggerPart = GunModels.MakePart(root, "Trigger", trig, MatLib.StainlessSteel, Vector3.back, 0.010f);

            PartMesh ham = new PartMesh();
            ham.Bar(new Vector3(0, yC + 0.022f, -0.040f), new Vector3(0, yC + 0.044f, -0.056f), 0.009f, 0.008f, 0.002f, Vector3.forward);
            ham.Box(new Vector3(0, yC + 0.046f, -0.058f), new Vector3(0.012f, 0.006f, 0.016f));
            g.hammer = GunModels.MakePart(root, "Hammer", ham, MatLib.DarkSteel, new Vector3(0f, -1f, 0.45f), 0.018f);

            PartMesh latch = new PartMesh();
            latch.Box(new Vector3(-0.0185f, yC + 0.002f, -0.014f), new Vector3(0.004f, 0.012f, 0.022f));
            Solid(root, "CylinderLatch", latch, MatLib.StainlessSteel, true, false);

            // ---- grip ----
            Vector3 gTop = new Vector3(0, -0.026f, -0.030f);
            Vector3 gBot = new Vector3(0, -0.114f, -0.070f);
            PartMesh grip = new PartMesh { useCoat = false };
            grip.Bar(gBot, gTop, 0.036f, 0.050f, 0.012f, Vector3.forward);
            PartFactory.Create("Grip", root, grip, c.gripMat, null);
            PartMesh med = new PartMesh();
            for (int s = -1; s <= 1; s += 2)
                med.Cylinder(new Vector3(s * 0.0185f, -0.070f, -0.050f), new Vector3(s * 0.0205f, -0.070f, -0.050f), 0.008f, Vector3.up, 12);
            Solid(root, "GripMedallions", med, c.cylinderMat, true, false);

            g.muzzle = GunModels.Marker(root, "Muzzle", new Vector3(0, yC, zM + 0.007f));
            g.ejectionPort = GunModels.Marker(root, "EjectionPort", new Vector3(0.020f, yC, (zC0 + zC1) * 0.5f));
            g.supportAnchor = GunModels.Marker(root, "SupportAnchor", new Vector3(-0.02f, -0.070f, -0.030f));

            ArmoryKit.GripAt(g, Vector3.Lerp(gBot, gTop, 0.50f), 0.085f);
            ArmoryKit.PistolSupport(g, new Vector3(-0.022f, -0.060f, 0.000f), 0.085f);

            ArmoryKit.Display(g, -0.050f, 0.078f, -0.036f);
            GunModels.FinishGun(g);
            return g;
        }

    }
}
