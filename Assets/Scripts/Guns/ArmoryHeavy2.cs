using UnityEngine;
using static GunRange.ArmoryKit;

namespace GunRange
{
    /// <summary>Shotguns, sniper rifles and machine guns.</summary>
    public static partial class ArmoryHeavy
    {
        public static GunController BuildBarrettM82()
        {
            GunSpec spec = Spec(GunKind.Rifle, GunClass.Sniper, "m82", "BARRETT M82", ".50 BMG", Sfx.ShotSniper, 10, 240f);
            spec.recoilRot = 13f; spec.recoilPos = 0.035f; spec.recoilRoll = 4.5f; spec.haptic = 1.0f; spec.muzzleSize = 2.0f; spec.bigFlash = true; spec.mass = 12.9f;
            GunController g = GunModels.NewGun("Sniper_M82", spec);
            Transform root = g.transform;

            PartMesh rec = new PartMesh();
            rec.Bar(new Vector3(0, 0.040f, -0.100f), new Vector3(0, 0.040f, 0.360f), 0.060f, 0.086f, 0.008f, Vector3.up);
            Solid(root, "Receiver", rec, MatLib.DarkSteel);
            PartMesh port = NM();
            port.Box(new Vector3(0.0306f, 0.056f, 0.120f), new Vector3(0.003f, 0.022f, 0.078f));
            Solid(root, "EjectionPortRecess", port, MatLib.BlackMatte, false, false);
            TopRail(root, 0.086f, -0.060f, 0.340f, 0.026f);
            AddScope(root, 0.128f, 0.120f, 0.340f, 0.020f, 0.032f);

            PartMesh barrel = new PartMesh();
            barrel.Cylinder(new Vector3(0, 0.062f, 0.350f), new Vector3(0, 0.062f, 1.040f), 0.016f, Vector3.up, 18);
            barrel.Box(new Vector3(0, 0.062f, 0.560f), new Vector3(0.040f, 0.050f, 0.050f));
            Solid(root, "Barrel", barrel, MatLib.MuzzleSteel);
            AddBrake(root, 0.062f, 1.030f, 1.150f, 0.028f, MatLib.MuzzleSteel, 4);
            PartMesh bore = NM();
            bore.Cylinder(new Vector3(0, 0.062f, 1.146f), new Vector3(0, 0.062f, 1.152f), 0.011f, Vector3.up, 14);
            Solid(root, "Bore", bore, MatLib.BlackMatte, false, false);

            // carry handle
            PartMesh handle = new PartMesh();
            handle.Box(new Vector3(0, 0.098f, 0.220f), new Vector3(0.026f, 0.016f, 0.070f));
            handle.Box(new Vector3(0, 0.090f, 0.190f), new Vector3(0.018f, 0.018f, 0.014f));
            handle.Box(new Vector3(0, 0.090f, 0.250f), new Vector3(0.018f, 0.018f, 0.014f));
            Solid(root, "CarryHandle", handle, MatLib.Polymer, false);

            // bolt carrier
            PartMesh bolt = new PartMesh();
            bolt.Box(new Vector3(0.0325f, 0.056f, 0.120f), new Vector3(0.007f, 0.020f, 0.078f));
            g.slide = Mov(root, "BoltCarrier", bolt, MatLib.Chrome, Vector3.back, 0.090f);
            g.slideGrab = Grab(root, "BoltGrab", new Vector3(0.042f, 0.056f, 0.110f), GrabKind.Slide, g, 0.055f, 1.0f);
            g.slideGrab.followObject = null;
            g.slideGrab.drivePart = g.slide;

            // big straight box magazine
            Mag(g, 10, new Vector3(0, -0.004f, 0.150f), Quaternion.identity, "m82", true, new Vector3(1.45f, 1.0f, 1.7f));
            TriggerAt(g, root, -0.004f, -0.010f, 0.050f, MatLib.DarkSteel);
            LongGrip(g, new Vector3(0, -0.004f, -0.040f), new Vector3(0, -0.102f, -0.070f), MatLib.Polymer);

            // skeleton stock
            PartMesh stock = NM();
            stock.Bar(new Vector3(0, 0.058f, -0.100f), new Vector3(0, 0.056f, -0.400f), 0.046f, 0.046f, 0.010f, Vector3.up);
            stock.Bar(new Vector3(0, -0.004f, -0.110f), new Vector3(0, 0.004f, -0.390f), 0.040f, 0.030f, 0.008f, Vector3.up);
            stock.Box(new Vector3(0, 0.026f, -0.404f), new Vector3(0.052f, 0.132f, 0.020f));
            stock.Box(new Vector3(0, 0.080f, -0.260f), new Vector3(0.044f, 0.014f, 0.150f));
            Solid(root, "Stock", stock, MatLib.Polymer, false);
            PartMesh pad = NM();
            pad.Box(new Vector3(0, 0.026f, -0.418f), new Vector3(0.054f, 0.136f, 0.012f));
            Solid(root, "ButtPad", pad, MatLib.GripRubber, false);

            g.magReleaseBtn = Grab(root, "MagRelease", new Vector3(0.034f, 0.006f, 0.130f), GrabKind.ButtonMagRelease, g, 0.045f, 0.8f);
            g.magReleaseBtn.followObject = null;
            g.actionReleaseBtn = Grab(root, "BoltCatch", new Vector3(-0.034f, 0.040f, 0.060f), GrabKind.ButtonActionRelease, g, 0.045f, 0.8f);
            g.actionReleaseBtn.followObject = null;

            AddBipod(root, 0.010f, 0.560f, 0.145f);
            SupportAt(g, new Vector3(0, 0.010f, 0.470f), 0.13f);
            g.muzzle = GunModels.Marker(root, "Muzzle", new Vector3(0, 0.062f, 1.156f));
            g.ejectionPort = GunModels.Marker(root, "EjectionPort", new Vector3(0.042f, 0.058f, 0.120f));
            Display(g, -0.086f, 0.104f, -0.030f);
            GunModels.FinishGun(g);
            return g;
        }

