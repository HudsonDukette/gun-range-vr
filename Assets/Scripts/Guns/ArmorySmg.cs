using UnityEngine;

namespace GunRange
{
    /// <summary>Submachine guns: MP5, Uzi, KRISS Vector, FN P90, Thompson M1A1.</summary>
    public static partial class ArmorySmg
    {
        public static GunController BuildMp5()
        {
            GunSpec spec = ArmoryKit.Spec(GunKind.Rifle, GunClass.Smg, "mp5", "H&K MP5", "9x19", Sfx.ShotSmg, 30, 800f);
            spec.modes = new[] { FireMode.Semi, FireMode.Auto };
            spec.recoilRot = 3.2f; spec.recoilPos = 0.008f; spec.recoilRoll = 1.8f; spec.haptic = 0.45f; spec.muzzleSize = 0.9f; spec.mass = 2.8f;
            GunController g = GunModels.NewGun("Smg_MP5", spec);
            Transform root = g.transform;

            PartMesh rec = new PartMesh();
            rec.Bar(new Vector3(0, 0.022f, -0.020f), new Vector3(0, 0.022f, 0.240f), 0.040f, 0.056f, 0.010f, Vector3.up);
            ArmoryKit.Solid(root, "Receiver", rec, MatLib.BlackAnodized);
            PartMesh port = new PartMesh { useCoat = false };
            port.Box(new Vector3(0.0205f, 0.034f, 0.130f), new Vector3(0.004f, 0.014f, 0.040f));
            ArmoryKit.Solid(root, "EjectionPortRecess", port, MatLib.BlackMatte, false, false);

            PartMesh sights = new PartMesh();
            sights.Cylinder(new Vector3(0.016f, 0.058f, 0.170f), new Vector3(-0.016f, 0.058f, 0.170f), 0.010f, Vector3.up, 14);
            sights.Box(new Vector3(0, 0.050f, 0.170f), new Vector3(0.020f, 0.012f, 0.026f));
            sights.Box(new Vector3(0, 0.066f, 0.600f), new Vector3(0.024f, 0.020f, 0.010f));
            sights.Box(new Vector3(0.010f, 0.080f, 0.600f), new Vector3(0.004f, 0.030f, 0.012f));
            sights.Box(new Vector3(-0.010f, 0.080f, 0.600f), new Vector3(0.004f, 0.030f, 0.012f));
            sights.Box(new Vector3(0, 0.078f, 0.600f), new Vector3(0.003f, 0.026f, 0.008f));
            ArmoryKit.Solid(root, "Sights", sights, MatLib.DarkSteel, true, false);

            PartMesh hg = new PartMesh { useCoat = false };
            hg.Bar(new Vector3(0, 0.026f, 0.240f), new Vector3(0, 0.026f, 0.440f), 0.052f, 0.062f, 0.016f, Vector3.up);
            for (int i = 0; i < 4; i++)
            {
                hg.Box(new Vector3(0.027f, 0.026f, 0.280f + i * 0.040f), new Vector3(0.004f, 0.034f, 0.018f));
                hg.Box(new Vector3(-0.027f, 0.026f, 0.280f + i * 0.040f), new Vector3(0.004f, 0.034f, 0.018f));
            }
            ArmoryKit.Solid(root, "Handguard", hg, MatLib.Polymer, false);

            PartMesh barrel = new PartMesh();
            barrel.Cylinder(new Vector3(0, 0.032f, 0.230f), new Vector3(0, 0.032f, 0.610f), 0.0085f, Vector3.up, 16);
            barrel.Frustum(new Vector3(0, 0.032f, 0.600f), new Vector3(0, 0.032f, 0.632f), 0.010f, 0.011f, Vector3.up, 16);
            barrel.Cylinder(new Vector3(-0.024f, 0.054f, 0.200f), new Vector3(-0.024f, 0.054f, 0.600f), 0.0075f, Vector3.up, 12);
            ArmoryKit.Solid(root, "Barrel", barrel, MatLib.DarkSteel);
            PartMesh bore = new PartMesh { useCoat = false };
            bore.Cylinder(new Vector3(0, 0.032f, 0.630f), new Vector3(0, 0.032f, 0.634f), 0.0052f, Vector3.up, 12);
            ArmoryKit.Solid(root, "Bore", bore, MatLib.BlackMatte, false, false);

            PartMesh ch = new PartMesh();
            ch.Cylinder(new Vector3(-0.024f, 0.054f, 0.470f), new Vector3(-0.046f, 0.054f, 0.470f), 0.0065f, Vector3.up, 12);
            ch.Box(new Vector3(-0.048f, 0.050f, 0.470f), new Vector3(0.012f, 0.026f, 0.016f));
            g.chargingHandle = ArmoryKit.Mov(root, "ChargingHandle", ch, MatLib.DarkSteel, Vector3.back, 0.075f);
            g.chargeGrab = ArmoryKit.MoveGrab(g, g.chargingHandle, g.chargingHandle.transform, "ChargeGrab", new Vector3(-0.050f, 0.050f, 0.470f), GrabKind.ChargingHandle, 0.075f, 1.6f);

            ArmoryKit.TriggerAt(g, root, -0.006f, -0.004f, 0.050f, MatLib.DarkSteel);
            ArmoryKit.LongGrip(g, new Vector3(0, -0.020f, -0.034f), new Vector3(0, -0.112f, -0.062f), MatLib.Polymer);
            ArmoryKit.Selector(g, new Vector3(-0.022f, 0.006f, -0.006f), 0.030f);
            ArmoryKit.Mag(g, 30, new Vector3(0, -0.010f, 0.100f), Quaternion.Euler(-6f, 0f, 0f), "mp5");

            PartMesh stock = new PartMesh { useCoat = false };
            stock.Bar(new Vector3(0, 0.032f, -0.020f), new Vector3(0, 0.014f, -0.300f), 0.044f, 0.074f, 0.016f, Vector3.up);
            stock.Box(new Vector3(0, 0.070f, -0.180f), new Vector3(0.032f, 0.008f, 0.140f));
            ArmoryKit.Solid(root, "Stock", stock, MatLib.Polymer, false);
            PartMesh pad = new PartMesh { useCoat = false };
            pad.Box(new Vector3(0, 0.012f, -0.308f), new Vector3(0.046f, 0.104f, 0.016f));
            ArmoryKit.Solid(root, "ButtPad", pad, MatLib.GripRubber, false);

            PartMesh bolt = new PartMesh();
            bolt.Box(new Vector3(0.0215f, 0.034f, 0.130f), new Vector3(0.005f, 0.011f, 0.036f));
            g.slide = ArmoryKit.Mov(root, "Bolt", bolt, MatLib.Chrome, Vector3.back, 0.050f);
            g.slideGrab = ArmoryKit.Grab(root, "BoltGrab", new Vector3(0.030f, 0.034f, 0.128f), GrabKind.Slide, g, 0.050f, 1.0f);
            g.slideGrab.followObject = null;
            g.slideGrab.drivePart = g.slide;

            g.magReleaseBtn = ArmoryKit.Grab(root, "MagRelease", new Vector3(0.020f, 0.004f, 0.085f), GrabKind.ButtonMagRelease, g, 0.040f, 0.8f);
            g.magReleaseBtn.followObject = null;
            g.actionReleaseBtn = ArmoryKit.Grab(root, "BoltCatch", new Vector3(-0.026f, 0.010f, 0.045f), GrabKind.ButtonActionRelease, g, 0.042f, 0.8f);
            g.actionReleaseBtn.followObject = null;

            ArmoryKit.SupportAt(g, new Vector3(0, 0.010f, 0.340f), 0.11f);
            g.muzzle = GunModels.Marker(root, "Muzzle", new Vector3(0, 0.032f, 0.638f));
            g.ejectionPort = GunModels.Marker(root, "EjectionPort", new Vector3(0.028f, 0.038f, 0.130f));
            ArmoryKit.Display(g, -0.060f, 0.070f, -0.012f);
            GunModels.FinishGun(g);
            return g;
        }

