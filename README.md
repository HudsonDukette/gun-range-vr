# Gun Range VR - Meta Quest 3

Repo: **https://github.com/HudsonDukette/gun-range-vr**

A Unity VR shooting range with realistic gun handling, a drivable sports car in an open car bay, and
a few reactive targets. Everything is built from code: no paid assets, no downloaded models, no audio files.
The 32 real guns, the hands, the car, the room, the targets, the PBR materials, the textures and every sound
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
| Pick up a gun | Touch any part of a gun on the armory rack with your hand and squeeze the grip button: the gun snaps into the shooting grip of that hand. Works with the left hand or the right hand, for all 32 guns | Close the hand (fist) while touching the gun |
| Hold / pick up a magazine, shell, car key | Grip button near the object | Close the hand (fist) at the object |
| Fire | Trigger | Curl the index finger |
| Drop / put back | Release grip, or B / Y. Released near its own rack slot, the gun snaps back onto the rack. Released anywhere else it falls onto the floor and can be picked up again | Open the hand |
| Magazine out / revolver reload / cycle the bolt rifle | A / X while holding a gun. On an empty chamber it releases the slide or bolt; with no magazine in a select-fire gun it changes the fire mode. Revolvers refill the cylinder with A / X. Bolt-action sniper rifles chamber the next round with A / X or by pulling the bolt handle | Push the magazine release or bolt catch |
| Insert magazine | Carry a spare magazine to the magazine well (it snaps in when close and aligned) | Same |
| Slide / bolt release when locked back | A / X, or push the slide stop / bolt catch with the other hand | Push the button with the other hand |
| Rack the pistol slide / bolt / charging handle | Grip it with the other hand, pull fully back, release | Same |
| Pump the shotgun | Grip the fore-end, pull back, push forward | Same |
| Load the shotgun | Grab a red shell, push its tip into the loading port under the receiver, then pump once | Same |
| Fire selector (AUTO / SEMI / 3-BURST) | Push the selector lever on the left side, or A / X when no magazine is in. Only guns with more than one real mode have a selector (M4, AK-47, SCAR-L, AUG, G36C, MP5, Uzi, Vector, P90, Thompson M1A1, M16A4, FAMAS F1) | Push the selector lever |
| **Drive the car** | Grab the **CAR KEY** fob on the bench. Left trigger = gas. Right trigger = steer right, right grip (empty hand) = steer left, right thumbstick = analog steering. Release the key to brake. | Close the hand on the key fob; same triggers/stick while controllers are on |
| Push the car | Walk into it or push it with your hands | Same |
| Reset targets, score, holes, car | Push the blue pad on the bench | Same |

The gun displays show chamber + magazine/tube count and the fire mode or a lock warning. The score board above
the shooting line shows score, best, hits/shots and accuracy.

## 5. What is in the range

**Guns: 32 real firearms, all built in code. Every one has a metal PBR body with a clear coat, a real muzzle
marker, a working trigger, a moving action (slide, bolt, bolt handle, charging handle, pump or revolver hammer)
and its own magazine / cylinder / belt box with the real capacity.**

| Section | Gun | Class detail | Caliber | Capacity | Fire mode(s) |
|---|---|---|---|---|---|
| PISTOLS | Beretta 92FS | semi-auto | 9x19 | 15 | SEMI |
| PISTOLS | Glock 17 | semi-auto, polymer frame | 9x19 | 17 | SEMI |
| PISTOLS | M1911 | semi-auto, wood grips | .45 ACP | 7 | SEMI |
| PISTOLS | SIG Sauer P226 | semi-auto | 9x19 | 15 | SEMI |
| PISTOLS | Desert Eagle | semi-auto, chrome | .50 AE | 9 | SEMI |
| PISTOLS | Walther PPK | semi-auto, compact | 7.65mm | 7 | SEMI |
| REVOLVERS | Colt Python | double action, vent rib | .357 Magnum | 6 | SEMI (DA) |
| REVOLVERS | S&W Model 29 | double action | .44 Magnum | 6 | SEMI (DA) |
| REVOLVERS | Ruger Super Redhawk | double action, stainless | .454 Casull | 6 | SEMI (DA) |
| SMG | H&K MP5 | closed bolt, charging handle | 9x19 | 30 | SEMI / AUTO |
| SMG | Uzi | open bolt, grip magazine | 9x19 | 32 | SEMI / AUTO |
| SMG | KRISS Vector | Super V, .45 | .45 ACP | 13 | SEMI / AUTO |
| SMG | FN P90 | bullpup, top magazine | 5.7x28 | 50 | SEMI / AUTO |
| SMG | Thompson M1A1 | wood stock, box magazine | .45 ACP | 30 | SEMI / AUTO |
| RIFLES | M4 Carbine | carbine | 5.56x45 | 30 | AUTO / SEMI |
| RIFLES | AK-47 | wood furniture, curved magazine | 7.62x39 | 30 | SEMI / AUTO |
| RIFLES | SCAR-L | tan polymer | 5.56x45 | 30 | SEMI / AUTO |
| RIFLES | Steyr AUG | bullpup, integrated scope | 5.56x45 | 30 | SEMI / AUTO |
| RIFLES | H&K G36C | short carbine | 5.56x45 | 30 | SEMI / AUTO |
| RIFLES | M16A4 | fixed stock, carry handle, burst | 5.56x45 | 30 | SEMI / 3-BURST |
| RIFLES | FAMAS F1 | bullpup, carry handle, burst | 5.56x45 | 25 | SEMI / 3-BURST |
| SHOTGUNS | Remington 870 | pump, 8-pellet buckshot | 12 gauge | 6 tube | PUMP |
| SHOTGUNS | Mossberg 500 | pump, tang safety | 12 gauge | 5 tube | PUMP |
| SHOTGUNS | Benelli M4 | semi-auto, ghost ring sights | 12 gauge | 7 tube | SEMI |
| SHOTGUNS | SPAS-12 | semi-auto, heat shield, carry handle | 12 gauge | 8 tube | SEMI |
| SNIPERS | Barrett M82 | semi-auto, .50, big brake | .50 BMG | 10 | SEMI |
| SNIPERS | Accuracy International AWM | bolt action, olive thumbhole stock | .338 Lapua | 5 | BOLT |
| SNIPERS | Remington M24 | bolt action | 7.62x51 | 5 | BOLT |
| SNIPERS | Dragunov SVD | semi-auto, scope, skeleton wood stock | 7.62x54R | 10 | SEMI |
| MACHINE GUNS | M249 SAW | belt box, bipod, carry handle | 5.56x45 | 100 belt | AUTO |
| MACHINE GUNS | PKM | belt box, bipod, wood stock | 7.62x54R | 100 belt | AUTO |
| MACHINE GUNS | M60 | belt box, bipod, carry handle | 7.62x51 | 100 belt | AUTO |