        public static GunController BuildAwm()
        {
            GunSpec spec = Spec(GunKind.Rifle, GunClass.Sniper, "awm", "AI AWM", ".338 Lapua", Sfx.ShotSniper, 5, 60f);
            spec.boltAction = true;
            spec.recoilRot = 12f; spec.recoilPos = 0.030f; spec.recoilRoll = 4.0f; spec.haptic = 1.0f; spec.muzzleSize = 1.8f; spec.bigFlash = true; spec.mass = 6.5f;
            GunController g = GunModels.NewGun("Sniper_AWM", spec);
            Transform root = g.transform;

            // olive thumbhole stock body
            PartMesh body = NM();
            body.Bar(new Vector3(0, 0.020f, -0.100f), new Vector3(0, 0.020f, 0.240f), 0.052f, 0.086f, 0.018f, Vector3.up);
            body.Bar(new Vector3(0, 0.020f, -0.340f), new Vector3(0, 0.020f, -0.100f), 0.048f, 0.090f, 0.016f, Vector3.up);
            body.Box(new Vector3(0, 0.070f, -0.240f), new Vector3(0.036f, 0.014f, 0.160f));
            Solid(root, "Stock", body, MatLib.OliveDrab, false);
            PartMesh pad = NM();
            pad.Box(new Vector3(0, 0.020f, -0.350f), new Vector3(0.050f, 0.112f, 0.016f));
            Solid(root, "ButtPad", pad, MatLib.GripRubber, false);

            PartMesh rec = new PartMesh();
            rec.Bar(new Vector3(0, 0.044f, -0.060f), new Vector3(0, 0.044f, 0.200f), 0.046f, 0.050f, 0.008f, Vector3.up);
            Solid(root, "Receiver", rec, MatLib.DarkSteel);
            PartMesh port = NM();
            port.Box(new Vector3(0.0236f, 0.050f, 0.110f), new Vector3(0.003f, 0.018f, 0.062f));
            Solid(root, "EjectionPortRecess", port, MatLib.BlackMatte, false, false);
            TopRail(root, 0.072f, -0.050f, 0.190f, 0.024f);
            AddScope(root, 0.110f, 0.070f, 0.320f, 0.019f, 0.030f);

            PartMesh barrel = new PartMesh();
            barrel.Cylinder(new Vector3(0, 0.042f, 0.200f), new Vector3(0, 0.042f, 0.620f), 0.0115f, Vector3.up, 18);
            Solid(root, "Barrel", barrel, MatLib.MuzzleSteel);
            AddBrake(root, 0.042f, 0.612f, 0.672f, 0.017f, MatLib.MuzzleSteel, 3);
            PartMesh bore = NM();
            bore.Cylinder(new Vector3(0, 0.042f, 0.670f), new Vector3(0, 0.042f, 0.674f), 0.0066f, Vector3.up, 14);
            Solid(root, "Bore", bore, MatLib.BlackMatte, false, false);

            BoltRifleBolt(g, root, 0.046f, 0.060f, 0.180f);
            Mag(g, 5, new Vector3(0, -0.022f, 0.090f), Quaternion.identity, "awm", true, new Vector3(1.05f, 0.86f, 1.25f));
            TriggerAt(g, root, -0.024f, -0.004f, 0.048f, MatLib.DarkSteel);
            LongGrip(g, new Vector3(0, -0.022f, -0.036f), new Vector3(0, -0.110f, -0.066f), MatLib.OliveDrab, 0.040f, 0.038f);

            g.magReleaseBtn = Grab(root, "MagRelease", new Vector3(-0.030f, -0.010f, 0.080f), GrabKind.ButtonMagRelease, g, 0.042f, 0.8f);
            g.magReleaseBtn.followObject = null;

            AddBipod(root, 0.010f, 0.480f, 0.125f);
            SupportAt(g, new Vector3(0, 0.008f, 0.400f), 0.12f);
            g.muzzle = GunModels.Marker(root, "Muzzle", new Vector3(0, 0.042f, 0.678f));
            g.ejectionPort = GunModels.Marker(root, "EjectionPort", new Vector3(0.034f, 0.052f, 0.110f));
            Display(g, -0.078f, 0.100f, -0.060f);
            GunModels.FinishGun(g);
            return g;
        }

