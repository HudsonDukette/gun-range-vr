using UnityEngine;

namespace GunRange
{
    /// <summary>Assault rifles: AK-47, SCAR-L, Steyr AUG, G36C, M16A4, FAMAS.</summary>
    public static partial class ArmoryRifles
    {
        public static GunController BuildG36C()
        {
            GunSpec spec = ArmoryKit.Spec(GunKind.Rifle, GunClass.Rifle, "g36c", "H&K G36C", "5.56x45", Sfx.ShotRifle, 30, 750f);
            spec.modes = new[] { FireMode.Semi, FireMode.Auto };
            spec.recoilRot = 4.0f; spec.recoilPos = 0.011f; spec.recoilRoll = 2.3f; spec.haptic = 0.6f; spec.muzzleSize = 1.05f; spec.mass = 3.3f;
            GunController g = GunModels.NewGun("Rifle_G36C", spec);
            Transform root = g.transform;

            PartMesh body = new PartMesh { useCoat = false };
            body.Bar(new Vector3(0, 0.036f, -0.020f), new Vector3(0, 0.036f, 0.260f), 0.046f, 0.066f, 0.010f, Vector3.up);
            body.Bar(new Vector3(0, 0.036f, 0.260f), new Vector3(0, 0.036f, 0.360f), 0.050f, 0.056f, 0.012f, Vector3.up);
            body.Box(new Vector3(0, 0.064f, 0.145f), new Vector3(0.032f, 0.022f, 0.230f));   // rail housing
            ArmoryKit.Solid(root, "Body", body, MatLib.Polymer, false);
            PartMesh vents = new PartMesh { useCoat = false };
            for (int i = 0; i < 4; i++)
            {
                vents.Box(new Vector3(0.0242f, 0.038f, 0.150f + i * 0.045f), new Vector3(0.004f, 0.014f, 0.024f));
                vents.Box(new Vector3(-0.0242f, 0.038f, 0.150f + i * 0.045f), new Vector3(0.004f, 0.014f, 0.024f));
            }
            ArmoryKit.Solid(root, "Vents", vents, MatLib.BlackMatte, false, false);
            ArmoryKit.TopRail(root, 0.078f, 0.030f, 0.350f, 0.024f);

            PartMesh sights = new PartMesh();
            sights.Box(new Vector3(0, 0.090f, 0.050f), new Vector3(0.020f, 0.018f, 0.016f));
            sights.Box(new Vector3(0, 0.090f, 0.330f), new Vector3(0.020f, 0.018f, 0.016f));
            ArmoryKit.Solid(root, "Sights", sights, MatLib.DarkSteel, true, false);

            PartMesh barrel = new PartMesh();
            barrel.Cylinder(new Vector3(0, 0.040f, 0.250f), new Vector3(0, 0.040f, 0.360f), 0.0085f, Vector3.up, 16);
            ArmoryKit.Solid(root, "Barrel", barrel, MatLib.DarkSteel);
            ArmoryKit.AddBrake(root, 0.040f, 0.356f, 0.424f, 0.014f, MatLib.MuzzleSteel, 3);
            PartMesh bore = new PartMesh { useCoat = false };
            bore.Cylinder(new Vector3(0, 0.040f, 0.422f), new Vector3(0, 0.040f, 0.426f), 0.0052f, Vector3.up, 12);
            ArmoryKit.Solid(root, "Bore", bore, MatLib.BlackMatte, false, false);

            PartMesh port = new PartMesh { useCoat = false };
            port.Box(new Vector3(0.0234f, 0.046f, 0.090f), new Vector3(0.002f, 0.016f, 0.042f));
            ArmoryKit.Solid(root, "EjectionPortRecess", port, MatLib.BlackMatte, false, false);
            PartMesh bolt = new PartMesh();
            bolt.Box(new Vector3(0.0248f, 0.046f, 0.090f), new Vector3(0.005f, 0.013f, 0.036f));
            g.slide = ArmoryKit.Mov(root, "Bolt", bolt, MatLib.Chrome, Vector3.back, 0.050f);
            g.slideGrab = ArmoryKit.Grab(root, "BoltGrab", new Vector3(0.034f, 0.046f, 0.090f), GrabKind.Slide, g, 0.050f, 1.0f);
            g.slideGrab.followObject = null;
            g.slideGrab.drivePart = g.slide;

            // folding skeleton stock
            PartMesh stock = new PartMesh { useCoat = false };
            stock.Bar(new Vector3(0, 0.048f, -0.020f), new Vector3(0, 0.040f, -0.300f), 0.038f, 0.024f, 0.006f, Vector3.up);
            stock.Bar(new Vector3(0, 0.008f, -0.030f), new Vector3(0, 0.000f, -0.290f), 0.034f, 0.022f, 0.006f, Vector3.up);
            stock.Box(new Vector3(0, 0.024f, -0.302f), new Vector3(0.040f, 0.100f, 0.020f));
            ArmoryKit.Solid(root, "Stock", stock, MatLib.Polymer, false);
            PartMesh pad = new PartMesh { useCoat = false };
            pad.Box(new Vector3(0, 0.024f, -0.316f), new Vector3(0.042f, 0.104f, 0.012f));
            ArmoryKit.Solid(root, "ButtPad", pad, MatLib.GripRubber, false);

            ArmoryKit.TriggerAt(g, root, -0.004f, -0.002f, 0.050f, MatLib.Polymer);
            ArmoryKit.LongGrip(g, new Vector3(0, -0.004f, -0.020f), new Vector3(0, -0.100f, -0.050f), MatLib.Polymer);
            ArmoryKit.Mag(g, 30, new Vector3(0, -0.006f, 0.080f), Quaternion.identity, "g36c", true);
            ArmoryKit.Selector(g, new Vector3(-0.025f, 0.004f, -0.012f), 0.028f);

            PartMesh ch = new PartMesh();
            ch.Box(new Vector3(-0.032f, 0.056f, 0.200f), new Vector3(0.014f, 0.014f, 0.024f));
            g.chargingHandle = ArmoryKit.Mov(root, "ChargingHandle", ch, MatLib.DarkSteel, Vector3.back, 0.070f);
            g.chargeGrab = ArmoryKit.MoveGrab(g, g.chargingHandle, g.chargingHandle.transform, "ChargeGrab", new Vector3(-0.034f, 0.056f, 0.200f), GrabKind.ChargingHandle, 0.075f, 1.6f);

            g.magReleaseBtn = ArmoryKit.Grab(root, "MagRelease", new Vector3(0.026f, -0.006f, 0.060f), GrabKind.ButtonMagRelease, g, 0.040f, 0.8f);
            g.magReleaseBtn.followObject = null;
            g.actionReleaseBtn = ArmoryKit.Grab(root, "BoltCatch", new Vector3(-0.027f, 0.018f, 0.060f), GrabKind.ButtonActionRelease, g, 0.042f, 0.8f);
            g.actionReleaseBtn.followObject = null;

            ArmoryKit.SupportAt(g, new Vector3(0, 0.008f, 0.310f), 0.11f);
            g.muzzle = GunModels.Marker(root, "Muzzle", new Vector3(0, 0.040f, 0.430f));
            g.ejectionPort = GunModels.Marker(root, "EjectionPort", new Vector3(0.030f, 0.046f, 0.090f));
            ArmoryKit.Display(g, -0.065f, 0.086f, -0.030f);
            GunModels.FinishGun(g);
            return g;
        }

