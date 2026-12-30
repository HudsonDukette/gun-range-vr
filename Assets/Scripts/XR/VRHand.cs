using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.XR;
using UnityEngine.XR.Hands;

namespace GunRange
{
    /// <summary>
    /// One VR hand. Works with Quest Touch controllers (grip / trigger / buttons + haptics) and
    /// falls back to XR Hands hand tracking (joint-derived curls + pinch) when the controllers are idle.
    /// The hand root is the palm centre. Local axes: +X = thumb side (mirrored for the left hand),
    /// +Y = fingers, +Z = back of the hand; the palm faces -Z and fingers curl with -X rotation.
    /// </summary>
    public class VRHand : MonoBehaviour
    {
        public static VRHand Left, Right;

        public int handIndex;                       // 0 = left, 1 = right
        public bool isRight { get { return handIndex == 1; } }

        [HideInInspector] public GrabPoint held;
        public bool tracked;
        public bool usingHandTracking;
        public float gripValue, triggerValue;
        public Vector2 stick;
        public bool stickLeftDown, stickRightDown;
        public bool gripHeld, gripDown, gripUp, primaryDown, secondaryDown, menuDown;
        public Vector3 Velocity { get; private set; }
        public Vector3 AngularVelocity { get; private set; }
        public Vector3 Position { get { return transform.position; } }
        public Quaternion Rotation { get { return transform.rotation; } }

        // ------------------------------------------------------------ devices / tracking
        XRController controller;
        Vector3Control cPos; QuaternionControl cRot; AxisControl cGrip, cTrigger;
        ButtonControl cPrimary, cSecondary, cMenu, cIsTracked;
        Vector2Control cStick;
        bool prevStickL, prevStickR;
        float ctrlGrip, ctrlTrigger; Vector3 ctrlPos; Quaternion ctrlRot; bool ctrlValid;

        XRHandSubsystem handSub;
        float handsFreshTime = -10f;
        int handSubFlags;                           // last UpdateSuccessFlags (int cast)
        bool htValid;
        float htFist, htIndex;
        readonly float[] htCurl = new float[5];
        float nextSubSearch;
        static readonly List<XRHandSubsystem> subBuffer = new List<XRHandSubsystem>();

        // ------------------------------------------------------------ finger rig
        readonly Transform[][] joints = new Transform[5][];
        const int FingerCount = 5;
        static readonly float[][] Len =
        {
            new[] { 0.034f, 0.030f, 0.024f },   // thumb
            new[] { 0.040f, 0.025f, 0.021f },   // index
            new[] { 0.044f, 0.028f, 0.022f },   // middle
            new[] { 0.040f, 0.026f, 0.021f },   // ring
            new[] { 0.032f, 0.020f, 0.018f }    // pinky
        };
        static readonly float[] Rad = { 0.0105f, 0.0095f, 0.0100f, 0.0095f, 0.0085f };
        // Right-hand canonical rig: thumb at +X; the left hand is mirrored across X.
        static readonly Vector3[] BasePos =
        {
            new Vector3(0.036f, 0.006f, -0.006f),
            new Vector3(0.030f, 0.040f, 0f),
            new Vector3(0.010f, 0.044f, 0f),
            new Vector3(-0.010f, 0.042f, 0f),
            new Vector3(-0.028f, 0.036f, 0f)
        };
        readonly float[] curl = new float[5];
        readonly float[] curlTarget = new float[5];
        bool mirrored;
        float thumbZ;

        // ------------------------------------------------------------ state
        bool prevHeldGrip;
        bool hadPrevPose; Vector3 prevPos; Quaternion prevRot;

        static Material gloveMat, padMat;
        static bool matsReady;
        static readonly Material[] fingerMats = new Material[2];
        static readonly Quaternion PalmFromCtrlRight = Quaternion.LookRotation(Vector3.right, Vector3.forward);
        static readonly Quaternion PalmFromCtrlLeft = Quaternion.LookRotation(Vector3.left, Vector3.forward);
        static readonly Vector3 PalmOffset = new Vector3(0f, 0.004f, 0.030f);
        static readonly List<GrabPoint> candidates = new List<GrabPoint>();
        static readonly List<float> candidateScores = new List<float>();

        // ------------------------------------------------------------ setup

