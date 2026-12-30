using UnityEngine;
using UnityEngine.Rendering;

namespace GunRange
{
    /// <summary>
    /// Creates every material and procedural texture at runtime (no external assets).
    /// Built-in Standard shader gives metallic / smoothness PBR with reflection probe support.
    /// Polished metal parts get a second submesh with the GunRange/ClearCoat shader.
    /// </summary>
    public static class MatLib
    {
        // Guns
        public static Material BluedSteel, DarkSteel, StainlessSteel, Chrome, BlackAnodized, Polymer, GripRubber, Wood, DesertTan, OliveDrab, Brass, Copper, HullRed, HullBrass, SightGreen, SightOrange, RedDotGlow, MuzzleSteel;
        // Range
        public static Material Floor, Wall, WallDark, Ceiling, BenchTop, BenchFrame, TargetSteel, TargetOrange, TargetWhite, Paper, LaneLine, LightPanel, RedButton, GreenButton, BlackMatte, Cardboard, Foam, RangeYellow, GunRackSteel;
        // Shaders / VFX materials
        public static Material Coat, Flash, Glow, Tracer, Hole, TargetFace, Smoke;
        public static Shader ShaderStandard, ShaderCoat, ShaderAdditive, ShaderDecal;

        static bool inited;

        public static void Init()
        {
            if (inited) return;
            inited = true;

            ShaderStandard = Shader.Find("Standard");
            if (ShaderStandard == null) ShaderStandard = Shader.Find("Standard (Specular setup)");
            ShaderCoat = Resources.Load<Shader>("Shaders/ClearCoat");
            ShaderAdditive = Resources.Load<Shader>("Shaders/Additive");
            ShaderDecal = Resources.Load<Shader>("Shaders/Decal");
            if (ShaderCoat == null) ShaderCoat = Shader.Find("GunRange/ClearCoat");
            if (ShaderAdditive == null) ShaderAdditive = Shader.Find("GunRange/Additive");
            if (ShaderDecal == null) ShaderDecal = Shader.Find("GunRange/Decal");
            if (ShaderStandard == null)
            {
                Debug.LogError("[GunRange] Shader 'Standard' is not in this build. Using a fallback shader so the game can still start.");
                ShaderStandard = Shader.Find("Legacy Shaders/Diffuse");
                if (ShaderStandard == null) ShaderStandard = Shader.Find("Sprites/Default");
                if (ShaderStandard == null) ShaderStandard = Shader.Find("UI/Default");
                if (ShaderStandard == null) ShaderStandard = ShaderCoat;
                if (ShaderStandard == null) ShaderStandard = ShaderAdditive;
                if (ShaderStandard == null) ShaderStandard = ShaderDecal;
            }
            if (ShaderStandard == null) Debug.LogError("[GunRange] No usable shader was found. Materials will be skipped.");

            Texture2D wood = MakeWoodTexture();
            Texture2D concrete = MakeConcreteTexture();

            // ---------- Firearm materials ----------
            BluedSteel = Pbr("BluedSteel", new Color(0.30f, 0.32f, 0.38f), 1.0f, 0.76f);
            DarkSteel = Pbr("DarkSteel", new Color(0.19f, 0.20f, 0.22f), 1.0f, 0.56f);
            StainlessSteel = Pbr("StainlessSteel", new Color(0.70f, 0.71f, 0.74f), 1.0f, 0.70f);
            Chrome = Pbr("Chrome", new Color(0.88f, 0.89f, 0.92f), 1.0f, 0.90f);
            BlackAnodized = Pbr("BlackAnodized", new Color(0.115f, 0.12f, 0.13f), 0.92f, 0.58f);
            MuzzleSteel = Pbr("MuzzleSteel", new Color(0.10f, 0.10f, 0.11f), 1.0f, 0.45f);
            Polymer = Pbr("Polymer", new Color(0.05f, 0.052f, 0.056f), 0.0f, 0.34f);
            GripRubber = Pbr("GripRubber", new Color(0.035f, 0.035f, 0.038f), 0.0f, 0.22f);
            Wood = Pbr("Wood", new Color(0.52f, 0.30f, 0.14f), 0.0f, 0.55f);
            DesertTan = Pbr("DesertTan", new Color(0.55f, 0.47f, 0.34f), 0.1f, 0.35f);
            OliveDrab = Pbr("OliveDrab", new Color(0.24f, 0.27f, 0.18f), 0.1f, 0.36f);
            if (Wood != null)
            {
                Wood.mainTexture = wood;
                Wood.SetTextureScale("_MainTex", new Vector2(3.5f, 3.5f));
            }
            Brass = Pbr("Brass", new Color(0.90f, 0.66f, 0.24f), 1.0f, 0.82f);
            Copper = Pbr("Copper", new Color(0.90f, 0.50f, 0.32f), 1.0f, 0.80f);
            HullRed = Pbr("HullRed", new Color(0.58f, 0.05f, 0.04f), 0.0f, 0.50f);
            HullBrass = Pbr("HullBrass", new Color(0.86f, 0.66f, 0.25f), 1.0f, 0.85f);
            SightGreen = Emissive("SightGreen", new Color(0.25f, 0.95f, 0.35f), 2.2f);
            SightOrange = Emissive("SightOrange", new Color(1.0f, 0.45f, 0.05f), 2.4f);
            RedDotGlow = Emissive("RedDotGlow", new Color(1.0f, 0.08f, 0.05f), 4.0f);

            // ---------- Range materials ----------
            Floor = Pbr("Floor", new Color(0.42f, 0.43f, 0.45f), 0.0f, 0.28f);
            if (Floor != null)
            {
                Floor.mainTexture = concrete;
                Floor.SetTextureScale("_MainTex", new Vector2(10f, 12f));
            }
            Wall = Pbr("Wall", new Color(0.52f, 0.53f, 0.55f), 0.0f, 0.15f);
            WallDark = Pbr("WallDark", new Color(0.16f, 0.17f, 0.19f), 0.1f, 0.3f);
            Ceiling = Pbr("Ceiling", new Color(0.10f, 0.105f, 0.12f), 0.0f, 0.1f);
            BenchTop = Pbr("BenchTop", new Color(0.38f, 0.37f, 0.36f), 0.0f, 0.42f);
            BenchFrame = Pbr("BenchFrame", new Color(0.12f, 0.125f, 0.135f), 0.85f, 0.5f);
            TargetSteel = Pbr("TargetSteel", new Color(0.52f, 0.54f, 0.58f), 0.85f, 0.52f);
            TargetOrange = Pbr("TargetOrange", new Color(0.95f, 0.38f, 0.05f), 0.2f, 0.5f);
            TargetWhite = Pbr("TargetWhite", new Color(0.86f, 0.86f, 0.84f), 0.1f, 0.45f);
            Paper = Pbr("Paper", new Color(0.88f, 0.86f, 0.80f), 0.0f, 0.2f);
            LaneLine = Pbr("LaneLine", new Color(0.95f, 0.78f, 0.08f), 0.0f, 0.35f);
            BlackMatte = Pbr("BlackMatte", new Color(0.025f, 0.025f, 0.028f), 0.0f, 0.12f);
            Cardboard = Pbr("Cardboard", new Color(0.55f, 0.42f, 0.27f), 0.0f, 0.18f);
            Foam = Pbr("Foam", new Color(0.09f, 0.10f, 0.12f), 0.0f, 0.08f);
            RangeYellow = Pbr("RangeYellow", new Color(0.92f, 0.72f, 0.06f), 0.2f, 0.45f);
            GunRackSteel = Pbr("GunRackSteel", new Color(0.22f, 0.23f, 0.25f), 0.9f, 0.55f);
            LightPanel = Emissive("LightPanel", new Color(1.0f, 0.97f, 0.90f), 2.6f);
            RedButton = Emissive("RedButton", new Color(1.0f, 0.12f, 0.08f), 1.6f);
            GreenButton = Emissive("GreenButton", new Color(0.15f, 1.0f, 0.35f), 1.6f);

            // ---------- VFX / shader materials ----------
            Coat = NewMat(ShaderCoat != null ? ShaderCoat : ShaderStandard, "CoatPass");
            if (Coat != null)
            {
                Coat.SetColor("_Color", new Color(1f, 1f, 1f, 1f));
                Coat.SetFloat("_CoatStrength", 1.0f);
                Coat.SetFloat("_FresnelPower", 4.0f);
                Coat.SetFloat("_Reflectivity", 1.0f);
            }

            Texture2D flashTex = MakeFlashTexture();
            Flash = NewMat(ShaderAdditive != null ? ShaderAdditive : ShaderStandard, "MuzzleFlash");
            if (Flash != null)
            {
                Flash.mainTexture = flashTex;
                Flash.SetColor("_Color", new Color(1.0f, 0.72f, 0.35f, 1f));
                Flash.SetFloat("_Intensity", 3.0f);
            }

            Glow = NewMat(ShaderAdditive != null ? ShaderAdditive : ShaderStandard, "Glow");
            if (Glow != null)
            {
                Glow.mainTexture = MakeGlowTexture();
                Glow.SetColor("_Color", new Color(1.0f, 0.85f, 0.6f, 1f));
                Glow.SetFloat("_Intensity", 1.5f);
            }

            Tracer = NewMat(ShaderAdditive != null ? ShaderAdditive : ShaderStandard, "Tracer");
            if (Tracer != null)
            {
                Tracer.mainTexture = Texture2D.whiteTexture;
                Tracer.SetColor("_Color", new Color(1.0f, 0.82f, 0.5f, 1f));
                Tracer.SetFloat("_Intensity", 2.2f);
            }

            Hole = NewMat(ShaderDecal != null ? ShaderDecal : ShaderStandard, "BulletHole");
            if (Hole != null)
            {
                Hole.mainTexture = MakeHoleTexture();
                Hole.SetColor("_Color", new Color(0.02f, 0.02f, 0.02f, 0.95f));
            }

            TargetFace = NewMat(ShaderDecal != null ? ShaderDecal : ShaderStandard, "TargetFace");
            if (TargetFace != null)
            {
                TargetFace.mainTexture = MakeTargetTexture();
                TargetFace.SetColor("_Color", Color.white);
            }
        }