        public static GunController BuildM24()
        {
            GunSpec spec = Spec(GunKind.Rifle, GunClass.Sniper, "m24", "REMINGTON M24", "7.62x51", Sfx.ShotSniper, 5, 60f);
            spec.boltAction = true;
            spec.recoilRot = 10f; spec.recoilPos = 0.026f; spec.recoilRoll = 3.6f; spec.haptic = 0.95f; spec.muzzleSize = 1.6f; spec.bigFlash = true; spec.mass = 5.4f;
            GunController g = GunModels.NewGun("Sniper_M24", spec);
            Transform root = g.transform;

            PartMesh body = NM();
            body.Bar(new Vector3(0, 0.020f, -0.080f), new Vector3(0, 0.020f, 0.220f), 0.050f, 0.078f, 0.016f, Vector3.up);
            body.Bar(new Vector3(0, 0.020f, -0.340f), new Vector3(0, 0.020f, -0.080f), 0.046f, 0.080f, 0.016f, Vector3.up);
            body.Box(new Vector3(0, 0.070f, -0.220f), new Vector3(0.044f, 0.016f, 0.140f));
            body.Box(new Vector3(0, -0.010f, -0.332f), new Vector3(0.040f, 0.052f, 0.050f));
            Solid(root, "Stock", body, MatLib.Polymer, false);
            PartMesh pad = NM();
            pad.Box(new Vector3(0, 0.020f, -0.350f), new Vector3(0.048f, 0.106f, 0.016f));
            Solid(root, "ButtPad", pad, MatLib.GripRubber, false);

            PartMesh rec = new PartMesh();
            rec.Bar(new Vector3(0, 0.042f, -0.060f), new Vector3(0, 0.042f, 0.200f), 0.042f, 0.046f, 0.010f, Vector3.up);
            rec.Cylinder(new Vector3(0, 0.050f, 0.020f), new Vector3(0, 0.050f, 0.080f), 0.013f, Vector3.up, 12);
            Solid(root, "Receiver", rec, MatLib.DarkSteel);
            PartMesh port = NM();
            port.Box(new Vector3(0.0216f, 0.048f, 0.110f), new Vector3(0.003f, 0.016f, 0.058f));
            Solid(root, "EjectionPortRecess", port, MatLib.BlackMatte, false, false);
            TopRail(root, 0.068f, -0.050f, 0.190f, 0.024f);
            AddScope(root, 0.106f, 0.070f, 0.300f, 0.018f, 0.028f);

            PartMesh barrel = new PartMesh();
            barrel.Cylinder(new Vector3(0, 0.042f, 0.200f), new Vector3(0, 0.042f, 0.660f), 0.0105f, Vector3.up, 18);
            barrel.Frustum(new Vector3(0, 0.042f, 0.652f), new Vector3(0, 0.042f, 0.664f), 0.0115f, 0.0095f, Vector3.up, 18);
            Solid(root, "Barrel", barrel, MatLib.MuzzleSteel);
            PartMesh bore = NM();
            bore.Cylinder(new Vector3(0, 0.042f, 0.662f), new Vector3(0, 0.042f, 0.666f), 0.0046f, Vector3.up, 12);
            Solid(root, "Bore", bore, MatLib.BlackMatte, false, false);

            BoltRifleBolt(g, root, 0.046f, 0.060f, 0.180f);
            Mag(g, 5, new Vector3(0, -0.020f, 0.090f), Quaternion.identity, "m24", true, new Vector3(1.0f, 0.86f, 1.2f));
            TriggerAt(g, root, -0.018f, -0.006f, 0.048f, MatLib.DarkSteel);
            LongGrip(g, new Vector3(0, -0.018f, -0.030f), new Vector3(0, -0.108f, -0.060f), MatLib.Polymer);

            g.magReleaseBtn = Grab(root, "MagRelease", new Vector3(0.030f, -0.006f, 0.070f), GrabKind.ButtonMagRelease, g, 0.042f, 0.8f);
            g.magReleaseBtn.followObject = null;

            AddBipod(root, 0.010f, 0.500f, 0.125f);
            SupportAt(g, new Vector3(0, 0.006f, 0.400f), 0.12f);
            g.muzzle = GunModels.Marker(root, "Muzzle", new Vector3(0, 0.042f, 0.668f));
            g.ejectionPort = GunModels.Marker(root, "EjectionPort", new Vector3(0.032f, 0.050f, 0.110f));
            Display(g, -0.072f, 0.096f, -0.050f);
            GunModels.FinishGun(g);
            return g;
        }

