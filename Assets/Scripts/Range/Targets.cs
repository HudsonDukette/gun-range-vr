using System.Collections.Generic;
using UnityEngine;

namespace GunRange
{
    /// <summary>Score keeping shared by the HUD and all targets.</summary>
    public static class RangeState
    {
        public static int Score, Shots, Hits, Best;
        public static int Version;

        public static float Accuracy { get { return Shots > 0 ? 100f * Hits / Shots : 0f; } }

        public static void RegisterShot(bool hitAnyTarget, bool multiPellet = false)
        {
            Shots++;
            if (hitAnyTarget) Hits++;
            Version++;
        }

        public static void AddScore(int pts)
        {
            Score += pts;
            if (Score > Best) Best = Score;
            Version++;
        }

        public static void ResetScore()
        {
            Score = 0; Shots = 0; Hits = 0;
            Version++;
        }
    }

    /// <summary>Base class for everything a bullet can score on.</summary>
    public abstract class Target : MonoBehaviour
    {
        public static readonly List<Target> All = new List<Target>();
        public int points = 100;

        void OnEnable() { if (!All.Contains(this)) All.Add(this); }
        void OnDisable() { All.Remove(this); }

        public abstract void OnShot(RaycastHit hit, Vector3 dir, GunSpec spec);
        public virtual void ResetTarget() { }
    }

    /// <summary>Hinged steel plate on a stand. A hit knocks it flat backwards; it stands up again after a few seconds.</summary>
    public class SteelPopper : Target
    {
        public Rigidbody plate;
        bool down;
        float downTime;
        float resetT = -1f;
        Vector3 restPos;
        Quaternion restRot;

        void Awake()
        {
            restPos = transform.localPosition;
            restRot = transform.localRotation;
        }

        public override void OnShot(RaycastHit hit, Vector3 dir, GunSpec spec)
        {
            if (plate == null) return;
            if (resetT >= 0f) return;
            float impulse = spec.kind == GunKind.Shotgun ? 26f : (spec.kind == GunKind.Rifle ? 19f : 17f);
            if (!down)
            {
                down = true;
                downTime = Time.time;
                plate.AddForceAtPosition(dir.normalized * impulse + Vector3.up * 1.5f, hit.point, ForceMode.Impulse);
                RangeState.AddScore(points);
                Sfx.PlayVar(Sfx.Ding, hit.point, 0.95f, 0.86f, 0.06f);
                Sfx.PlayVar(Sfx.PopperFall, transform.position, 0.8f, 1f, 0.05f);
            }
            else
            {
                plate.AddForceAtPosition(dir.normalized * impulse * 0.25f, hit.point, ForceMode.Impulse);
                Sfx.PlayVar(Sfx.Ding, hit.point, 0.5f, 1.05f, 0.06f);
            }
        }

        void FixedUpdate()
        {
            if (plate == null || plate.isKinematic) return;
            // Hinge limits: 0 (standing) .. 86 degrees (flat backwards).
            Vector3 e = plate.transform.localEulerAngles;
            float x = e.x > 180f ? e.x - 360f : e.x;
            if (x > 86f || x < -1f)
            {
                x = Mathf.Clamp(x, 0f, 86f);
                plate.transform.localEulerAngles = new Vector3(x, 0f, 0f);
                Vector3 av = plate.angularVelocity;
                av.x = 0f;
                plate.angularVelocity = av;
                if (x >= 86f) { Vector3 v = plate.velocity; v = Vector3.zero; plate.velocity = v; }
            }
        }

        void Update()
        {
            if (plate == null) return;
            if (down && resetT < 0f && Time.time - downTime > 4.0f) resetT = 0f;
            if (resetT >= 0f)
            {
                resetT += Time.deltaTime;
                plate.isKinematic = true;
                Vector3 v = Vector3.zero; plate.velocity = v; plate.angularVelocity = v;
                plate.transform.localPosition = restPos;
                plate.transform.localRotation = Quaternion.RotateTowards(plate.transform.localRotation, restRot, Time.deltaTime * 420f);
                if (resetT > 0.6f || Quaternion.Angle(plate.transform.localRotation, restRot) < 0.5f)
                {
                    plate.transform.localRotation = restRot;
                    plate.isKinematic = false;
                    down = false;
                    resetT = -1f;
                }
            }
        }

