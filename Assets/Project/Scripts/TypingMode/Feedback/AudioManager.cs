using System;
using DG.Tweening;
using UnityEngine;
using Random = UnityEngine.Random;

namespace TypemUp.TypingMode.Feedback
{
    public enum Sfx { Shot, Hit, Explosion, Error, Lock, Damage, Combo, Wave, GameOver, Record, Start, Click, Hover }

    public class AudioManager : MonoBehaviour
    {
        [Serializable]
        private class Sound
        {
            public Sfx id;
            public AudioClip[] clips;
            [Range(0f, 1f)] public float volume = 1f;
            [Range(0f, 0.3f)] public float pitchVariation;
        }

        private const string MutedKey = "TypemUp.Muted";

        [SerializeField] Sound[] _sounds;
        [SerializeField] AudioSource _music;
        [SerializeField, Range(0f, 1f)] float _musicVolume = 0.4f;
        [SerializeField, Min(1)] int _voices = 12;

        private AudioSource[] _sources;
        private int _nextSource;

        public bool IsMuted { get; private set; }
        public event Action<bool> OnMuteChanged;

        private void Awake()
        {
            _sources = new AudioSource[_voices];
            for (int i = 0; i < _voices; i++)
            {
                _sources[i] = gameObject.AddComponent<AudioSource>();
                _sources[i].playOnAwake = false;
            }

            // Browsers decode on first play, which would make the first sound late.
            foreach (var sound in _sounds)
            {
                foreach (var clip in sound.clips)
                    clip.LoadAudioData();
            }

            SetMuted(PlayerPrefs.GetInt(MutedKey, 0) == 1);
            _music.volume = 0f;
            _music.Play();
        }

        public void ToggleMute()
        {
            SetMuted(!IsMuted);
            PlayerPrefs.SetInt(MutedKey, IsMuted ? 1 : 0);
            PlayerPrefs.Save();
        }

        public void SetMusicIntensity(float intensity, float duration = 0.6f)
        {
            _music.DOKill();
            _music.DOFade(_musicVolume * intensity, duration).SetUpdate(true).SetLink(gameObject);
        }

        public void SetMusicPitch(float pitch, float duration)
        {
            DOTween.Kill(this);
            DOTween.To(() => _music.pitch, value => _music.pitch = value, pitch, duration)
                .SetUpdate(true).SetTarget(this).SetLink(gameObject);
        }

        public void Play(Sfx id, float pitch = 1f)
        {
            foreach (var sound in _sounds)
            {
                if (sound.id != id || sound.clips.Length == 0)
                    continue;

                var source = _sources[_nextSource];
                _nextSource = (_nextSource + 1) % _sources.Length;
                source.clip = sound.clips[Random.Range(0, sound.clips.Length)];
                source.volume = sound.volume;
                source.pitch = pitch * (1f + Random.Range(-sound.pitchVariation, sound.pitchVariation));
                source.Play();
                return;
            }
        }

        private void SetMuted(bool muted)
        {
            IsMuted = muted;
            AudioListener.volume = muted ? 0f : 1f;
            OnMuteChanged?.Invoke(muted);
        }
    }
}
