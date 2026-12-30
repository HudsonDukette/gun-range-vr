using System.Collections.Generic;
using UnityEngine;

namespace GunRange
{
    /// <summary>
    /// A hinged car panel (door, hood, engine cover). It opens when a bullet hits it and closes itself again.
    /// The transform origin must sit on the hinge line.
    /// </summary>
    public class CarPanel : MonoBehaviour
    {
        public Vector3 openEuler = new Vector3(0f, 60f, 0f);
        public float openTime = 0.40f;
        public float holdOpen = 5f;
        public float closeTime = 0.9f;
        public string label = "Panel";

        Vector3 basePos;
        Quaternion baseRot;
        float t;        // 0 = closed, 1 = open
        float timer;    // seconds left until it closes
        bool inited;

        public bool IsOpen { get { return timer > 0f; } }
        public bool IsInited { get { return inited; } }

        public void Init()
        {
            if (inited) return;
            inited = true;
            basePos = transform.localPosition;
            baseRot = transform.localRotation;
            t = 0f;
            timer = 0f;
        }

        /// <summary>Start (or restart) the open-and-close cycle.</summary>
        public void Open()
        {
            if (!inited) Init();
            timer = holdOpen;
        }

        public void CloseNow()
        {
            if (!inited) Init();
            timer = 0f;
        }

        public void Tick(float dt)
        {
            if (!inited) Init();
            float target = timer > 0f ? 1f : 0f;
            if (timer > 0f) timer -= dt;
            float dur = target > t ? openTime : closeTime;
            t = Mathf.MoveTowards(t, target, dt / Mathf.Max(0.05f, dur));
            float s = t * t * (3f - 2f * t);
            transform.localPosition = basePos;
            transform.localRotation = baseRot * Quaternion.Euler(openEuler * s);
        }
    }

    /// <summary>Car key fob: hold it in a hand to remote-drive the car.</summary>
    public class CarKeyItem : MonoBehaviour
    {
        public Rigidbody rb;
        public GrabPoint grabPoint;
        public Collider[] colliders;

        public void SetPhysics(bool dynamicBody)
        {
            if (rb != null)
            {
                rb.isKinematic = !dynamicBody;
                if (dynamicBody)
                {
                    rb.velocity = Vector3.zero;
                    rb.angularVelocity = Vector3.zero;
                }
            }
        }
    }

    /// <summary>
    /// One drivable sports car: Rigidbody + 4 WheelColliders (rear wheel drive), hinged panels,
    /// key fob controls (left trigger = gas, right trigger / right stick = steering) and hit reactions.
    /// The car is parked with its brakes on until a hand holds the key fob.
    /// </summary>
    public class CarController : MonoBehaviour
    {
        public static readonly List<CarController> All = new List<CarController>();

        public Rigidbody body;
        public WheelCollider[] wheels = new WheelCollider[4];   // 0 FL, 1 FR, 2 RL, 3 RR
        public Transform[] wheelVisuals = new Transform[4];
        public Quaternion[] wheelBaseRot = new Quaternion[4];
        public CarPanel[] panels;

        // Tuning
        public float maxMotorTorque = 3200f;     // total, split across the two rear wheels (N*m)
        public float maxBrakeTorque = 3600f;     // per wheel (N*m)
        public float maxSteer = 31f;             // degrees at low speed
        public float topSpeed = 19f;             // m/s where drive torque fades out
        public float downforce = 1.1f;           // kg/m at speed^2

        public Vector3 startPos;
        public Quaternion startRot = Quaternion.identity;

        float steerNow;
        float lastHitTime = -10f;
        int hitCount;

        public int HitCount { get { return hitCount; } }

        void OnEnable() { if (!All.Contains(this)) All.Add(this); }
        void OnDisable() { All.Remove(this); }

        public void Init()
        {
            startPos = transform.position;
            startRot = transform.rotation;
            if (body != null)
            {
                body.centerOfMass = new Vector3(0f, 0.36f, 0.08f);
                body.maxAngularVelocity = 8f;
            }
            if (panels != null)
                for (int i = 0; i < panels.Length; i++)
                    if (panels[i] != null) panels[i].Init();
        }

        public static void ResetAllCars()
        {
            for (int i = 0; i < All.Count; i++) All[i].ResetCar();
        }

        public void ResetCar()
        {
            if (body == null) return;
            bool wasKin = body.isKinematic;
            body.isKinematic = true;
            body.transform.SetPositionAndRotation(startPos, startRot);
            body.velocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
            body.isKinematic = wasKin;
            steerNow = 0f;
            if (panels != null)
                for (int i = 0; i < panels.Length; i++)
                    if (panels[i] != null) panels[i].CloseNow();
        }

        /// <summary>True while a hand holds the key fob for this car.</summary>
        public bool KeyHeld(VRHand hand)
        {
            return hand != null && hand.held != null && hand.held.kind == GrabKind.CarKey;
        }