        static Material NewMat(Shader shader, string name)
        {
            if (shader == null)
            {
                Debug.LogError("[GunRange] Missing shader for material '" + name + "'. Material skipped.");
                return null;
            }
            Material m = new Material(shader);
            m.name = name;
            return m;
        }

        public static Material Pbr(string name, Color color, float metallic, float smoothness)
        {
            Material m = NewMat(ShaderStandard, name);
            if (m == null) return null;
            m.SetColor("_Color", color);
            m.SetFloat("_Metallic", metallic);
            m.SetFloat("_Glossiness", smoothness);
            m.enableInstancing = false;
            return m;
        }

        public static Material Emissive(string name, Color color, float intensity)
        {
            Material m = NewMat(ShaderStandard, name);
            if (m == null) return null;
            m.SetColor("_Color", color * 0.8f);
            m.SetFloat("_Metallic", 0.0f);
            m.SetFloat("_Glossiness", 0.7f);
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", color * intensity);
            m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            return m;
        }

        // ---------------------------------------------------------------- textures

        static Texture2D NewTex(int w, int h)
        {
            Texture2D t = new Texture2D(w, h, TextureFormat.RGBA32, true, false);
            t.wrapMode = TextureWrapMode.Repeat;
            t.filterMode = FilterMode.Bilinear;
            t.anisoLevel = 4;
            return t;
        }

