using UnityEngine;

namespace GunRange
{
    /// <summary>
    /// All sound effects are synthesised at start-up as PCM clips, so the project needs no audio assets.
    /// </summary>
    public static class Sfx
    {
        const int SR = 22050;
        public static AudioClip ShotPistol, ShotRifle, ShotShotgun, ShotHeavyPistol, ShotRevolver, ShotSmg, ShotSniper, ShotMG, DryFire, SlideRack, BoltRack, MagOut, MagIn, ShellInsert, ShellDrop, CasingTink, Ding, Thock, PopperFall, Beep, Click, PumpBack, HullDrop, SelectorClick, HitScore;

        static AudioSource[] pool;
        static int next;
        static bool inited;

        public static void Init(Transform parent)
        {
            if (inited) return;
            inited = true;

            ShotPistol = NoiseBurst("ShotPistol", 0.34f, 0.050f, 165f, 0.80f, 1.15f, 0.55f, 101);
            ShotRifle = NoiseBurst("ShotRifle", 0.30f, 0.036f, 115f, 0.65f, 0.95f, 0.82f, 202);
            ShotShotgun = NoiseBurst("ShotShotgun", 0.60f, 0.115f, 78f, 1.0f, 1.05f, 0.34f, 303);
            ShotHeavyPistol = NoiseBurst("ShotHeavyPistol", 0.40f, 0.060f, 130f, 0.95f, 1.0f, 0.62f, 606);
            ShotRevolver = NoiseBurst("ShotRevolver", 0.50f, 0.085f, 95f, 1.0f, 1.05f, 0.55f, 505);
            ShotSmg = NoiseBurst("ShotSmg", 0.22f, 0.028f, 200f, 0.60f, 0.85f, 0.90f, 707);
            ShotSniper = NoiseBurst("ShotSniper", 0.85f, 0.160f, 70f, 1.0f, 1.10f, 0.75f, 808);
            ShotMG = NoiseBurst("ShotMG", 0.42f, 0.055f, 85f, 1.0f, 0.95f, 0.60f, 909);
            DryFire = Clicks("DryFire", 0.05f, 2600f, 0.006f, 0.8f, 404);
            MagOut = Mix("MagOut", 0.13f, Clicks("a", 0.09f, 1500f, 0.008f, 0.55f, 11), Clicks("b", 0.09f, 900f, 0.03f, 0.8f, 12));
            MagIn = Mix("MagIn", 0.16f, Clicks("a", 0.16f, 700f, 0.022f, 0.95f, 13), Clicks("b", 0.16f, 2400f, 0.005f, 0.6f, 14));
            ShellInsert = Mix("ShellInsert", 0.14f, Clicks("a", 0.14f, 600f, 0.018f, 0.9f, 15), Clicks("b", 0.14f, 1900f, 0.005f, 0.5f, 16));
            Click = Clicks("Click", 0.045f, 2100f, 0.005f, 0.75f, 17);
            SelectorClick = Clicks("SelectorClick", 0.06f, 1700f, 0.007f, 0.8f, 18);
            SlideRack = TwoClicks("SlideRack", 0.07f, 1400f, 0.012f, 0.9f, 2600f, 0.005f, 0.8f, 19);
            BoltRack = TwoClicks("BoltRack", 0.085f, 800f, 0.016f, 1.0f, 1700f, 0.007f, 0.85f, 20);
            PumpBack = TwoClicks("PumpBack", 0.075f, 700f, 0.018f, 1.0f, 1500f, 0.008f, 0.75f, 21);
            CasingTink = Tink("CasingTink", 0.22f, 2450f, 3720f, 0.035f, 22);
            HullDrop = Clicks("HullDrop", 0.09f, 420f, 0.02f, 0.6f, 23);
            ShellDrop = Clicks("ShellDrop", 0.07f, 1300f, 0.01f, 0.5f, 24);
            Ding = Tink("Ding", 1.1f, 760f, 1490f, 0.30f, 25);
            HitScore = Tink("HitScore", 0.35f, 1180f, 1870f, 0.09f, 26);
            Thock = NoiseBurst("Thock", 0.14f, 0.022f, 210f, 0.35f, 0.9f, 0.22f, 27);
            PopperFall = NoiseBurst("PopperFall", 0.35f, 0.07f, 70f, 1.0f, 0.5f, 0.12f, 28);
            Beep = Tone("Beep", 0.15f, 880f, 0.17f, 29);

            GameObject root = new GameObject("SfxPool");
            if (parent != null) root.transform.SetParent(parent, false);
            pool = new AudioSource[16];
            for (int i = 0; i < pool.Length; i++)
            {
                GameObject go = new GameObject("Audio" + i);
                go.transform.SetParent(root.transform, false);
                AudioSource a = go.AddComponent<AudioSource>();
                a.playOnAwake = false;
                a.spatialBlend = 1f;
                a.dopplerLevel = 0f;
                a.rolloffMode = AudioRolloffMode.Linear;
                a.minDistance = 1.5f;
                a.maxDistance = 45f;
                a.spread = 20f;
                pool[i] = a;
            }
        }