        public static GunController BuildM16A4()
        {
            GunSpec spec = ArmoryKit.Spec(GunKind.Rifle, GunClass.Rifle, "m16a4", "M16A4", "5.56x45", Sfx.ShotRifle, 30, 750f);
            spec.modes = new[] { FireMode.Semi, FireMode.Burst };
            spec.burstCount = 3;
            spec.recoilRot = 3.8f; spec.recoilPos = 0.012f; spec.recoilRoll = 2.2f; spec.haptic = 0.6f; spec.muzzleSize = 1.15f; spec.mass = 3.4f;
            GunController g = GunModels.NewGun("Rifle_M16A4", spec);
            Transform root = g.transform;

            // lower
            PartMesh lower = new PartMesh();
            lower.Bar(new Vector3(0, -0.010f, -0.085f), new Vector3(0, -0.010f, 0.052f), 0.036f, 0.044f, 0.006f, Vector3.up);
            lower.Bar(new Vector3(0, -0.020f, 0.048f), new Vector3(0, -0.076f, 0.048f), 0.036f, 0.062f, 0.006f, Vector3.forward);
            ArmoryKit.Solid(root, "LowerReceiver", lower, MatLib.BlackAnodized);

            // upper + fixed carry handle
            PartMesh upper = new PartMesh();
            upper.Bar(new Vector3(0, 0.036f, -0.090f), new Vector3(0, 0.036f, 0.130f), 0.036f, 0.050f, 0.007f, Vector3.up);
            upper.Bar(new Vector3(0, 0.072f, -0.070f), new Vector3(0, 0.072f, 0.060f), 0.022f, 0.018f, 0.005f, Vector3.up);
            upper.Box(new Vector3(0, 0.076f, -0.070f), new Vector3(0.026f, 0.030f, 0.022f));
            upper.Box(new Vector3(0, 0.066f, 0.070f), new Vector3(0.022f, 0.014f, 0.026f));
            upper.Box(new Vector3(0, 0.058f, -0.062f), new Vector3(0.020f, 0.016f, 0.016f));
            upper.Box(new Vector3(0.0185f, 0.046f, 0.012f), new Vector3(0.007f, 0.020f, 0.016f));
            ArmoryKit.Solid(root, "UpperReceiver", upper, MatLib.BlackAnodized);
            PartMesh port = new PartMesh { useCoat = false };
            port.Box(new Vector3(0.0188f, 0.046f, 0.050f), new Vector3(0.004f, 0.016f, 0.050f));
            ArmoryKit.Solid(root, "EjectionPortRecess", port, MatLib.BlackMatte, false, false);
            PartMesh chd = new PartMesh();
            chd.Box(new Vector3(0, 0.058f, -0.098f), new Vector3(0.056f, 0.010f, 0.014f));
            chd.Box(new Vector3(0.027f, 0.058f, -0.102f), new Vector3(0.012f, 0.014f, 0.018f));
            chd.Box(new Vector3(-0.027f, 0.058f, -0.102f), new Vector3(0.012f, 0.014f, 0.018f));
            g.chargingHandle = ArmoryKit.Mov(root, "ChargingHandle", chd, MatLib.DarkSteel, Vector3.back, 0.085f);
            g.chargeGrab = ArmoryKit.MoveGrab(g, g.chargingHandle, g.chargingHandle.transform, "ChargeGrab", new Vector3(0f, 0.068f, -0.102f), GrabKind.ChargingHandle, 0.080f, 1.6f);

            PartMesh bolt = new PartMesh();
            bolt.Box(new Vector3(0.0205f, 0.046f, 0.050f), new Vector3(0.006f, 0.013f, 0.044f));
            g.slide = ArmoryKit.Mov(root, "BoltCarrier", bolt, MatLib.Chrome, Vector3.back, 0.052f);
            g.slideGrab = ArmoryKit.Grab(root, "BoltGrab", new Vector3(0.034f, 0.046f, 0.044f), GrabKind.Slide, g, 0.050f, 1.0f);
            g.slideGrab.followObject = null;
            g.slideGrab.drivePart = g.slide;

            // rifle-length handguard
            PartMesh hg = new PartMesh { useCoat = false };
            hg.Bar(new Vector3(0, 0.036f, 0.134f), new Vector3(0, 0.036f, 0.510f), 0.046f, 0.050f, 0.016f, Vector3.up);
            for (int i = 0; i < 6; i++)
            {
                hg.Box(new Vector3(0.020f, 0.036f, 0.170f + i * 0.058f), new Vector3(0.008f, 0.010f, 0.034f));
                hg.Box(new Vector3(-0.020f, 0.036f, 0.170f + i * 0.058f), new Vector3(0.008f, 0.010f, 0.034f));
            }
            ArmoryKit.Solid(root, "Handguard", hg, MatLib.Polymer, false);

            // barrel, front sight tower, flash hider
            PartMesh barrel = new PartMesh();
            barrel.Cylinder(new Vector3(0, 0.038f, 0.120f), new Vector3(0, 0.038f, 0.700f), 0.0084f, Vector3.up, 16);
            barrel.Box(new Vector3(0, 0.052f, 0.555f), new Vector3(0.020f, 0.028f, 0.024f));
            ArmoryKit.Solid(root, "Barrel", barrel, MatLib.MuzzleSteel);
            ArmoryKit.AddBrake(root, 0.038f, 0.698f, 0.748f, 0.012f, MatLib.MuzzleSteel, 5);
            PartMesh bore = new PartMesh { useCoat = false };
            bore.Cylinder(new Vector3(0, 0.038f, 0.746f), new Vector3(0, 0.038f, 0.750f), 0.0046f, Vector3.up, 12);
            ArmoryKit.Solid(root, "Bore", bore, MatLib.BlackMatte, false, false);
            PartMesh fs = new PartMesh();
            fs.Box(new Vector3(0, 0.078f, 0.560f), new Vector3(0.016f, 0.036f, 0.022f));
            fs.Box(new Vector3(0, 0.102f, 0.560f), new Vector3(0.003f, 0.018f, 0.007f));
            fs.Box(new Vector3(0.007f, 0.098f, 0.560f), new Vector3(0.003f, 0.016f, 0.007f));
            fs.Box(new Vector3(-0.007f, 0.098f, 0.560f), new Vector3(0.003f, 0.016f, 0.007f));
            ArmoryKit.Solid(root, "FrontSight", fs, MatLib.DarkSteel, true, false);

            // buffer tube + fixed A2 stock
            PartMesh tube = new PartMesh();
            tube.Cylinder(new Vector3(0, 0.038f, -0.090f), new Vector3(0, 0.038f, -0.300f), 0.0145f, Vector3.up, 16);
            ArmoryKit.Solid(root, "BufferTube", tube, MatLib.DarkSteel);
            PartMesh stock = new PartMesh { useCoat = false };
            stock.Bar(new Vector3(0, 0.032f, -0.180f), new Vector3(0, 0.024f, -0.380f), 0.042f, 0.082f, 0.014f, Vector3.up);
            stock.Bar(new Vector3(0, -0.006f, -0.190f), new Vector3(0, -0.004f, -0.370f), 0.036f, 0.034f, 0.010f, Vector3.up);
            ArmoryKit.Solid(root, "Stock", stock, MatLib.Polymer, false);
            PartMesh pad = new PartMesh { useCoat = false };
            pad.Box(new Vector3(0, 0.024f, -0.389f), new Vector3(0.044f, 0.122f, 0.016f));
            ArmoryKit.Solid(root, "ButtPad", pad, MatLib.GripRubber, false);

            ArmoryKit.TriggerAt(g, root, -0.030f, -0.002f, 0.050f, MatLib.BlackAnodized);
            ArmoryKit.LongGrip(g, new Vector3(0, -0.024f, -0.008f), new Vector3(0, -0.116f, -0.036f), MatLib.Polymer);
            ArmoryKit.Mag(g, 30, new Vector3(0, -0.070f, 0.048f), Quaternion.identity, "m16a4");
            ArmoryKit.Selector(g, new Vector3(-0.021f, 0.000f, -0.030f), 0.028f);

            g.magReleaseBtn = ArmoryKit.Grab(root, "MagRelease", new Vector3(0.030f, -0.022f, 0.030f), GrabKind.ButtonMagRelease, g, 0.040f, 0.8f);
            g.magReleaseBtn.followObject = null;
            g.actionReleaseBtn = ArmoryKit.Grab(root, "BoltCatch", new Vector3(-0.030f, 0.000f, 0.043f), GrabKind.ButtonActionRelease, g, 0.042f, 0.8f);
            g.actionReleaseBtn.followObject = null;

            ArmoryKit.SupportAt(g, new Vector3(0, 0.006f, 0.300f), 0.11f);
            g.muzzle = GunModels.Marker(root, "Muzzle", new Vector3(0, 0.038f, 0.756f));
            g.ejectionPort = GunModels.Marker(root, "EjectionPort", new Vector3(0.028f, 0.048f, 0.050f));
            ArmoryKit.Display(g, -0.062f, 0.086f, -0.070f);
            GunModels.FinishGun(g);
            return g;
        }

