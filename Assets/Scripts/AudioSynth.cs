using UnityEngine;

namespace SignQuest
{
    /// <summary>
    /// Synthesizes procedural PCM audio clips (UI click, correct chime, wrong thud, milestone sting, ambient loop)
    /// and manages Music/SFX gain levels with PlayerPrefs persistence.
    /// </summary>
    public class AudioSynth : MonoBehaviour
    {
        const int SampleRate = 44100;
        const string MusicPrefKey = "SignQuest_MusicVol";
        const string SfxPrefKey   = "SignQuest_SFXVol";

        public static AudioSynth Instance { get; private set; }

        public float MusicVol { get; private set; } = 0.55f;
        public float SFXVol   { get; private set; } = 0.80f;

        AudioSource musicSource;
        AudioSource sfxSource;

        AudioClip clickClip;
        AudioClip correctClip;
        AudioClip wrongClip;
        AudioClip milestoneClip;
        AudioClip ambientClip;

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            MusicVol = PlayerPrefs.GetFloat(MusicPrefKey, 0.55f);
            SFXVol   = PlayerPrefs.GetFloat(SfxPrefKey, 0.80f);

            musicSource = gameObject.AddComponent<AudioSource>();
            musicSource.loop = true;
            musicSource.playOnAwake = false;
            musicSource.spatialBlend = 0f;

            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.loop = false;
            sfxSource.playOnAwake = false;
            sfxSource.spatialBlend = 0f;

            BuildClips();
            ApplyVolumes();
        }

        void Start()
        {
            if (ambientClip != null && !musicSource.isPlaying)
            {
                musicSource.clip = ambientClip;
                musicSource.Play();
            }
        }

        public void SetMusicVolume(float value)
        {
            MusicVol = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(MusicPrefKey, MusicVol);
            ApplyVolumes();
        }

        public void SetSFXVolume(float value)
        {
            SFXVol = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(SfxPrefKey, SFXVol);
            ApplyVolumes();
        }

        public void SetPausedDuck(bool paused)
        {
            float duck = paused ? 0.5f : 1.0f;
            if (musicSource != null)
            {
                musicSource.volume = MusicVol * 0.35f * duck;
            }
        }

        void ApplyVolumes()
        {
            if (musicSource != null) musicSource.volume = MusicVol * 0.35f;
            if (sfxSource != null)   sfxSource.volume = SFXVol;
        }

        public void PlayClick()
        {
            if (sfxSource == null || clickClip == null) return;
            sfxSource.pitch = Random.Range(0.96f, 1.04f);
            sfxSource.PlayOneShot(clickClip, SFXVol * 0.65f);
        }

        public void PlayCorrect()
        {
            if (sfxSource == null || correctClip == null) return;
            sfxSource.pitch = Random.Range(0.94f, 1.06f);
            sfxSource.PlayOneShot(correctClip, SFXVol);
        }

        public void PlayWrong()
        {
            if (sfxSource == null || wrongClip == null) return;
            sfxSource.pitch = Random.Range(0.95f, 1.03f);
            sfxSource.PlayOneShot(wrongClip, SFXVol * 0.85f);
        }

        public void PlayMilestone()
        {
            if (sfxSource == null || milestoneClip == null) return;
            sfxSource.pitch = 1.0f;
            sfxSource.PlayOneShot(milestoneClip, SFXVol);
        }

        void BuildClips()
        {
            clickClip     = BuildNoiseClick(0.022f);
            correctClip   = BuildPitchSweep(880f, 1320f, 0.11f, 0.45f);
            wrongClip     = BuildPitchSweep(310f, 195f, 0.18f, 0.35f);
            milestoneClip = BuildTriadSting(new[] { 523.25f, 659.25f, 783.99f, 1046.50f }, 0.12f, 0.42f);
            ambientClip   = BuildCozyAmbient(6.4f);
        }

        static AudioClip BuildNoiseClick(float duration)
        {
            int count = Mathf.Max(64, Mathf.RoundToInt(SampleRate * duration));
            float[] data = new float[count];
            float prev = 0f;
            var rng = new System.Random(101);
            for (int i = 0; i < count; i++)
            {
                float t = (float)i / count;
                float white = (float)(rng.NextDouble() * 2.0 - 1.0);
                prev = prev * 0.65f + white * 0.35f;
                float env = FadeEnvelope(i, count) * (1f - t);
                data[i] = prev * env * 0.45f;
            }
            return CreateClip("SFX_Click", data);
        }

