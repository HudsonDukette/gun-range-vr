using UnityEngine;
using static GunRange.ArmoryKit;

namespace GunRange
{
    /// <summary>Shotguns, sniper rifles and machine guns.</summary>
    public static partial class ArmoryHeavy
    {
        public static GunController BuildM249()
        {
            GunSpec spec = Spec(GunKind.Rifle, GunClass.MachineGun, "m249", "M249 SAW", "5.56x45", Sfx.ShotMG, 100, 800f);
            spec.modes = new[] { FireMode.Auto };
            spec.fireMode = FireMode.Auto;
            spec.recoilRot = 5.0f; spec.recoilPos = 0.014f; spec.recoilRoll = 2.8f; spec.haptic = 0.7f; spec.muzzleSize = 1.35f; spec.mass = 7.7f;
            GunController g = GunModels.NewGun("MG_M249", spec);
            Transform root = g.transform;

            PartMesh rec = new PartMesh();
            rec.Bar(new Vector3(0, 0.040f, -0.050f), new Vector3(0, 0.040f, 0.300f), 0.060f, 0.080f, 0.012f, Vector3.up);
            Solid(root, "Receiver", rec, MatLib.DarkSteel);
            PartMesh cover = new PartMesh();
            cover.Bar(new Vector3(0, 0.088f, -0.030f), new Vector3(0, 0.084f, 0.150f), 0.050f, 0.020f, 0.006f, Vector3.up);
            Solid(root, "FeedCover", cover, MatLib.BlackAnodized);
            PartMesh port = NM();
            port.Box(new Vector3(0.0306f, 0.050f, 0.090f), new Vector3(0.003f, 0.016f, 0.052f));
            Solid(root, "EjectionPortRecess", port, MatLib.BlackMatte, false, false);
            TopRail(root, 0.074f, 0.000f, 0.270f, 0.024f);

            PartMesh barrel = new PartMesh();
            barrel.Cylinder(new Vector3(0, 0.056f, 0.290f), new Vector3(0, 0.056f, 0.620f), 0.0115f, Vector3.up, 16);
            barrel.Cylinder(new Vector3(0, 0.028f, 0.290f), new Vector3(0, 0.028f, 0.500f), 0.008f, Vector3.up, 12);
            barrel.Box(new Vector3(0, 0.056f, 0.500f), new Vector3(0.024f, 0.046f, 0.026f));
            Solid(root, "Barrel", barrel, MatLib.MuzzleSteel);
            PartMesh shield = new PartMesh();
            for (int i = 0; i < 4; i++)
            {
                shield.Box(new Vector3(0.014f, 0.070f, 0.330f + i * 0.040f), new Vector3(0.004f, 0.004f, 0.026f));
                shield.Box(new Vector3(-0.014f, 0.070f, 0.330f + i * 0.040f), new Vector3(0.004f, 0.004f, 0.026f));
            }
            shield.Cylinder(new Vector3(0.016f, 0.070f, 0.310f), new Vector3(0.016f, 0.070f, 0.490f), 0.003f, Vector3.up, 8);
            shield.Cylinder(new Vector3(-0.016f, 0.070f, 0.310f), new Vector3(-0.016f, 0.070f, 0.490f), 0.003f, Vector3.up, 8);
            Solid(root, "HeatShield", shield, MatLib.DarkSteel, true, false);
            AddBrake(root, 0.056f, 0.612f, 0.672f, 0.016f, MatLib.MuzzleSteel, 3);
            PartMesh bore = NM();
            bore.Cylinder(new Vector3(0, 0.056f, 0.670f), new Vector3(0, 0.056f, 0.674f), 0.0052f, Vector3.up, 12);
            Solid(root, "Bore", bore, MatLib.BlackMatte, false, false);
            MgCarryHandle(root, 0.080f, 0.128f, 0.340f, 0.450f, MatLib.DarkSteel);

            PartMesh sights = new PartMesh();
            sights.Box(new Vector3(0, 0.096f, 0.596f), new Vector3(0.018f, 0.032f, 0.014f));
            sights.Box(new Vector3(0, 0.116f, 0.596f), new Vector3(0.003f, 0.014f, 0.007f));
            Solid(root, "FrontSight", sights, MatLib.DarkSteel, true, false);

            PartMesh bolt = new PartMesh();
            bolt.Box(new Vector3(0.0320f, 0.050f, 0.090f), new Vector3(0.005f, 0.016f, 0.050f));
            g.slide = Mov(root, "Bolt", bolt, MatLib.Chrome, Vector3.back, 0.060f);
            g.slideGrab = Grab(root, "BoltGrab", new Vector3(0.040f, 0.050f, 0.090f), GrabKind.Slide, g, 0.055f, 1.0f);
            g.slideGrab.followObject = null;
            g.slideGrab.drivePart = g.slide;

            PartMesh ch = new PartMesh();
            ch.Box(new Vector3(0.036f, 0.056f, 0.240f), new Vector3(0.018f, 0.016f, 0.026f));
            g.chargingHandle = Mov(root, "ChargingHandle", ch, MatLib.DarkSteel, Vector3.back, 0.080f);
            g.chargeGrab = MoveGrab(g, g.chargingHandle, g.chargingHandle.transform, "ChargeGrab", new Vector3(0.040f, 0.056f, 0.240f), GrabKind.ChargingHandle, 0.080f, 1.6f);

            // 100-round ammo box under the receiver + belt
            Mag(g, 100, new Vector3(0, -0.004f, 0.120f), Quaternion.identity, "m249", true, new Vector3(1.55f, 1.0f, 2.0f));
            BeltRounds(root, -0.020f, 0.050f, 0.150f, 5);
            TriggerAt(g, root, 0.000f, -0.008f, 0.050f, MatLib.DarkSteel);
            LongGrip(g, new Vector3(0, 0.000f, -0.030f), new Vector3(0, -0.100f, -0.062f), MatLib.Polymer);

            PartMesh stock = NM();
            stock.Bar(new Vector3(0, 0.050f, -0.050f), new Vector3(0, 0.036f, -0.300f), 0.046f, 0.068f, 0.014f, Vector3.up);
            stock.Box(new Vector3(0, 0.076f, -0.180f), new Vector3(0.036f, 0.010f, 0.130f));
            Solid(root, "Stock", stock, MatLib.Polymer, false);
            PartMesh pad = NM();
            pad.Box(new Vector3(0, 0.034f, -0.308f), new Vector3(0.048f, 0.112f, 0.016f));
            Solid(root, "ButtPad", pad, MatLib.GripRubber, false);

            g.magReleaseBtn = Grab(root, "MagRelease", new Vector3(0.033f, 0.004f, 0.120f), GrabKind.ButtonMagRelease, g, 0.045f, 0.8f);
            g.magReleaseBtn.followObject = null;
            g.actionReleaseBtn = Grab(root, "BoltCatch", new Vector3(-0.033f, 0.036f, 0.060f), GrabKind.ButtonActionRelease, g, 0.045f, 0.8f);
            g.actionReleaseBtn.followObject = null;

            AddBipod(root, 0.020f, 0.520f, 0.135f);
            SupportAt(g, new Vector3(0, 0.010f, 0.400f), 0.13f);
            g.muzzle = GunModels.Marker(root, "Muzzle", new Vector3(0, 0.056f, 0.680f));
            g.ejectionPort = GunModels.Marker(root, "EjectionPort", new Vector3(0.040f, 0.052f, 0.090f));
            Display(g, -0.086f, 0.100f, -0.030f);
            GunModels.FinishGun(g);
            return g;
        }