        public static GunController BuildSvd()
        {
            GunSpec spec = Spec(GunKind.Rifle, GunClass.Sniper, "svd", "DRAGUNOV SVD", "7.62x54R", Sfx.ShotRifle, 10, 400f);
            spec.recoilRot = 7f; spec.recoilPos = 0.020f; spec.recoilRoll = 3.0f; spec.haptic = 0.8f; spec.muzzleSize = 1.5f; spec.mass = 4.3f;
            GunController g = GunModels.NewGun("Sniper_SVD", spec);
            Transform root = g.transform;

            // skeleton wood stock
            PartMesh stock = new PartMesh();
            stock.Bar(new Vector3(0, 0.050f, -0.040f), new Vector3(0, 0.030f, -0.330f), 0.038f, 0.026f, 0.006f, Vector3.up);
            stock.Bar(new Vector3(0, -0.010f, -0.040f), new Vector3(0, -0.020f, -0.330f), 0.038f, 0.022f, 0.006f, Vector3.up);
            stock.Box(new Vector3(0, 0.014f, -0.338f), new Vector3(0.040f, 0.112f, 0.018f));
            stock.Box(new Vector3(0, 0.052f, -0.180f), new Vector3(0.034f, 0.010f, 0.140f));
            Solid(root, "Stock", stock, MatLib.Wood);

            PartMesh rec = new PartMesh();
            rec.Bar(new Vector3(0, 0.030f, -0.040f), new Vector3(0, 0.030f, 0.240f), 0.042f, 0.056f, 0.006f, Vector3.up);
            rec.Bar(new Vector3(0, 0.060f, -0.040f), new Vector3(0, 0.060f, 0.140f), 0.038f, 0.018f, 0.008f, Vector3.up);
            Solid(root, "Receiver", rec, MatLib.BluedSteel);
            PartMesh port = NM();
            port.Box(new Vector3(0.0216f, 0.042f, 0.070f), new Vector3(0.003f, 0.014f, 0.050f));
            Solid(root, "EjectionPortRecess", port, MatLib.BlackMatte, false, false);

            PartMesh gas = new PartMesh();
            gas.Cylinder(new Vector3(0, 0.066f, 0.200f), new Vector3(0, 0.066f, 0.430f), 0.0075f, Vector3.up, 12);
            gas.Box(new Vector3(0, 0.052f, 0.440f), new Vector3(0.020f, 0.038f, 0.024f));
            Solid(root, "GasTube", gas, MatLib.DarkSteel);
            PartMesh wu = new PartMesh();
            wu.Bar(new Vector3(0, 0.066f, 0.215f), new Vector3(0, 0.066f, 0.390f), 0.034f, 0.026f, 0.010f, Vector3.up);
            Solid(root, "UpperHandguard", wu, MatLib.Wood);
            PartMesh wl = new PartMesh();
            wl.Bar(new Vector3(0, 0.026f, 0.240f), new Vector3(0, 0.026f, 0.440f), 0.048f, 0.048f, 0.016f, Vector3.up);
            Solid(root, "Handguard", wl, MatLib.Wood);

            PartMesh barrel = new PartMesh();
            barrel.Cylinder(new Vector3(0, 0.040f, 0.240f), new Vector3(0, 0.040f, 0.690f), 0.0088f, Vector3.up, 16);
            barrel.Box(new Vector3(0, 0.066f, 0.650f), new Vector3(0.016f, 0.034f, 0.022f));
            barrel.Box(new Vector3(0.008f, 0.090f, 0.650f), new Vector3(0.004f, 0.020f, 0.010f));
            barrel.Box(new Vector3(-0.008f, 0.090f, 0.650f), new Vector3(0.004f, 0.020f, 0.010f));
            Solid(root, "Barrel", barrel, MatLib.MuzzleSteel);
            AddBrake(root, 0.040f, 0.688f, 0.732f, 0.011f, MatLib.MuzzleSteel, 2);
            PartMesh bore = NM();
            bore.Cylinder(new Vector3(0, 0.040f, 0.730f), new Vector3(0, 0.040f, 0.734f), 0.0046f, Vector3.up, 12);
            Solid(root, "Bore", bore, MatLib.BlackMatte, false, false);

            AddScope(root, 0.096f, 0.130f, 0.300f, 0.018f, 0.027f);

            PartMesh ch = new PartMesh();
            ch.Box(new Vector3(0.030f, 0.044f, 0.205f), new Vector3(0.022f, 0.012f, 0.016f));
            g.chargingHandle = Mov(root, "ChargingHandle", ch, MatLib.DarkSteel, Vector3.back, 0.080f);
            g.chargeGrab = MoveGrab(g, g.chargingHandle, g.chargingHandle.transform, "ChargeGrab", new Vector3(0.036f, 0.044f, 0.205f), GrabKind.ChargingHandle, 0.075f, 1.6f);

            PartMesh bolt = new PartMesh();
            bolt.Box(new Vector3(0.0228f, 0.042f, 0.070f), new Vector3(0.005f, 0.012f, 0.046f));
            g.slide = Mov(root, "Bolt", bolt, MatLib.Chrome, Vector3.back, 0.070f);
            g.slideGrab = Grab(root, "BoltGrab", new Vector3(0.032f, 0.042f, 0.070f), GrabKind.Slide, g, 0.050f, 1.0f);
            g.slideGrab.followObject = null;
            g.slideGrab.drivePart = g.slide;

            Mag(g, 10, new Vector3(0, -0.002f, 0.105f), Quaternion.identity, "svd", true, new Vector3(1.0f, 0.74f, 1.0f));
            TriggerAt(g, root, 0.002f, 0.002f, 0.048f, MatLib.BluedSteel);
            LongGrip(g, new Vector3(0, 0.002f, -0.018f), new Vector3(0, -0.098f, -0.048f), MatLib.Wood, 0.038f, 0.034f, true);
            Selector(g, new Vector3(-0.023f, 0.014f, 0.000f), 0.030f);

            g.magReleaseBtn = Grab(root, "MagRelease", new Vector3(-0.024f, 0.000f, 0.090f), GrabKind.ButtonMagRelease, g, 0.040f, 0.8f);
            g.magReleaseBtn.followObject = null;
            g.actionReleaseBtn = Grab(root, "BoltCatch", new Vector3(-0.026f, 0.016f, 0.050f), GrabKind.ButtonActionRelease, g, 0.042f, 0.8f);
            g.actionReleaseBtn.followObject = null;

            SupportAt(g, new Vector3(0, 0.004f, 0.340f), 0.11f);
            g.muzzle = GunModels.Marker(root, "Muzzle", new Vector3(0, 0.040f, 0.738f));
            g.ejectionPort = GunModels.Marker(root, "EjectionPort", new Vector3(0.030f, 0.044f, 0.070f));
            Display(g, -0.066f, 0.092f, -0.020f);
            GunModels.FinishGun(g);
            return g;
        }

