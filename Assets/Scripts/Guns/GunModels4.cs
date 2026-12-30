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
        public static GunController BuildRifle()
        {
            GunSpec spec = new GunSpec
            {
                kind = GunKind.Rifle,
                gunClass = GunClass.Rifle,
                magId = "m4",
                modes = new[] { FireMode.Auto, FireMode.Semi },
                displayName = "M4 CARBINE",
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
