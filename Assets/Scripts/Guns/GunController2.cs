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
                        if (chambered && !needsPump && cycleTime < 0f) FireShotgun();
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
                    if (cycleTime >= 0f || (Time.time - lastShotTime) < spec.FireInterval) break;
                    bool want = false;
                    if (fireMode == FireMode.Auto)
                    {
                        want = pulled;
                    }
                    else if (fireMode == FireMode.Burst)
                    {
                        if (burstLeft > 0) want = true;
                        else if (pulled && triggerArmed) { burstLeft = Mathf.Max(1, spec.burstCount); triggerArmed = false; want = true; }
                    }
                    else
                    {
                        want = pulled && triggerArmed;
                        if (want) triggerArmed = false;
                    }
                    if (!want) break;
                    if (chambered && !slideLocked)
                    {
                        FireRifle();
                        if (fireMode == FireMode.Burst) burstLeft--;
                    }
                    else if (fireMode == FireMode.Semi || triggerArmed || burstLeft > 0)
                    {
                        // one dry click per trigger pull / burst
                        triggerArmed = false;
                        burstLeft = 0;
                        DryFire();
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
            lastShotTime = Time.time;
            if (spec.revolver)
            {
                cylinderRounds = Mathf.Max(0, cylinderRounds - 1);
                chambered = cylinderRounds > 0;
                slideLocked = cylinderRounds <= 0;
                PlayShot();
                displayDirty = true;
                return;
            }
            EjectCasing(true);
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
            if (spec.pumpAction) { needsPump = true; pumpedBack = false; }
            FireBullets();
            lastShotTime = Time.time;
            if (!spec.pumpAction) StartCycle(0.11f);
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
            if (spec.kind == GunKind.Shotgun)
            {
                if (ejectionPort != null) EjectCasing(true);
                if (tubeRounds > 0) { tubeRounds--; chambered = true; } else chambered = false;
                hammerT = 1f;
                if (hammer != null) hammer.SetT(hammerT);
                displayDirty = true;
                return;
            }
            if (spec.boltAction)
            {
                chambered = false;
                slideLocked = false;
                needsBolt = true;
                hammerT = 0f;
                if (hammer != null) hammer.SetT(hammerT);
                displayDirty = true;
                return;
            }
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
            if (spec.boltAction)
            {
                needsBolt = false;
                slideLocked = false;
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
                Sfx.PlayVar(Sfx.BoltRack, transform.position, 0.9f, 0.95f, 0.04f);
                displayDirty = true;
                return;
            }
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
                    if (slide != null) slide.SetT(slideLocked || needsBolt ? 1f : 0f);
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
                    float target = (slideLocked || needsBolt) ? 1f : 0f;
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

            if (spec.revolver && hammerT <= 0f && lastShotTime > 0f && Time.time - lastShotTime > 0.12f) hammerT = 1f;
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
            if (spec.revolver)
                return spec.displayName + "\n" + cylinderRounds + "/" + spec.magazineCapacity + "  CYLINDER" + (cylinderRounds <= 0 ? "  A/X: RELOAD" : "") + "\nDOUBLE ACTION";
            switch (spec.kind)
            {
                case GunKind.Pistol:
                    return spec.displayName + "\n" + (chambered ? "1" : "0") + "+" + (magazine != null ? magazine.rounds : 0) + (magazine == null ? "  NO MAG" : "") + (slideLocked ? "  SLIDE LOCK" : "") + "\nSEMI";
                case GunKind.Rifle:
                    {
                        string fm = fireMode == FireMode.Auto ? "AUTO" : (fireMode == FireMode.Burst ? spec.burstCount + "-BURST" : "SEMI");
                        string st = slideLocked ? "  BOLT LOCK" : (needsBolt ? "  BOLT OPEN" : "");
                        return spec.displayName + "\n" + (chambered ? "1" : "0") + "+" + (magazine != null ? magazine.rounds : 0) + (magazine == null ? "  NO MAG" : "") + st + "\n" + fm;
                    }
                default:
                    return spec.displayName + "\n" + (chambered ? "1" : "0") + "+" + tubeRounds + (needsPump ? "  PUMP" : "") + "\n" + (spec.pumpAction ? "PUMP" : "SEMI");
            }
        }

    }
}