        public void Init(int index)
        {
            handIndex = index;
            mirrored = index == 0;
            if (isRight) Right = this; else Left = this;
            if (!matsReady)
            {
                matsReady = true;
                gloveMat = MatLib.Pbr("GloveFabric", new Color(0.10f, 0.11f, 0.135f), 0.0f, 0.30f);
                padMat = MatLib.Pbr("GlovePad", new Color(0.035f, 0.035f, 0.04f), 0.0f, 0.44f);
            }
            fingerMats[0] = gloveMat;
            fingerMats[1] = padMat;
            thumbZ = mirrored ? 50f : -50f;
            BuildRig();
            for (int f = 0; f < FingerCount; f++) curl[f] = 0.12f;
            ApplyFingers();
        }

        void BuildRig()
        {
            Rigidbody rb = gameObject.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;
            rb.mass = 0.5f;

            PartMesh palm = new PartMesh { useCoat = false, mirrored = mirrored };
            palm.Bar(new Vector3(0.002f, -0.050f, 0f), new Vector3(0.002f, 0.040f, 0f), 0.080f, 0.030f, 0.012f, Vector3.forward);
            palm.Sphere(new Vector3(0.031f, 0.006f, -0.006f), 0.018f, 10, 6);
            palm.Cylinder(new Vector3(0f, -0.090f, 0f), new Vector3(0.002f, -0.042f, 0f), 0.027f, Vector3.forward, 12);
            palm.Box(new Vector3(0f, 0.032f, -0.0165f), new Vector3(0.070f, 0.022f, 0.004f));  // palm pad
            PartFactory.Create("Palm", transform, palm, gloveMat, null, true);

            for (int f = 0; f < FingerCount; f++)
            {
                joints[f] = new Transform[3];
                Vector3 basePos = BasePos[f];
                if (mirrored) basePos.x = -basePos.x;
                Transform parent = transform;
                for (int j = 0; j < 3; j++)
                {
                    float len = Len[f][j];
                    float r = Rad[f];
                    PartMesh seg = new PartMesh { useCoat = false };
                    seg.Cylinder(new Vector3(0f, -r * 0.2f, 0f), new Vector3(0f, len, 0f), r, Vector3.forward, 10);
                    seg.Sphere(new Vector3(0f, len, 0f), r, 10, 6);
                    seg.Sphere(new Vector3(0f, 0f, 0f), r, 10, 6);
                    GameObject go = PartFactory.Create("F" + f + "_" + j, parent, seg, j == 2 ? padMat : gloveMat, null, false);
                    if (j == 0) go.transform.localPosition = basePos;
                    else go.transform.localPosition = new Vector3(0f, Len[f][j - 1], 0f);
                    go.transform.localRotation = Quaternion.identity;
                    CapsuleCollider cc = go.AddComponent<CapsuleCollider>();
                    cc.direction = 1;
                    cc.radius = r * 0.96f;
                    cc.height = len + r * 1.6f;
                    cc.center = new Vector3(0f, len * 0.5f, 0f);
                    joints[f][j] = go.transform;
                    parent = go.transform;
                }
            }
            PartFactory.SetLayer(gameObject, Layers.Hand);
        }

        // ------------------------------------------------------------ ticking

