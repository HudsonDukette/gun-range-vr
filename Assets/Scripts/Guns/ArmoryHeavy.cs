using UnityEngine;
using static GunRange.ArmoryKit;

namespace GunRange
{
    /// <summary>Shotguns, sniper rifles and machine guns.</summary>
    public static partial class ArmoryHeavy
    {
        static GunSpec ShotSpec(string id, string display, int tube, bool pump, float rpm)
        {
            GunSpec spec = Spec(GunKind.Shotgun, GunClass.Shotgun, id, display, "12 gauge", Sfx.ShotShotgun, 0, rpm);
            spec.tubeCapacity = tube;
            spec.pumpAction = pump;
            spec.pellets = 8;
            spec.spreadDeg = 2.6f;
            spec.bigFlash = true;
            return spec;
        }

        static PartMesh NM() { return new PartMesh { useCoat = false }; }

        // ------------------------------------------------------------------ SHOTGUNS

        public static GunController BuildMossberg500()
        {
            GunSpec spec = ShotSpec("mossberg500", "MOSSBERG 500", 5, true, 70f);
            spec.recoilRot = 11f; spec.recoilPos = 0.034f; spec.recoilRoll = 4.2f; spec.haptic = 0.95f; spec.muzzleSize = 1.7f; spec.mass = 3.2f;
            GunController g = GunModels.NewGun("Shotgun_Mossberg500", spec);
            Transform root = g.transform;

            PartMesh rec = new PartMesh();
            rec.Bar(new Vector3(0, 0.020f, -0.020f), new Vector3(0, 0.020f, 0.200f), 0.038f, 0.076f, 0.008f, Vector3.up);
            rec.Cylinder(new Vector3(-0.019f, 0.038f, 0.160f), new Vector3(-0.0205f, 0.038f, 0.160f), 0.004f, Vector3.up, 10);
            Solid(root, "Receiver", rec, MatLib.BlackAnodized);
            PartMesh ports = NM();
            ports.Box(new Vector3(0f, -0.0205f, 0.080f), new Vector3(0.024f, 0.004f, 0.062f));
            ports.Box(new Vector3(0.0205f, 0.032f, 0.090f), new Vector3(0.003f, 0.017f, 0.074f));
            Solid(root, "Ports", ports, MatLib.BlackMatte, false, false);

            TriggerAt(g, root, -0.018f, -0.004f, 0.040f, MatLib.BlackAnodized);

            PartMesh barrel = new PartMesh();
            barrel.Cylinder(new Vector3(0, 0.052f, 0.190f), new Vector3(0, 0.052f, 0.640f), 0.0118f, Vector3.up, 18);
            barrel.Frustum(new Vector3(0, 0.052f, 0.632f), new Vector3(0, 0.052f, 0.648f), 0.0132f, 0.0126f, Vector3.up, 18);
            Solid(root, "Barrel", barrel, MatLib.DarkSteel);
            PartMesh bore = NM();
            bore.Cylinder(new Vector3(0, 0.052f, 0.6465f), new Vector3(0, 0.052f, 0.6495f), 0.0086f, Vector3.up, 14);
            Solid(root, "Bore", bore, MatLib.BlackMatte, false, false);
            PartMesh bead = NM();
            bead.Sphere(new Vector3(0, 0.0665f, 0.622f), 0.0036f, 10, 6);
            Solid(root, "BeadSight", bead, MatLib.Brass, false, false);

            PartMesh tube = new PartMesh();
            tube.Cylinder(new Vector3(0, 0.022f, 0.190f), new Vector3(0, 0.022f, 0.590f), 0.0135f, Vector3.up, 16);
            tube.Box(new Vector3(0, 0.037f, 0.590f), new Vector3(0.030f, 0.042f, 0.016f));
            Solid(root, "ShellTube", tube, MatLib.DarkSteel);

            // black polymer stock
            PartMesh stock = NM();
            stock.Bar(new Vector3(0f, 0.000f, 0.010f), new Vector3(0f, 0.006f, -0.070f), 0.038f, 0.050f, 0.010f, Vector3.up);
            stock.Bar(new Vector3(0f, 0.006f, -0.070f), new Vector3(0f, -0.022f, -0.372f), 0.040f, 0.072f, 0.014f, Vector3.up);
            stock.Box(new Vector3(0f, 0.038f, -0.200f), new Vector3(0.032f, 0.010f, 0.180f));
            Solid(root, "Stock", stock, MatLib.Polymer, false);
            PartMesh pad = NM();
            pad.Box(new Vector3(0f, -0.020f, -0.380f), new Vector3(0.042f, 0.104f, 0.016f));
            Solid(root, "ButtPad", pad, MatLib.GripRubber, false);

            // ribbed polymer pump
            PartMesh pump = NM();
            pump.Bar(new Vector3(0f, 0.022f, 0.330f), new Vector3(0f, 0.022f, 0.470f), 0.048f, 0.046f, 0.014f, Vector3.up);
            for (int i = 0; i < 6; i++)
                pump.Box(new Vector3(0f, 0.022f, 0.340f + i * 0.022f), new Vector3(0.052f, 0.048f, 0.009f));
            pump.Cylinder(new Vector3(0, 0.022f, 0.322f), new Vector3(0, 0.022f, 0.332f), 0.0185f, Vector3.up, 14);
            g.pump = Mov(root, "Pump", pump, MatLib.Polymer, Vector3.back, 0.085f);
            g.pumpGrab = MoveGrab(g, g.pump, g.pump.transform, "PumpGrab", new Vector3(0f, 0.016f, 0.400f), GrabKind.Pump, 0.105f, 1.6f);

            // tang safety on top of the receiver
            PartMesh safe = new PartMesh();
            safe.Box(new Vector3(0f, 0.060f, -0.006f), new Vector3(0.010f, 0.008f, 0.020f));
            Solid(root, "TangSafety", safe, MatLib.StainlessSteel, true, false);

            GripAt(g, new Vector3(0f, -0.004f, -0.024f), 0.090f);
            g.muzzle = GunModels.Marker(root, "Muzzle", new Vector3(0, 0.052f, 0.652f));
            g.ejectionPort = GunModels.Marker(root, "EjectionPort", new Vector3(0.026f, 0.034f, 0.090f));
            g.loadPort = GunModels.Marker(root, "LoadPort", new Vector3(0, -0.030f, 0.082f));
            Display(g, -0.052f, 0.072f, 0.130f);
            GunModels.FinishGun(g);
            return g;
        }