        public override void ResetTarget()
        {
            if (plate == null) return;
            down = false;
            resetT = -1f;
            plate.isKinematic = true;
            plate.transform.localPosition = restPos;
            plate.transform.localRotation = restRot;
            plate.velocity = Vector3.zero;
            plate.angularVelocity = Vector3.zero;
            plate.isKinematic = false;
        }

        public static SteelPopper Create(Transform parent, Vector3 floorPos, int points, float hingeHeight = 1.24f)
        {
            GameObject root = new GameObject("SteelPopper");
            root.transform.SetParent(parent, false);
            root.transform.position = floorPos;

            // stand (static)
            PartMesh stand = new PartMesh { useCoat = false };
            stand.Box(new Vector3(0f, 0.03f, 0f), new Vector3(0.44f, 0.06f, 0.44f));
            stand.Box(new Vector3(0f, hingeHeight * 0.5f, 0f), new Vector3(0.08f, hingeHeight, 0.08f));
            stand.Box(new Vector3(0f, hingeHeight - 0.035f, -0.05f), new Vector3(0.26f, 0.07f, 0.04f)); // bracket in front
            PartFactory.Create("Stand", root.transform, stand, MatLib.DarkSteel, null, true);

            // hinged plate
            GameObject plateGo = new GameObject("Plate");
            plateGo.transform.SetParent(root.transform, false);
            plateGo.transform.localPosition = new Vector3(0f, hingeHeight, 0f);

            Rigidbody rb = plateGo.AddComponent<Rigidbody>();
            rb.mass = 5f;
            rb.drag = 0.02f;
            rb.angularDrag = 0.55f;
            rb.centerOfMass = Vector3.zero;   // pivot = hinge at the bottom of the plate
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.constraints = RigidbodyConstraints.FreezePositionX | RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezePositionZ
                             | RigidbodyConstraints.FreezeRotationY | RigidbodyConstraints.FreezeRotationZ;

            PartMesh pm = new PartMesh();
            pm.Box(new Vector3(0f, 0.19f, 0f), new Vector3(0.11f, 0.38f, 0.014f));                                  // torso
            pm.Box(new Vector3(0f, 0.40f, 0f), new Vector3(0.22f, 0.06f, 0.014f));                                  // shoulders
            pm.Cylinder(new Vector3(0f, 0.50f, -0.007f), new Vector3(0f, 0.50f, 0.007f), 0.095f, Vector3.up, 24);   // head
            PartFactory.Create("PlateMesh", plateGo.transform, pm, MatLib.TargetSteel, MatLib.Coat, true);

            PartMesh bull = new PartMesh { useCoat = false };
            bull.Cylinder(new Vector3(0f, 0.50f, -0.0105f), new Vector3(0f, 0.50f, -0.0070f), 0.042f, Vector3.up, 20);
            PartFactory.Create("Bullseye", plateGo.transform, bull, MatLib.TargetOrange, null, false);

            SteelPopper sp = plateGo.AddComponent<SteelPopper>();
            sp.plate = rb;
            sp.points = points;

            PartFactory.SetLayer(root, Layers.Target);
            return sp;
        }
    }

    /// <summary>Steel gong hanging from a pivot. Swings with real physics when hit and rings.</summary>
    public class SwingingGong : Target
    {
        public Rigidbody gong;
        Vector3 restPos;
        Quaternion restRot;
        float lastHit = -10f;

        void Awake()
        {
            restPos = transform.localPosition;
            restRot = transform.localRotation;
        }

