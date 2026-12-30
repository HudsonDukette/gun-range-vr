using UnityEngine;

namespace GunRange
{
    /// <summary>Submachine guns: MP5, Uzi, KRISS Vector, FN P90, Thompson M1A1.</summary>
    public static partial class ArmorySmg
    {
        public static GunController BuildP90()
        {
            GunSpec spec = ArmoryKit.Spec(GunKind.Rifle, GunClass.Smg, "p90", "FN P90", "5.7x28", Sfx.ShotSmg, 50, 900f);
            spec.modes = new[] { FireMode.Semi, FireMode.Auto };
            spec.recoilRot = 2.8f; spec.recoilPos = 0.007f; spec.recoilRoll = 1.8f; spec.haptic = 0.45f; spec.muzzleSize = 0.85f; spec.mass = 2.6f;
            GunController g = GunModels.NewGun("Smg_P90", spec);
            Transform root = g.transform;

            // polymer shell (bullpup)
            PartMesh body = new PartMesh { useCoat = false };
            body.Bar(new Vector3(0, 0.016f, -0.160f), new Vector3(0, 0.016f, 0.130f), 0.056f, 0.086f, 0.022f, Vector3.up);
            body.Bar(new Vector3(0, -0.012f, -0.300f), new Vector3(0, 0.000f, -0.120f), 0.044f, 0.072f, 0.016f, Vector3.up);   // rear stock
            body.Bar(new Vector3(0, 0.052f, -0.140f), new Vector3(0, 0.010f, -0.150f), 0.046f, 0.030f, 0.010f, Vector3.up);    // thumbhole top
            body.Box(new Vector3(0, 0.022f, -0.292f), new Vector3(0.040f, 0.050f, 0.020f));
            ArmoryKit.Solid(root, "Body", body, MatLib.Polymer, false);
            PartMesh pad = new PartMesh { useCoat = false };
            pad.Box(new Vector3(0, 0.000f, -0.312f), new Vector3(0.046f, 0.096f, 0.014f));
            ArmoryKit.Solid(root, "ButtPad", pad, MatLib.GripRubber, false);

            // top-mounted magazine (runs back over the receiver)
            ArmoryKit.Mag(g, 50, new Vector3(0, 0.066f, 0.120f), Quaternion.Euler(90f, 0f, 0f), "p90", true, new Vector3(1.25f, 0.98f, 1.95f));

            // barrel + slotted flash hider
            PartMesh barrel = new PartMesh();
            barrel.Cylinder(new Vector3(0, 0.022f, 0.120f), new Vector3(0, 0.022f, 0.200f), 0.0085f, Vector3.up, 16);
            barrel.Cylinder(new Vector3(0, 0.022f, 0.196f), new Vector3(0, 0.022f, 0.250f), 0.0115f, Vector3.up, 16);
            for (int i = 0; i < 3; i++) barrel.Box(new Vector3(0.012f, 0.022f, 0.212f + i * 0.012f), new Vector3(0.006f, 0.012f, 0.006f));
            ArmoryKit.Solid(root, "Barrel", barrel, MatLib.DarkSteel);
            PartMesh bore = new PartMesh { useCoat = false };
            bore.Cylinder(new Vector3(0, 0.022f, 0.248f), new Vector3(0, 0.022f, 0.252f), 0.0048f, Vector3.up, 12);
            ArmoryKit.Solid(root, "Bore", bore, MatLib.BlackMatte, false, false);

            // ring sight posts + top rail
            PartMesh rs = new PartMesh();
            rs.Box(new Vector3(0, 0.060f, 0.060f), new Vector3(0.030f, 0.022f, 0.012f));
            rs.Box(new Vector3(0.014f, 0.070f, 0.060f), new Vector3(0.004f, 0.014f, 0.010f));
            rs.Box(new Vector3(-0.014f, 0.070f, 0.060f), new Vector3(0.004f, 0.014f, 0.010f));
            rs.Box(new Vector3(0, 0.070f, 0.060f), new Vector3(0.004f, 0.010f, 0.006f));
            ArmoryKit.Solid(root, "RingSight", rs, MatLib.DarkSteel, true, false);

            // integrated guard loop and trigger
            ArmoryKit.TriggerAt(g, root, -0.027f, 0.004f, 0.036f, MatLib.Polymer);
            ArmoryKit.LongGrip(g, new Vector3(0, -0.012f, -0.030f), new Vector3(0, -0.072f, -0.044f), MatLib.Polymer, 0.036f, 0.034f);

            // dual charging handles at the front sides
            PartMesh ch = new PartMesh();
            ch.Box(new Vector3(0.032f, 0.002f, 0.078f), new Vector3(0.012f, 0.016f, 0.020f));
            ch.Box(new Vector3(-0.032f, 0.002f, 0.078f), new Vector3(0.012f, 0.016f, 0.020f));
            g.chargingHandle = ArmoryKit.Mov(root, "ChargingHandle", ch, MatLib.DarkSteel, Vector3.back, 0.060f);
            g.chargeGrab = ArmoryKit.MoveGrab(g, g.chargingHandle, g.chargingHandle.transform, "ChargeGrab", new Vector3(0.033f, 0.002f, 0.078f), GrabKind.ChargingHandle, 0.070f, 1.6f);

            g.magReleaseBtn = ArmoryKit.Grab(root, "MagRelease", new Vector3(0.026f, 0.030f, 0.100f), GrabKind.ButtonMagRelease, g, 0.040f, 0.8f);
            g.magReleaseBtn.followObject = null;
            g.actionReleaseBtn = ArmoryKit.Grab(root, "BoltCatch", new Vector3(-0.026f, 0.034f, 0.090f), GrabKind.ButtonActionRelease, g, 0.042f, 0.8f);
            g.actionReleaseBtn.followObject = null;

            ArmoryKit.SupportAt(g, new Vector3(0, -0.020f, 0.080f), 0.10f);
            g.muzzle = GunModels.Marker(root, "Muzzle", new Vector3(0, 0.022f, 0.256f));
            g.ejectionPort = GunModels.Marker(root, "EjectionPort", new Vector3(0f, -0.030f, 0.010f));
            ArmoryKit.Display(g, -0.085f, 0.040f, -0.170f);
            GunModels.FinishGun(g);
            return g;
        }