        static float Hash(int x, int y, int seed)
        {
            int n = x * 374761393 + y * 668265263 + seed * 1442695040;
            n = (n ^ (n >> 13)) * 1274126177;
            n = n ^ (n >> 16);
            return (n & 0x7fffffff) / (float)0x7fffffff;
        }

        static float ValueNoise(float x, float y, int seed)
        {
            int xi = Mathf.FloorToInt(x), yi = Mathf.FloorToInt(y);
            float fx = x - xi, fy = y - yi;
            fx = fx * fx * (3f - 2f * fx); fy = fy * fy * (3f - 2f * fy);
            float a = Hash(xi, yi, seed), b = Hash(xi + 1, yi, seed), c = Hash(xi, yi + 1, seed), d = Hash(xi + 1, yi + 1, seed);
            return Mathf.Lerp(Mathf.Lerp(a, b, fx), Mathf.Lerp(c, d, fx), fy);
        }

        static Texture2D MakeWoodTexture()
        {
            int s = 256;
            Texture2D t = NewTex(s, s);
            Color[] px = new Color[s * s];
            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    float u = x / (float)s, v = y / (float)s;
                    float warp = ValueNoise(u * 3f, v * 9f, 3) * 0.6f + ValueNoise(u * 9f, v * 24f, 7) * 0.25f;
                    float grain = Mathf.Sin((v * 46f + warp * 7f) * Mathf.PI) * 0.5f + 0.5f;
                    float fine = ValueNoise(u * 80f, v * 7f, 11);
                    float k = Mathf.Clamp01(grain * 0.62f + fine * 0.25f + 0.12f);
                    Color dark = new Color(0.20f, 0.095f, 0.04f);
                    Color mid = new Color(0.55f, 0.30f, 0.13f);
                    Color light = new Color(0.74f, 0.48f, 0.24f);
                    Color c = k < 0.55f ? Color.Lerp(dark, mid, k / 0.55f) : Color.Lerp(mid, light, (k - 0.55f) / 0.45f);
                    c.a = 1f;
                    px[y * s + x] = c;
                }
            }
            t.SetPixels(px); t.Apply(true);
            return t;
        }

        static Texture2D MakeConcreteTexture()
        {
            int s = 256;
            Texture2D t = NewTex(s, s);
            Color[] px = new Color[s * s];
            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    float u = x / (float)s, v = y / (float)s;
                    float n = ValueNoise(u * 12f, v * 12f, 21) * 0.45f + ValueNoise(u * 40f, v * 40f, 22) * 0.3f + Hash(x, y, 23) * 0.12f;
                    float v1 = 0.62f + n * 0.38f;
                    px[y * s + x] = new Color(v1, v1, v1, 1f);
                }
            }
            t.SetPixels(px); t.Apply(true);
            return t;
        }

        static Texture2D MakeFlashTexture()
        {
            int s = 128;
            Texture2D t = NewTex(s, s);
            t.wrapMode = TextureWrapMode.Clamp;
            Color[] px = new Color[s * s];
            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    float u = (x + 0.5f) / s * 2f - 1f, v = (y + 0.5f) / s * 2f - 1f;
                    float r = Mathf.Sqrt(u * u + v * v);
                    float ang = Mathf.Atan2(v, u);
                    float core = Mathf.Clamp01(1f - r * 1.9f);
                    float spikes = Mathf.Pow(Mathf.Abs(Mathf.Cos(ang * 2f + 0.4f)), 6f) * Mathf.Clamp01(1f - r * 0.95f);
                    float a = Mathf.Clamp01(core * core * 1.3f + spikes * 0.9f);
                    Color c = Color.Lerp(new Color(1f, 0.55f, 0.2f), new Color(1f, 0.98f, 0.85f), Mathf.Clamp01(core * 1.6f));
                    px[y * s + x] = new Color(c.r, c.g, c.b, a);
                }
            }
            t.SetPixels(px); t.Apply(true);
            return t;
        }

        static Texture2D MakeGlowTexture()
        {
            int s = 64;
            Texture2D t = NewTex(s, s);
            t.wrapMode = TextureWrapMode.Clamp;
            Color[] px = new Color[s * s];
            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    float u = (x + 0.5f) / s * 2f - 1f, v = (y + 0.5f) / s * 2f - 1f;
                    float r = Mathf.Clamp01(Mathf.Sqrt(u * u + v * v));
                    float a = Mathf.Pow(1f - r, 2.2f);
                    px[y * s + x] = new Color(1f, 1f, 1f, a);
                }
            }
            t.SetPixels(px); t.Apply(true);
            return t;
        }

        static Texture2D MakeHoleTexture()
        {
            int s = 64;
            Texture2D t = NewTex(s, s);
            t.wrapMode = TextureWrapMode.Clamp;
            Color[] px = new Color[s * s];
            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    float u = (x + 0.5f) / s * 2f - 1f, v = (y + 0.5f) / s * 2f - 1f;
                    float r = Mathf.Sqrt(u * u + v * v);
                    float a = Mathf.Clamp01((0.85f - r) / 0.35f);
                    float core = Mathf.Clamp01((0.45f - r) / 0.2f);
                    float g = Mathf.Lerp(0.22f, 0.0f, core);
                    px[y * s + x] = new Color(g, g, g, a);
                }
            }
            t.SetPixels(px); t.Apply(true);
            return t;
        }

        static Texture2D MakeTargetTexture()
        {
            int s = 512;
            Texture2D t = NewTex(s, s);
            t.wrapMode = TextureWrapMode.Clamp;
            Color[] px = new Color[s * s];
            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    float u = (x + 0.5f) / s * 2f - 1f, v = (y + 0.5f) / s * 2f - 1f;
                    float r = Mathf.Sqrt(u * u + v * v);
                    Color c;
                    if (r > 0.94f) c = new Color(0.93f, 0.93f, 0.9f);
                    else
                    {
                        int ring = Mathf.FloorToInt(r / 0.94f * 10f);
                        bool black = (ring % 2) == 0;
                        c = black ? new Color(0.055f, 0.055f, 0.06f) : new Color(0.94f, 0.93f, 0.90f);
                        if (ring >= 9) c = new Color(0.86f, 0.62f, 0.08f);
                        if (r < 0.075f) c = new Color(0.95f, 0.72f, 0.08f);
                    }
                    c.a = 1f;
                    px[y * s + x] = c;
                }
            }
            t.SetPixels(px); t.Apply(true);
            return t;
        }
    }
}