        /// <summary>Reads devices / hand tracking and places the hand root. Called first every frame.</summary>
        public void TickInput(float dt)
        {
            gripDown = gripUp = primaryDown = secondaryDown = menuDown = stickLeftDown = stickRightDown = false;
            ReadController();
            ReadHandTracking();
            usingHandTracking = !ctrlValid && htValid;

            if (!ctrlValid && !htValid)
            {
                tracked = false;
                if (prevHeldGrip) { gripUp = true; prevHeldGrip = false; }
                gripHeld = false; gripValue = 0f; triggerValue = 0f; stick = Vector2.zero;
                hadPrevPose = false;
                Velocity = Vector3.zero; AngularVelocity = Vector3.zero;
                return;
            }
            tracked = true;

            Vector3 newPos; Quaternion newRot; float gv, tv;
            if (usingHandTracking)
            {
                newPos = htPalmPos; newRot = htPalmRot;
                gv = htFist; tv = htIndex;
            }
            else
            {
                newPos = ctrlPos + ctrlRot * PalmOffset;
                newRot = ctrlRot * (isRight ? PalmFromCtrlRight : PalmFromCtrlLeft);
                gv = ctrlGrip; tv = ctrlTrigger;
            }
            transform.SetPositionAndRotation(newPos, newRot);

            if (hadPrevPose && dt > 1e-5f)
            {
                Vector3 v = (newPos - prevPos) / dt;
                if (v.magnitude > 12f) v = v.normalized * 12f;
                Velocity = Vector3.Lerp(Velocity, v, 0.55f);
                Quaternion dq = newRot * Quaternion.Inverse(prevRot);
                Vector3 e = dq.eulerAngles;
                e = new Vector3(Mathf.DeltaAngle(0f, e.x), Mathf.DeltaAngle(0f, e.y), Mathf.DeltaAngle(0f, e.z)) * Mathf.Deg2Rad / dt;
                if (e.magnitude > 25f) e = e.normalized * 25f;
                AngularVelocity = Vector3.Lerp(AngularVelocity, e, 0.5f);
            }
            else
            {
                Velocity = Vector3.zero; AngularVelocity = Vector3.zero;
            }
            prevPos = newPos; prevRot = newRot; hadPrevPose = true;

            gripValue = Mathf.Clamp01(gv);
            triggerValue = Mathf.Clamp01(tv);

            // Grip with hysteresis. Controller: squeeze axis. Hand tracking: middle/ring/pinky fist.
            bool nowHeld;
            if (prevHeldGrip) nowHeld = usingHandTracking ? gripValue > 0.55f : gripValue > 0.35f;
            else nowHeld = usingHandTracking ? gripValue > 0.72f : gripValue > 0.62f;
            if (nowHeld && !prevHeldGrip) gripDown = true;
            if (!nowHeld && prevHeldGrip) gripUp = true;
            prevHeldGrip = nowHeld;
            gripHeld = nowHeld;
        }

        void CacheControls()
        {
            cPos = null; cRot = null; cGrip = null; cTrigger = null;
            cPrimary = null; cSecondary = null; cMenu = null; cIsTracked = null;
            if (controller == null) return;
            cPos = controller.TryGetChildControl<Vector3Control>("devicePosition");
            cRot = controller.TryGetChildControl<QuaternionControl>("deviceRotation");
            cGrip = controller.TryGetChildControl<AxisControl>("grip");
            cTrigger = controller.TryGetChildControl<AxisControl>("trigger");
            cPrimary = controller.TryGetChildControl<ButtonControl>("primaryButton");
            cSecondary = controller.TryGetChildControl<ButtonControl>("secondaryButton");
            cMenu = controller.TryGetChildControl<ButtonControl>("menuButton");
            cIsTracked = controller.TryGetChildControl<ButtonControl>("isTracked");
            cStick = controller.TryGetChildControl<Vector2Control>("primary2DAxis");
        }

        void ReadController()
        {
            if (controller == null || !controller.added)
            {
                controller = isRight ? XRController.rightHand : XRController.leftHand;
                if (controller != null) CacheControls();
            }
            if (controller == null || !controller.added || cPos == null || cRot == null)
            {
                ctrlValid = false;
                return;
            }
            bool trackedNow = cIsTracked == null || cIsTracked.isPressed;
            if (!trackedNow)
            {
                ctrlValid = false;
                stick = Vector2.zero;
                prevStickL = prevStickR = false;
                return;
            }
            ctrlPos = cPos.ReadValue();
            ctrlRot = cRot.ReadValue();
            ctrlGrip = cGrip != null ? cGrip.ReadValue() : 0f;
            ctrlTrigger = cTrigger != null ? cTrigger.ReadValue() : 0f;
            // Ignore the zero pose some runtimes report while tracking is lost.
            if (ctrlPos.sqrMagnitude < 1e-8f && ctrlRot.x == 0f && ctrlRot.y == 0f && ctrlRot.z == 0f && ctrlRot.w == 0f)
            {
                ctrlValid = false;
                return;
            }
            ctrlValid = true;
            if (cPrimary != null && cPrimary.wasPressedThisFrame) primaryDown = true;
            if (cSecondary != null && cSecondary.wasPressedThisFrame) secondaryDown = true;
            if (cMenu != null && cMenu.wasPressedThisFrame) menuDown = true;

            Vector2 st = cStick != null ? cStick.ReadValue() : Vector2.zero;
            stick = st;
            bool sl = st.x < -0.62f, sr = st.x > 0.62f;
            if (sl && !prevStickL) stickLeftDown = true;
            if (sr && !prevStickR) stickRightDown = true;
            prevStickL = sl; prevStickR = sr;
        }

