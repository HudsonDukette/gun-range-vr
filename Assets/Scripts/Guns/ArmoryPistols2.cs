using System.Collections.Generic;
using UnityEngine;
using static GunRange.ArmoryKit;

namespace GunRange
{
    public static partial class ArmoryPistols
{
        public static GunController BuildGlock17()
        {
            return BuildPistol(new PistolCfg
            {
                id = "glock17", display = "GLOCK 17", caliber = "9x19", capacity = 17, clip = Sfx.ShotPistol, rpm = 400f,
                length = 0.245f, gripLen = 0.092f, width = 0.030f, boxy = true, rail = true, hasHammer = false,
                frameMat = MatLib.Polymer, slideMat = MatLib.DarkSteel, gripMat = MatLib.Polymer,
                recoilRot = 6.0f, recoilPos = 0.014f, slideH = 0.017f
            });
        }

        public static GunController BuildM1911()
        {
            return BuildPistol(new PistolCfg
            {
                id = "m1911", display = "M1911 .45", caliber = ".45 ACP", capacity = 7, clip = Sfx.ShotHeavyPistol, rpm = 400f,
                length = 0.255f, gripLen = 0.088f, width = 0.028f, woodGrip = true, hasHammer = true, spurHammer = true,
                frameMat = MatLib.BluedSteel, slideMat = MatLib.BluedSteel, gripMat = MatLib.Wood,
                recoilRot = 9.0f, recoilPos = 0.022f, haptic = 0.8f, muzzleSize = 1.15f, barrelR = 0.0088f, slideH = 0.015f
            });
        }

        public static GunController BuildP226()
        {
            return BuildPistol(new PistolCfg
            {
                id = "p226", display = "SIG P226", caliber = "9x19", capacity = 15, clip = Sfx.ShotPistol, rpm = 420f,
                length = 0.235f, gripLen = 0.090f, width = 0.032f, rail = true, hasHammer = true,
                frameMat = MatLib.DarkSteel, slideMat = MatLib.BluedSteel, gripMat = MatLib.GripRubber,
                recoilRot = 6.2f, recoilPos = 0.015f, slideH = 0.017f
            });
        }

        public static GunController BuildDesertEagle()
        {
            return BuildPistol(new PistolCfg
            {
                id = "deagle", display = "DESERT EAGLE", caliber = ".50 AE", capacity = 9, clip = Sfx.ShotHeavyPistol, rpm = 300f,
                length = 0.310f, gripLen = 0.102f, width = 0.036f, rail = true, hasHammer = true, spurHammer = true, bigFlash = true,
                frameMat = MatLib.DarkSteel, slideMat = MatLib.Chrome, gripMat = MatLib.GripRubber,
                recoilRot = 13f, recoilPos = 0.030f, haptic = 1.0f, muzzleSize = 1.5f, barrelR = 0.0135f, barrelY = 0.019f, slideH = 0.026f
            });
        }

        public static GunController BuildPpk()
        {
            return BuildPistol(new PistolCfg
            {
                id = "ppk", display = "WALTHER PPK", caliber = "7.65mm", capacity = 7, clip = Sfx.ShotPistol, rpm = 380f,
                length = 0.190f, gripLen = 0.074f, width = 0.025f, hasHammer = true,
                frameMat = MatLib.BluedSteel, slideMat = MatLib.BluedSteel, gripMat = MatLib.Polymer,
                recoilRot = 5.0f, recoilPos = 0.010f, haptic = 0.5f, muzzleSize = 0.85f, barrelR = 0.0068f, slideH = 0.014f
            });
        }

        public static GunController BuildPython()
        {
            return BuildRevolver(new RevolverCfg
            {
                id = "python", display = "COLT PYTHON .357", caliber = ".357 Magnum", capacity = 6, clip = Sfx.ShotRevolver, rpm = 260f,
                barrelLen = 0.175f, barrelR = 0.0105f, rib = true, fullLug = true,
                frameMat = MatLib.BluedSteel, gripMat = MatLib.Wood, cylinderMat = MatLib.BluedSteel,
                recoilRot = 9f, recoilPos = 0.022f
            });
        }

        public static GunController BuildModel29()
        {
            return BuildRevolver(new RevolverCfg
            {
                id = "sw29", display = "S&W MODEL 29 .44", caliber = ".44 Magnum", capacity = 6, clip = Sfx.ShotRevolver, rpm = 240f,
                barrelLen = 0.185f, barrelR = 0.0115f, rib = false, fullLug = false,
                frameMat = MatLib.BluedSteel, gripMat = MatLib.Wood, cylinderMat = MatLib.BluedSteel,
                recoilRot = 11.5f, recoilPos = 0.028f, haptic = 0.95f, muzzleSize = 1.35f
            });
        }

        public static GunController BuildRedhawk()
        {
            return BuildRevolver(new RevolverCfg
            {
                id = "redhawk", display = "RUGER SUPER REDHAWK", caliber = ".454 Casull", capacity = 6, clip = Sfx.ShotRevolver, rpm = 230f,
                barrelLen = 0.200f, barrelR = 0.0125f, rib = false, fullLug = true,
                frameMat = MatLib.StainlessSteel, gripMat = MatLib.GripRubber, cylinderMat = MatLib.StainlessSteel,
                recoilRot = 13f, recoilPos = 0.032f, haptic = 1.0f, muzzleSize = 1.45f
            });
        }
    }
}
