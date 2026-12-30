using System.Collections.Generic;
using UnityEngine;

namespace GunRange
{
    /// <summary>
    /// One complete firearm: grip / trigger / fire modes / slide cycle / pump / charging handle /
    /// magazine / shell loading / ejection / recoil / hitscan. Mesh and parts are built by GunModels.
    /// </summary>
    public partial class GunController : MonoBehaviour
    {
        public static readonly List<GunController> All = new List<GunController>();

        public GunSpec spec;
        public Rigidbody body;
        public Transform muzzle;
        public Transform ejectionPort;
        public Transform magWell;
        public Transform loadPort;
        public Transform supportAnchor;

        // Moving parts
        public MovingPart slide;            // pistol slide / rifle bolt carrier
        public MovingPart pump;             // shotgun fore-end
        public MovingPart chargingHandle;   // rifle charging handle
        public MovingPart triggerPart;
        public MovingPart hammer;
        public MovingPart selector;

        // Grab points
        public GrabPoint grip;
        public GrabPoint support;
        public GrabPoint pumpGrab;
        public GrabPoint chargeGrab;
        public GrabPoint slideGrab;
        public GrabPoint magReleaseBtn;
        public GrabPoint actionReleaseBtn;
        public GrabPoint selectorBtn;

        public GunMagazine magazine;        // seated magazine (pistol / rifle)
        public TextMesh displayText;

        // ---------------- runtime state ----------------
        [HideInInspector] public VRHand heldBy;
        VRHand actionHand;
        GrabPoint actionPoint;

        [HideInInspector] public bool chambered;
        // Rack position: when the gun is released near it, the gun snaps back onto its rack.
        [HideInInspector] public bool hasHome;
        [HideInInspector] public Vector3 homePos;
        [HideInInspector] public Quaternion homeRot = Quaternion.identity;
        [HideInInspector] public int tubeRounds;
        [HideInInspector] public bool slideLocked;     // pistol slide / rifle bolt locked to the rear
        [HideInInspector] public bool needsPump;       // shotgun needs a pump cycle
        [HideInInspector] public bool needsBolt;       // bolt-action rifle must be cycled by hand
        bool pumpedBack;
        [HideInInspector] public FireMode fireMode;
        int burstLeft;
        int cylinderRounds;
        bool triggerArmed = true;
        float lastShotTime = -10f;
        int dryClickCount;

        // scripted slide / bolt cycle
        float cycleTime = -1f;
        float cycleDuration = 0.08f;
        float hammerT = 1f;

        // recoil
        Vector3 recoilPos, recoilVel, recoilRot, recoilRotVel;

        // bullets
        static readonly RaycastHit[] hitBuf = new RaycastHit[64];
        readonly List<RaycastHit> sorted = new List<RaycastHit>(64);

        string lastDisplay = "";
        bool displayDirty = true;

        // ------------------------------------------------------------------ lifecycle

        void Awake()
        {
            if (spec == null) spec = new GunSpec();
            if (spec.modes == null || spec.modes.Length == 0)
            {
                if (spec.kind == GunKind.Rifle)
                    spec.modes = spec.fireMode == FireMode.Auto ? new[] { FireMode.Auto, FireMode.Semi } : new[] { FireMode.Semi, FireMode.Auto };
                else
                    spec.modes = new[] { spec.fireMode };
            }
            fireMode = spec.modes[0];
            if (triggerPart != null) triggerPart.Init();
            if (slide != null) slide.Init();
            if (pump != null) pump.Init();
            if (chargingHandle != null) chargingHandle.Init();
            if (hammer != null) hammer.Init();
            if (selector != null) selector.Init();
            RebakeColliders();
            if (body != null)
            {
                body.isKinematic = true;
                body.mass = spec.mass > 0f ? spec.mass : (spec.kind == GunKind.Pistol ? 1.0f : (spec.kind == GunKind.Shotgun ? 3.4f : 3.2f));
                body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            }
            hammerT = 1f;
            if (hammer != null) hammer.SetT(hammerT);
            if (selector != null) selector.SetT(ModeT());
            if (magazine != null && magazine.seatedIn == null) InsertMagazine(magazine, true);
            if (spec.revolver)
            {
                cylinderRounds = Mathf.Max(0, spec.magazineCapacity);
                chambered = cylinderRounds > 0;
                slideLocked = cylinderRounds <= 0;
            }
            displayDirty = true;
        }