        Vector3 htPalmPos; Quaternion htPalmRot;

        void FindHandSubsystem()
        {
            if (handSub != null && handSub.running) return;
            subBuffer.Clear();
            SubsystemManager.GetSubsystems(subBuffer);
            for (int i = 0; i < subBuffer.Count; i++)
            {
                if (subBuffer[i] != null)
                {
                    handSub = subBuffer[i];
                    handSub.updatedHands -= OnHandsUpdated;
                    handSub.updatedHands += OnHandsUpdated;
                    return;
                }
            }
        }

        void OnHandsUpdated(XRHandSubsystem subsystem, XRHandSubsystem.UpdateSuccessFlags flags, XRHandSubsystem.UpdateType type)
        {
            if (flags != XRHandSubsystem.UpdateSuccessFlags.None)
            {
                handsFreshTime = Time.time;
                handSubFlags = (int)flags;
            }
        }

        void ReadHandTracking()
        {
            htValid = false;
            if (handSub == null && Time.time >= nextSubSearch)
            {
                nextSubSearch = Time.time + 1f;
                FindHandSubsystem();
            }
            if (handSub == null || !handSub.running) return;
            if (Time.time - handsFreshTime > 0.3f) return;
            int needed = isRight ? (int)XRHandSubsystem.UpdateSuccessFlags.RightHandJoints : (int)XRHandSubsystem.UpdateSuccessFlags.LeftHandJoints;
            if ((handSubFlags & needed) == 0) return;
            XRHand h = isRight ? handSub.rightHand : handSub.leftHand;
            if (!h.isTracked) return;

            Pose wrist, palm, indexProx, indexTip, middleProx, middleTip, ringProx, ringTip, littleProx, littleTip, thumbTip;
            if (!h.GetJoint(XRHandJointID.Wrist).TryGetPose(out wrist)) return;
            if (!h.GetJoint(XRHandJointID.Palm).TryGetPose(out palm)) return;
            if (!h.GetJoint(XRHandJointID.IndexProximal).TryGetPose(out indexProx)) return;
            if (!h.GetJoint(XRHandJointID.IndexTip).TryGetPose(out indexTip)) return;
            if (!h.GetJoint(XRHandJointID.MiddleProximal).TryGetPose(out middleProx)) return;
            if (!h.GetJoint(XRHandJointID.MiddleTip).TryGetPose(out middleTip)) return;
            if (!h.GetJoint(XRHandJointID.RingProximal).TryGetPose(out ringProx)) return;
            if (!h.GetJoint(XRHandJointID.RingTip).TryGetPose(out ringTip)) return;
            if (!h.GetJoint(XRHandJointID.LittleProximal).TryGetPose(out littleProx)) return;
            if (!h.GetJoint(XRHandJointID.LittleTip).TryGetPose(out littleTip)) return;
            if (!h.GetJoint(XRHandJointID.ThumbTip).TryGetPose(out thumbTip)) return;

            Vector3 w = wrist.position, p = palm.position;
            Vector3 y = (middleProx.position - w).normalized;
            Vector3 kx = isRight ? (indexProx.position - littleProx.position) : (littleProx.position - indexProx.position);
            Vector3 x = kx - y * Vector3.Dot(kx, y);
            if (x.sqrMagnitude < 1e-8f || y.sqrMagnitude < 1e-8f) return;
            x.Normalize();
            Vector3 z = Vector3.Cross(x, y).normalized;
            htPalmPos = p + y * 0.005f;
            htPalmRot = Quaternion.LookRotation(z, y);

            // Curl estimates from fingertip-to-wrist distance versus the straight-chain length.
            htCurl[1] = CurlEstimate(w, indexProx.position, indexTip.position, indexProx.position - w);
            htCurl[2] = CurlEstimate(w, middleProx.position, middleTip.position, middleProx.position - w);
            htCurl[3] = CurlEstimate(w, ringProx.position, ringTip.position, ringProx.position - w);
            htCurl[4] = CurlEstimate(w, littleProx.position, littleTip.position, littleProx.position - w);
            Vector3 td = thumbTip.position - w;
            float tStraight = 0.095f;
            htCurl[0] = Mathf.Clamp01((0.98f - td.magnitude / tStraight) / 0.34f) * 0.9f + 0.05f;

            htIndex = Mathf.Clamp01((htCurl[1] - 0.12f) / 0.62f);
            htFist = Mathf.Clamp01((htCurl[2] + htCurl[3] + htCurl[4]) / 3f);
            htValid = true;
        }