        public override void OnShot(RaycastHit hit, Vector3 dir, GunSpec spec)
        {
            if (gong == null) return;
            if (Time.time - lastHit < 0.10f) return;
            lastHit = Time.time;
            float impulse = spec.kind == GunKind.Shotgun ? 46f : (spec.kind == GunKind.Rifle ? 30f : 24f);
            Vector3 force = dir.normalized * impulse;
            // The disc hangs below the pivot, so a push in +Z at the disc swings it back.
            gong.AddForceAtPosition(force, hit.point, ForceMode.Impulse);
            RangeState.AddScore(points);
            Sfx.PlayVar(Sfx.Ding, hit.point, 1.0f, 0.62f, 0.04f);
        }

        public override void ResetTarget()
        {
            if (gong == null) return;
            gong.isKinematic = true;
            gong.transform.localPosition = restPos;
            gong.transform.localRotation = restRot;
            gong.velocity = Vector3.zero;
            gong.angularVelocity = Vector3.zero;
            gong.isKinematic = false;
        }

        void FixedUpdate()
        {
            if (gong == null || gong.isKinematic) return;
            // The Rigidbody pivots around its origin (the hanger), so gravity alone cannot pull the disc down.
            // This angular spring stands in for gravity and makes the gong swing back and settle.
            float angle = transform.localEulerAngles.x;
            if (angle > 180f) angle -= 360f;
            Vector3 av = gong.angularVelocity;
            float accel = -95f * angle * Mathf.Deg2Rad - 2.2f * av.x;
            gong.AddTorque(transform.right * accel, ForceMode.Acceleration);
            if (Mathf.Abs(angle) > 78f)
            {
                transform.localEulerAngles = new Vector3(Mathf.Clamp(angle, -78f, 78f), 0f, 0f);
                av.x *= 0.3f;
                gong.angularVelocity = av;
            }
        }

        public static SwingingGong Create(Transform parent, Vector3 pivotPos, float radius, int points, float rodLength = 0.55f)
        {
            GameObject root = new GameObject("SwingingGong");
            root.transform.SetParent(parent, false);
            root.transform.position = pivotPos;

            // hanger + small cross bar so the pivot looks physical
            PartMesh hanger = new PartMesh { useCoat = false };
            hanger.Box(new Vector3(0f, 0.02f, 0f), new Vector3(0.12f, 0.05f, 0.08f));
            hanger.Cylinder(new Vector3(-0.07f, 0f, 0f), new Vector3(0.07f, 0f, 0f), 0.012f, Vector3.up, 10);
            PartFactory.Create("Hanger", root.transform, hanger, MatLib.DarkSteel, null, false);

            GameObject gongGo = new GameObject("Gong");
            gongGo.transform.SetParent(root.transform, false);
            gongGo.transform.localPosition = Vector3.zero;

            Rigidbody rb = gongGo.AddComponent<Rigidbody>();
            rb.mass = 9f;
            rb.drag = 0.02f;
            rb.angularDrag = 0.05f;
            rb.centerOfMass = Vector3.zero;   // pivot = hanger rod at the top
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.constraints = RigidbodyConstraints.FreezePositionX | RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezePositionZ
                             | RigidbodyConstraints.FreezeRotationY | RigidbodyConstraints.FreezeRotationZ;

            float cy = -rodLength - radius;
            PartMesh pm = new PartMesh();
            pm.Cylinder(new Vector3(0f, -0.02f, 0f), new Vector3(0f, cy + radius, 0f), 0.009f, Vector3.up, 10);
            pm.Cylinder(new Vector3(0f, cy, -0.012f), new Vector3(0f, cy, 0.012f), radius, Vector3.up, 28);
            PartFactory.Create("GongMesh", gongGo.transform, pm, MatLib.TargetSteel, MatLib.Coat, true);

            PartMesh bull = new PartMesh { useCoat = false };
            bull.Cylinder(new Vector3(0f, cy, -0.016f), new Vector3(0f, cy, -0.012f), radius * 0.33f, Vector3.up, 22);
            PartFactory.Create("GongBull", gongGo.transform, bull, MatLib.TargetOrange, null, false);

            SwingingGong sg = gongGo.AddComponent<SwingingGong>();
            sg.gong = rb;
            sg.points = points;

            PartFactory.SetLayer(root, Layers.Target);
            return sg;
        }
    }

