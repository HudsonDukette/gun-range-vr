using System.Collections.Generic;
using UnityEngine;

namespace GunRange
{
    public enum GunKind { Pistol = 0, Shotgun = 1, Rifle = 2 }
    public enum FireMode { Semi = 0, Auto = 1, Burst = 2 }
    public enum GunClass { Pistol = 0, Revolver = 1, Smg = 2, Rifle = 3, Shotgun = 4, Sniper = 5, MachineGun = 6 }

    public enum GrabKind
    {
        Grip,               // firing hand on the grip (snaps to the designed hold)
        SupportGrip,        // second hand wrapping the firing hand
        Pump,               // shotgun fore-end (slides on its axis)
        ChargingHandle,     // rifle charging handle (slides on its axis)
        Slide,              // pistol slide / rifle bolt (slides on its axis)
        Magazine,           // pistol / rifle magazine
        Shell,              // loose 12 gauge shell
        ButtonMagRelease,   // push button
        ButtonActionRelease,// slide stop / bolt catch
        ButtonSelector,     // fire selector
        ButtonRangeReset,   // range reset button on the bench
        CarKey              // car key fob (remote-drives the sports car)
    }

    /// <summary>Physics layer indices. Names are not required; masks use the indices directly.</summary>
    public static class Layers
    {
        public const int Hand = 8;
        public const int Gun = 9;
        public const int Target = 10;
        public const int Env = 11;
        public const int Prop = 12;
        public const int Shell = 13;
        public const int Item = 14;
        public const int CarProbe = 15;      // bullet-only wheel probes (all physics contacts disabled)

        /// <summary>Everything a bullet ray can hit (hands are excluded).</summary>
        public const int RayMask = ~(1 << Hand);
        public const int HandMask = 1 << Hand;
    }

    /// <summary>A rigid gun part that slides along a fixed local axis (slide, bolt, pump, trigger, hammer, selector).</summary>
    public class MovingPart : MonoBehaviour
    {
        public Vector3 axis = Vector3.back;
        public float travel = 0.04f;
        public float speed = 1f;                 // max speed in t per second for scripted motion
        [HideInInspector] public float t;
        [HideInInspector] public Vector3 restLocal;
        [HideInInspector] public bool inited;

        public void Init()
        {
            if (inited) return;
            inited = true;
            axis = axis.sqrMagnitude > 1e-8f ? axis.normalized : Vector3.back;
            restLocal = transform.localPosition;
            t = 0f;
            Apply();
        }

        public void SetT(float value)
        {
            t = Mathf.Clamp01(value);
            Apply();
        }

        public void Apply()
        {
            transform.localPosition = restLocal + axis * (t * travel);
        }
    }

    /// <summary>
    /// A place a hand can grab. Lives on the gun root, on moving parts, on magazines and on shells.
    /// For snap grabs (grip / support grip) the designed hand pose relative to 'space' is used;
    /// for other grabs the offset between hand and object is recorded at grab time.
    /// </summary>
    public class GrabPoint : MonoBehaviour
    {
        public static readonly List<GrabPoint> All = new List<GrabPoint>();

        public GrabKind kind;
        public GunController gun;          // owning gun (null for loose items)
        public float radius = 0.075f;
        public float priority = 0f;
        public int handMask = 3;           // bit 0 = left hand, bit 1 = right hand

        // Designed hand pose for Grip / SupportGrip (relative to the gun root).
        public Vector3 handPosLeft;
        public Quaternion handRotLeft = Quaternion.identity;
        public Vector3 handPosRight;
        public Quaternion handRotRight = Quaternion.identity;
        public bool hasDesignedPose;

        // What follows the hand for Grip / SupportGrip / Magazine / Shell grabs.
        public GameObject followObject;
        // What the hand pose offset is expressed relative to (null -> transform itself for items, gun root for grips).
        public Transform spaceOverride;
        // Moving part driven by the hand (Pump / ChargingHandle / Slide).
        public MovingPart drivePart;
        // Item payloads.
        public GunMagazine magItem;
        public ShellItem shellItem;
        public RangeButton rangeButton;
        public CarKeyItem carKey;

        // Runtime per-hand grab data.
        readonly Vector3[] rtPos = new Vector3[2];
        readonly Quaternion[] rtRot = new Quaternion[2] { Quaternion.identity, Quaternion.identity };
        readonly Transform[] rtSpace = new Transform[2];
        readonly bool[] rtValid = new bool[2];
        readonly float[] rtStartT = new float[2];
        readonly Vector3[] rtStartHand = new Vector3[2];
        public bool Engaged { get; private set; }

        public Vector3 HandPos(int hand) { return hand == 1 ? handPosRight : handPosLeft; }
        public Quaternion HandRot(int hand) { return hand == 1 ? handRotRight : handRotLeft; }

        void OnEnable() { if (!All.Contains(this)) All.Add(this); }
        void OnDisable() { All.Remove(this); }

        /// <summary>The transform the grabbed object's pose is expressed in (for grips: the gun root).</summary>
        public Transform ObjectSpace
        {
            get
            {
                if (spaceOverride != null) return spaceOverride;
                if (followObject != null) return followObject.transform;
                return transform;
            }
        }

