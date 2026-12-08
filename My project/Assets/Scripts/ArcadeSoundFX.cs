using UnityEngine;

/// <summary>
/// Bộ tạo âm thanh hiệu ứng kiểu Arcade / Flappy Bird bằng sóng âm PCM (không cần file .wav ngoài):
/// Tự động tuân theo trạng thái Bật/Tắt và mức Âm lượng trong mục Cài Đặt.
/// </summary>
public static class ArcadeSoundFX
{
    private static AudioSource sfxSource;
    private static AudioClip clipClick;
    private static AudioClip clipCoin;
    private static AudioClip clipPickup;
    private static AudioClip clipShield;
    private static AudioClip clipHit;
    private static AudioClip clipWin;

    private static void EnsureInitialized()
    {
        if (!Application.isPlaying) return;

        if (sfxSource == null)
        {
            GameObject host = GameObject.Find("ArcadeAudioHost");
            if (host == null)
            {
                host = new GameObject("ArcadeAudioHost");
                Object.DontDestroyOnLoad(host);
            }
            sfxSource = host.GetComponent<AudioSource>();
            if (sfxSource == null) sfxSource = host.AddComponent<AudioSource>();
            sfxSource.playOnAwake = false;
            sfxSource.spatialBlend = 0f;
        }

        if (clipClick == null)  clipClick  = CreateToneClip("SfxClick",  0.055f, 680f, 920f, false);
        if (clipCoin == null)   clipCoin   = CreateDualNoteClip("SfxCoin", 0.18f, 988f, 1319f);   // Tiếng ting ăn xu B5 -> E6 kiểu Flappy Bird!
        if (clipPickup == null) clipPickup = CreateDualNoteClip("SfxGem",  0.16f, 784f, 1046f);   // G5 -> C6
        if (clipShield == null) clipShield = CreateDualNoteClip("SfxShld", 0.24f, 523f, 784f);
        if (clipHit == null)    clipHit    = CreateToneClip("SfxHit",    0.18f, 220f, 85f, true);
        if (clipWin == null)    clipWin    = CreateArpeggioClip("SfxWin", new float[] { 523f, 659f, 784f, 1046f }, 0.09f);
    }

    public static void PlayClick()  { EnsureInitialized(); Play(clipClick, 0.55f); }
    public static void PlayCoin()   { EnsureInitialized(); Play(clipCoin, 0.75f); }
    public static void PlayPickup() { EnsureInitialized(); Play(clipPickup, 0.70f); }
    public static void PlayShield() { EnsureInitialized(); Play(clipShield, 0.75f); }
    public static void PlayHit()    { EnsureInitialized(); Play(clipHit, 0.85f); }
    public static void PlayWin()    { EnsureInitialized(); Play(clipWin, 0.80f); }

    private static void Play(AudioClip clip, float scale)
    {
        if (!Application.isPlaying) return;
        if (!GameDataCatalog.GetSfxEnabled()) return;

        EnsureInitialized();
        if (clip == null) clipClick = CreateToneClip("SfxClick", 0.055f, 680f, 920f, false);
        AudioClip target = clip != null ? clip : clipClick;
        if (sfxSource != null && target != null)
        {
            sfxSource.PlayOneShot(target, GameDataCatalog.GetSfxVolume() * scale);
        }
    }

    private static AudioClip CreateToneClip(string name, float duration, float startFreq, float endFreq, bool addNoise)
    {
        int rate = 22050;
        int samples = Mathf.Max(64, Mathf.RoundToInt(rate * duration));
        float[] data = new float[samples];
        float phase = 0f;

        for (int i = 0; i < samples; i++)
        {
            float t = (float)i / samples;
            float freq = Mathf.Lerp(startFreq, endFreq, t);
            phase += (freq * 2f * Mathf.PI) / rate;
            float env = (1f - t) * (1f - t);
            float wave = Mathf.Sin(phase) * 0.7f + Mathf.Sign(Mathf.Sin(phase)) * 0.15f;
            if (addNoise)
            {
                float n = Mathf.Sin(i * 12.9898f) * 43758.5453f;
                n -= Mathf.Floor(n);
                wave = wave * 0.6f + (n * 2f - 1f) * 0.4f;
            }
            data[i] = wave * env * 0.45f;
        }

        AudioClip clip = AudioClip.Create(name, samples, 1, rate, false);
        clip.SetData(data, 0);
        return clip;
    }

    private static AudioClip CreateDualNoteClip(string name, float duration, float freqA, float freqB)
    {
        int rate = 22050;
        int samples = Mathf.Max(64, Mathf.RoundToInt(rate * duration));
        int split = samples / 3;
        float[] data = new float[samples];
        float phase = 0f;

        for (int i = 0; i < samples; i++)
        {
            float freq = (i < split) ? freqA : freqB;
            phase += (freq * 2f * Mathf.PI) / rate;
            float localT = (i < split) ? (float)i / split : (float)(i - split) / (samples - split);
            float env = 1f - localT * 0.85f;
            data[i] = (Mathf.Sin(phase) * 0.8f + Mathf.Sin(phase * 2f) * 0.2f) * env * 0.40f;
        }

        AudioClip clip = AudioClip.Create(name, samples, 1, rate, false);
        clip.SetData(data, 0);
        return clip;
    }

    private static AudioClip CreateArpeggioClip(string name, float[] notes, float stepDur)
    {
        int rate = 22050;
        int stepSamples = Mathf.RoundToInt(rate * stepDur);
        int total = stepSamples * notes.Length;
        float[] data = new float[total];
        float phase = 0f;

        for (int i = 0; i < total; i++)
        {
            int idx = Mathf.Min(notes.Length - 1, i / stepSamples);
            float localT = (i % stepSamples) / (float)stepSamples;
            phase += (notes[idx] * 2f * Mathf.PI) / rate;
            float env = 1f - localT * 0.65f;
            data[i] = Mathf.Sin(phase) * env * 0.40f;
        }

        AudioClip clip = AudioClip.Create(name, total, 1, rate, false);
        clip.SetData(data, 0);
        return clip;
    }
}