        public static GunController BuildFamas()
        {
            GunSpec spec = ArmoryKit.Spec(GunKind.Rifle, GunClass.Rifle, "famas", "FAMAS F1", "5.56x45", Sfx.ShotRifle, 25, 900f);
            spec.modes = new[] { FireMode.Semi, FireMode.Burst };
            spec.burstCount = 3;
            spec.recoilRot = 4.2f; spec.recoilPos = 0.013f; spec.recoilRoll = 2.4f; spec.haptic = 0.6f; spec.muzzleSize = 1.15f; spec.mass = 3.6f;
            GunController g = GunModels.NewGun("Rifle_FAMAS", spec);
            Transform root = g.transform;

            PartMesh body = new PartMesh { useCoat = false };
            body.Bar(new Vector3(0, 0.030f, -0.120f), new Vector3(0, 0.030f, 0.200f), 0.050f, 0.084f, 0.016f, Vector3.up);
            body.Bar(new Vector3(0, 0.030f, -0.340f), new Vector3(0, 0.030f, -0.120f), 0.046f, 0.088f, 0.016f, Vector3.up);
            body.Bar(new Vector3(0, 0.030f, 0.200f), new Vector3(0, 0.030f, 0.360f), 0.046f, 0.050f, 0.010f, Vector3.up);
            ArmoryKit.Solid(root, "Body", body, MatLib.Polymer, false);
            PartMesh pad = new PartMesh { useCoat = false };
            pad.Box(new Vector3(0, 0.030f, -0.350f), new Vector3(0.048f, 0.110f, 0.016f));
            ArmoryKit.Solid(root, "ButtPad", pad, MatLib.GripRubber, false);

            // big carry handle
            PartMesh handle = new PartMesh { useCoat = false };
            handle.Box(new Vector3(0, 0.104f, -0.060f), new Vector3(0.020f, 0.070f, 0.018f));
            handle.Box(new Vector3(0, 0.104f, 0.110f), new Vector3(0.020f, 0.070f, 0.018f));
            handle.Bar(new Vector3(0, 0.142f, -0.070f), new Vector3(0, 0.142f, 0.130f), 0.028f, 0.018f, 0.005f, Vector3.up);
            ArmoryKit.Solid(root, "CarryHandle", handle, MatLib.Polymer, false);
            PartMesh hs = new PartMesh();
            hs.Box(new Vector3(0, 0.128f, 0.000f), new Vector3(0.006f, 0.016f, 0.030f));
            hs.Box(new Vector3(0, 0.128f, 0.110f), new Vector3(0.004f, 0.014f, 0.010f));
            ArmoryKit.Solid(root, "HandleSight", hs, MatLib.DarkSteel, true, false);

            // barrel, brake, folded bipod
            PartMesh barrel = new PartMesh();
            barrel.Cylinder(new Vector3(0, 0.040f, 0.200f), new Vector3(0, 0.040f, 0.455f), 0.0088f, Vector3.up, 16);
            ArmoryKit.Solid(root, "Barrel", barrel, MatLib.DarkSteel);
            ArmoryKit.AddBrake(root, 0.040f, 0.450f, 0.500f, 0.016f, MatLib.MuzzleSteel, 2);
            ArmoryKit.AddBipod(root, 0.016f, 0.420f, 0.085f);
            PartMesh bore = new PartMesh { useCoat = false };
            bore.Cylinder(new Vector3(0, 0.040f, 0.498f), new Vector3(0, 0.040f, 0.502f), 0.0052f, Vector3.up, 12);
            ArmoryKit.Solid(root, "Bore", bore, MatLib.BlackMatte, false, false);

            // ejection port right (bullpup)
            PartMesh port = new PartMesh { useCoat = false };
            port.Box(new Vector3(0.0254f, 0.040f, 0.140f), new Vector3(0.002f, 0.016f, 0.044f));
            ArmoryKit.Solid(root, "EjectionPortRecess", port, MatLib.BlackMatte, false, false);
            PartMesh bolt = new PartMesh();
            bolt.Box(new Vector3(0.0268f, 0.040f, 0.140f), new Vector3(0.005f, 0.013f, 0.038f));
            g.slide = ArmoryKit.Mov(root, "Bolt", bolt, MatLib.Chrome, Vector3.back, 0.050f);
            g.slideGrab = ArmoryKit.Grab(root, "BoltGrab", new Vector3(0.036f, 0.040f, 0.140f), GrabKind.Slide, g, 0.050f, 1.0f);
            g.slideGrab.followObject = null;
            g.slideGrab.drivePart = g.slide;

            ArmoryKit.TriggerAt(g, root, -0.012f, -0.010f, 0.052f, MatLib.Polymer);
            ArmoryKit.LongGrip(g, new Vector3(0, -0.012f, -0.040f), new Vector3(0, -0.108f, -0.070f), MatLib.Polymer);
            ArmoryKit.Mag(g, 25, new Vector3(0, -0.014f, 0.120f), Quaternion.identity, "famas", true);
            ArmoryKit.Selector(g, new Vector3(-0.027f, 0.010f, -0.020f), 0.028f);

            // charging handle inside the carry handle (left)
            PartMesh ch = new PartMesh();
            ch.Box(new Vector3(-0.024f, 0.100f, 0.170f), new Vector3(0.012f, 0.016f, 0.024f));
            g.chargingHandle = ArmoryKit.Mov(root, "ChargingHandle", ch, MatLib.DarkSteel, Vector3.back, 0.070f);
            g.chargeGrab = ArmoryKit.MoveGrab(g, g.chargingHandle, g.chargingHandle.transform, "ChargeGrab", new Vector3(-0.026f, 0.100f, 0.170f), GrabKind.ChargingHandle, 0.075f, 1.6f);

            g.magReleaseBtn = ArmoryKit.Grab(root, "MagRelease", new Vector3(0.027f, -0.004f, 0.100f), GrabKind.ButtonMagRelease, g, 0.040f, 0.8f);
            g.magReleaseBtn.followObject = null;
            g.actionReleaseBtn = ArmoryKit.Grab(root, "BoltCatch", new Vector3(-0.028f, 0.022f, 0.090f), GrabKind.ButtonActionRelease, g, 0.042f, 0.8f);
            g.actionReleaseBtn.followObject = null;

            ArmoryKit.SupportAt(g, new Vector3(0, 0.000f, 0.290f), 0.11f);
            g.muzzle = GunModels.Marker(root, "Muzzle", new Vector3(0, 0.040f, 0.506f));
            g.ejectionPort = GunModels.Marker(root, "EjectionPort", new Vector3(0.034f, 0.042f, 0.140f));
            ArmoryKit.Display(g, -0.075f, 0.082f, -0.250f);
            GunModels.FinishGun(g);
            return g;
        }
    }
}