        public static void Play(AudioClip clip, Vector3 pos, float vol = 1f, float pitch = 1f)
        {
            if (clip == null || pool == null) return;
            AudioSource a = pool[next];
            next = (next + 1) % pool.Length;
            a.transform.position = pos;
            a.clip = clip;
            a.volume = Mathf.Clamp01(vol);
            a.pitch = pitch;
            a.Play();
        }

        public static void PlayVar(AudioClip clip, Vector3 pos, float vol, float pitch, float pitchVar)
        {
            Play(clip, pos, vol, pitch + Random.Range(-pitchVar, pitchVar));
        }

        // ------------------------------------------------------------ synthesis

        static AudioClip Make(string name, float[] data)
        {
            AudioClip clip = AudioClip.Create(name, data.Length, 1, SR, false);
            clip.SetData(data, 0);
            return clip;
        }

        static float[] Rand(int seed, int count)
        {
            float[] r = new float[count];
            System.Random rng = new System.Random(seed);
            for (int i = 0; i < count; i++)
            {
                float v = (float)(rng.NextDouble() * 2.0 - 1.0);
                if ((i & 1) == 0) v *= 0.85f;
                r[i] = v;
            }
            return r;
        }

        /// <summary>Gunshot: low-passed noise crack + decaying low thump.</summary>
        public static AudioClip NoiseBurst(string name, float dur, float decay, float lowFreq, float lowAmp, float noiseAmp, float brightness, int seed)
        {
            int n = (int)(SR * dur);
            float[] d = new float[n];
            float[] noise = Rand(seed, n);
            float lp = 0f, lp2 = 0f, phase = 0f, phase2 = 0f;
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)SR;
                float env = Mathf.Exp(-t / decay);
                float b = Mathf.Lerp(brightness, brightness * 0.35f, Mathf.Clamp01(t / (decay * 2.5f)));
                lp += (noise[i] - lp) * b;
                lp2 += (lp - lp2) * 0.5f;
                float f = lowFreq * (1f - 0.55f * Mathf.Clamp01(t / dur));
                phase += 2f * Mathf.PI * f / SR;
                phase2 += 2f * Mathf.PI * f * 0.5f / SR;
                float attack = Mathf.Clamp01(t / 0.0012f);
                float body = (Mathf.Sin(phase) * 0.75f + Mathf.Sin(phase2) * 0.45f) * Mathf.Exp(-t / (decay * 1.15f));
                float tail = lp2 * Mathf.Exp(-t / (decay * 2.2f)) * 0.35f;
                float s = (lp2 * noiseAmp + body * lowAmp + tail) * env * attack;
                d[i] = Mathf.Clamp(s, -1f, 1f);
            }
            // small fade out to avoid clicks
            int fade = Mathf.Min(n, 400);
            for (int i = 0; i < fade; i++) d[n - 1 - i] *= i / (float)fade;
            return Make(name, d);
        }

        static void AddClick(float[] d, float start, float freq, float decay, float amp, int seed)
        {
            int s0 = (int)(start * SR);
            int len = Mathf.Min(d.Length - s0, (int)(decay * 9f * SR) + 8);
            if (len <= 0) return;
            float[] noise = Rand(seed, len);
            float lp = 0f, phase = start * freq * Mathf.PI * 2f;
            for (int i = 0; i < len; i++)
            {
                float t = i / (float)SR;
                float env = Mathf.Exp(-t / decay) * Mathf.Clamp01(t / 0.0006f);
                lp += (noise[i] - lp) * 0.75f;
                phase += 2f * Mathf.PI * freq / SR;
                float s = (lp * 0.55f + Mathf.Sin(phase) * 0.65f) * env * amp;
                d[s0 + i] = Mathf.Clamp(d[s0 + i] + s, -1f, 1f);
            }
        }

        public static AudioClip Clicks(string name, float dur, float freq, float decay, float amp, int seed)
        {
            int n = (int)(SR * dur);
            float[] d = new float[n];
            AddClick(d, 0f, freq, decay, amp, seed);
            return Make(name, d);
        }

        public static AudioClip TwoClicks(string name, float dur, float f1, float dec1, float amp1, float f2, float dec2, float amp2, int seed)
        {
            int n = (int)(SR * dur);
            float[] d = new float[n];
            AddClick(d, 0f, f1, dec1, amp1, seed);
            AddClick(d, dur * 0.55f, f2, dec2, amp2, seed + 7);
            return Make(name, d);
        }

        public static AudioClip Tink(string name, float dur, float f1, float f2, float decay, int seed)
        {
            int n = (int)(SR * dur);
            float[] d = new float[n];
            float p1 = 0f, p2 = 0.7f, p3 = 1.9f;
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)SR;
                float env = Mathf.Exp(-t / decay) * Mathf.Clamp01(t / 0.0015f);
                p1 += 2f * Mathf.PI * f1 / SR;
                p2 += 2f * Mathf.PI * f2 / SR;
                p3 += 2f * Mathf.PI * (f2 * 1.62f) / SR;
                float ring = Mathf.Sin(p1) * 0.6f + Mathf.Sin(p2) * 0.35f + Mathf.Sin(p3) * 0.2f * Mathf.Exp(-t / (decay * 0.4f));
                float fm = 1f + 0.15f * Mathf.Sin(p3 * 0.5f);
                d[i] = Mathf.Clamp(ring * env * fm * 0.8f, -1f, 1f);
            }
            int fade = Mathf.Min(n, 300);
            for (int i = 0; i < fade; i++) d[n - 1 - i] *= i / (float)fade;
            return Make(name, d);
        }

        public static AudioClip Tone(string name, float dur, float freq, float amp, int seed)
        {
            int n = (int)(SR * dur);
            float[] d = new float[n];
            float phase = 0f;
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)SR;
                float env = Mathf.Clamp01(t / 0.004f) * Mathf.Clamp01((dur - t) / 0.02f);
                phase += 2f * Mathf.PI * freq / SR;
                d[i] = Mathf.Sin(phase) * env * amp;
            }
            return Make(name, d);
        }

        static AudioClip Mix(string name, float dur, AudioClip a, AudioClip b)
        {
            int n = (int)(SR * dur);
            float[] da = new float[Mathf.Max(1, a.samples * a.channels)], db = new float[Mathf.Max(1, b.samples * b.channels)];
            a.GetData(da, 0); b.GetData(db, 0);
            float[] d = new float[n];
            for (int i = 0; i < n; i++)
            {
                float s = 0f;
                if (i < da.Length) s += da[i];
                if (i < db.Length) s += db[i];
                d[i] = Mathf.Clamp(s, -1f, 1f);
            }
            return Make(name, d);
        }
    }
}