        float ModeT()
        {
            if (spec == null || spec.modes == null || spec.modes.Length < 2) return 0f;
            int idx = 0;
            for (int i = 0; i < spec.modes.Length; i++) if (spec.modes[i] == fireMode) idx = i;
            return idx / (float)(spec.modes.Length - 1);
        }

        void OnEnable() { if (!All.Contains(this)) All.Add(this); }
        void OnDisable() { All.Remove(this); }

        /// <summary>Adds up compound colliders (used when a gun drops so it never clips through the floor).</summary>
        void RebakeColliders()
        {
            if (body == null) return;
            Collider[] cols = body.GetComponentsInChildren<Collider>(true);
            body.isKinematic = true;
            for (int i = 0; i < cols.Length; i++) cols[i].enabled = true;
        }

        // ------------------------------------------------------------------ queries used by hands

        public bool CanGrab(GrabPoint gp, VRHand hand)
        {
            if (gp == null || hand == null) return false;
            switch (gp.kind)
            {
                case GrabKind.Grip:
                    return heldBy == null || heldBy == hand;
                case GrabKind.SupportGrip:
                    return heldBy != null && heldBy != hand && actionHand == null;
                case GrabKind.Pump:
                    return pump != null && heldBy != null && actionHand == null && hand != heldBy;
                case GrabKind.ChargingHandle:
                    return chargingHandle != null && heldBy != null && actionHand == null && hand != heldBy;
                case GrabKind.Slide:
                    return slide != null && slideGrab != null && gp == slideGrab && heldBy != null && actionHand == null && hand != heldBy && (needsBolt || !slideLocked) && cycleTime < 0f;
                case GrabKind.Magazine:
                    return gp.magItem != null;
                case GrabKind.ButtonMagRelease:
                    return !spec.revolver && spec.kind != GunKind.Shotgun && magazine != null;
                case GrabKind.ButtonActionRelease:
                    return slideLocked && !spec.revolver;
                case GrabKind.ButtonSelector:
                    return spec.kind == GunKind.Rifle && spec.modes != null && spec.modes.Length > 1;
            }
            return false;
        }

        /// <summary>Called by VRHand when it decides to hold this grab point.</summary>
        public void OnGrabbed(GrabPoint gp, VRHand hand)
        {
            switch (gp.kind)
            {
                case GrabKind.Grip:
                    heldBy = hand;
                    if (body != null) body.isKinematic = true;
                    break;
                case GrabKind.SupportGrip:
                    break;
                case GrabKind.Pump:
                case GrabKind.ChargingHandle:
                case GrabKind.Slide:
                    actionHand = hand;
                    actionPoint = gp;
                    break;
                case GrabKind.Magazine:
                    if (gp.magItem != null)
                    {
                        if (gp.magItem.seatedIn == this)
                        {
                            // Pulling the magazine out by hand.
                            DetachMagazine(false);
                            Sfx.PlayVar(Sfx.MagOut, gp.magItem.transform.position, 0.8f, 1f, 0.06f);
                        }
                        if (gp.magItem.rb != null && gp.magItem.rb.isKinematic == false)
                        {
                            // picked up from the bench / floor: record a free offset before it turns kinematic
                            gp.magItem.rb.velocity = Vector3.zero;
                        }
                        gp.magItem.SetPhysics(false);
                    }
                    break;
            }
        }

        /// <summary>Called by VRHand right after the offset was recorded (for magazines that were just detached).</summary>
        public void OnMagazineAttachedToHand(GunMagazine mag)
        {
            if (mag != null) { mag.SetPhysics(false); if (mag.grabPoint != null) mag.grabPoint.followObject = mag.gameObject; }
        }