        public static GunController BuildBenelliM4()
        {
            GunSpec spec = ShotSpec("benellim4", "BENELLI M4", 7, false, 180f);
            spec.recoilRot = 10f; spec.recoilPos = 0.030f; spec.recoilRoll = 3.8f; spec.haptic = 0.9f; spec.muzzleSize = 1.65f; spec.mass = 3.6f;
            GunController g = GunModels.NewGun("Shotgun_BenelliM4", spec);
            Transform root = g.transform;

            PartMesh rec = new PartMesh();
            rec.Bar(new Vector3(0, 0.022f, -0.020f), new Vector3(0, 0.022f, 0.200f), 0.042f, 0.080f, 0.010f, Vector3.up);
            rec.Cylinder(new Vector3(-0.021f, 0.040f, 0.150f), new Vector3(-0.023f, 0.040f, 0.150f), 0.004f, Vector3.up, 10);
            Solid(root, "Receiver", rec, MatLib.BlackAnodized);
            PartMesh port = NM();
            port.Box(new Vector3(0.0215f, 0.036f, 0.100f), new Vector3(0.004f, 0.018f, 0.062f));
            Solid(root, "EjectionPortRecess", port, MatLib.BlackMatte, false, false);

            // ghost ring rear sight and front post
            PartMesh sights = new PartMesh();
            sights.Box(new Vector3(0.010f, 0.062f, 0.000f), new Vector3(0.004f, 0.020f, 0.010f));
            sights.Box(new Vector3(-0.010f, 0.062f, 0.000f), new Vector3(0.004f, 0.020f, 0.010f));
            sights.Box(new Vector3(0, 0.071f, 0.000f), new Vector3(0.024f, 0.004f, 0.010f));
            sights.Box(new Vector3(0.009f, 0.076f, 0.560f), new Vector3(0.004f, 0.024f, 0.014f));
            sights.Box(new Vector3(-0.009f, 0.076f, 0.560f), new Vector3(0.004f, 0.024f, 0.014f));
            sights.Box(new Vector3(0, 0.084f, 0.560f), new Vector3(0.003f, 0.016f, 0.008f));
            Solid(root, "Sights", sights, MatLib.DarkSteel, true, false);

            // barrel + shell tube
            PartMesh barrel = new PartMesh();
            barrel.Cylinder(new Vector3(0, 0.052f, 0.190f), new Vector3(0, 0.052f, 0.610f), 0.0115f, Vector3.up, 18);
            barrel.Frustum(new Vector3(0, 0.052f, 0.604f), new Vector3(0, 0.052f, 0.618f), 0.013f, 0.0125f, Vector3.up, 18);
            Solid(root, "Barrel", barrel, MatLib.DarkSteel);
            PartMesh bore = NM();
            bore.Cylinder(new Vector3(0, 0.052f, 0.6165f), new Vector3(0, 0.052f, 0.6195f), 0.0084f, Vector3.up, 14);
            Solid(root, "Bore", bore, MatLib.BlackMatte, false, false);
            PartMesh tube = new PartMesh();
            tube.Cylinder(new Vector3(0, 0.020f, 0.190f), new Vector3(0, 0.020f, 0.582f), 0.0135f, Vector3.up, 16);
            tube.Box(new Vector3(0, 0.036f, 0.580f), new Vector3(0.032f, 0.046f, 0.016f));
            Solid(root, "ShellTube", tube, MatLib.DarkSteel);

            // polymer handguard over the tube
            PartMesh hg = NM();
            hg.Bar(new Vector3(0f, 0.036f, 0.235f), new Vector3(0f, 0.036f, 0.420f), 0.050f, 0.058f, 0.015f, Vector3.up);
            for (int i = 0; i < 4; i++)
            {
                hg.Box(new Vector3(0.026f, 0.036f, 0.270f + i * 0.038f), new Vector3(0.004f, 0.024f, 0.016f));
                hg.Box(new Vector3(-0.026f, 0.036f, 0.270f + i * 0.038f), new Vector3(0.004f, 0.024f, 0.016f));
            }
            Solid(root, "Handguard", hg, MatLib.Polymer, false);

            // bolt (cycles by itself after every shot)
            PartMesh bolt = new PartMesh();
            bolt.Box(new Vector3(0.0228f, 0.038f, 0.100f), new Vector3(0.006f, 0.016f, 0.064f));
            bolt.Box(new Vector3(0.0228f, 0.048f, 0.074f), new Vector3(0.006f, 0.006f, 0.014f));
            g.slide = Mov(root, "Bolt", bolt, MatLib.Chrome, Vector3.back, 0.072f);

            TriggerAt(g, root, -0.018f, -0.002f, 0.042f, MatLib.BlackAnodized);

            // pistol-grip polymer stock
            LongGrip(g, new Vector3(0, -0.010f, -0.030f), new Vector3(0, -0.104f, -0.060f), MatLib.Polymer);
            PartMesh stock = NM();
            stock.Bar(new Vector3(0, 0.038f, -0.020f), new Vector3(0, 0.024f, -0.320f), 0.044f, 0.078f, 0.014f, Vector3.up);
            stock.Box(new Vector3(0, 0.070f, -0.180f), new Vector3(0.034f, 0.010f, 0.150f));
            Solid(root, "Stock", stock, MatLib.Polymer, false);
            PartMesh pad = NM();
            pad.Box(new Vector3(0, 0.024f, -0.328f), new Vector3(0.046f, 0.108f, 0.016f));
            Solid(root, "ButtPad", pad, MatLib.GripRubber, false);

            SupportAt(g, new Vector3(0, 0.014f, 0.330f), 0.115f);
            g.muzzle = GunModels.Marker(root, "Muzzle", new Vector3(0, 0.052f, 0.626f));
            g.ejectionPort = GunModels.Marker(root, "EjectionPort", new Vector3(0.030f, 0.042f, 0.100f));
            g.loadPort = GunModels.Marker(root, "LoadPort", new Vector3(0, -0.032f, 0.078f));
            Display(g, -0.056f, 0.078f, 0.130f);
            GunModels.FinishGun(g);
            return g;
        }