        public static GunController BuildPkm()
        {
            GunSpec spec = Spec(GunKind.Rifle, GunClass.MachineGun, "pkm", "PKM", "7.62x54R", Sfx.ShotMG, 100, 650f);
            spec.modes = new[] { FireMode.Auto };
            spec.fireMode = FireMode.Auto;
            spec.recoilRot = 6.5f; spec.recoilPos = 0.018f; spec.recoilRoll = 3.2f; spec.haptic = 0.8f; spec.muzzleSize = 1.5f; spec.mass = 9.0f;
            GunController g = GunModels.NewGun("MG_PKM", spec);
            Transform root = g.transform;

            PartMesh rec = new PartMesh();
            rec.Bar(new Vector3(0, 0.036f, -0.040f), new Vector3(0, 0.036f, 0.260f), 0.056f, 0.072f, 0.008f, Vector3.up);
            rec.Bar(new Vector3(0, 0.078f, -0.030f), new Vector3(0, 0.078f, 0.160f), 0.046f, 0.016f, 0.006f, Vector3.up);
            Solid(root, "Receiver", rec, MatLib.BluedSteel);
            PartMesh port = NM();
            port.Box(new Vector3(0.0286f, 0.046f, 0.070f), new Vector3(0.003f, 0.014f, 0.052f));
            Solid(root, "EjectionPortRecess", port, MatLib.BlackMatte, false, false);

            PartMesh barrel = new PartMesh();
            barrel.Cylinder(new Vector3(0, 0.052f, 0.250f), new Vector3(0, 0.052f, 0.730f), 0.0105f, Vector3.up, 16);
            barrel.Cylinder(new Vector3(0, 0.022f, 0.250f), new Vector3(0, 0.022f, 0.520f), 0.0075f, Vector3.up, 12);
            barrel.Box(new Vector3(0, 0.038f, 0.525f), new Vector3(0.024f, 0.056f, 0.028f));
            barrel.Box(new Vector3(0, 0.078f, 0.700f), new Vector3(0.016f, 0.036f, 0.022f));
            barrel.Box(new Vector3(0.008f, 0.100f, 0.700f), new Vector3(0.004f, 0.022f, 0.010f));
            barrel.Box(new Vector3(-0.008f, 0.100f, 0.700f), new Vector3(0.004f, 0.022f, 0.010f));
            Solid(root, "Barrel", barrel, MatLib.MuzzleSteel);
            PartMesh brake = new PartMesh();
            brake.Frustum(new Vector3(0, 0.052f, 0.725f), new Vector3(0, 0.052f, 0.776f), 0.013f, 0.017f, Vector3.up, 16);
            Solid(root, "FlashHider", brake, MatLib.MuzzleSteel);
            PartMesh bore = NM();
            bore.Cylinder(new Vector3(0, 0.052f, 0.774f), new Vector3(0, 0.052f, 0.778f), 0.0056f, Vector3.up, 12);
            Solid(root, "Bore", bore, MatLib.BlackMatte, false, false);
            MgCarryHandle(root, 0.086f, 0.116f, 0.300f, 0.410f, MatLib.Wood);

            PartMesh bolt = new PartMesh();
            bolt.Box(new Vector3(0.0300f, 0.048f, 0.070f), new Vector3(0.005f, 0.014f, 0.048f));
            g.slide = Mov(root, "Bolt", bolt, MatLib.Chrome, Vector3.back, 0.060f);
            g.slideGrab = Grab(root, "BoltGrab", new Vector3(0.038f, 0.048f, 0.070f), GrabKind.Slide, g, 0.055f, 1.0f);
            g.slideGrab.followObject = null;
            g.slideGrab.drivePart = g.slide;

            PartMesh ch = new PartMesh();
            ch.Box(new Vector3(0.034f, 0.052f, 0.185f), new Vector3(0.018f, 0.014f, 0.026f));
            g.chargingHandle = Mov(root, "ChargingHandle", ch, MatLib.DarkSteel, Vector3.back, 0.080f);
            g.chargeGrab = MoveGrab(g, g.chargingHandle, g.chargingHandle.transform, "ChargeGrab", new Vector3(0.038f, 0.052f, 0.185f), GrabKind.ChargingHandle, 0.080f, 1.6f);

            Mag(g, 100, new Vector3(0, -0.002f, 0.130f), Quaternion.identity, "pkm", true, new Vector3(1.7f, 1.0f, 2.1f));
            BeltRounds(root, -0.020f, 0.046f, 0.160f, 5);
            TriggerAt(g, root, 0.000f, -0.008f, 0.050f, MatLib.BluedSteel);
            LongGrip(g, new Vector3(0, 0.000f, -0.026f), new Vector3(0, -0.098f, -0.058f), MatLib.Wood, 0.038f, 0.034f, true);

            PartMesh stock = new PartMesh();
            stock.Bar(new Vector3(0, 0.042f, -0.040f), new Vector3(0, 0.020f, -0.330f), 0.042f, 0.064f, 0.012f, Vector3.up);
            stock.Box(new Vector3(0, 0.054f, -0.180f), new Vector3(0.030f, 0.010f, 0.140f));
            Solid(root, "Stock", stock, MatLib.Wood);
            PartMesh pad = NM();
            pad.Box(new Vector3(0, 0.018f, -0.339f), new Vector3(0.044f, 0.108f, 0.016f));
            Solid(root, "ButtPad", pad, MatLib.GripRubber, false);

            g.magReleaseBtn = Grab(root, "MagRelease", new Vector3(0.031f, 0.002f, 0.130f), GrabKind.ButtonMagRelease, g, 0.045f, 0.8f);
            g.magReleaseBtn.followObject = null;
            g.actionReleaseBtn = Grab(root, "BoltCatch", new Vector3(-0.031f, 0.036f, 0.050f), GrabKind.ButtonActionRelease, g, 0.045f, 0.8f);
            g.actionReleaseBtn.followObject = null;

            AddBipod(root, 0.020f, 0.560f, 0.135f);
            SupportAt(g, new Vector3(0, 0.012f, 0.420f), 0.13f);
            g.muzzle = GunModels.Marker(root, "Muzzle", new Vector3(0, 0.052f, 0.782f));
            g.ejectionPort = GunModels.Marker(root, "EjectionPort", new Vector3(0.038f, 0.048f, 0.070f));
            Display(g, -0.082f, 0.096f, -0.020f);
            GunModels.FinishGun(g);
            return g;
        }

