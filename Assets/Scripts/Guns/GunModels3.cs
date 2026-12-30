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
        public static GunController BuildShotgun()
        {
            GunSpec spec = new GunSpec
            {
                kind = GunKind.Shotgun,
                gunClass = GunClass.Shotgun,
                pumpAction = true,
                displayName = "REMINGTON 870",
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

    }
}