        static AudioClip BuildPitchSweep(float startHz, float endHz, float duration, float amp)
        {
            int count = Mathf.Max(128, Mathf.RoundToInt(SampleRate * duration));
            float[] data = new float[count];
            double phase = 0.0;
            for (int i = 0; i < count; i++)
            {
                float t = (float)i / count;
                float freq = Mathf.Lerp(startHz, endHz, t);
                phase += 2.0 * Mathf.PI * freq / SampleRate;
                float wave = Mathf.Sin((float)phase) * 0.8f + Mathf.Sin((float)phase * 2f) * 0.2f;
                float env = FadeEnvelope(i, count) * Mathf.Pow(1f - t, 0.65f);
                data[i] = wave * env * amp;
            }
            return CreateClip("SFX_Sweep", data);
        }

        static AudioClip BuildTriadSting(float[] notesHz, float noteDuration, float amp)
        {
            int noteSamples = Mathf.RoundToInt(SampleRate * noteDuration);
            int stepSamples = Mathf.RoundToInt(noteSamples * 0.82f);
            int total = stepSamples * (notesHz.Length - 1) + noteSamples + Mathf.RoundToInt(SampleRate * 0.15f);
            float[] data = new float[total];

            for (int n = 0; n < notesHz.Length; n++)
            {
                int offset = n * stepSamples;
                int len = (n == notesHz.Length - 1) ? total - offset : noteSamples;
                float freq = notesHz[n];
                for (int i = 0; i < len && (offset + i) < total; i++)
                {
                    float t = (float)i / len;
                    float phase = 2f * Mathf.PI * freq * i / SampleRate;
                    float wave = Mathf.Sin(phase) * 0.78f + Mathf.Sin(phase * 2f) * 0.22f;
                    float env = FadeEnvelope(i, len) * Mathf.Pow(1f - t, 0.55f);
                    data[offset + i] += wave * env * amp;
                }
            }

            for (int i = 0; i < total; i++)
                data[i] = Mathf.Clamp(data[i], -0.95f, 0.95f);

            return CreateClip("SFX_Milestone", data);
        }

        static AudioClip BuildCozyAmbient(float duration)
        {
            int count = Mathf.RoundToInt(SampleRate * duration);
            float[] data = new float[count];
            float[] chord = { 261.63f, 329.63f, 392.00f, 523.25f }; // Warm C-major pad
            float brown = 0f;
            var rng = new System.Random(42);

            for (int i = 0; i < count; i++)
            {
                float tSec = (float)i / SampleRate;
                float loopNorm = (float)i / count;
                float white = (float)(rng.NextDouble() * 2.0 - 1.0);
                brown = Mathf.Clamp(brown * 0.985f + white * 0.03f, -0.35f, 0.35f);

                float swell = 0.55f + 0.45f * Mathf.Sin(2f * Mathf.PI * loopNorm * 2f);
                float pad = 0f;
                for (int c = 0; c < chord.Length; c++)
                {
                    float detune = 1f + (c - 1.5f) * 0.0015f;
                    pad += Mathf.Sin(2f * Mathf.PI * chord[c] * detune * tSec) * 0.14f;
                }

                float sample = (brown * 0.30f + pad * swell) * 0.5f;
                // Smooth loop crossfade at edges (20ms)
                int edge = Mathf.RoundToInt(SampleRate * 0.02f);
                if (i < edge) sample *= (float)i / edge;
                if (i > count - edge) sample *= (float)(count - i) / edge;
                data[i] = sample;
            }
            return CreateClip("Ambient_Meadow", data);
        }

        static float FadeEnvelope(int index, int total)
        {
            int fadeSamples = Mathf.Max(16, Mathf.RoundToInt(SampleRate * 0.005f)); // 5 ms fade
            float fin  = index < fadeSamples ? (float)index / fadeSamples : 1f;
            float fout = index > total - fadeSamples ? (float)(total - index) / fadeSamples : 1f;
            return Mathf.Clamp01(Mathf.Min(fin, fout));
        }

        static AudioClip CreateClip(string name, float[] samples)
        {
            var clip = AudioClip.Create(name, samples.Length, 1, SampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }
    }
}
