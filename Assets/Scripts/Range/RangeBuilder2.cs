using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace GunRange
{
    /// <summary>Builds the indoor shooting range: room, bench, guns, ammo, targets, lights, probe, HUD.</summary>
    public static partial class RangeBuilder
    {
        static List<GunController>[] BuildAllGuns()
        {
            List<GunController>[] s = new List<GunController>[7];
            for (int i = 0; i < 7; i++) s[i] = new List<GunController>();
            var pistols = s[(int)GunClass.Pistol];
            pistols.Add(GunModels.BuildPistol());
            pistols.Add(ArmoryPistols.BuildGlock17());
            pistols.Add(ArmoryPistols.BuildM1911());
            pistols.Add(ArmoryPistols.BuildP226());
            pistols.Add(ArmoryPistols.BuildDesertEagle());
            pistols.Add(ArmoryPistols.BuildPpk());

            var revolvers = s[(int)GunClass.Revolver];
            revolvers.Add(ArmoryPistols.BuildPython());
            revolvers.Add(ArmoryPistols.BuildModel29());
            revolvers.Add(ArmoryPistols.BuildRedhawk());

            var smg = s[(int)GunClass.Smg];
            smg.Add(ArmorySmg.BuildMp5());
            smg.Add(ArmorySmg.BuildUzi());
            smg.Add(ArmorySmg.BuildVector());
            smg.Add(ArmorySmg.BuildP90());
            smg.Add(ArmorySmg.BuildThompson());

            var rifles = s[(int)GunClass.Rifle];
            rifles.Add(GunModels.BuildRifle());
            rifles.Add(ArmoryRifles.BuildAk47());
            rifles.Add(ArmoryRifles.BuildScarL());
            rifles.Add(ArmoryRifles.BuildAug());
            rifles.Add(ArmoryRifles.BuildG36C());
            rifles.Add(ArmoryRifles.BuildM16A4());
            rifles.Add(ArmoryRifles.BuildFamas());

            var shotguns = s[(int)GunClass.Shotgun];
            shotguns.Add(GunModels.BuildShotgun());
            shotguns.Add(ArmoryHeavy.BuildMossberg500());
            shotguns.Add(ArmoryHeavy.BuildBenelliM4());
            shotguns.Add(ArmoryHeavy.BuildSpas12());

            var snipers = s[(int)GunClass.Sniper];
            snipers.Add(ArmoryHeavy.BuildBarrettM82());
            snipers.Add(ArmoryHeavy.BuildAwm());
            snipers.Add(ArmoryHeavy.BuildM24());
            snipers.Add(ArmoryHeavy.BuildSvd());

            var mg = s[(int)GunClass.MachineGun];
            mg.Add(ArmoryHeavy.BuildM249());
            mg.Add(ArmoryHeavy.BuildPkm());
            mg.Add(ArmoryHeavy.BuildM60());
            return s;
        }

        /// <summary>Bounds of the gun meshes in the gun root's local space (text labels are ignored).</summary>
        static Bounds LocalBounds(GunController g)
        {
            Transform root = g.transform;
            Bounds total = new Bounds();
            bool has = false;
            MeshFilter[] mfs = g.GetComponentsInChildren<MeshFilter>(true);
            for (int i = 0; i < mfs.Length; i++)
            {
                MeshFilter mf = mfs[i];
                if (mf.sharedMesh == null || mf.GetComponent<TextMesh>() != null) continue;
                Bounds b = mf.sharedMesh.bounds;
                Vector3 mn = b.min, mx = b.max;
                for (int k = 0; k < 8; k++)
                {
                    Vector3 corner = new Vector3((k & 1) == 0 ? mn.x : mx.x, (k & 2) == 0 ? mn.y : mx.y, (k & 4) == 0 ? mn.z : mx.z);
                    Vector3 lp = root.InverseTransformPoint(mf.transform.TransformPoint(corner));
                    if (!has) { total = new Bounds(lp, Vector3.zero); has = true; }
                    else total.Encapsulate(lp);
                }
            }
            return total;
        }

        /// <summary>One board per class along the back wall (z = -3.44), each slot holding one upright gun.</summary>
        static void BuildArmory(Transform t)
        {
            List<GunController>[] sections = BuildAllGuns();
            string[] titles = { "PISTOLS", "REVOLVERS", "SMG", "RIFLES", "SHOTGUNS", "SNIPERS", "MACHINE GUNS" };
            float[] slotGap = { 0.04f, 0.04f, 0.05f, 0.06f, 0.05f, 0.06f, 0.07f };
            float[] shelfY = { 1.04f, 1.04f, 0.72f, 0.60f, 0.58f, 0.60f, 0.58f };
            const float margin = 0.10f, sectionGap = 0.10f;

            // Upright pose: gun +Z (muzzle) -> world +Y, gun +X (right side) -> world +Z (the room), gun +Y (top) -> world +X.
            Quaternion rackRot = Quaternion.LookRotation(Vector3.up, Vector3.right);

            float[][] halfW = new float[7][];
            Vector3[][] wc = new Vector3[7][];
            Vector3[][] we = new Vector3[7][];
            for (int s = 0; s < 7; s++)
            {
                halfW[s] = new float[sections[s].Count];
                wc[s] = new Vector3[sections[s].Count];
                we[s] = new Vector3[sections[s].Count];
                for (int i = 0; i < sections[s].Count; i++)
                {
                    GunController g = sections[s][i];
                    g.transform.SetParent(t, true);
                    Bounds lb = LocalBounds(g);
                    Vector3 worldCenter = rackRot * lb.center;
                    Vector3 worldExt = new Vector3(Mathf.Abs(lb.extents.y), Mathf.Abs(lb.extents.z), Mathf.Abs(lb.extents.x));
                    float w = worldExt.x * 2f;
                    halfW[s][i] = w;
                    wc[s][i] = worldCenter;
                    we[s][i] = worldExt;
                }
            }

            float[] secW = new float[7];
            float total = 0f;
            for (int s = 0; s < 7; s++)
            {
                float w = margin * 2f;
                for (int i = 0; i < sections[s].Count; i++) w += halfW[s][i] + (i > 0 ? slotGap[s] : 0f);
                secW[s] = w;
                total += w + (s > 0 ? sectionGap : 0f);
            }
            float x = 4.95f - total;
            if (x < -10.3f) x = -10.3f;
            float boardZ = -3.44f;
            float boardFront = boardZ + 0.03f;
            float boardBottom = 0.10f, boardH = 2.35f;

            for (int s = 0; s < 7; s++)
            {
                float x0 = x;
                float w = secW[s];
                float yMid = boardBottom + boardH * 0.5f;
                BoxPrim(t, "RackBoard", new Vector3(x0 + w * 0.5f, yMid, boardZ), new Vector3(w, boardH, 0.06f), MatLib.GunRackSteel, Layers.Prop);
                BoxPrim(t, "RackShelf", new Vector3(x0 + w * 0.5f, shelfY[s] - 0.035f, boardFront + 0.09f), new Vector3(w - 0.06f, 0.05f, 0.22f), MatLib.BenchFrame, Layers.Prop);
                BoxPrim(t, "RackPostL", new Vector3(x0 + 0.03f, yMid, boardFront + 0.05f), new Vector3(0.06f, boardH, 0.10f), MatLib.BenchFrame, Layers.Prop);
                BoxPrim(t, "RackPostR", new Vector3(x0 + w - 0.03f, yMid, boardFront + 0.05f), new Vector3(0.06f, boardH, 0.10f), MatLib.BenchFrame, Layers.Prop);
                // section sign: class name and gun count
                BoxPrim(t, "RackSign", new Vector3(x0 + w * 0.5f, 2.78f, boardFront + 0.035f), new Vector3(w - 0.08f, 0.46f, 0.03f), MatLib.BlackMatte, Layers.Prop);
                float cs = Mathf.Min(0.011f, (w - 0.20f) / (titles[s].Length * 0.074f));
                GunModels.MakeText(t, "RackSignText", new Vector3(x0 + w * 0.5f, 2.78f, boardFront + 0.055f), new Vector3(0f, 180f, 0f), 64, cs, new Color(1f, 0.80f, 0.25f)).text = titles[s] + "\n" + sections[s].Count + (sections[s].Count == 1 ? " GUN" : " GUNS");

                float gx = x0 + margin;
                for (int i = 0; i < sections[s].Count; i++)
                {
                    GunController g = sections[s][i];
                    float wg = halfW[s][i];
                    Vector3 centerW = wc[s][i];
                    Vector3 extW = we[s][i];
                    float px = gx + wg * 0.5f - centerW.x;
                    float py = shelfY[s] + 0.01f - centerW.y + extW.y;
                    float pz = boardFront + 0.02f - centerW.z + extW.z;
                    g.transform.rotation = rackRot;
                    g.transform.position = new Vector3(px, py, pz);
                    g.homePos = g.transform.position;
                    g.homeRot = rackRot;
                    g.hasHome = true;

                    // name plate under the slot
                    string nm = g.spec.displayName;
                    float lcs = Mathf.Min(0.0024f, (wg - 0.01f) / (nm.Length * 0.0058f));
                    GunModels.MakeText(t, "GunLabel", new Vector3(gx + wg * 0.5f, shelfY[s] - 0.035f, boardFront + 0.205f), new Vector3(0f, 180f, 0f), 60, lcs, new Color(0.86f, 0.90f, 0.96f)).text = nm;

                    gx += wg;
                    if (i < sections[s].Count - 1)
                    {
                        BoxPrim(t, "RackPeg", new Vector3(gx + slotGap[s] * 0.5f, shelfY[s] + 0.45f, boardFront + 0.06f), new Vector3(0.024f, 0.90f, 0.10f), MatLib.BenchFrame, Layers.Prop);
                        gx += slotGap[s];
                    }
                }
                x += w + sectionGap;
            }
        }

        static void SpareMag(GunKind kind, int capacity, Transform parent, Vector3 pos, Quaternion rot)
        {
            GunMagazine mag = GunModels.MakeMagazine(kind, capacity, parent, pos, rot, kind == GunKind.Pistol ? "SpareMag_Pistol" : "SpareMag_Rifle");
            mag.SetPhysics(true);
            PartFactory.SetLayer(mag.gameObject, Layers.Item);
        }

        /// <summary>Renders the reflection probe again (used after the first frames once everything has settled).</summary>
        public static void ReRenderProbe()
        {
            if (Probe != null) Probe.RenderProbe();
        }
    }
}