        public static GunController BuildUzi()
        {
            GunSpec spec = ArmoryKit.Spec(GunKind.Rifle, GunClass.Smg, "uzi", "UZI 9MM", "9x19", Sfx.ShotSmg, 32, 600f);
            spec.modes = new[] { FireMode.Semi, FireMode.Auto };
            spec.recoilRot = 3.8f; spec.recoilPos = 0.010f; spec.recoilRoll = 2.0f; spec.haptic = 0.5f; spec.muzzleSize = 0.95f; spec.mass = 3.5f;
            GunController g = GunModels.NewGun("Smg_Uzi", spec);
            Transform root = g.transform;

            PartMesh rec = new PartMesh();
            rec.Bar(new Vector3(0, 0.030f, -0.040f), new Vector3(0, 0.030f, 0.240f), 0.050f, 0.070f, 0.008f, Vector3.up);
            rec.Box(new Vector3(0, 0.067f, 0.080f), new Vector3(0.026f, 0.006f, 0.200f));       // top rib
            rec.Box(new Vector3(0.016f, 0.042f, 0.130f), new Vector3(0.004f, 0.014f, 0.028f));  // ejection port
            rec.Box(new Vector3(0, 0.012f, -0.010f), new Vector3(0.024f, 0.030f, 0.070f));      // rear grip back
            ArmoryKit.Solid(root, "Receiver", rec, MatLib.BlackAnodized);
            PartMesh recess = new PartMesh { useCoat = false };
            recess.Box(new Vector3(0.0205f, 0.042f, 0.130f), new Vector3(0.004f, 0.012f, 0.026f));
            ArmoryKit.Solid(root, "EjectionPortRecess", recess, MatLib.BlackMatte, false, false);

            PartMesh sights = new PartMesh();
            sights.Box(new Vector3(0.012f, 0.078f, -0.020f), new Vector3(0.004f, 0.020f, 0.014f));
            sights.Box(new Vector3(-0.012f, 0.078f, -0.020f), new Vector3(0.004f, 0.020f, 0.014f));
            sights.Box(new Vector3(0.011f, 0.080f, 0.370f), new Vector3(0.004f, 0.022f, 0.014f));
            sights.Box(new Vector3(-0.011f, 0.080f, 0.370f), new Vector3(0.004f, 0.022f, 0.014f));
            sights.Box(new Vector3(0, 0.070f, 0.370f), new Vector3(0.004f, 0.012f, 0.010f));
            ArmoryKit.Solid(root, "Sights", sights, MatLib.DarkSteel, true, false);

            PartMesh barrel = new PartMesh();
            barrel.Cylinder(new Vector3(0, 0.038f, 0.230f), new Vector3(0, 0.038f, 0.400f), 0.009f, Vector3.up, 16);
            barrel.Cylinder(new Vector3(0, 0.038f, 0.236f), new Vector3(0, 0.038f, 0.262f), 0.014f, Vector3.up, 16);
            ArmoryKit.Solid(root, "Barrel", barrel, MatLib.DarkSteel);
            PartMesh bore = new PartMesh { useCoat = false };
            bore.Cylinder(new Vector3(0, 0.038f, 0.398f), new Vector3(0, 0.038f, 0.402f), 0.0052f, Vector3.up, 12);
            ArmoryKit.Solid(root, "Bore", bore, MatLib.BlackMatte, false, false);

            // magazine inside the pistol grip
            ArmoryKit.LongGrip(g, new Vector3(0, 0.000f, 0.020f), new Vector3(0, -0.095f, 0.020f), MatLib.Polymer, 0.044f, 0.042f);
            ArmoryKit.TriggerAt(g, root, -0.005f, 0.040f, 0.050f, MatLib.DarkSteel);
            ArmoryKit.Mag(g, 32, new Vector3(0, 0.000f, 0.020f), Quaternion.identity, "uzi", true);
            ArmoryKit.Selector(g, new Vector3(-0.028f, 0.022f, 0.000f), 0.028f);

            // folding wire stock
            PartMesh stock = new PartMesh();
            for (int s = -1; s <= 1; s += 2)
            {
                stock.Cylinder(new Vector3(s * 0.018f, 0.050f, -0.040f), new Vector3(s * 0.018f, 0.046f, -0.300f), 0.005f, Vector3.up, 10);
                stock.Cylinder(new Vector3(s * 0.018f, 0.050f, -0.040f), new Vector3(s * 0.018f, 0.012f, -0.300f), 0.005f, Vector3.up, 10);
            }
            stock.Box(new Vector3(0, 0.030f, -0.300f), new Vector3(0.044f, 0.070f, 0.012f));
            ArmoryKit.Solid(root, "Stock", stock, MatLib.DarkSteel);
            PartMesh pad = new PartMesh { useCoat = false };
            pad.Box(new Vector3(0, 0.030f, -0.308f), new Vector3(0.046f, 0.076f, 0.012f));
            ArmoryKit.Solid(root, "ButtPad", pad, MatLib.GripRubber, false);

            // top charging knob
            PartMesh ch = new PartMesh();
            ch.Cylinder(new Vector3(0, 0.066f, 0.030f), new Vector3(0, 0.084f, 0.030f), 0.008f, Vector3.up, 12);
            ch.Box(new Vector3(0, 0.086f, 0.030f), new Vector3(0.022f, 0.008f, 0.016f));
            g.chargingHandle = ArmoryKit.Mov(root, "ChargingHandle", ch, MatLib.DarkSteel, Vector3.back, 0.070f);
            g.chargeGrab = ArmoryKit.MoveGrab(g, g.chargingHandle, g.chargingHandle.transform, "ChargeGrab", new Vector3(0, 0.086f, 0.030f), GrabKind.ChargingHandle, 0.075f, 1.6f);

            g.magReleaseBtn = ArmoryKit.Grab(root, "MagRelease", new Vector3(-0.030f, -0.050f, 0.020f), GrabKind.ButtonMagRelease, g, 0.040f, 0.8f);
            g.magReleaseBtn.followObject = null;
            g.actionReleaseBtn = ArmoryKit.Grab(root, "BoltCatch", new Vector3(-0.030f, 0.022f, 0.060f), GrabKind.ButtonActionRelease, g, 0.042f, 0.8f);
            g.actionReleaseBtn.followObject = null;

            ArmoryKit.SupportAt(g, new Vector3(0, -0.010f, 0.180f), 0.10f);
            g.muzzle = GunModels.Marker(root, "Muzzle", new Vector3(0, 0.038f, 0.408f));
            g.ejectionPort = GunModels.Marker(root, "EjectionPort", new Vector3(0.028f, 0.044f, 0.130f));
            ArmoryKit.Display(g, -0.070f, 0.090f, -0.030f);
            GunModels.FinishGun(g);
            return g;
        }