        public void Tick(float dt)
        {
            Drive(dt);
            UpdateWheels();
            if (panels != null)
                for (int i = 0; i < panels.Length; i++)
                    if (panels[i] != null) panels[i].Tick(dt);

            if (body == null || body.isKinematic) return;
            // Safety respawn: fell out of the room, or rolled on its roof and stopped.
            if (transform.position.y < -3f)
            {
                ResetCar();
                return;
            }
            if (Vector3.Dot(transform.up, Vector3.up) < 0.15f && body.velocity.sqrMagnitude < 0.6f && Time.time - lastHitTime > 1.2f)
                ResetCar();
        }

        void Drive(float dt)
        {
            if (body == null) return;
            VRHand l = VRHand.Left, r = VRHand.Right;
            VRHand keyHand = null;
            if (KeyHeld(l)) keyHand = l;
            else if (KeyHeld(r)) keyHand = r;
            bool driving = keyHand != null;

            float throttle = 0f, steerIn = 0f;
            if (driving)
            {
                // Left hand trigger = throttle (the key is normally held in the left hand).
                // Right hand = steering: trigger steers right, grip (when the hand is empty) steers left,
                // right thumbstick X gives analog steering on top.
                if (l != null && l.tracked) throttle = TriggerAxis(l);
                if (r != null && r.tracked)
                {
                    steerIn = r.stick.x;
                    if (keyHand == l)
                        steerIn += TriggerAxis(r) - (r.held == null ? GripAxis(r) : 0f);
                    else
                        steerIn += (r.primaryDown ? 0.4f : 0f) - (r.secondaryDown ? 0.4f : 0f);
                }
            }
            steerIn = Mathf.Clamp(steerIn, -1f, 1f);

            float speed = body.velocity.magnitude;
            float steerLimit = maxSteer * Mathf.Lerp(1f, 0.42f, Mathf.Clamp01(speed / topSpeed));
            steerNow = Mathf.MoveTowards(steerNow, steerIn * steerLimit, dt * 140f);

            float motor = 0f, brake = 0f;
            if (driving)
            {
                float tq = maxMotorTorque * Mathf.Clamp01(1.15f - speed / topSpeed);
                motor = throttle * tq;
                if (throttle < 0.03f) brake = 70f;      // engine braking when the trigger is released
            }
            else
            {
                brake = maxBrakeTorque;                 // parking brake / handbrake
            }

            for (int i = 0; i < wheels.Length; i++)
            {
                WheelCollider w = wheels[i];
                if (w == null) continue;
                bool front = i < 2;
                w.steerAngle = front ? steerNow : 0f;
                w.motorTorque = front ? 0f : motor * 0.5f;
                w.brakeTorque = brake;
            }

            if (speed > 0.5f)
                body.AddForce(-transform.up * (downforce * speed * speed), ForceMode.Force);
        }

        static float TriggerAxis(VRHand h)
        {
            return Mathf.Clamp01((h.triggerValue - 0.12f) / 0.78f);
        }

        static float GripAxis(VRHand h)
        {
            return Mathf.Clamp01((h.gripValue - 0.30f) / 0.60f);
        }

        void UpdateWheels()
        {
            for (int i = 0; i < wheels.Length; i++)
            {
                WheelCollider w = wheels[i];
                Transform v = wheelVisuals[i];
                if (w == null || v == null) continue;
                w.GetWorldPose(out Vector3 pos, out Quaternion rot);
                v.SetPositionAndRotation(pos, rot * wheelBaseRot[i]);
            }
        }

        /// <summary>Called by GunController when a bullet ray hits any collider that belongs to this car.</summary>
        public void OnShot(RaycastHit hit, Vector3 dir, GunSpec spec)
        {
            lastHitTime = Time.time;
            hitCount++;

            float impulse = 480f;
            if (spec != null)
            {
                if (spec.kind == GunKind.Shotgun) impulse = 420f * Mathf.Max(1, spec.pellets);
                else if (spec.kind == GunKind.Rifle) impulse = 190f;
            }
            if (body != null && dir.sqrMagnitude > 1e-6f)
                body.AddForceAtPosition(dir.normalized * impulse, hit.point, ForceMode.Impulse);

            bool tire = hit.collider.gameObject.layer == Layers.CarProbe;
            if (tire)
            {
                Sfx.PlayVar(Sfx.Thock, hit.point, 0.9f, 0.9f, 0.08f);
            }
            else
            {
                Fx.BulletHole(hit);
                Sfx.PlayVar(Sfx.Ding, hit.point, 0.85f, Random.Range(0.55f, 0.85f), 0.10f);
                Sfx.PlayVar(Sfx.Thock, hit.point, 0.75f, 1.05f, 0.06f);
            }

            // A hit on a door, the hood or the engine cover pops it open for a few seconds.
            CarPanel panel = hit.collider.GetComponentInParent<CarPanel>();
            if (panel != null) panel.Open();
        }
    }
}
