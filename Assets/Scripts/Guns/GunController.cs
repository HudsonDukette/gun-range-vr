using System.Collections.Generic;
using UnityEngine;

namespace GunRange
{
    /// <summary>
    /// One complete firearm: grip / trigger / fire modes / slide cycle / pump / charging handle /
    /// magazine / shell loading / ejection / recoil / hitscan. Mesh and parts are built by GunModels.
    /// </summary>
    public class GunController : MonoBehaviour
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
        [HideInInspector] public int tubeRounds;
        [HideInInspector] public bool slideLocked;     // pistol slide / rifle bolt locked to the rear
        [HideInInspector] public bool needsPump;       // shotgun needs a pump cycle
        bool pumpedBack;
        [HideInInspector] public FireMode fireMode;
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
            fireMode = spec.fireMode;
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
                body.mass = spec.kind == GunKind.Pistol ? 1.0f : (spec.kind == GunKind.Shotgun ? 3.4f : 3.2f);
                body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            }
            hammerT = 1f;
            if (hammer != null) hammer.SetT(hammerT);
            if (selector != null) selector.SetT(fireMode == FireMode.Auto ? 1f : 0f);
            if (magazine != null && magazine.seatedIn == null) InsertMagazine(magazine, true);
            displayDirty = true;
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
                    return slide != null && slideGrab != null && gp == slideGrab && heldBy != null && actionHand == null && hand != heldBy && !slideLocked && cycleTime < 0f;
                case GrabKind.Magazine:
                    return gp.magItem != null;
                case GrabKind.ButtonMagRelease:
                    return spec.kind != GunKind.Shotgun && magazine != null;
                case GrabKind.ButtonActionRelease:
                    return slideLocked;
                case GrabKind.ButtonSelector:
                    return spec.kind == GunKind.Rifle;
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
            if (slideLocked)
            {
                ActionRelease();
            }
            else if (magazine != null)
            {
                DetachMagazine(true);
            }
            else if (spec.kind == GunKind.Rifle)
            {
                ToggleSelector();
            }
            else
            {
                Sfx.PlayVar(Sfx.Click, transform.position, 0.5f, 1f, 0.05f);
            }
            hand.Haptic(0.3f, 0.05f);
        }

        // ------------------------------------------------------------------ magazines & shells

        public bool CanAcceptMagazine(GunMagazine mag)
        {
            return (spec.kind == GunKind.Pistol || spec.kind == GunKind.Rifle)
                   && magazine == null && mag != null && mag.kind == spec.kind && magWell != null;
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
            if (spec.kind != GunKind.Rifle) return;
            fireMode = fireMode == FireMode.Auto ? FireMode.Semi : FireMode.Auto;
            triggerArmed = true;
            if (selector != null) selector.SetT(fireMode == FireMode.Auto ? 1f : 0f);
            Sfx.PlayVar(Sfx.SelectorClick, transform.position, 0.8f, 1f, 0.05f);
            displayDirty = true;
        }

        void ActionRelease()
        {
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
        public void Tick(float dt)
        {
            FollowHeldHand(dt);
            TickTrigger(dt);
            TickParts(dt);
            if (displayDirty) UpdateDisplay();
        }

        void FollowHeldHand(float dt)
        {
            if (heldBy == null || heldBy.held == null || heldBy.held.gun != this || heldBy.held.kind != GrabKind.Grip)
            {
                // not held: let recoil springs settle
                RecoilSpring(dt);
                return;
            }
            GrabPoint gp = heldBy.held;
            gp.GetHandPose(heldBy.handIndex, out Vector3 handLocalPos, out Quaternion handLocalRot);
            Quaternion gunRot = heldBy.Rotation * Quaternion.Inverse(handLocalRot);
            Vector3 gunPos = heldBy.Position - gunRot * handLocalPos;

            RecoilSpring(dt);
            Quaternion recRot = Quaternion.Euler(recoilRot.x, recoilRot.y, recoilRot.z);
            transform.rotation = gunRot * recRot;
            transform.position = gunPos + transform.rotation * recoilPos;
        }

        void RecoilSpring(float dt)
        {
            if (dt <= 0f) return;
            recoilVel += (-recoilPos * 240f - recoilVel * 21f) * dt;
            recoilPos += recoilVel * dt;
            recoilRotVel += (-recoilRot * 210f - recoilRotVel * 19f) * dt;
            recoilRot += recoilRotVel * dt;
            if (recoilPos.sqrMagnitude < 1e-10f && recoilVel.sqrMagnitude < 1e-8f) recoilPos = recoilVel = Vector3.zero;
        }

        void AddRecoil()
        {
            recoilVel += new Vector3(Random.Range(-0.15f, 0.15f), 0.25f, -1f) * spec.recoilPos * 24f;
            recoilRotVel += new Vector3(-spec.recoilRot, Random.Range(-spec.recoilYaw, spec.recoilYaw), Random.Range(-spec.recoilRoll, spec.recoilRoll)) * 19f;
            if (heldBy != null) heldBy.Haptic(spec.haptic, 0.07f);
        }

        // ------------------------------------------------------------------ trigger & firing

        void TickTrigger(float dt)
        {
            VRHand hb = heldBy;
            float trig = hb != null ? hb.triggerValue : 0f;
            float tp = Mathf.Clamp01((trig - 0.12f) / 0.78f);
            if (triggerPart != null) triggerPart.SetT(tp);

            bool pulled = trig >= 0.55f;
            if (trig <= 0.22f) triggerArmed = true;
            if (hb == null) return;

            switch (spec.kind)
            {
                case GunKind.Shotgun:
                    if (pulled && triggerArmed)
                    {
                        triggerArmed = false;
                        if (chambered && !needsPump) FireShotgun();
                        else DryFire();
                    }
                    break;

                case GunKind.Pistol:
                    if (pulled && triggerArmed && cycleTime < 0f && (Time.time - lastShotTime) >= spec.FireInterval)
                    {
                        triggerArmed = false;
                        if (chambered && !slideLocked) FirePistol();
                        else DryFire();
                    }
                    break;

                case GunKind.Rifle:
                    if (pulled && cycleTime < 0f && (Time.time - lastShotTime) >= spec.FireInterval && (fireMode == FireMode.Auto || triggerArmed))
                    {
                        if (chambered && !slideLocked)
                        {
                            if (fireMode != FireMode.Auto) triggerArmed = false;
                            FireRifle();
                        }
                        else if (triggerArmed)
                        {
                            // one dry click per trigger pull, also in auto
                            triggerArmed = false;
                            DryFire();
                        }
                    }
                    break;
            }
        }

        void DryFire()
        {
            dryClickCount++;
            Sfx.PlayVar(Sfx.DryFire, transform.position, 0.75f, 1f, 0.06f);
        }

        void PlayShot()
        {
            Sfx.PlayVar(spec.shotClip, muzzle.position, 1.0f, 1f, 0.04f);
            Fx.MuzzleFlash(muzzle.position, muzzle.rotation, spec.muzzleSize, spec.bigFlash);
            AddRecoil();
        }

        void FirePistol()
        {
            chambered = false;
            hammerT = 0f;
            if (hammer != null) hammer.SetT(0f);
            FireBullets();
            EjectCasing(true);
            lastShotTime = Time.time;
            StartCycle(0.085f);
            PlayShot();
        }

        void FireRifle()
        {
            chambered = false;
            FireBullets();
            EjectCasing(true);
            lastShotTime = Time.time;
            StartCycle(0.065f);
            PlayShot();
        }

        void FireShotgun()
        {
            chambered = false;
            needsPump = true;
            pumpedBack = false;
            FireBullets();
            lastShotTime = Time.time;
            PlayShot();
        }

        void StartCycle(float duration)
        {
            cycleTime = 0f;
            cycleDuration = duration;
            slideLocked = false;
        }

        void FinishCycle()
        {
            if (magazine != null && magazine.rounds > 0)
            {
                magazine.rounds--;
                chambered = true;
                hammerT = 1f;
            }
            else
            {
                chambered = false;
                slideLocked = true;
                hammerT = 0f;
            }
            if (hammer != null) hammer.SetT(hammerT);
            displayDirty = true;
        }

        void CompleteSlideRack()
        {
            // Slide pulled fully back by hand and released.
            if (chambered)
            {
                EjectCasing(true);
                chambered = false;
            }
            if (magazine != null && magazine.rounds > 0)
            {
                magazine.rounds--;
                chambered = true;
                slideLocked = false;
                hammerT = 1f;
            }
            else
            {
                slideLocked = true;
                hammerT = 0f;
            }
            if (hammer != null) hammer.SetT(hammerT);
            Sfx.PlayVar(Sfx.SlideRack, transform.position, 0.85f, 1f, 0.05f);
            displayDirty = true;
        }

        void CompleteCharge()
        {
            // Rifle charging handle pulled fully back and released.
            if (chambered)
            {
                EjectCasing(true);
                chambered = false;
            }
            slideLocked = false;
            if (magazine != null && magazine.rounds > 0)
            {
                magazine.rounds--;
                chambered = true;
            }
            Sfx.PlayVar(Sfx.BoltRack, transform.position, 0.9f, 1f, 0.05f);
            displayDirty = true;
        }

        void PumpRear()
        {
            if (pumpedBack) return;
            pumpedBack = true;
            bool eject = false;
            if (needsPump) { needsPump = false; eject = true; }
            else if (chambered) { eject = true; }
            chambered = false;
            if (eject) EjectCasing(true);
            Sfx.PlayVar(Sfx.PumpBack, transform.position, 0.9f, 1f, 0.05f);
            displayDirty = true;
        }

        void PumpForward()
        {
            pumpedBack = false;
            if (!chambered && tubeRounds > 0)
            {
                tubeRounds--;
                chambered = true;
                Sfx.PlayVar(Sfx.SlideRack, transform.position, 0.8f, 0.92f, 0.05f);
            }
            displayDirty = true;
        }

        // ------------------------------------------------------------------ moving parts

        void TickParts(float dt)
        {
            // Scripted slide / bolt cycle after a shot.
            if (cycleTime >= 0f)
            {
                cycleTime += dt;
                float u = cycleTime / cycleDuration;
                if (u >= 1f)
                {
                    cycleTime = -1f;
                    FinishCycle();
                    if (slide != null) slide.SetT(slideLocked ? 1f : 0f);
                }
                else if (slide != null)
                {
                    slide.SetT(u < 0.38f ? Mathf.Clamp01(u / 0.38f) : Mathf.Clamp01((1f - u) / 0.62f));
                }
            }
            else if (slide != null)
            {
                bool manualSlide = actionHand != null && actionPoint != null && actionPoint.kind == GrabKind.Slide;
                if (manualSlide)
                {
                    slide.SetT(actionPoint.DriveFromHand(actionHand.handIndex, actionHand.Position));
                }
                else
                {
                    float target = slideLocked ? 1f : 0f;
                    slide.SetT(Mathf.MoveTowards(slide.t, target, dt * (spec.kind == GunKind.Rifle ? 11f : 10f)));
                }
            }

            // Charging handle: driven by hand, springs back when released.
            if (chargingHandle != null)
            {
                bool driven = actionHand != null && actionPoint != null && actionPoint.kind == GrabKind.ChargingHandle;
                if (driven) chargingHandle.SetT(actionPoint.DriveFromHand(actionHand.handIndex, actionHand.Position));
                else chargingHandle.SetT(Mathf.MoveTowards(chargingHandle.t, 0f, dt * 9f));
            }

            // Pump: driven by hand, springs forward when released.
            if (pump != null)
            {
                bool driven = actionHand != null && actionPoint != null && actionPoint.kind == GrabKind.Pump;
                if (driven) pump.SetT(actionPoint.DriveFromHand(actionHand.handIndex, actionHand.Position));
                else pump.SetT(Mathf.MoveTowards(pump.t, 0f, dt * 4.4f));
                if (pump.t >= 0.88f) PumpRear();
                if (pumpedBack && pump.t <= 0.05f) PumpForward();
            }

            if (hammer != null) hammer.SetT(Mathf.MoveTowards(hammer.t, hammerT, dt * 16f));
        }

        // ------------------------------------------------------------------ shooting

        bool IsOwnCollider(Collider c)
        {
            Transform t = c.transform;
            return t == transform || t.IsChildOf(transform);
        }


        void FireBullets()
        {
            Vector3 origin = muzzle.position;
            Vector3 fwd = transform.forward;
            int pellets = Mathf.Max(1, spec.pellets);
            bool anyTarget = false;
            for (int p = 0; p < pellets; p++)
            {
                Vector3 dir = spreadDir(fwd, spec.spreadDeg);
                sorted.Clear();
                int n = Physics.RaycastNonAlloc(origin, dir, hitBuf, 150f, Layers.RayMask, QueryTriggerInteraction.Ignore);
                for (int i = 0; i < n; i++) if (!IsOwnCollider(hitBuf[i].collider)) sorted.Add(hitBuf[i]);
                sorted.Sort((a, b) => a.distance.CompareTo(b.distance));
                Vector3 end = origin + dir * 80f;
                if (sorted.Count > 0)
                {
                    RaycastHit hit = sorted[0];
                    end = hit.point;
                    Target target = hit.collider.GetComponentInParent<Target>();
                    if (target != null)
                    {
                        anyTarget = true;
                        target.OnShot(hit, dir, spec);
                    }
                    else
                    {
                        CarController car = hit.collider.GetComponentInParent<CarController>();
                        if (car != null)
                        {
                            car.OnShot(hit, dir, spec);
                        }
                        else
                        {
                            Fx.BulletHole(hit);
                            Sfx.PlayVar(Sfx.Thock, hit.point, 0.7f, 1f, 0.08f);
                        }
                    }
                }
                if (p == 0) Fx.Tracer(origin, end);
            }
            RangeState.RegisterShot(anyTarget, pellets > 1);
        }

        Vector3 spreadDir(Vector3 fwd, float deg)
        {
            if (deg <= 0.0001f) return fwd;
            float a = Random.Range(0f, Mathf.PI * 2f);
            float r = Mathf.Tan(deg * Mathf.Deg2Rad) * Mathf.Sqrt(Random.value);
            Vector3 right = Vector3.Cross(Vector3.up, fwd).normalized;
            if (right.sqrMagnitude < 0.01f) right = Vector3.right;
            Vector3 up = Vector3.Cross(fwd, right).normalized;
            return (fwd + right * (Mathf.Cos(a) * r) + up * (Mathf.Sin(a) * r)).normalized;
        }

        void EjectCasing(bool spent)
        {
            if (ejectionPort == null) return;
            Vector3 pos = ejectionPort.position;
            Vector3 vel;
            if (spec.kind == GunKind.Pistol)
            {
                vel = transform.TransformDirection(new Vector3(1f, 0.65f, -0.2f)) * Random.Range(2.1f, 2.8f) + Random.insideUnitSphere * 0.25f;
                Casings.Spawn(pos, Quaternion.LookRotation(transform.right + transform.up * 0.3f), vel, CasingKind.PistolBrass);
            }
            else if (spec.kind == GunKind.Rifle)
            {
                vel = transform.TransformDirection(new Vector3(1f, 0.35f, 0.45f)) * Random.Range(3.2f, 4.0f) + Random.insideUnitSphere * 0.4f;
                Casings.Spawn(pos, Quaternion.LookRotation(transform.right + transform.forward * 0.4f), vel, CasingKind.RifleBrass);
            }
            else
            {
                vel = transform.TransformDirection(new Vector3(0.9f, 0.55f, -0.25f)) * Random.Range(1.8f, 2.4f) + Random.insideUnitSphere * 0.25f;
                Casings.Spawn(pos, Quaternion.LookRotation(transform.right + transform.up * 0.3f), vel, spent ? CasingKind.SpentHull : CasingKind.LiveHull);
            }
        }

        // ------------------------------------------------------------------ display

        string BuildDisplay()
        {
            switch (spec.kind)
            {
                case GunKind.Pistol:
                    return spec.displayName + "\n" + (chambered ? "1" : "0") + "+" + (magazine != null ? magazine.rounds : 0) + (magazine == null ? "  NO MAG" : "") + (slideLocked ? "  SLIDE LOCK" : "") + "\nSEMI";
                case GunKind.Rifle:
                    return spec.displayName + "\n" + (chambered ? "1" : "0") + "+" + (magazine != null ? magazine.rounds : 0) + (magazine == null ? "  NO MAG" : "") + (slideLocked ? "  BOLT LOCK" : "") + "\n" + (fireMode == FireMode.Auto ? "AUTO" : "SEMI");
                default:
                    return spec.displayName + "\n" + (chambered ? "1" : "0") + "+" + tubeRounds + (needsPump ? "  PUMP" : "") + "\nPUMP";
            }
        }

        public void UpdateDisplay()
        {
            displayDirty = false;
            string s = BuildDisplay();
            if (displayText != null && s != lastDisplay)
            {
                displayText.text = s;
                lastDisplay = s;
            }
        }
    }
}