        public static GunController BuildThompson()
        {
            GunSpec spec = ArmoryKit.Spec(GunKind.Rifle, GunClass.Smg, "thompson", "THOMPSON M1A1", ".45 ACP", Sfx.ShotSmg, 30, 700f);
            spec.modes = new[] { FireMode.Semi, FireMode.Auto };
            spec.recoilRot = 4.2f; spec.recoilPos = 0.012f; spec.recoilRoll = 2.4f; spec.haptic = 0.55f; spec.muzzleSize = 1.0f; spec.mass = 4.8f;
            GunController g = GunModels.NewGun("Smg_Thompson", spec);
            Transform root = g.transform;

            PartMesh rec = new PartMesh();
            rec.Bar(new Vector3(0, 0.030f, -0.020f), new Vector3(0, 0.030f, 0.240f), 0.042f, 0.058f, 0.008f, Vector3.up);
            rec.Box(new Vector3(0.0215f, 0.042f, 0.090f), new Vector3(0.004f, 0.014f, 0.040f));
            ArmoryKit.Solid(root, "Receiver", rec, MatLib.BluedSteel);
            PartMesh port = new PartMesh { useCoat = false };
            port.Box(new Vector3(0.0225f, 0.042f, 0.090f), new Vector3(0.004f, 0.012f, 0.036f));
            ArmoryKit.Solid(root, "EjectionPortRecess", port, MatLib.BlackMatte, false, false);

            // finned barrel
            PartMesh barrel = new PartMesh();
            barrel.Cylinder(new Vector3(0, 0.042f, 0.230f), new Vector3(0, 0.042f, 0.450f), 0.010f, Vector3.up, 16);
            for (int i = 0; i < 12; i++)
                barrel.Frustum(new Vector3(0, 0.042f, 0.250f + i * 0.008f), new Vector3(0, 0.042f, 0.254f + i * 0.008f), 0.015f, 0.015f, Vector3.up, 14);
            barrel.Frustum(new Vector3(0, 0.042f, 0.440f), new Vector3(0, 0.042f, 0.458f), 0.012f, 0.013f, Vector3.up, 16);
            ArmoryKit.Solid(root, "Barrel", barrel, MatLib.BluedSteel);
            PartMesh bore = new PartMesh { useCoat = false };
            bore.Cylinder(new Vector3(0, 0.042f, 0.456f), new Vector3(0, 0.042f, 0.460f), 0.0056f, Vector3.up, 12);
            ArmoryKit.Solid(root, "Bore", bore, MatLib.BlackMatte, false, false);

            // rear sight (protected) and front blade
            PartMesh sights = new PartMesh();
            sights.Box(new Vector3(0, 0.070f, -0.012f), new Vector3(0.030f, 0.022f, 0.020f));
            sights.Box(new Vector3(0, 0.082f, -0.012f), new Vector3(0.006f, 0.010f, 0.008f));
            sights.Box(new Vector3(0, 0.070f, 0.434f), new Vector3(0.020f, 0.022f, 0.012f));
            sights.Box(new Vector3(0, 0.082f, 0.434f), new Vector3(0.004f, 0.016f, 0.008f));
            ArmoryKit.Solid(root, "Sights", sights, MatLib.DarkSteel, true, false);

            // vertical wood fore-grip (no grip point of its own: the support hand holds it)
            ArmoryKit.TriggerAt(g, root, -0.002f, 0.000f, 0.050f, MatLib.DarkSteel);
            PartMesh fore = new PartMesh();
            fore.Bar(new Vector3(0, 0.000f, 0.300f), new Vector3(0, -0.080f, 0.290f), 0.038f, 0.042f, 0.012f, Vector3.forward);
            ArmoryKit.Solid(root, "ForeGrip", fore, MatLib.Wood, true);
            g.support = ArmoryKit.Grab(root, "Support", new Vector3(0, -0.040f, 0.296f), GrabKind.SupportGrip, g, 0.10f, 1.5f);
            ArmoryKit.Pose(g.support, new Vector3(0.006f, -0.040f, 0.296f), ArmoryKit.HR(new Vector3(0.55f, -0.83f, 0f), Vector3.forward));

            // wood buttstock
            ArmoryKit.LongGrip(g, new Vector3(0, -0.002f, -0.010f), new Vector3(0, -0.100f, -0.035f), MatLib.Wood, 0.040f, 0.034f, true);
            PartMesh stock = new PartMesh();
            stock.Bar(new Vector3(0, 0.040f, -0.030f), new Vector3(0, 0.030f, -0.330f), 0.044f, 0.082f, 0.016f, Vector3.up);
            stock.Bar(new Vector3(0, 0.014f, -0.050f), new Vector3(0, 0.010f, -0.320f), 0.034f, 0.036f, 0.010f, Vector3.up);
            ArmoryKit.Solid(root, "Stock", stock, MatLib.Wood);
            PartMesh pad = new PartMesh { useCoat = false };
            pad.Box(new Vector3(0, 0.028f, -0.338f), new Vector3(0.046f, 0.108f, 0.016f));
            ArmoryKit.Solid(root, "ButtPad", pad, MatLib.GripRubber, false);

            // straight box magazine
            ArmoryKit.Mag(g, 30, new Vector3(0, -0.002f, 0.105f), Quaternion.identity, "thompson", true);
            ArmoryKit.Selector(g, new Vector3(-0.024f, 0.016f, -0.008f), 0.028f);

            // top charging handle
            PartMesh ch = new PartMesh();
            ch.Cylinder(new Vector3(0.012f, 0.060f, 0.030f), new Vector3(0.012f, 0.076f, 0.030f), 0.006f, Vector3.up, 12);
            ch.Box(new Vector3(0.012f, 0.078f, 0.030f), new Vector3(0.020f, 0.008f, 0.014f));
            g.chargingHandle = ArmoryKit.Mov(root, "ChargingHandle", ch, MatLib.DarkSteel, Vector3.back, 0.070f);
            g.chargeGrab = ArmoryKit.MoveGrab(g, g.chargingHandle, g.chargingHandle.transform, "ChargeGrab", new Vector3(0.012f, 0.078f, 0.030f), GrabKind.ChargingHandle, 0.075f, 1.6f);

            g.magReleaseBtn = ArmoryKit.Grab(root, "MagRelease", new Vector3(-0.024f, 0.004f, 0.105f), GrabKind.ButtonMagRelease, g, 0.040f, 0.8f);
            g.magReleaseBtn.followObject = null;
            g.actionReleaseBtn = ArmoryKit.Grab(root, "BoltCatch", new Vector3(-0.026f, 0.016f, 0.050f), GrabKind.ButtonActionRelease, g, 0.042f, 0.8f);
            g.actionReleaseBtn.followObject = null;

            g.muzzle = GunModels.Marker(root, "Muzzle", new Vector3(0, 0.042f, 0.462f));
            g.ejectionPort = GunModels.Marker(root, "EjectionPort", new Vector3(0.030f, 0.046f, 0.090f));
            ArmoryKit.Display(g, -0.070f, 0.078f, -0.012f);
            GunModels.FinishGun(g);
            return g;
        }
    }
}
