using UnityEngine;

namespace GunRange
{
    /// <summary>Assault rifles: AK-47, SCAR-L, Steyr AUG, G36C, M16A4, FAMAS.</summary>
    public static partial class ArmoryRifles
    {
        public static GunController BuildAk47()
        {
            GunSpec spec = ArmoryKit.Spec(GunKind.Rifle, GunClass.Rifle, "ak47", "AK-47", "7.62x39", Sfx.ShotRifle, 30, 600f);
            spec.modes = new[] { FireMode.Semi, FireMode.Auto };
            spec.recoilRot = 5.5f; spec.recoilPos = 0.018f; spec.recoilRoll = 3.0f; spec.haptic = 0.7f; spec.muzzleSize = 1.15f; spec.mass = 3.8f;
            GunController g = GunModels.NewGun("Rifle_AK47", spec);
            Transform root = g.transform;

            PartMesh rec = new PartMesh();
            rec.Bar(new Vector3(0, 0.030f, -0.020f), new Vector3(0, 0.030f, 0.240f), 0.042f, 0.056f, 0.006f, Vector3.up);
            rec.Bar(new Vector3(0, 0.062f, -0.020f), new Vector3(0, 0.062f, 0.150f), 0.040f, 0.020f, 0.008f, Vector3.up);   // dust cover
            rec.Box(new Vector3(0, 0.054f, 0.170f), new Vector3(0.034f, 0.030f, 0.050f));                                 // rear sight block
            rec.Box(new Vector3(0.0215f, 0.040f, 0.060f), new Vector3(0.004f, 0.014f, 0.046f));                           // ejection port
            ArmoryKit.Solid(root, "Receiver", rec, MatLib.BluedSteel);
            PartMesh port = new PartMesh { useCoat = false };
            port.Box(new Vector3(0.0225f, 0.040f, 0.060f), new Vector3(0.004f, 0.012f, 0.042f));
            ArmoryKit.Solid(root, "EjectionPortRecess", port, MatLib.BlackMatte, false, false);

            // rear sight leaf
            PartMesh rs = new PartMesh();
            rs.Box(new Vector3(0, 0.074f, 0.170f), new Vector3(0.024f, 0.012f, 0.040f));
            rs.Box(new Vector3(0.006f, 0.082f, 0.190f), new Vector3(0.006f, 0.010f, 0.008f));
            rs.Box(new Vector3(-0.006f, 0.082f, 0.190f), new Vector3(0.006f, 0.010f, 0.008f));
            ArmoryKit.Solid(root, "RearSight", rs, MatLib.DarkSteel, true, false);

            // gas tube + upper handguard, lower handguard (wood)
            PartMesh gas = new PartMesh();
            gas.Cylinder(new Vector3(0, 0.068f, 0.200f), new Vector3(0, 0.068f, 0.370f), 0.008f, Vector3.up, 12);
            gas.Box(new Vector3(0, 0.052f, 0.380f), new Vector3(0.022f, 0.040f, 0.026f));    // gas block
            ArmoryKit.Solid(root, "GasTube", gas, MatLib.DarkSteel);
            PartMesh woodUpper = new PartMesh();
            woodUpper.Bar(new Vector3(0, 0.068f, 0.215f), new Vector3(0, 0.068f, 0.345f), 0.036f, 0.028f, 0.010f, Vector3.up);
            ArmoryKit.Solid(root, "UpperHandguard", woodUpper, MatLib.Wood);
            PartMesh woodLow = new PartMesh();
            woodLow.Bar(new Vector3(0, 0.024f, 0.240f), new Vector3(0, 0.024f, 0.400f), 0.050f, 0.052f, 0.016f, Vector3.up);
            for (int i = 0; i < 3; i++) woodLow.Box(new Vector3(0, 0.026f, 0.280f + i * 0.040f), new Vector3(0.052f, 0.020f, 0.010f));
            ArmoryKit.Solid(root, "Handguard", woodLow, MatLib.Wood);

            // barrel, front sight, slant brake
            PartMesh barrel = new PartMesh();
            barrel.Cylinder(new Vector3(0, 0.038f, 0.240f), new Vector3(0, 0.038f, 0.530f), 0.0088f, Vector3.up, 16);
            barrel.Box(new Vector3(0, 0.064f, 0.510f), new Vector3(0.016f, 0.036f, 0.022f));      // front sight base
            barrel.Box(new Vector3(0.008f, 0.088f, 0.510f), new Vector3(0.004f, 0.022f, 0.010f));
            barrel.Box(new Vector3(-0.008f, 0.088f, 0.510f), new Vector3(0.004f, 0.022f, 0.010f));
            barrel.Cylinder(new Vector3(0, 0.038f, 0.520f), new Vector3(0, 0.038f, 0.548f), 0.011f, Vector3.up, 16);
            ArmoryKit.Solid(root, "Barrel", barrel, MatLib.DarkSteel);
            PartMesh brake = new PartMesh();
            brake.Frustum(new Vector3(0, 0.038f, 0.548f), new Vector3(0, 0.045f, 0.582f), 0.0115f, 0.013f, Vector3.up, 16);
            ArmoryKit.Solid(root, "SlantBrake", brake, MatLib.MuzzleSteel);
            PartMesh bore = new PartMesh { useCoat = false };
            bore.Cylinder(new Vector3(0, 0.045f, 0.580f), new Vector3(0, 0.045f, 0.584f), 0.0052f, Vector3.forward, 12);
            ArmoryKit.Solid(root, "Bore", bore, MatLib.BlackMatte, false, false);

            // wood stock
            PartMesh stock = new PartMesh();
            stock.Bar(new Vector3(0, 0.036f, -0.020f), new Vector3(0, -0.012f, -0.300f), 0.042f, 0.076f, 0.014f, Vector3.up);
            stock.Bar(new Vector3(0, 0.050f, -0.060f), new Vector3(0, 0.022f, -0.280f), 0.030f, 0.014f, 0.005f, Vector3.up);
            ArmoryKit.Solid(root, "Stock", stock, MatLib.Wood);
            PartMesh pad = new PartMesh { useCoat = false };
            pad.Box(new Vector3(0, -0.010f, -0.307f), new Vector3(0.044f, 0.118f, 0.014f));
            ArmoryKit.Solid(root, "ButtPad", pad, MatLib.GripRubber, false);

            ArmoryKit.TriggerAt(g, root, -0.002f, 0.002f, 0.050f, MatLib.BluedSteel);
            ArmoryKit.LongGrip(g, new Vector3(0, -0.006f, -0.016f), new Vector3(0, -0.100f, -0.046f), MatLib.Wood, 0.038f, 0.034f, true);
            ArmoryKit.Mag(g, 30, new Vector3(0, -0.004f, 0.098f), Quaternion.Euler(-6f, 0f, 0f), "ak47");
            ArmoryKit.Selector(g, new Vector3(-0.023f, 0.016f, 0.010f), 0.032f);

            // charging handle (right side, moves with the bolt carrier)
            PartMesh ch = new PartMesh();
            ch.Box(new Vector3(0.030f, 0.044f, 0.205f), new Vector3(0.024f, 0.012f, 0.016f));
            g.chargingHandle = ArmoryKit.Mov(root, "ChargingHandle", ch, MatLib.DarkSteel, Vector3.back, 0.080f);
            g.chargeGrab = ArmoryKit.MoveGrab(g, g.chargingHandle, g.chargingHandle.transform, "ChargeGrab", new Vector3(0.036f, 0.044f, 0.205f), GrabKind.ChargingHandle, 0.075f, 1.6f);

            g.magReleaseBtn = ArmoryKit.Grab(root, "MagRelease", new Vector3(-0.024f, -0.002f, 0.086f), GrabKind.ButtonMagRelease, g, 0.040f, 0.8f);
            g.magReleaseBtn.followObject = null;

            ArmoryKit.SupportAt(g, new Vector3(0, 0.002f, 0.320f), 0.11f);
            g.muzzle = GunModels.Marker(root, "Muzzle", new Vector3(0, 0.045f, 0.586f));
            g.ejectionPort = GunModels.Marker(root, "EjectionPort", new Vector3(0.030f, 0.044f, 0.060f));
            ArmoryKit.Display(g, -0.065f, 0.090f, -0.020f);
            GunModels.FinishGun(g);
            return g;
        }