        /// <summary>Called by VRHand when it releases its grab point.</summary>
        public void OnHandReleased(VRHand hand, GrabPoint gp)
        {
            if (gp == null) return;
            switch (gp.kind)
            {
                case GrabKind.Grip:
                    if (heldBy == hand) heldBy = null;
                    recoilPos = recoilVel = recoilRot = recoilRotVel = Vector3.zero;
                    if (hasHome && (transform.position - homePos).sqrMagnitude < 0.45f * 0.45f)
                    {
                        // Released at its rack: put the gun back on its pegs.
                        if (body != null)
                        {
                            body.isKinematic = true;
                            body.velocity = Vector3.zero;
                            body.angularVelocity = Vector3.zero;
                            body.position = homePos;
                            body.rotation = homeRot;
                        }
                        transform.SetPositionAndRotation(homePos, homeRot);
                        break;
                    }
                    if (body != null)
                    {
                        body.isKinematic = false;
                        body.velocity = hand.Velocity;
                        body.angularVelocity = hand.AngularVelocity + Random.insideUnitSphere * 0.3f;
                        body.WakeUp();
                    }
                    break;
                case GrabKind.SupportGrip:
                    break;
                case GrabKind.Pump:
                    if (actionHand == hand) { actionHand = null; actionPoint = null; }
                    if (pump != null && pump.t >= 0.85f) PumpRear();
                    break;
                case GrabKind.ChargingHandle:
                    if (actionHand == hand) { actionHand = null; actionPoint = null; }
                    if (chargingHandle != null && chargingHandle.t >= 0.78f) CompleteCharge();
                    break;
                case GrabKind.Slide:
                    if (actionHand == hand) { actionHand = null; actionPoint = null; }
                    if (slide != null && slide.t >= 0.80f) CompleteSlideRack();
                    break;
            }
        }

        public void PressButton(GrabKind kind, VRHand hand)
        {
            switch (kind)
            {
                case GrabKind.ButtonMagRelease:
                    if (magazine != null) DetachMagazine(true);
                    else Sfx.PlayVar(Sfx.Click, transform.position, 0.6f, 1f, 0.08f);
                    break;
                case GrabKind.ButtonActionRelease:
                    ActionRelease();
                    break;
                case GrabKind.ButtonSelector:
                    ToggleSelector();
                    break;
            }
            if (hand != null) hand.Haptic(0.35f, 0.05f);
        }

        /// <summary>Controller primary button (A / X) while holding the gun.</summary>
        public void OnPrimary(VRHand hand)
        {
            if (hand == null || hand != heldBy) return;
            if (spec.kind == GunKind.Shotgun)
            {
                Sfx.PlayVar(Sfx.Click, transform.position, 0.5f, 1f, 0.05f);
                return;
            }
            if (spec.revolver)
            {
                ReloadRevolver();
                hand.Haptic(0.3f, 0.05f);
                return;
            }
            if (needsBolt)
            {
                CompleteSlideRack();
                hand.Haptic(0.35f, 0.06f);
                return;
            }
            if (slideLocked)
            {
                ActionRelease();
            }
            else if (magazine != null)
            {
                DetachMagazine(true);
            }
            else if (spec.kind == GunKind.Rifle && spec.modes != null && spec.modes.Length > 1)
            {
                ToggleSelector();
            }
            else
            {
                Sfx.PlayVar(Sfx.Click, transform.position, 0.5f, 1f, 0.05f);
            }
            hand.Haptic(0.3f, 0.05f);
        }

        void ReloadRevolver()
        {
            if (!spec.revolver) return;
            cylinderRounds = Mathf.Max(0, spec.magazineCapacity);
            chambered = cylinderRounds > 0;
            slideLocked = cylinderRounds <= 0;
            triggerArmed = true;
            Sfx.PlayVar(Sfx.MagIn, transform.position, 0.85f, 1.05f, 0.05f);
            displayDirty = true;
        }

        // ------------------------------------------------------------------ magazines & shells