        public static GunController BuildM60()
        {
            GunSpec spec = Spec(GunKind.Rifle, GunClass.MachineGun, "m60", "M60", "7.62x51", Sfx.ShotMG, 100, 550f);
            spec.modes = new[] { FireMode.Auto };
            spec.fireMode = FireMode.Auto;
            spec.recoilRot = 6.8f; spec.recoilPos = 0.018f; spec.recoilRoll = 3.4f; spec.haptic = 0.85f; spec.muzzleSize = 1.5f; spec.mass = 10.5f;
            GunController g = GunModels.NewGun("MG_M60", spec);
            Transform root = g.transform;

            PartMesh rec = new PartMesh();
            rec.Bar(new Vector3(0, 0.038f, -0.040f), new Vector3(0, 0.038f, 0.280f), 0.058f, 0.074f, 0.010f, Vector3.up);
            Solid(root, "Receiver", rec, MatLib.DarkSteel);
            PartMesh cover = new PartMesh();
            cover.Bar(new Vector3(0, 0.084f, -0.020f), new Vector3(0, 0.082f, 0.170f), 0.048f, 0.020f, 0.008f, Vector3.up);
            Solid(root, "FeedCover", cover, MatLib.BlackAnodized);
            PartMesh port = NM();
            port.Box(new Vector3(0.0306f, 0.048f, 0.080f), new Vector3(0.003f, 0.016f, 0.052f));
            Solid(root, "EjectionPortRecess", port, MatLib.BlackMatte, false, false);

            PartMesh barrel = new PartMesh();
            barrel.Cylinder(new Vector3(0, 0.054f, 0.270f), new Vector3(0, 0.054f, 0.620f), 0.0105f, Vector3.up, 16);
            barrel.Cylinder(new Vector3(0, 0.028f, 0.270f), new Vector3(0, 0.028f, 0.460f), 0.0075f, Vector3.up, 12);
            barrel.Box(new Vector3(0, 0.040f, 0.470f), new Vector3(0.024f, 0.052f, 0.026f));
            barrel.Box(new Vector3(0, 0.080f, 0.594f), new Vector3(0.016f, 0.034f, 0.022f));
            barrel.Box(new Vector3(0.008f, 0.102f, 0.594f), new Vector3(0.004f, 0.020f, 0.010f));
            barrel.Box(new Vector3(-0.008f, 0.102f, 0.594f), new Vector3(0.004f, 0.020f, 0.010f));
            Solid(root, "Barrel", barrel, MatLib.MuzzleSteel);
            AddBrake(root, 0.054f, 0.612f, 0.672f, 0.015f, MatLib.MuzzleSteel, 3);
            PartMesh bore = NM();
            bore.Cylinder(new Vector3(0, 0.054f, 0.670f), new Vector3(0, 0.054f, 0.674f), 0.0056f, Vector3.up, 12);
            Solid(root, "Bore", bore, MatLib.BlackMatte, false, false);
            MgCarryHandle(root, 0.082f, 0.118f, 0.330f, 0.440f, MatLib.DarkSteel);

            PartMesh bolt = new PartMesh();
            bolt.Box(new Vector3(0.0320f, 0.050f, 0.080f), new Vector3(0.005f, 0.016f, 0.048f));
            g.slide = Mov(root, "Bolt", bolt, MatLib.Chrome, Vector3.back, 0.060f);
            g.slideGrab = Grab(root, "BoltGrab", new Vector3(0.040f, 0.050f, 0.080f), GrabKind.Slide, g, 0.055f, 1.0f);
            g.slideGrab.followObject = null;
            g.slideGrab.drivePart = g.slide;

            PartMesh ch = new PartMesh();
            ch.Box(new Vector3(0.036f, 0.054f, 0.205f), new Vector3(0.018f, 0.016f, 0.026f));
            g.chargingHandle = Mov(root, "ChargingHandle", ch, MatLib.DarkSteel, Vector3.back, 0.080f);
            g.chargeGrab = MoveGrab(g, g.chargingHandle, g.chargingHandle.transform, "ChargeGrab", new Vector3(0.040f, 0.054f, 0.205f), GrabKind.ChargingHandle, 0.080f, 1.6f);

            Mag(g, 100, new Vector3(0, -0.002f, 0.140f), Quaternion.identity, "m60", true, new Vector3(1.6f, 1.0f, 2.0f));
            BeltRounds(root, -0.020f, 0.048f, 0.170f, 5);
            TriggerAt(g, root, 0.000f, -0.006f, 0.050f, MatLib.DarkSteel);
            LongGrip(g, new Vector3(0, 0.000f, -0.030f), new Vector3(0, -0.100f, -0.062f), MatLib.Polymer);

            PartMesh stock = NM();
            stock.Bar(new Vector3(0, 0.046f, -0.050f), new Vector3(0, 0.030f, -0.320f), 0.044f, 0.068f, 0.016f, Vector3.up);
            stock.Box(new Vector3(0, 0.072f, -0.190f), new Vector3(0.034f, 0.010f, 0.140f));
            Solid(root, "Stock", stock, MatLib.Polymer, false);
            PartMesh pad = NM();
            pad.Box(new Vector3(0, 0.028f, -0.329f), new Vector3(0.046f, 0.112f, 0.016f));
            Solid(root, "ButtPad", pad, MatLib.GripRubber, false);

            g.magReleaseBtn = Grab(root, "MagRelease", new Vector3(0.033f, 0.004f, 0.140f), GrabKind.ButtonMagRelease, g, 0.045f, 0.8f);
            g.magReleaseBtn.followObject = null;
            g.actionReleaseBtn = Grab(root, "BoltCatch", new Vector3(-0.033f, 0.036f, 0.060f), GrabKind.ButtonActionRelease, g, 0.045f, 0.8f);
            g.actionReleaseBtn.followObject = null;

            AddBipod(root, 0.022f, 0.520f, 0.135f);
            SupportAt(g, new Vector3(0, 0.012f, 0.420f), 0.13f);
            g.muzzle = GunModels.Marker(root, "Muzzle", new Vector3(0, 0.054f, 0.680f));
            g.ejectionPort = GunModels.Marker(root, "EjectionPort", new Vector3(0.040f, 0.050f, 0.080f));
            Display(g, -0.084f, 0.098f, -0.020f);
            GunModels.FinishGun(g);
            return g;
        }
    }
}
