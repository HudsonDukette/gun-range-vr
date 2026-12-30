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
        public static GunController BuildPistol()
        {
            GunSpec spec = new GunSpec
            {
                kind = GunKind.Pistol,
                gunClass = GunClass.Pistol,
                magId = "m9",
                displayName = "BERETTA 92FS",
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

    }
}