        /// <summary>Called when a hand starts holding this point. Returns false if the grab is refused.</summary>
        public bool BeginHold(VRHand hand, Vector3 handPos, Quaternion handRot)
        {
            if (Engaged) return false;
            int h = hand.handIndex;
            Transform sp = ObjectSpace;
            if (hasDesignedPose && (kind == GrabKind.Grip || kind == GrabKind.SupportGrip))
            {
                rtPos[h] = HandPos(h);
                rtRot[h] = HandRot(h);
            }
            else
            {
                rtPos[h] = sp.InverseTransformPoint(handPos);
                rtRot[h] = Quaternion.Inverse(sp.rotation) * handRot;
            }
            rtSpace[h] = sp;
            rtValid[h] = true;
            if (drivePart != null)
            {
                rtStartT[h] = drivePart.t;
                rtStartHand[h] = drivePart.transform.InverseTransformPoint(handPos);
            }
            Engaged = true;
            return true;
        }

        public void EndHold(int h)
        {
            rtValid[h] = false;
            rtSpace[h] = null;
            Engaged = false;
        }

        /// <summary>Moves the followed object so that the hand stays at its recorded offset.</summary>
        public void FollowHand(int h, Vector3 handPos, Quaternion handRot)
        {
            if (!rtValid[h] || followObject == null || rtSpace[h] == null) return;
            Quaternion objRot = handRot * Quaternion.Inverse(rtRot[h]);
            Vector3 objPos = handPos - objRot * rtPos[h];
            rtSpace[h].SetPositionAndRotation(objPos, objRot);
        }

        /// <summary>Pose the hand should take (SupportGrip: the gun moves the hand).</summary>
        public void GetHandPose(int h, out Vector3 pos, out Quaternion rot)
        {
            Transform sp = rtSpace[h];
            if (sp == null) { pos = transform.position; rot = transform.rotation; return; }
            pos = sp.TransformPoint(rtPos[h]);
            rot = sp.rotation * rtRot[h];
        }

        /// <summary>Converts hand motion into part travel along the part axis. Returns the new t.</summary>
        public float DriveFromHand(int h, Vector3 handPos)
        {
            if (drivePart == null || rtValid[h] == false) return 0f;
            Vector3 local = drivePart.transform.InverseTransformPoint(handPos);
            Vector3 delta = local - rtStartHand[h];
            float dt = Vector3.Dot(delta, drivePart.axis) / Mathf.Max(0.001f, drivePart.travel);
            return Mathf.Clamp01(rtStartT[h] + dt);
        }
    }

    /// <summary>Pistol / rifle detachable magazine. Local origin is the top centre (feed lips), +Y points up into the gun.</summary>
    public class GunMagazine : MonoBehaviour
    {
        public static readonly List<GunMagazine> All = new List<GunMagazine>();
        public GunKind kind;
        public string magId = "";
        public int capacity;
        public int rounds;
        public Rigidbody rb;
        public Collider[] colliders;
        public Vector3 centerOfMassLocal;
        public GunController seatedIn;
        public GrabPoint grabPoint;

        void OnEnable() { if (!All.Contains(this)) All.Add(this); }
        void OnDisable() { All.Remove(this); }

        public void SetPhysics(bool dynamicBody)
        {
            if (rb != null)
            {
                rb.isKinematic = !dynamicBody;
                if (dynamicBody) rb.centerOfMass = centerOfMassLocal;
            }
            if (colliders != null)
                for (int i = 0; i < colliders.Length; i++)
                    if (colliders[i] != null) colliders[i].enabled = true;
        }
    }

    /// <summary>Loose 12 gauge shell. Local origin at the base centre, +Z toward the crimped tip.</summary>
    public class ShellItem : MonoBehaviour
    {
        public GrabPoint grabPoint;
        public Rigidbody rb;
        public float length = 0.058f;
        public void SetPhysics(bool dynamicBody)
        {
            if (rb != null)
            {
                rb.isKinematic = !dynamicBody;
                if (dynamicBody) rb.centerOfMass = new Vector3(0f, 0f, length * 0.45f);
            }
        }
    }

    /// <summary>Numbers that describe how one gun behaves.</summary>
    public class GunSpec
    {
        public GunKind kind;
        public GunClass gunClass = GunClass.Pistol;
        public string magId = "";
        public float mass = 0f;              // kg; 0 = class default
        public bool revolver = false;        // cylinder fed, no slide, reload with A/X
        public bool boltAction = false;      // manual bolt cycle after every shot
        public bool pumpAction = true;       // shotgun: pump (true) or semi-auto (false)
        public FireMode[] modes;             // fire modes in selector order; null = derived from kind
        public int burstCount = 3;
        public string displayName;
        public string caliber;
        public FireMode fireMode = FireMode.Semi;
        public float rpm = 400f;            // rounds per minute (fire interval = 60 / rpm)
        public int pellets = 1;             // 8 for 12 gauge buckshot
        public float spreadDeg = 0.35f;     // cone half-angle per pellet
        public float recoilRot = 7f;        // degrees of muzzle rise per shot
        public float recoilPos = 0.018f;    // metres of rearward shove per shot
        public float recoilYaw = 1.2f;      // random yaw in degrees
        public float recoilRoll = 2.5f;     // random roll in degrees
        public float haptic = 0.75f;
        public float muzzleSize = 1f;
        public bool bigFlash = false;
        public int magazineCapacity = 15;
        public int tubeCapacity = 0;
        public AudioClip shotClip;

        public float FireInterval { get { return 60f / Mathf.Max(30f, rpm); } }
    }
}