        public bool CanAcceptMagazine(GunMagazine mag)
        {
            if (spec.revolver || spec.kind == GunKind.Shotgun || magazine != null || mag == null || mag.kind != spec.kind || magWell == null) return false;
            if (mag.magId.Length > 0 && spec.magId.Length > 0 && mag.magId != spec.magId) return false;
            return true;
        }

        public void InsertMagazine(GunMagazine mag, bool silent = false)
        {
            if (mag == null || magWell == null) return;
            magazine = mag;
            mag.seatedIn = this;
            if (mag.grabPoint != null)
            {
                mag.grabPoint.gun = this;
                mag.grabPoint.kind = GrabKind.Magazine;
                mag.grabPoint.followObject = mag.gameObject;
            }
            mag.transform.SetParent(magWell, false);
            mag.transform.localPosition = Vector3.zero;
            mag.transform.localRotation = Quaternion.identity;
            mag.SetPhysics(false);
            if (!silent)
            {
                Sfx.PlayVar(Sfx.MagIn, magWell.position, 0.9f, 1f, 0.05f);
                if (heldBy != null) heldBy.Haptic(0.5f, 0.07f);
            }
            displayDirty = true;
        }

        public void DetachMagazine(bool eject)
        {
            if (magazine == null) return;
            GunMagazine mag = magazine;
            magazine = null;
            mag.seatedIn = null;
            if (mag.grabPoint != null) mag.grabPoint.gun = null;
            mag.transform.SetParent(null, true);
            mag.SetPhysics(true);
            if (eject && mag.rb != null)
            {
                Vector3 dir = transform.TransformDirection(new Vector3(0.15f, -0.5f, -0.05f));
                mag.rb.velocity = dir + (body != null ? body.velocity : Vector3.zero);
                mag.rb.angularVelocity = Random.insideUnitSphere * 2.5f;
                mag.rb.WakeUp();
                Sfx.PlayVar(Sfx.MagOut, mag.transform.position, 0.8f, 1f, 0.06f);
            }
            displayDirty = true;
        }

        /// <summary>Shotgun: tries to push a held shell into the loading port. tipPos is the shell's front end in world space.</summary>
        public bool TryLoadShell(Vector3 tipPos, VRHand hand)
        {
            if (spec.kind != GunKind.Shotgun || loadPort == null) return false;
            if (tubeRounds >= spec.tubeCapacity) return false;
            if ((tipPos - loadPort.position).sqrMagnitude > 0.075f * 0.075f) return false;
            tubeRounds++;
            Sfx.PlayVar(Sfx.ShellInsert, loadPort.position, 0.9f, 1f, 0.06f);
            if (hand != null) hand.Haptic(0.45f, 0.06f);
            displayDirty = true;
            return true;
        }

        // ------------------------------------------------------------------ selector / action release

        public void ToggleSelector()
        {
            if (spec.kind != GunKind.Rifle || spec.modes == null || spec.modes.Length < 2) return;
            int idx = 0;
            for (int i = 0; i < spec.modes.Length; i++) if (spec.modes[i] == fireMode) idx = i;
            fireMode = spec.modes[(idx + 1) % spec.modes.Length];
            burstLeft = 0;
            triggerArmed = true;
            if (selector != null) selector.SetT(ModeT());
            Sfx.PlayVar(Sfx.SelectorClick, transform.position, 0.8f, 1f, 0.05f);
            displayDirty = true;
        }

        void ActionRelease()
        {
            if (spec.revolver) { ReloadRevolver(); return; }
            if (!slideLocked) return;
            slideLocked = false;
            cycleTime = -1f;
            if (slide != null) slide.SetT(0f);
            if (magazine != null && magazine.rounds > 0)
            {
                magazine.rounds--;
                chambered = true;
                hammerT = 1f;
                if (hammer != null) hammer.SetT(hammerT);
            }
            Sfx.PlayVar(Sfx.SlideRack, transform.position, 0.85f, 1.05f, 0.05f);
            displayDirty = true;
        }

        // ------------------------------------------------------------------ main tick

        /// <summary>Called by GameBootstrap every frame, after hands have moved.</summary>
    }
}
