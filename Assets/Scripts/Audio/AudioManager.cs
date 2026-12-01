using System.Collections.Generic;
using UnityEngine;

namespace ChickenShooter
{
    // Plays the music and the sound effects. Part of the GameManager prefab, so it survives scene changes.
    public class AudioManager : MonoBehaviour
    {
        const string MusicKey = "MusicVolume";
        const string EffectsKey = "EffectsVolume";

        [SerializeField] AudioSource music;
        [SerializeField] AudioSource effects;
        [Tooltip("The same clip is not started again within this many seconds.")]
        [SerializeField] float repeatGap = 0.05f;

        readonly Dictionary<AudioClip, float> lastPlayed = new Dictionary<AudioClip, float>();

        public float MusicVolume
        {
            get => PlayerPrefs.GetFloat(MusicKey, 0.6f);
            set
            {
                PlayerPrefs.SetFloat(MusicKey, value);
                music.volume = value;
            }
        }

        public float EffectsVolume
        {
            get => PlayerPrefs.GetFloat(EffectsKey, 0.8f);
            set
            {
                PlayerPrefs.SetFloat(EffectsKey, value);
                effects.volume = value;
            }
        }

        public AudioClip CurrentMusic => music.clip;

        void Start()
        {
            music.volume = MusicVolume;
            effects.volume = EffectsVolume;
        }

        public void PlayMusic(AudioClip clip)
        {
            if (music.clip == clip && music.isPlaying) return;

            music.clip = clip;
            music.loop = true;
            music.volume = MusicVolume;
            if (clip != null) music.Play();
            else music.Stop();
        }

        public void StopMusic() => music.Stop();

        public void Play(AudioClip clip)
        {
            if (clip == null) return;
            if (lastPlayed.TryGetValue(clip, out float time) && Time.unscaledTime - time < repeatGap) return;

            lastPlayed[clip] = Time.unscaledTime;
            effects.PlayOneShot(clip, 1f);
        }
    }
}