        public static GunController BuildVector()
        {
            GunSpec spec = ArmoryKit.Spec(GunKind.Rifle, GunClass.Smg, "vector", "KRISS VECTOR", ".45 ACP", Sfx.ShotSmg, 13, 1000f);
            spec.modes = new[] { FireMode.Semi, FireMode.Auto };
            spec.recoilRot = 3.0f; spec.recoilPos = 0.008f; spec.recoilRoll = 2.2f; spec.haptic = 0.5f; spec.muzzleSize = 0.9f; spec.mass = 3.0f;
            GunController g = GunModels.NewGun("Smg_Vector", spec);
            Transform root = g.transform;

            // slab upper receiver
            PartMesh upper = new PartMesh();
            upper.Bar(new Vector3(0, 0.032f, -0.030f), new Vector3(0, 0.032f, 0.220f), 0.050f, 0.068f, 0.008f, Vector3.up);
            ArmoryKit.Solid(root, "UpperReceiver", upper, MatLib.BlackAnodized);
            // slanted Super-V magazine housing ahead of the trigger guard
            PartMesh house = new PartMesh { useCoat = false };
            house.Bar(new Vector3(0, 0.000f, 0.170f), new Vector3(0, -0.066f, 0.062f), 0.050f, 0.100f, 0.014f, Vector3.forward);
            ArmoryKit.Solid(root, "MagHousing", house, MatLib.Polymer, false);
            PartMesh port = new PartMesh { useCoat = false };
            port.Box(new Vector3(0.0262f, 0.040f, 0.095f), new Vector3(0.004f, 0.014f, 0.040f));
            ArmoryKit.Solid(root, "EjectionPortRecess", port, MatLib.BlackMatte, false, false);

            // top rail + flip sights
            ArmoryKit.TopRail(root, 0.070f, -0.020f, 0.270f, 0.024f);
            PartMesh sights = new PartMesh();
            sights.Box(new Vector3(0, 0.084f, -0.006f), new Vector3(0.020f, 0.016f, 0.012f));
            sights.Box(new Vector3(0, 0.084f, 0.256f), new Vector3(0.020f, 0.016f, 0.012f));
            ArmoryKit.Solid(root, "Sights", sights, MatLib.DarkSteel, true, false);

            // barrel + shroud
            PartMesh barrel = new PartMesh();
            barrel.Cylinder(new Vector3(0, 0.038f, 0.210f), new Vector3(0, 0.038f, 0.300f), 0.009f, Vector3.up, 16);
            barrel.Cylinder(new Vector3(0, 0.038f, 0.262f), new Vector3(0, 0.038f, 0.332f), 0.015f, Vector3.up, 16);
            for (int i = 0; i < 3; i++) barrel.Box(new Vector3(0, 0.038f, 0.276f + i * 0.018f), new Vector3(0.034f, 0.010f, 0.008f));
            ArmoryKit.Solid(root, "Barrel", barrel, MatLib.DarkSteel);
            PartMesh bore = new PartMesh { useCoat = false };
            bore.Cylinder(new Vector3(0, 0.038f, 0.330f), new Vector3(0, 0.038f, 0.334f), 0.0052f, Vector3.up, 12);
            ArmoryKit.Solid(root, "Bore", bore, MatLib.BlackMatte, false, false);

            ArmoryKit.TriggerAt(g, root, -0.004f, -0.006f, 0.050f, MatLib.Polymer);
            ArmoryKit.LongGrip(g, new Vector3(0, -0.014f, -0.030f), new Vector3(0, -0.104f, -0.056f), MatLib.Polymer);
            ArmoryKit.Mag(g, 13, new Vector3(0, -0.060f, 0.070f), Quaternion.Euler(-22f, 0f, 0f), "vector", true);
            ArmoryKit.Selector(g, new Vector3(-0.027f, 0.020f, -0.010f), 0.028f);

            // skeleton folding stock
            PartMesh stock = new PartMesh { useCoat = false };
            stock.Bar(new Vector3(0, 0.052f, -0.030f), new Vector3(0, 0.050f, -0.280f), 0.036f, 0.020f, 0.005f, Vector3.up);
            stock.Bar(new Vector3(0, 0.014f, -0.030f), new Vector3(0, 0.020f, -0.280f), 0.034f, 0.020f, 0.005f, Vector3.up);
            stock.Box(new Vector3(0, 0.032f, -0.284f), new Vector3(0.036f, 0.090f, 0.022f));
            ArmoryKit.Solid(root, "Stock", stock, MatLib.Polymer, false);
            PartMesh pad = new PartMesh { useCoat = false };
            pad.Box(new Vector3(0, 0.032f, -0.298f), new Vector3(0.038f, 0.096f, 0.012f));
            ArmoryKit.Solid(root, "ButtPad", pad, MatLib.GripRubber, false);

            // left-side charging handle
            PartMesh ch = new PartMesh();
            ch.Box(new Vector3(-0.030f, 0.052f, 0.020f), new Vector3(0.014f, 0.016f, 0.020f));
            g.chargingHandle = ArmoryKit.Mov(root, "ChargingHandle", ch, MatLib.DarkSteel, Vector3.back, 0.065f);
            g.chargeGrab = ArmoryKit.MoveGrab(g, g.chargingHandle, g.chargingHandle.transform, "ChargeGrab", new Vector3(-0.030f, 0.052f, 0.020f), GrabKind.ChargingHandle, 0.075f, 1.6f);

            PartMesh bolt = new PartMesh();
            bolt.Box(new Vector3(0.0272f, 0.040f, 0.095f), new Vector3(0.005f, 0.011f, 0.034f));
            g.slide = ArmoryKit.Mov(root, "Bolt", bolt, MatLib.Chrome, Vector3.back, 0.048f);
            g.slideGrab = ArmoryKit.Grab(root, "BoltGrab", new Vector3(0.036f, 0.040f, 0.095f), GrabKind.Slide, g, 0.050f, 1.0f);
            g.slideGrab.followObject = null;
            g.slideGrab.drivePart = g.slide;

            g.magReleaseBtn = ArmoryKit.Grab(root, "MagRelease", new Vector3(0.028f, -0.020f, 0.090f), GrabKind.ButtonMagRelease, g, 0.040f, 0.8f);
            g.magReleaseBtn.followObject = null;
            g.actionReleaseBtn = ArmoryKit.Grab(root, "BoltCatch", new Vector3(-0.030f, 0.020f, 0.062f), GrabKind.ButtonActionRelease, g, 0.042f, 0.8f);
            g.actionReleaseBtn.followObject = null;

            ArmoryKit.SupportAt(g, new Vector3(0, -0.024f, 0.150f), 0.11f);
            g.muzzle = GunModels.Marker(root, "Muzzle", new Vector3(0, 0.038f, 0.338f));
            g.ejectionPort = GunModels.Marker(root, "EjectionPort", new Vector3(0.034f, 0.044f, 0.095f));
            ArmoryKit.Display(g, -0.075f, 0.088f, -0.015f);
            GunModels.FinishGun(g);
            return g;
        }

    }
}
