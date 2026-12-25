using UnityEngine;

/// <summary>
/// Runtime placeholder sounds for the Sighing Shore. Every clip is
/// synthesized here, named Placeholder_..., and replaced in Phase 5.
/// No external files are loaded.
/// </summary>
public static class PlaceholderAudio
{
    private const int SampleRate = 22050;

    private static AudioClip ambient;
    private static AudioClip footstep;
    private static AudioClip swing;
    private static AudioClip hit;
    private static AudioClip urnBreak;
    private static AudioSource oneShot;

    public static AudioClip Ambient => ambient != null ? ambient : ambient = BuildAmbient();
    public static AudioClip Footstep => footstep != null ? footstep : footstep = BuildFootstep();
    public static AudioClip Swing => swing != null ? swing : swing = BuildSwing();
    public static AudioClip Hit => hit != null ? hit : hit = BuildHit();
    public static AudioClip UrnBreak => urnBreak != null ? urnBreak : urnBreak = BuildUrnBreak();

    public static void Play(AudioClip clip, float volume)
    {
        if (clip == null)
        {
            return;
        }

        if (oneShot == null)
        {
            GameObject host = new GameObject("PlaceholderAudio");
            Object.DontDestroyOnLoad(host);
            oneShot = host.AddComponent<AudioSource>();
            oneShot.playOnAwake = false;
            oneShot.spatialBlend = 0f;
        }

        oneShot.PlayOneShot(clip, volume);
    }

    private static AudioClip BuildAmbient()
    {
        const float seconds = 8f;
        int count = Mathf.RoundToInt(SampleRate * seconds);
        float[] data = new float[count];
        float wind = 0f;
        float water = 0f;
        for (int i = 0; i < count; i++)
        {
            float t = i / (float)SampleRate;
            float noise = Hash(i) * 2f - 1f;
            wind = Mathf.Lerp(wind, noise, 0.035f);
            water = Mathf.Lerp(water, noise, 0.012f);
            float swell = 0.72f + 0.28f * Mathf.Sin(t * 0.55f);
            float lap = 0.55f + 0.45f * Mathf.Sin(t * 1.7f + 0.4f);
            data[i] = (wind * 0.22f * swell) + (water * 0.16f * lap);
        }

        CrossfadeLoop(data, SampleRate / 4);
        data[data.Length - 1] = data[0];
        return Make("Placeholder_AmbientWindWater", data);
    }

    private static AudioClip BuildFootstep()
    {
        return Make("Placeholder_Footstep", Burst(0.09f, 90f, 0.55f, 18f));
    }

    private static AudioClip BuildSwing()
    {
        int count = Mathf.RoundToInt(SampleRate * 0.11f);
        float[] data = new float[count];
        float filtered = 0f;
        for (int i = 0; i < count; i++)
        {
            float u = i / (float)(count - 1);
            filtered = Mathf.Lerp(filtered, Hash(i + 40) * 2f - 1f, 0.25f + u * 0.4f);
            data[i] = filtered * Mathf.Sin(u * Mathf.PI) * 0.35f;
        }

        FadeEdges(data, 64);
        return Make("Placeholder_SwingWhoosh", data);
    }

    private static AudioClip BuildHit()
    {
        return Make("Placeholder_HitThud", Burst(0.08f, 140f, 0.7f, 22f));
    }

    private static AudioClip BuildUrnBreak()
    {
        int count = Mathf.RoundToInt(SampleRate * 0.16f);
        float[] data = new float[count];
        for (int i = 0; i < count; i++)
        {
            float t = i / (float)SampleRate;
            float env = Mathf.Exp(-t * 16f);
            float body = Mathf.Sin(t * 180f * Mathf.PI * 2f) * 0.35f;
            float grit = (Hash(i + 90) * 2f - 1f) * 0.45f;
            data[i] = (body + grit) * env;
        }

        FadeEdges(data, 48);
        return Make("Placeholder_UrnBreak", data);
    }

    private static float[] Burst(float seconds, float hz, float tone, float decay)
    {
        int count = Mathf.RoundToInt(SampleRate * seconds);
        float[] data = new float[count];
        for (int i = 0; i < count; i++)
        {
            float t = i / (float)SampleRate;
            float env = Mathf.Exp(-t * decay);
            data[i] = (Mathf.Sin(t * hz * Mathf.PI * 2f) * tone + (Hash(i) * 2f - 1f) * 0.25f) * env;
        }

        FadeEdges(data, 32);
        return data;
    }

    private static AudioClip Make(string name, float[] data)
    {
        AudioClip clip = AudioClip.Create(name, data.Length, 1, SampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }

    private static void CrossfadeLoop(float[] data, int fade)
    {
        fade = Mathf.Min(fade, data.Length / 4);
        for (int i = 0; i < fade; i++)
        {
            float u = i / (float)fade;
            int tail = data.Length - fade + i;
            float mixed = data[tail] * (1f - u) + data[i] * u;
            data[i] = mixed;
            data[tail] = mixed;
        }
    }

    private static void FadeEdges(float[] data, int fade)
    {
        fade = Mathf.Min(fade, data.Length / 2);
        for (int i = 0; i < fade; i++)
        {
            float u = i / (float)fade;
            data[i] *= u;
            data[data.Length - 1 - i] *= u;
        }
    }

    private static float Hash(int i)
    {
        uint x = (uint)(i * 747796405 + 2891336453);
        x = (x ^ (x >> 16)) * 2246822519u;
        x ^= x >> 13;
        return (x & 0xFFFFFF) / 16777215f;
    }
}