Sounds fit the class: pistol, heavy pistol, revolver, SMG, rifle, shotgun, sniper and machine gun each have
their own synthesised shot sound.

**Where the guns are: the armory wall.** The racks stand on the back wall behind the shooting bench (z = -3.4,
x -6.6..4.9). Turn around from the start point to see them. Seven boards, one per class, in this order from
left to right: PISTOLS (6), REVOLVERS (3), SMG (5), RIFLES (7), SHOTGUNS (4), SNIPERS (4), MACHINE GUNS (3).
Every section has a sign above it with its name and gun count, a shelf, side posts and dividers between the
slots, and a small name plate under every gun. All 32 guns start upright on their rack (muzzle up, side to the
room) as kinematic bodies, so none of them float or fall. Walk up to the racks, touch any gun and squeeze the
grip button: it snaps into the shooting grip of that hand (left or right). Squeeze the grip again (or press
B / Y): if your hand is near that gun's own slot it snaps back onto its rack; anywhere else the gun becomes a
free physics body, falls to the floor and can be picked up again. The rack boards, shelves and posts are solid
colliders, so you cannot walk through the armory.

The bench still has the 12 gauge shell tray, spare 9 mm and 5.56 magazines, the blue reset pad and the CAR KEY.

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
    Guns/GunModels.cs            the first three guns (92FS, 870, M4), magazines, shells + shared part helpers
    Guns/ArmoryCore.cs           armory builder helpers, the 6 pistols and 3 revolvers
    Guns/ArmorySmg.cs            5 submachine guns
    Guns/ArmoryRifles.cs         6 assault rifles
    Guns/ArmoryHeavy.cs          3 shotguns, 4 sniper rifles, 3 machine guns
    Guns/Casings.cs              ejected brass / hulls
    Range/Targets.cs             score state, poppers, gongs, paper target, reset pad, HUD
    Range/RangeBuilder.cs        room, car bay, bench, lights, reflection probe, armory racks, ammo, car, key fob, targets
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
  `VRHand.FindTouchedGun`. If pickup feels too easy or too hard, change `bestD` there. Racked guns are
  kinematic and do not move when touched. A dropped (free) gun can be pushed by a hand without pressing grip.
- **Armory look and performance**: the 29 new guns are built from parametric code models (bar, cylinder,
  frustum primitives). They follow each real gun's layout and parts, but they are not CAD-accurate copies, and
  nobody has seen them in a headset yet. 32 guns add about 500 mesh objects with colliders; if the Quest frame
  rate drops, the first thing to cut is the reflection probe resolution or the number of parts per gun.
- **Magazine fit**: a spare magazine fits any gun of the same action kind (pistol magazine into pistols,
  rifle-shaped magazine into rifles / SMGs / machine guns) unless both magazines carry the same gun id. So the
  bench spare 9 mm magazines fit any pistol, and the bench 5.56 magazines fit any rifle-class gun.
- **Revolvers** have no detachable magazine; A / X refills the 6-round cylinder. **Bolt-action rifles** (AWM,
  M24) need the bolt handle pulled back and released, or A / X, after every shot. **Semi-auto shotguns**
  (Benelli M4, SPAS-12) cycle by themselves; the two pump shotguns use the fore-end. Machine guns are
  AUTO only and feed from a 100-round belt box that can be removed with the magazine release.
- **Walking and turning**: walk 2.2 m/s, smooth turn 110 deg/s at full stick. Both are constants at the top of
  `GameBootstrap.cs`. Snap turn is 30 degrees per stick flick.
- **Hand tracking** needs the two hand-tracking OpenXR features enabled. It only takes over when both
  controllers are idle/off; controllers always win when they are tracked.
- **Rendering**: built-in render pipeline, one real-time reflection probe rendered at start and again after
  4 frames. If the paint or metal looks flat on the device, check that the ReflectionProbe object is active and
  `QualitySettings.realtimeReflectionProbes` is on (the script sets it).