    /// <summary>Paper bullseye. Scores by ring (distance from the face centre) and keeps bullet holes.</summary>
    public class PaperTarget : Target
    {
        public float radius = 0.30f;

        public override void OnShot(RaycastHit hit, Vector3 dir, GunSpec spec)
        {
            Fx.BulletHole(hit);
            Vector3 local = transform.InverseTransformPoint(hit.point);
            float r = new Vector2(local.x, local.y).magnitude / Mathf.Max(0.01f, radius);
            int pts;
            if (r < 0.13f) pts = 100;
            else if (r < 0.30f) pts = 80;
            else if (r < 0.47f) pts = 60;
            else if (r < 0.64f) pts = 40;
            else if (r < 0.82f) pts = 25;
            else if (r <= 1.0f) pts = 10;
            else pts = 5;
            if (spec.pellets > 1) pts = Mathf.Max(5, pts / 2);
            RangeState.AddScore(pts);
            Sfx.PlayVar(Sfx.HitScore, hit.point, 0.85f, 1f, 0.05f);
        }

        public static PaperTarget Create(Transform parent, Vector3 centerPos, float size, int points)
        {
            GameObject root = new GameObject("PaperTarget");
            root.transform.SetParent(parent, false);
            root.transform.position = centerPos;

            // cardboard backer doubles as the hit box
            PartMesh backer = new PartMesh { useCoat = false };
            backer.Box(new Vector3(0f, 0f, 0.014f), new Vector3(size + 0.05f, size + 0.05f, 0.024f));
            GameObject backerGo = PartFactory.Create("Backer", root.transform, backer, MatLib.Cardboard, null, true);
            backerGo.layer = Layers.Target;

            // printed face (unlit decal material, no collider)
            PartMesh face = new PartMesh { useCoat = false };
            face.QuadXY(new Vector3(0f, 0f, -0.0005f), size, size);
            GameObject faceGo = PartFactory.Create("Face", root.transform, face, MatLib.TargetFace, null, false);
            faceGo.layer = Layers.Target;

            PaperTarget pt = root.AddComponent<PaperTarget>();
            pt.radius = size * 0.5f;
            pt.points = points;
            root.layer = Layers.Target;
            return pt;
        }
    }

    /// <summary>Big blue pad on the bench: resets targets, score, casings, bullet holes and the car.</summary>
    public class RangeButton : MonoBehaviour
    {
        float flashT = -1f;
        Material mat;

        public void SetMaterial(Material m) { mat = m; }

        public void Press(VRHand hand)
        {
            ResetAll();
            if (hand != null) hand.Haptic(0.35f, 0.06f);
        }

        public static void ResetAll()
        {
            for (int i = 0; i < Target.All.Count; i++) Target.All[i].ResetTarget();
            RangeState.ResetScore();
            CarController.ResetAllCars();
            Fx.ClearHoles();
            Casings.ClearAll();
            Sfx.Play(Sfx.Beep, new Vector3(0f, 1.0f, 0.6f), 0.8f, 1f);
        }

        void Update()
        {
            if (flashT >= 0f)
            {
                flashT += Time.deltaTime;
                if (flashT > 0.25f) flashT = -1f;
            }
        }
    }

    /// <summary>World-space score board above the shooting line.</summary>
    public class RangeHud : MonoBehaviour
    {
        public TextMesh stats;
        public TextMesh info;
        int lastVersion = -1;

        void Start() { Refresh(); }

        void Update()
        {
            if (lastVersion != RangeState.Version) Refresh();
        }

        public void Refresh()
        {
            lastVersion = RangeState.Version;
            if (stats != null)
                stats.text = string.Format("SCORE {0}     BEST {1}\nHITS {2} / {3}     ACCURACY {4}%", RangeState.Score, RangeState.Best, RangeState.Hits, RangeState.Shots, Mathf.RoundToInt(RangeState.Accuracy));
        }
    }
}
