using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;
using UnityEngine.Rendering;
using UnityEngine.XR;

namespace GunRange
{
    /// <summary>
    /// The only object in the scene: builds the player rig, the range, guns and hands at start-up,
    /// then drives everything in a fixed order every frame.
    /// </summary>
    public class GameBootstrap : MonoBehaviour
    {
        public static GameBootstrap Instance;
        public Camera cam;
        public VRHand left, right;

        Transform playerRoot;
        CharacterController playerCc;
        readonly List<XRInputSubsystem> xrSubs = new List<XRInputSubsystem>();
        bool originFixed;
        float originTryUntil;
        int frames;
        bool probeRedone;

        void Awake()
        {
            Instance = this;

            // Materials / shaders / sounds / effects first (everything else depends on them).
            MatLib.Init();
            Sfx.Init(transform);
            Fx.Init(transform);
            Casings.Init(transform);

            Application.targetFrameRate = 72;
            QualitySettings.vSyncCount = 0;
            QualitySettings.realtimeReflectionProbes = true;
            // Wheel bullet probes never touch physics bodies (raycasts still hit them).
            for (int i = 0; i < 16; i++) if (i != Layers.CarProbe) Physics.IgnoreLayerCollision(Layers.CarProbe, i, true);
            QualitySettings.pixelLightCount = 6;
            QualitySettings.shadowDistance = 26f;
            QualitySettings.shadowResolution = ShadowResolution.Medium;
            QualitySettings.antiAliasing = 2;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.13f, 0.14f, 0.17f);
            RenderSettings.fog = false;
            RenderSettings.skybox = null;

            BuildPlayer();
            RangeBuilder.Build(transform);

            originTryUntil = Time.time + 4f;
        }

        void BuildPlayer()
        {
            playerRoot = new GameObject("Player").transform;
            playerRoot.SetParent(transform, false);
            playerRoot.gameObject.layer = Layers.Hand;
            playerCc = playerRoot.gameObject.AddComponent<CharacterController>();
            playerCc.height = 1.60f;
            playerCc.radius = 0.28f;
            playerCc.center = new Vector3(0f, 0.85f, 0f);
            playerCc.stepOffset = 0.30f;
            playerCc.slopeLimit = 45f;
            playerCc.skinWidth = 0.03f;

            GameObject camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            camGo.transform.SetParent(playerRoot, false);
            camGo.transform.localPosition = new Vector3(0f, 1.6f, 0f);
            cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.02f, 0.02f, 0.03f);
            cam.nearClipPlane = 0.03f;
            cam.farClipPlane = 70f;
            cam.fieldOfView = 90f;
            cam.allowMSAA = true;
            camGo.AddComponent<AudioListener>();

            TrackedPoseDriver tpd = camGo.AddComponent<TrackedPoseDriver>();
            tpd.positionInput = new InputActionProperty(new InputAction("HeadPosition", InputActionType.Value, "<XRHMD>/centerEyePosition", null, null, "Vector3"));
            tpd.rotationInput = new InputActionProperty(new InputAction("HeadRotation", InputActionType.Value, "<XRHMD>/centerEyeRotation", null, null, "Quaternion"));
            tpd.trackingType = TrackedPoseDriver.TrackingType.RotationAndPosition;
            tpd.updateType = TrackedPoseDriver.UpdateType.UpdateAndBeforeRender;

            left = MakeHand("LeftHand", 0);
            right = MakeHand("RightHand", 1);
        }

        VRHand MakeHand(string name, int index)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(playerRoot, false);
            VRHand h = go.AddComponent<VRHand>();
            h.Init(index);
            return h;
        }

        void FixTrackingOrigin()
        {
            if (originFixed || Time.time > originTryUntil) return;
            xrSubs.Clear();
            SubsystemManager.GetSubsystems(xrSubs);
            for (int i = 0; i < xrSubs.Count; i++)
            {
                if (xrSubs[i] != null && xrSubs[i].running)
                {
                    if (xrSubs[i].TrySetTrackingOriginMode(TrackingOriginModeFlags.Floor)) originFixed = true;
                }
            }
        }

        void Update()
        {
            float dt = Time.deltaTime;
            if (dt > 0.1f) dt = 0.1f;
            FixTrackingOrigin();
            UpdateLocomotion(dt);

            // 1. hands read input / tracking and move
            left.TickInput(dt);
            right.TickInput(dt);
            // 2. hands grab, release, carry magazines and shells
            left.TickInteraction(dt);
            right.TickInteraction(dt);
            // 3. guns follow the firing hand (recoil included), run the trigger and all moving parts
            for (int i = 0; i < GunController.All.Count; i++) GunController.All[i].Tick(dt);
            // 3b. the car: drive-by-key inputs, WheelColliders, panels
            for (int i = 0; i < CarController.All.Count; i++) CarController.All[i].Tick(dt);
            // 4. support hands follow the gun, fingers and haptics update
            left.TickPost(dt);
            right.TickPost(dt);
            Fx.Update();

            frames++;
            if (!probeRedone && frames == 4)
            {
                probeRedone = true;
                RangeBuilder.ReRenderProbe();
            }
        }

        /// <summary>Smooth walk on the left stick, 30 degree snap turn on the right stick (off while driving the car).</summary>
        void UpdateLocomotion(float dt)
        {
            if (playerCc == null || cam == null) return;
            Vector2 mv = (left != null && left.tracked) ? left.stick : Vector2.zero;
            if (mv.magnitude < 0.15f) mv = Vector2.zero;
            float yaw = cam.transform.eulerAngles.y;
            Vector3 move = Quaternion.Euler(0f, yaw, 0f) * new Vector3(mv.x, 0f, mv.y);
            if (move.sqrMagnitude > 1f) move.Normalize();
            Vector3 v = move * 2.2f;
            v.y = -1.5f;
            playerCc.Move(v * dt);

            bool driving = (left != null && left.held != null && left.held.kind == GrabKind.CarKey) ||
                           (right != null && right.held != null && right.held.kind == GrabKind.CarKey);
            if (!driving && right != null && right.tracked && (right.stickLeftDown || right.stickRightDown))
            {
                Vector3 head = cam.transform.position;
                playerRoot.RotateAround(head, Vector3.up, right.stickLeftDown ? -30f : 30f);
            }
        }

        void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus)
            {
                if (left != null) left.ForceRelease();
                if (right != null) right.ForceRelease();
            }
        }
    }
}