        // @@SNIPERS@@
        // ------------------------------------------------------------------ MACHINE GUNS

        static void BeltRounds(Transform root, float x, float y, float z, int n)
        {
            PartMesh belt = new PartMesh();
            for (int i = 0; i < n; i++)
                belt.Box(new Vector3(x, y - i * 0.011f, z + i * 0.012f), new Vector3(0.012f, 0.010f, 0.026f));
            Solid(root, "BeltRounds", belt, MatLib.Brass, true, false);
        }

        static void MgCarryHandle(Transform root, float baseY, float topY, float z0, float z1, Material postMat)
        {
            PartMesh h = new PartMesh();
            h.Box(new Vector3(0, (baseY + topY) * 0.5f, z0), new Vector3(0.020f, topY - baseY, 0.016f));
            h.Box(new Vector3(0, (baseY + topY) * 0.5f, z1), new Vector3(0.020f, topY - baseY, 0.016f));
            Solid(root, "CarryHandlePosts", h, postMat, true, false);
            PartMesh bar = new PartMesh { useCoat = false };
            bar.Bar(new Vector3(0, topY + 0.010f, z0 - 0.010f), new Vector3(0, topY + 0.010f, z1 + 0.010f), 0.028f, 0.020f, 0.006f, Vector3.up);
            Solid(root, "CarryHandle", bar, MatLib.Polymer, false);
        }

    }
}