        static float CurlEstimate(Vector3 wrist, Vector3 prox, Vector3 tip, Vector3 proxDir)
        {
            float baseLen = (prox - wrist).magnitude;
            float straight = baseLen + 0.085f;
            float ratio = (tip - wrist).magnitude / Mathf.Max(0.02f, straight);
            return Mathf.Clamp01((0.98f - ratio) / 0.40f);
        }

        /// <summary>Grab / release / carry / drive logic. Called after TickInput, before gun ticks.</summary>
        public void TickInteraction(float dt)
        {
            if (!tracked)
            {
                if (held != null) ReleaseHeld(true);
                return;
            }

            if (held != null)
            {
                // Release on grip-up or the secondary (B / Y) button.
                if (gripUp || secondaryDown) ReleaseHeld(true);
            }

            if (held == null)
            {
                if (gripDown) TryGrab();
                return;
            }

            GrabPoint gp = held;
            switch (gp.kind)
            {
                case GrabKind.Grip:
                case GrabKind.SupportGrip:
                    // The gun reads our pose in its own Tick (recoil included).
                    break;

                case GrabKind.Pump:
                case GrabKind.ChargingHandle:
                case GrabKind.Slide:
                    // The gun converts our hand motion into part travel.
                    break;

                case GrabKind.Magazine:
                    {
                        gp.FollowHand(handIndex, Position, Rotation);
                        GunMagazine mag = gp.magItem;
                        if (mag != null && mag.seatedIn == null)
                        {
                            for (int i = 0; i < GunController.All.Count; i++)
                            {
                                GunController gun = GunController.All[i];
                                if (!gun.CanAcceptMagazine(mag)) continue;
                                if (!gun.gameObject.activeInHierarchy) continue;
                                Vector3 delta = mag.transform.position - gun.magWell.position;
                                if (delta.sqrMagnitude > 0.075f * 0.075f) continue;
                                if (Vector3.Dot(mag.transform.up, gun.magWell.up) < 0.65f) continue;
                                ReleaseHeld(false);
                                gun.InsertMagazine(mag);
                                Haptic(0.55f, 0.08f);
                                return;
                            }
                        }
                        break;
                    }

                case GrabKind.CarKey:
                    gp.FollowHand(handIndex, Position, Rotation);
                    break;

                case GrabKind.Shell:
                    {
                        gp.FollowHand(handIndex, Position, Rotation);
                        ShellItem si = gp.shellItem;
                        if (si != null)
                        {
                            Vector3 tip = si.transform.position + si.transform.forward * si.length;
                            for (int i = 0; i < GunController.All.Count; i++)
                            {
                                GunController gun = GunController.All[i];
                                if (gun.TryLoadShell(tip, this))
                                {
                                    held = null;
                                    gp.EndHold(handIndex);
                                    Object.Destroy(si.gameObject);
                                    return;
                                }
                            }
                        }
                        break;
                    }
            }

            if (held != null && held.kind == GrabKind.Grip && primaryDown && held.gun != null)
                held.gun.OnPrimary(this);
        }

