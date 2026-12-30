# Gun Range VR - Meta Quest 3

Repo: **https://github.com/HudsonDukette/gun-range-vr**

A Unity VR shooting range with realistic gun handling, a drivable sports car in an open car bay, and
a few reactive targets. Everything is built from code: no paid assets, no downloaded models, no audio files.
The three guns, the hands, the car, the room, the targets, the PBR materials, the textures and every sound
are generated when the app starts.

> **Status:** the scripts were compile-checked against API stubs only. The project has **not** been opened in
> Unity yet, and **no APK has been built or tested on a headset yet**. Follow the steps below on the Windows PC
> to produce and install the APK.

## 1. Clone and open (Windows)

```powershell
git clone https://github.com/HudsonDukette/gun-range-vr.git
```

Then, once: install **Unity Hub** (https://unity.com/download) and in Hub install **Unity 6000.0.64f1 LTS**
with the **Android Build Support** module, including **Android SDK & NDK Tools** and **OpenJDK**.
Sign in to Hub with a free Unity Personal licence. No other SDK or JDK is needed.

In Unity Hub: **Add > Add project from disk** > pick the cloned `gun-range-vr` folder > open it with **6000.0.64f1**.
The first import takes a few minutes (packages resolve from `Packages/manifest.json`:
Input System 1.20.2, XR Plug-in Management 4.7.0, OpenXR 1.19.1, XR Hands 1.10.0, XR Interaction Toolkit 3.7.0).
If Unity asks "Enable the new Input System backends?" click **Yes**.

## 2. Build the APK (one menu click)

In the Unity menu bar click: **GunRange > Build Quest 3 APK (setup + build)**.

The script does all of this for you:

- creates `Assets/Scenes/GunRange.unity` with the single `GameBootstrap` object,
- sets the package name `com.hudson.gunrangevr`, ARM64 only, IL2CPP, Vulkan, Linear colour, min Android 10 (API 29),
- switches the platform to Android,
- enables the **OpenXR** loader for Android and turns on the Quest features
  (Meta Quest Support, Oculus Touch Controller Profile, Meta Quest Touch Plus Controller Profile,
  Hand Tracking Subsystem, Meta Hand Tracking Aim) and Multi-view rendering,
- builds the APK to **`Builds/GunRangeVR_Quest3.apk`**
  (full path: `<folder you cloned into>\Builds\GunRangeVR_Quest3.apk`).

With the setup done you can rebuild any time with just **GunRange > Build Quest 3 APK (setup + build)**.
Command line version (optional):

```
"C:\Program Files\Unity\Hub\Editor\6000.0.64f1\Editor\Unity.exe" -batchmode -quit -projectPath "<folder you cloned into>" -executeMethod GunRange.EditorTools.GunRangeBuild.BuildFromCommandLine -logFile "<folder you cloned into>\Builds\build.log"
```

### If the automatic setup stops (manual fallback, about 2 minutes)

1. **Edit > Project Settings > XR Plug-in Management** > Android tab: tick **OpenXR**. Restart the Editor if asked.
2. On the **OpenXR** tab (still Android) tick: **Meta Quest Support** (gear icon > tick **Quest 3** as target device),
   **Oculus Touch Controller Profile**, **Meta Quest Touch Plus Controller Profile**,
   **Hand Tracking Subsystem**, **Meta Hand Tracking Aim**.
3. **File > Build Profiles** (or Build Settings): platform **Android**, then **Build**.
   Save as `Builds\GunRangeVR_Quest3.apk`.
4. If the Console says the active input handling is wrong: Project Settings > Player > Other Settings >
   Active Input Handling = **Input System Package (New)**, then restart the Editor.

## 3. Install on the Quest 3

1. Put the Quest 3 in **Developer Mode** (Meta Horizon phone app > headset > Headset settings > Developer Mode).
2. Connect the Quest 3 to the PC by USB-C and accept **Allow USB debugging** in the headset.
3. Install with **SideQuest** (drag `Builds\GunRangeVR_Quest3.apk` into the SideQuest window) or with ADB:

   ```
   adb devices
   adb install -r "<folder you cloned into>\Builds\GunRangeVR_Quest3.apk"
   ```
4. In the headset: **Library > Unknown Sources > Gun Range VR**.

## 4. Controls

| Action | Quest Touch controller | Hand tracking |
|---|---|---|
| Walk | Left thumbstick (smooth, always on) | - |
| Turn | Right thumbstick (smooth, always on). Press the left controller menu button to switch to 30 degree snap turn (off while driving) | - |
| Pick up a gun | Touch any part of the gun with your hand and squeeze the grip button: the gun snaps into the shooting grip of that hand. Works with the left hand or the right hand, for all three guns | Close the hand (fist) while touching the gun |
| Hold / pick up a magazine, shell, car key | Grip button near the object | Close the hand (fist) at the object |
| Fire | Trigger | Curl the index finger |
| Drop | Release grip, or B / Y. A gun falls onto the bench or the floor and can be picked up again | Open the hand |
| Magazine out | A / X while holding a gun, or push the magazine release, or grab the magazine and pull | Push the magazine release, or pinch the magazine and pull |
| Insert magazine | Carry a spare magazine to the magazine well (it snaps in when close and aligned) | Same |
| Slide / bolt release when locked back | A / X, or push the slide stop / bolt catch with the other hand | Push the button with the other hand |
| Rack the pistol slide / rifle charging handle | Grip it with the other hand, pull fully back, release | Same |
| Pump the shotgun | Grip the fore-end, pull back, push forward | Same |
| Load the shotgun | Grab a red shell, push its tip into the loading port under the receiver, then pump once | Same |
| Rifle fire selector (AUTO / SEMI) | Push the selector lever on the left side, or A / X when no magazine is in | Push the selector lever |
| **Drive the car** | Grab the **CAR KEY** fob on the bench. Left trigger = gas. Right trigger = steer right, right grip (empty hand) = steer left, right thumbstick = analog steering. Release the key to brake. | Close the hand on the key fob; same triggers/stick while controllers are on |
| Push the car | Walk into it or push it with your hands | Same |
| Reset targets, score, holes, car | Push the blue pad on the bench | Same |

The gun displays show chamber + magazine/tube count and the fire mode or a lock warning. The score board above
the shooting line shows score, best, hits/shots and accuracy.

## 5. What is in the range

**Guns**
- **Pistol (M9 9 mm style)**: 15+1, semi-auto, slide cycles and locks back when empty, exposed hammer,
  open-top slide, barrel, guide rod, accessory rail, 3-dot sights, 15-round magazine.
- **Shotgun (M870 12 ga style pump)**: 6+1 tube, 8-pellet buckshot spread, wooden stock, vent rib barrel,
  shell tube, moving fore-end with bars, shell lifter, loading port, red 12 ga shells.
- **Rifle (M4 / AR-15 5.56 style)**: 30+1, full auto at 700 rpm (selector switches to SEMI), bolt carrier,
  charging handle, gas block and tube, handguard with rails, buffer tube and stock, 30-round magazine.

**All three guns start on the bench**, lying on their sides and spaced apart: shotgun on the left, pistol in the
middle, rifle on the right, muzzles pointing to your right and sights toward you. Walk up, touch any gun and
squeeze the grip button: it snaps into the shooting grip of that hand (left or right). Squeeze the grip again
(or press B / Y) to drop it; it falls onto the bench or the floor and can be picked up again.

**The car: a modern mid-engine sports coupe (candy red metallic, clear coat)**
- **Shape**: 4.5 m long, 1.96 m wide, 1.22 m high coupe. Sculpted body built from lofted cross-sections:
  low nose, wide front and rear fenders with wheel arches, side scallops along the doors, fastback cabin,
  ducktail lip spoiler, rear diffuser. Not a box: the body is one smooth lofted shell.
- **Parts, all modelled in code**: body shell, underbody, tinted glass greenhouse, painted roof, A-pillars,
  B-pillars, rear buttresses, two doors (with handles and side mirrors), hood with vents, engine cover with
  louvers, front splitter with fins, grille and side intakes with slats, LED headlights (two strips each side),
  full-width LED taillight bar with rear accents, diffuser fins, four chrome exhaust tips, side skirts and
  side scoops, interior: dashboard, instrument hood, centre screen, centre console, leather seats with tan
  inserts and headrests, leather steering wheel with three alloy spokes, rear view mirror.
- **Wheels**: four tires with a proper sidewall profile, 30 tread blocks each in two rows with a centre groove,
  10-spoke polished alloy rims with a deep lip, hub cap, brake disc and yellow caliper; every wheel spins,
  steers and follows its real suspension travel (WheelCollider + `GetWorldPose`).
- **Shine**: metallic paint (metallic 0.78, smoothness 0.86) with a clear-coat reflection pass, tinted glass
  shader with Fresnel reflections, polished alloy rims with clear coat, chrome exhausts, a real-time reflection
  probe over the whole room, ceiling light panels and two extra lights over the car bay.
- **Physics and colliders**: the car is a 1350 kg Rigidbody on 4 WheelColliders (springs, dampers, tire
  friction curves), rear-wheel drive, front-wheel steering, downforce at speed, parking brake when no hand holds
  the key. Colliders: body (nose, core, tail boxes), glass cabin, roof, pillars, both doors, hood (three fitted
  boxes), engine cover, arches, skirts, splitter, grille, interior parts, and a bullet-only sphere probe on
  each wheel. Every part of the car has a collider.
- **Moving parts**: wheels roll and steer, suspension compresses and rebounds when the car is hit, the body
  jolts from bullet impulse, and the doors, hood and engine cover **pop open for 6 seconds when shot**, then
  close again. The car can be pushed by hand or by walking into it.
- **Hits**: bullet holes on the paint and glass, metal "ding" + thud on metal, rubber thud on tires (no hole),
  impulse on the body of the car.
- **Where**: the room is wider now. The left half (x -10.7..-3.3) is the open car bay: floor markings, a
  CAR BAY sign, the car parked at about 7 m to the left of the shooting line, and a 15 m lane to drive down.
  The car resets to its parking spot when you press the blue pad, or by itself if it leaves the room or ends
  up on its roof.

**Targets**: 3 steel poppers that fall flat when hit and stand up again (lane 1, 6-10 m), a paper bullseye
scored by ring (lane 2, 8 m), 2 swinging steel gongs (lane 3, 12-15 m).

**Input and hands**: Quest Touch controllers (grip / trigger / buttons / thumbsticks + haptics) and a fallback
to hand tracking (XR Hands) when the controllers are idle. Palm + 5 fingers with 3 bones each, all with
colliders. Walking is always on: a CharacterController moves you smoothly on the left stick in the direction you
look; the right stick turns smoothly; the left menu button switches to 30 degree snap turn. Gravity and floor
collision keep you on the floor, and walls, the bench and the car are solid, so you cannot walk through them.

## 6. Project layout

```
Assets/
  Editor/GunRangeBuild.cs        menu + batch build, player settings, OpenXR setup
  Resources/Shaders/             ClearCoat, Additive, Decal, CarGlass (built-in pipeline shaders)
  Scripts/
    Core/GameBootstrap.cs        builds the player rig and range, walking, drives every frame
    Car/CarModels.cs             car materials, body loft, glass, panels, trim, interior, wheels, WheelColliders, key fob
    Car/CarController.cs         car drive logic, wheel visuals, panel hinges, key fob item, hit reactions
    Util/MeshBuilder.cs          mesh primitives: boxes, bars, cylinders, spheres, extrusion, loft, revolve
    Util/MaterialFactory.cs      PBR materials, clear-coat pass, procedural textures
    Util/Sfx.cs                  synthesised audio clips + 3D audio pool
    Util/Fx.cs                   muzzle flash, tracer, bullet holes
    XR/VRHand.cs                 tracking (controllers + XR Hands), finger rig, grab logic, haptics
    Guns/GunDefs.cs              enums, layers, moving parts, grab points, magazine/shell items, gun specs
    Guns/GunController.cs        trigger, fire modes, slide cycle, pump, charging handle, mags, recoil, hitscan
    Guns/GunModels.cs            the three guns and their parts, magazines and shells
    Guns/Casings.cs              ejected brass / hulls
    Range/Targets.cs             score state, poppers, gongs, paper target, reset pad, HUD
    Range/RangeBuilder.cs        room, car bay, bench, lights, reflection probe, guns, ammo, car, key fob, targets
Tools/CompileCheck/              dotnet stub project used to compile-check the scripts outside Unity (ignored by Unity)
```

## 7. Known limits / things to check on the device

- **Not tested in Unity or on a headset.** First build will show real numbers (hand poses, light levels, sound
  volumes, recoil feel, car tuning). Expect to tune a few constants: grip poses in `GunModels.cs`, recoil in the
  `GunSpec` blocks, car torque/brakes/springs at the top of `CarController.cs` and in `CarModels.Build`,
  light intensities in `RangeBuilder.cs`.
- **Car look**: the body is a lofted low-poly shell (about 16 cross-sections). It reads as a sleek mid-engine
  coupe, not a photoreal model. If a panel overlap or a wheel gap looks off, the numbers to adjust are the
  section table in `CarModels.BuildBody` and the track/axle constants at the top of `CarModels`.
- **Driving**: the car is remote-controlled from the key fob because the player cannot sit in it. Steering
  sensitivity, grip and top speed are untested on a device. Release the key (or press B/Y) to stop.
- **Gun pickup**: the gun grab uses "hand touches the gun collider + grip button" with a 7.5 cm reach in
  `VRHand.FindTouchedGun`. If pickup feels too easy or too hard, change `bestD` there. A hand that touches a
  gun on the bench without pressing grip will push the gun slightly, like a real object.
- **Walking and turning**: walk 2.2 m/s, smooth turn 110 deg/s at full stick. Both are constants at the top of
  `GameBootstrap.cs`. Snap turn is 30 degrees per stick flick.
- **Hand tracking** needs the two hand-tracking OpenXR features enabled. It only takes over when both
  controllers are idle/off; controllers always win when they are tracked.
- **Rendering**: built-in render pipeline, one real-time reflection probe rendered at start and again after
  4 frames. If the paint or metal looks flat on the device, check that the ReflectionProbe object is active and
  `QualitySettings.realtimeReflectionProbes` is on (the script sets it).