        public static GunController BuildSpas12()
        {
            GunSpec spec = ShotSpec("spas12", "SPAS-12", 8, false, 150f);
            spec.recoilRot = 11f; spec.recoilPos = 0.032f; spec.recoilRoll = 4.0f; spec.haptic = 0.95f; spec.muzzleSize = 1.7f; spec.mass = 4.4f;
            GunController g = GunModels.NewGun("Shotgun_SPAS12", spec);
            Transform root = g.transform;

            PartMesh rec = new PartMesh();
            rec.Bar(new Vector3(0, 0.024f, -0.020f), new Vector3(0, 0.024f, 0.220f), 0.044f, 0.078f, 0.008f, Vector3.up);
            Solid(root, "Receiver", rec, MatLib.BlackAnodized);
            PartMesh port = NM();
            port.Box(new Vector3(0.0225f, 0.038f, 0.100f), new Vector3(0.004f, 0.018f, 0.062f));
            Solid(root, "EjectionPortRecess", port, MatLib.BlackMatte, false, false);

            // barrel + perforated heat shield
            PartMesh barrel = new PartMesh();
            barrel.Cylinder(new Vector3(0, 0.052f, 0.210f), new Vector3(0, 0.052f, 0.600f), 0.0115f, Vector3.up, 18);
            barrel.Frustum(new Vector3(0, 0.052f, 0.592f), new Vector3(0, 0.052f, 0.608f), 0.013f, 0.0125f, Vector3.up, 18);
            barrel.Cylinder(new Vector3(0.014f, 0.066f, 0.250f), new Vector3(0.014f, 0.066f, 0.560f), 0.0035f, Vector3.up, 10);
            barrel.Cylinder(new Vector3(-0.014f, 0.066f, 0.250f), new Vector3(-0.014f, 0.066f, 0.560f), 0.0035f, Vector3.up, 10);
            barrel.Cylinder(new Vector3(0, 0.076f, 0.250f), new Vector3(0, 0.076f, 0.560f), 0.0035f, Vector3.up, 10);
            barrel.Cylinder(new Vector3(0, 0.032f, 0.250f), new Vector3(0, 0.032f, 0.560f), 0.0035f, Vector3.up, 10);
            Solid(root, "Barrel", barrel, MatLib.MuzzleSteel);
            PartMesh bore = NM();
            bore.Cylinder(new Vector3(0, 0.052f, 0.6065f), new Vector3(0, 0.052f, 0.6095f), 0.0084f, Vector3.up, 14);
            Solid(root, "Bore", bore, MatLib.BlackMatte, false, false);
            PartMesh shieldSlots = NM();
            for (int i = 0; i < 6; i++)
                for (int s = -1; s <= 1; s += 2)
                    shieldSlots.Box(new Vector3(0, 0.052f + s * 0.012f, 0.280f + i * 0.046f), new Vector3(0.032f, 0.003f, 0.018f));
            Solid(root, "HeatShieldSlots", shieldSlots, MatLib.BlackMatte, false, false);

            PartMesh tube = new PartMesh();
            tube.Cylinder(new Vector3(0, 0.020f, 0.210f), new Vector3(0, 0.020f, 0.540f), 0.0135f, Vector3.up, 16);
            Solid(root, "ShellTube", tube, MatLib.DarkSteel);

            // carry handle above the barrel
            PartMesh handle = new PartMesh();
            handle.Box(new Vector3(0, 0.098f, 0.270f), new Vector3(0.024f, 0.020f, 0.016f));
            handle.Box(new Vector3(0, 0.098f, 0.450f), new Vector3(0.024f, 0.020f, 0.016f));
            handle.Bar(new Vector3(0, 0.116f, 0.265f), new Vector3(0, 0.116f, 0.455f), 0.026f, 0.016f, 0.005f, Vector3.up);
            Solid(root, "CarryHandle", handle, MatLib.Polymer, false);
            PartMesh cs = new PartMesh();
            cs.Box(new Vector3(0, 0.130f, 0.400f), new Vector3(0.006f, 0.012f, 0.030f));
            Solid(root, "CarrySight", cs, MatLib.StainlessSteel, true, false);

            // bolt
            PartMesh bolt = new PartMesh();
            bolt.Box(new Vector3(0.0238f, 0.040f, 0.100f), new Vector3(0.006f, 0.016f, 0.064f));
            g.slide = Mov(root, "Bolt", bolt, MatLib.Chrome, Vector3.back, 0.072f);

            TriggerAt(g, root, -0.014f, -0.004f, 0.046f, MatLib.BlackAnodized);
            LongGrip(g, new Vector3(0, -0.008f, -0.030f), new Vector3(0, -0.104f, -0.060f), MatLib.Polymer);

            // skeleton folding stock
            PartMesh stock = new PartMesh();
            stock.Bar(new Vector3(0, 0.050f, -0.020f), new Vector3(0, 0.036f, -0.300f), 0.040f, 0.026f, 0.006f, Vector3.up);
            stock.Bar(new Vector3(0, 0.004f, -0.030f), new Vector3(0, 0.000f, -0.290f), 0.036f, 0.024f, 0.006f, Vector3.up);
            stock.Box(new Vector3(0, 0.020f, -0.302f), new Vector3(0.040f, 0.100f, 0.020f));
            Solid(root, "Stock", stock, MatLib.DarkSteel);
            PartMesh pad = NM();
            pad.Box(new Vector3(0, 0.020f, -0.316f), new Vector3(0.042f, 0.104f, 0.012f));
            Solid(root, "ButtPad", pad, MatLib.GripRubber, false);

            SupportAt(g, new Vector3(0, 0.008f, 0.390f), 0.115f);
            g.muzzle = GunModels.Marker(root, "Muzzle", new Vector3(0, 0.052f, 0.616f));
            g.ejectionPort = GunModels.Marker(root, "EjectionPort", new Vector3(0.032f, 0.042f, 0.100f));
            g.loadPort = GunModels.Marker(root, "LoadPort", new Vector3(0, -0.030f, 0.082f));
            Display(g, -0.058f, 0.080f, 0.135f);
            GunModels.FinishGun(g);
            return g;
        }

        // ------------------------------------------------------------------ SNIPERS

        static void BoltRifleBolt(GunController g, Transform root, float y, float zBody0, float zBody1)
        {
            PartMesh bolt = new PartMesh();
            bolt.Cylinder(new Vector3(0.010f, y, zBody0), new Vector3(0.010f, y, zBody1), 0.0095f, Vector3.up, 14);
            bolt.Bar(new Vector3(0.016f, y, zBody1 - 0.030f), new Vector3(0.044f, y - 0.022f, zBody1 - 0.048f), 0.010f, 0.010f, 0.003f, Vector3.up);
            bolt.Sphere(new Vector3(0.048f, y - 0.026f, zBody1 - 0.052f), 0.012f, 10, 6);
            g.slide = Mov(root, "Bolt", bolt, MatLib.Chrome, Vector3.back, 0.085f);
            g.slideGrab = Grab(root, "BoltGrab", new Vector3(0.050f, y - 0.028f, zBody1 - 0.052f), GrabKind.Slide, g, 0.070f, 1.8f);
            g.slideGrab.followObject = null;
            g.slideGrab.drivePart = g.slide;
        }

    }
}