        void TryGrab()
        {
            Vector3 p = Position;
            // Use a point a little toward the fingers: that is where objects are actually picked up.
            Vector3 reach = p + Rotation * new Vector3(0f, 0.045f, 0f);

            // A gun that the hand touches (anywhere on the gun) is picked up by its shooting grip.
            GunController touched = FindTouchedGun(p, reach);
            if (touched != null)
            {
                if (TryBeginHold(touched.grip))
                {
                    Haptic(0.2f, 0.04f);
                    return;
                }
            }

            candidates.Clear();
            candidateScores.Clear();
            for (int i = 0; i < GrabPoint.All.Count; i++)
            {
                GrabPoint gp = GrabPoint.All[i];
                if (gp == null || gp.Engaged) continue;
                if ((gp.handMask & (1 << handIndex)) == 0) continue;
                Vector3 gpos = gp.transform.position;
                float d = Mathf.Min((gpos - p).magnitude, (gpos - reach).magnitude);
                if (d > gp.radius) continue;
                float score = gp.priority * 0.05f - d / gp.radius;
                candidates.Add(gp);
                candidateScores.Add(score);
            }
            // Highest score first.
            for (int a = 0; a < candidates.Count - 1; a++)
            {
                for (int b = a + 1; b < candidates.Count; b++)
                {
                    if (candidateScores[b] > candidateScores[a])
                    {
                        float ts = candidateScores[a]; candidateScores[a] = candidateScores[b]; candidateScores[b] = ts;
                        GrabPoint tg = candidates[a]; candidates[a] = candidates[b]; candidates[b] = tg;
                    }
                }
            }
            for (int i = 0; i < candidates.Count; i++)
            {
                if (TryBeginHold(candidates[i])) break;
            }
        }

        /// <summary>The gun whose body touches the hand (palm or finger point) most closely; null if none.</summary>
        GunController FindTouchedGun(Vector3 p, Vector3 reach)
        {
            GunController best = null;
            float bestD = 0.075f;
            for (int i = 0; i < GunController.All.Count; i++)
            {
                GunController g = GunController.All[i];
                if (g == null || g.grip == null || g.heldBy != null || g.grip.Engaged) continue;
                if (!g.gameObject.activeInHierarchy) continue;
                Collider[] cols = g.GetComponentsInChildren<Collider>();
                for (int c = 0; c < cols.Length; c++)
                {
                    Collider col = cols[c];
                    if (col == null || !col.enabled) continue;
                    float d = (col.ClosestPoint(p) - p).magnitude;
                    float d2 = (col.ClosestPoint(reach) - reach).magnitude;
                    if (d2 < d) d = d2;
                    if (d < bestD) { bestD = d; best = g; }
                }
            }
            return best;
        }

        bool TryBeginHold(GrabPoint gp)
        {
            if (gp.Engaged || gp.gun != null && !gp.gun.CanGrab(gp, this)) return false;

            bool isButton = gp.kind == GrabKind.ButtonMagRelease || gp.kind == GrabKind.ButtonActionRelease || gp.kind == GrabKind.ButtonSelector || gp.kind == GrabKind.ButtonRangeReset;
            if (isButton)
            {
                if (gp.gun != null) gp.gun.PressButton(gp.kind, this);
                else if (gp.rangeButton != null) gp.rangeButton.Press(this);
                return true;
            }

            if (gp.kind == GrabKind.Magazine && gp.magItem != null && gp.gun == null && gp.magItem.seatedIn != null)
                return false;

            // Let the gun update its state before the offset is recorded (kinematic swaps, detach).
            if (gp.gun != null) gp.gun.OnGrabbed(gp, this);
            else if (gp.kind == GrabKind.Magazine && gp.magItem != null) gp.magItem.SetPhysics(false);
            else if (gp.kind == GrabKind.Shell && gp.shellItem != null) gp.shellItem.SetPhysics(false);
            else if (gp.kind == GrabKind.CarKey && gp.carKey != null) gp.carKey.SetPhysics(false);

            if (!gp.BeginHold(this, Position, Rotation)) return false;
            held = gp;
            return true;
        }

        void ReleaseHeld(bool notifyGun)
        {
            GrabPoint gp = held;
            held = null;
            if (gp == null) return;
            gp.EndHold(handIndex);
            if (gp.kind == GrabKind.Magazine && gp.magItem != null && gp.magItem.seatedIn == null)
            {
                gp.magItem.SetPhysics(true);
                if (gp.magItem.rb != null)
                {
                    gp.magItem.rb.velocity = Velocity * 0.6f;
                    gp.magItem.rb.angularVelocity = Random.insideUnitSphere * 2f;
                }
            }
            else if (gp.kind == GrabKind.Shell && gp.shellItem != null)
            {
                gp.shellItem.SetPhysics(true);
                if (gp.shellItem.rb != null) gp.shellItem.rb.velocity = Velocity * 0.5f;
            }
            else if (gp.kind == GrabKind.CarKey && gp.carKey != null)
            {
                gp.carKey.SetPhysics(true);
                if (gp.carKey.rb != null) gp.carKey.rb.velocity = Velocity * 0.4f;
            }
            if (notifyGun && gp.gun != null) gp.gun.OnHandReleased(this, gp);
        }