        public static GunController BuildScarL()
        {
            GunSpec spec = ArmoryKit.Spec(GunKind.Rifle, GunClass.Rifle, "scarl", "SCAR-L", "5.56x45", Sfx.ShotRifle, 30, 650f);
            spec.modes = new[] { FireMode.Semi, FireMode.Auto };
            spec.recoilRot = 4.0f; spec.recoilPos = 0.011f; spec.recoilRoll = 2.4f; spec.haptic = 0.6f; spec.muzzleSize = 1.15f; spec.mass = 3.6f;
            GunController g = GunModels.NewGun("Rifle_SCAR", spec);
            Transform root = g.transform;

            PartMesh upper = new PartMesh();
            upper.Bar(new Vector3(0, 0.040f, -0.040f), new Vector3(0, 0.040f, 0.300f), 0.046f, 0.060f, 0.008f, Vector3.up);
            upper.Bar(new Vector3(0, 0.000f, -0.040f), new Vector3(0, 0.000f, 0.100f), 0.044f, 0.040f, 0.006f, Vector3.up);
            ArmoryKit.Solid(root, "Receiver", upper, MatLib.DesertTan);
            PartMesh port = new PartMesh { useCoat = false };
            port.Box(new Vector3(0.0234f, 0.050f, 0.085f), new Vector3(0.002f, 0.018f, 0.046f));
            ArmoryKit.Solid(root, "EjectionPortRecess", port, MatLib.BlackMatte, false, false);

            // handguard
            PartMesh hg = new PartMesh { useCoat = false };
            hg.Bar(new Vector3(0, 0.040f, 0.300f), new Vector3(0, 0.040f, 0.500f), 0.050f, 0.050f, 0.012f, Vector3.up);
            for (int i = 0; i < 3; i++)
            {
                hg.Box(new Vector3(0.0255f, 0.040f, 0.350f + i * 0.050f), new Vector3(0.004f, 0.018f, 0.026f));
                hg.Box(new Vector3(-0.0255f, 0.040f, 0.350f + i * 0.050f), new Vector3(0.004f, 0.018f, 0.026f));
            }
            ArmoryKit.Solid(root, "Handguard", hg, MatLib.DesertTan, false);
            ArmoryKit.TopRail(root, 0.076f, -0.020f, 0.520f, 0.022f);

            // sights
            PartMesh sights = new PartMesh();
            sights.Box(new Vector3(0, 0.086f, -0.010f), new Vector3(0.020f, 0.016f, 0.014f));
            sights.Box(new Vector3(0, 0.092f, 0.432f), new Vector3(0.016f, 0.028f, 0.014f));
            sights.Box(new Vector3(0.008f, 0.104f, 0.432f), new Vector3(0.004f, 0.016f, 0.010f));
            sights.Box(new Vector3(-0.008f, 0.104f, 0.432f), new Vector3(0.004f, 0.016f, 0.010f));
            ArmoryKit.Solid(root, "Sights", sights, MatLib.DarkSteel, true, false);

            // barrel + flash hider
            PartMesh barrel = new PartMesh();
            barrel.Cylinder(new Vector3(0, 0.042f, 0.290f), new Vector3(0, 0.042f, 0.560f), 0.0085f, Vector3.up, 16);
            barrel.Box(new Vector3(0, 0.056f, 0.430f), new Vector3(0.022f, 0.032f, 0.026f));
            ArmoryKit.Solid(root, "Barrel", barrel, MatLib.MuzzleSteel);
            ArmoryKit.AddBrake(root, 0.042f, 0.556f, 0.604f, 0.012f, MatLib.MuzzleSteel, 3);
            PartMesh bore = new PartMesh { useCoat = false };
            bore.Cylinder(new Vector3(0, 0.042f, 0.602f), new Vector3(0, 0.042f, 0.606f), 0.0048f, Vector3.up, 12);
            ArmoryKit.Solid(root, "Bore", bore, MatLib.BlackMatte, false, false);

            // folding stock (tan polymer)
            PartMesh stock = new PartMesh { useCoat = false };
            stock.Bar(new Vector3(0, 0.052f, -0.040f), new Vector3(0, 0.048f, -0.300f), 0.040f, 0.048f, 0.010f, Vector3.up);
            stock.Box(new Vector3(0, 0.080f, -0.200f), new Vector3(0.034f, 0.012f, 0.160f));
            stock.Bar(new Vector3(0, -0.010f, -0.050f), new Vector3(0, 0.000f, -0.290f), 0.036f, 0.026f, 0.006f, Vector3.up);
            ArmoryKit.Solid(root, "Stock", stock, MatLib.DesertTan, false);
            PartMesh pad = new PartMesh { useCoat = false };
            pad.Box(new Vector3(0, 0.036f, -0.310f), new Vector3(0.044f, 0.112f, 0.016f));
            ArmoryKit.Solid(root, "ButtPad", pad, MatLib.GripRubber, false);

            ArmoryKit.TriggerAt(g, root, -0.020f, -0.004f, 0.048f, MatLib.DesertTan);
            ArmoryKit.LongGrip(g, new Vector3(0, -0.020f, -0.030f), new Vector3(0, -0.112f, -0.058f), MatLib.GripRubber);
            ArmoryKit.Mag(g, 30, new Vector3(0, -0.022f, 0.085f), Quaternion.identity, "scarl");
            ArmoryKit.Selector(g, new Vector3(-0.024f, 0.000f, -0.020f), 0.028f);

            // non-reciprocating charging handle (left)
            PartMesh ch = new PartMesh();
            ch.Box(new Vector3(-0.032f, 0.062f, 0.090f), new Vector3(0.016f, 0.014f, 0.024f));
            g.chargingHandle = ArmoryKit.Mov(root, "ChargingHandle", ch, MatLib.DarkSteel, Vector3.back, 0.070f);
            g.chargeGrab = ArmoryKit.MoveGrab(g, g.chargingHandle, g.chargingHandle.transform, "ChargeGrab", new Vector3(-0.034f, 0.062f, 0.090f), GrabKind.ChargingHandle, 0.075f, 1.6f);

            PartMesh bolt = new PartMesh();
            bolt.Box(new Vector3(0.0250f, 0.050f, 0.085f), new Vector3(0.005f, 0.016f, 0.040f));
            g.slide = ArmoryKit.Mov(root, "Bolt", bolt, MatLib.Chrome, Vector3.back, 0.050f);
            g.slideGrab = ArmoryKit.Grab(root, "BoltGrab", new Vector3(0.034f, 0.050f, 0.085f), GrabKind.Slide, g, 0.050f, 1.0f);
            g.slideGrab.followObject = null;
            g.slideGrab.drivePart = g.slide;

            g.magReleaseBtn = ArmoryKit.Grab(root, "MagRelease", new Vector3(0.024f, -0.006f, 0.062f), GrabKind.ButtonMagRelease, g, 0.040f, 0.8f);
            g.magReleaseBtn.followObject = null;
            g.actionReleaseBtn = ArmoryKit.Grab(root, "BoltCatch", new Vector3(-0.026f, 0.018f, 0.060f), GrabKind.ButtonActionRelease, g, 0.042f, 0.8f);
            g.actionReleaseBtn.followObject = null;

            ArmoryKit.SupportAt(g, new Vector3(0, 0.002f, 0.400f), 0.11f);
            g.muzzle = GunModels.Marker(root, "Muzzle", new Vector3(0, 0.042f, 0.610f));
            g.ejectionPort = GunModels.Marker(root, "EjectionPort", new Vector3(0.030f, 0.050f, 0.085f));
            ArmoryKit.Display(g, -0.065f, 0.092f, -0.048f);
            GunModels.FinishGun(g);
            return g;
        }