        public void ForceRelease()
        {
            if (held != null) ReleaseHeld(true);
        }

        /// <summary>Called after the gun ticks: support-grip hands follow the gun, fingers and haptics update.</summary>
        public void TickPost(float dt)
        {
            if (held != null && held.kind == GrabKind.SupportGrip)
            {
                held.GetHandPose(handIndex, out Vector3 hp, out Quaternion hr);
                transform.SetPositionAndRotation(hp, hr);
                Velocity = Vector3.zero; AngularVelocity = Vector3.zero;
            }
            UpdateCurls(dt);
            ApplyFingers();
        }

        // ------------------------------------------------------------ fingers

        void UpdateCurls(float dt)
        {
            float[] target = curlTarget;
            if (held == null)
            {
                target[0] = 0.12f;
                float g = usingHandTracking ? 0f : Mathf.Clamp01(gripValue);
                float t = usingHandTracking ? 0f : Mathf.Clamp01(triggerValue);
                target[1] = Mathf.Lerp(0.08f, 0.35f, g) + 0.25f * t;
                target[2] = Mathf.Lerp(0.10f, 0.92f, g);
                target[3] = Mathf.Lerp(0.12f, 0.95f, g);
                target[4] = Mathf.Lerp(0.15f, 0.95f, g);
            }
            else
            {
                switch (held.kind)
                {
                    case GrabKind.Grip:
                        {
                            float t = Mathf.Clamp01((triggerValue - 0.08f) / 0.80f);
                            target[0] = 0.42f;
                            target[1] = Mathf.Lerp(0.16f, 1.0f, t);
                            target[2] = 1.0f; target[3] = 1.0f; target[4] = 1.0f;
                            break;
                        }
                    case GrabKind.SupportGrip:
                        target[0] = 0.55f; target[1] = 0.93f; target[2] = 1.0f; target[3] = 1.0f; target[4] = 1.0f;
                        break;
                    case GrabKind.Pump:
                        target[0] = 0.62f; target[1] = 0.92f; target[2] = 0.96f; target[3] = 0.96f; target[4] = 0.96f;
                        break;
                    default:
                        target[0] = 0.70f; target[1] = 0.95f; target[2] = 0.98f; target[3] = 0.98f; target[4] = 0.98f;
                        break;
                }
            }

            for (int f = 0; f < FingerCount; f++)
            {
                float tf = target[f];
                // Let real tracked joints win when hand tracking is the active source (trigger index stays live).
                if (usingHandTracking && tracked && !(held != null && held.kind == GrabKind.Grip && f == 1))
                    tf = htCurl[f];
                curl[f] = Mathf.MoveTowards(curl[f], Mathf.Clamp01(tf), dt * 16f);
            }
        }

        void ApplyFingers()
        {
            for (int f = 1; f < FingerCount; f++)
            {
                float c = curl[f];
                joints[f][0].localRotation = Quaternion.Euler(-c * 80f, 0f, 0f);
                joints[f][1].localRotation = Quaternion.Euler(-c * 98f, 0f, 0f);
                joints[f][2].localRotation = Quaternion.Euler(-c * 62f, 0f, 0f);
            }
            float tc = curl[0];
            joints[0][0].localRotation = Quaternion.Euler(-10f - tc * 30f, 0f, thumbZ * (1f - 0.55f * tc));
            joints[0][1].localRotation = Quaternion.Euler(-tc * 40f, 0f, 0f);
            joints[0][2].localRotation = Quaternion.Euler(-tc * 46f, 0f, 0f);
        }

        // ------------------------------------------------------------ haptics

        public void Haptic(float amplitude, float duration)
        {
            XRControllerWithRumble rumble = controller as XRControllerWithRumble;
            if (rumble != null && rumble.added) rumble.SendImpulse(Mathf.Clamp01(amplitude), Mathf.Max(0.01f, duration));
        }
    }
}