        public static GunController BuildAug()
        {
            GunSpec spec = ArmoryKit.Spec(GunKind.Rifle, GunClass.Rifle, "aug", "STEYR AUG", "5.56x45", Sfx.ShotRifle, 30, 680f);
            spec.modes = new[] { FireMode.Semi, FireMode.Auto };
            spec.recoilRot = 4.0f; spec.recoilPos = 0.011f; spec.recoilRoll = 2.3f; spec.haptic = 0.6f; spec.muzzleSize = 1.1f; spec.mass = 3.6f;
            GunController g = GunModels.NewGun("Rifle_AUG", spec);
            Transform root = g.transform;

            PartMesh body = new PartMesh { useCoat = false };
            body.Bar(new Vector3(0, 0.024f, -0.100f), new Vector3(0, 0.024f, 0.240f), 0.056f, 0.090f, 0.020f, Vector3.up);
            body.Bar(new Vector3(0, 0.016f, -0.320f), new Vector3(0, 0.016f, -0.100f), 0.050f, 0.086f, 0.016f, Vector3.up);
            body.Box(new Vector3(0, 0.064f, 0.150f), new Vector3(0.030f, 0.018f, 0.170f));  // top ridge
            ArmoryKit.Solid(root, "Body", body, MatLib.OliveDrab, false);
            PartMesh pad = new PartMesh { useCoat = false };
            pad.Box(new Vector3(0, 0.016f, -0.330f), new Vector3(0.052f, 0.100f, 0.016f));
            ArmoryKit.Solid(root, "ButtPad", pad, MatLib.GripRubber, false);

            // integrated scope
            ArmoryKit.AddScope(root, 0.098f, 0.010f, 0.220f, 0.018f, 0.025f);

            // barrel, flash hider, folding foregrip
            PartMesh barrel = new PartMesh();
            barrel.Cylinder(new Vector3(0, 0.040f, 0.235f), new Vector3(0, 0.040f, 0.472f), 0.0085f, Vector3.up, 16);
            barrel.Cylinder(new Vector3(0, 0.018f, 0.330f), new Vector3(0, -0.020f, 0.322f), 0.011f, Vector3.up, 12);
            ArmoryKit.Solid(root, "Barrel", barrel, MatLib.DarkSteel);
            ArmoryKit.AddBrake(root, 0.040f, 0.468f, 0.512f, 0.011f, MatLib.MuzzleSteel, 2);
            PartMesh bore = new PartMesh { useCoat = false };
            bore.Cylinder(new Vector3(0, 0.040f, 0.510f), new Vector3(0, 0.040f, 0.514f), 0.0048f, Vector3.up, 12);
            ArmoryKit.Solid(root, "Bore", bore, MatLib.BlackMatte, false, false);

            // ejection port and bolt at the rear right (bullpup)
            PartMesh port = new PartMesh { useCoat = false };
            port.Box(new Vector3(0.0284f, 0.036f, -0.020f), new Vector3(0.002f, 0.018f, 0.050f));
            ArmoryKit.Solid(root, "EjectionPortRecess", port, MatLib.BlackMatte, false, false);
            PartMesh bolt = new PartMesh();
            bolt.Box(new Vector3(0.0298f, 0.036f, -0.020f), new Vector3(0.005f, 0.015f, 0.044f));
            g.slide = ArmoryKit.Mov(root, "Bolt", bolt, MatLib.Chrome, Vector3.back, 0.050f);
            g.slideGrab = ArmoryKit.Grab(root, "BoltGrab", new Vector3(0.038f, 0.036f, -0.020f), GrabKind.Slide, g, 0.050f, 1.0f);
            g.slideGrab.followObject = null;
            g.slideGrab.drivePart = g.slide;

            ArmoryKit.TriggerAt(g, root, -0.021f, 0.006f, 0.054f, MatLib.Polymer);
            ArmoryKit.LongGrip(g, new Vector3(0, -0.021f, -0.020f), new Vector3(0, -0.105f, -0.050f), MatLib.Polymer, 0.042f, 0.038f);
            ArmoryKit.Mag(g, 30, new Vector3(0, -0.024f, 0.100f), Quaternion.identity, "aug");
            ArmoryKit.Selector(g, new Vector3(-0.030f, 0.006f, -0.030f), 0.030f);

            // left-side charging handle
            PartMesh ch = new PartMesh();
            ch.Box(new Vector3(-0.032f, 0.046f, 0.200f), new Vector3(0.016f, 0.018f, 0.024f));
            g.chargingHandle = ArmoryKit.Mov(root, "ChargingHandle", ch, MatLib.DarkSteel, Vector3.back, 0.070f);
            g.chargeGrab = ArmoryKit.MoveGrab(g, g.chargingHandle, g.chargingHandle.transform, "ChargeGrab", new Vector3(-0.034f, 0.046f, 0.200f), GrabKind.ChargingHandle, 0.075f, 1.6f);

            g.magReleaseBtn = ArmoryKit.Grab(root, "MagRelease", new Vector3(-0.032f, -0.006f, 0.080f), GrabKind.ButtonMagRelease, g, 0.040f, 0.8f);
            g.magReleaseBtn.followObject = null;
            g.actionReleaseBtn = ArmoryKit.Grab(root, "BoltCatch", new Vector3(-0.032f, 0.012f, 0.060f), GrabKind.ButtonActionRelease, g, 0.042f, 0.8f);
            g.actionReleaseBtn.followObject = null;

            ArmoryKit.SupportAt(g, new Vector3(0, 0.000f, 0.350f), 0.11f);
            g.muzzle = GunModels.Marker(root, "Muzzle", new Vector3(0, 0.040f, 0.518f));
            g.ejectionPort = GunModels.Marker(root, "EjectionPort", new Vector3(0.036f, 0.040f, -0.020f));
            ArmoryKit.Display(g, -0.070f, 0.094f, -0.240f);
            GunModels.FinishGun(g);
            return g;
        }

    }
}
