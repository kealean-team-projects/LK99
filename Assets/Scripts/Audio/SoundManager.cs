using Core;
using UnityEngine;
using UnityEngine.Serialization;

public sealed class SoundManager : MonoBehaviour, IAudioService {
    public static IAudioService Instance { get; private set; }

    [Header("AudioClip")]
    [FormerlySerializedAs("BgmClip")]
    [SerializeField] private AudioClip[] bgmClips;
    [FormerlySerializedAs("SfxClip")]
    [SerializeField] private AudioClip[] sfxClips;

    [Header("AudioSource")]
    [FormerlySerializedAs("BgmSourse")]
    [SerializeField] private AudioSource bgmSource;
    [FormerlySerializedAs("SfxSourse")]
    [SerializeField] private AudioSource sfxSource;

    private void Awake() {
        if (Instance == null) {
            Instance = this;
            AudioServices.Current = this;
            DontDestroyOnLoad(gameObject);
            return;
        }

        if (!ReferenceEquals(Instance, this)) {
            Destroy(gameObject);
        }
    }

    private void OnDestroy() {
        if (ReferenceEquals(Instance, this)) {
            Instance = null;
        }

        if (ReferenceEquals(AudioServices.Current, this)) {
            AudioServices.Current = null;
        }
    }

    public void PlayBgm(Bgm bgmType) {
        if (bgmSource == null || !TryGetClip(bgmClips, (int)bgmType, out var clip)) {
            Debug.LogWarning($"BGM clip not found for {bgmType}.", this);
            return;
        }

        if (bgmSource.clip == clip && bgmSource.isPlaying) return;

        bgmSource.clip = clip;
        bgmSource.loop = true;
        bgmSource.Play();
    }

    public void PlaySfx(Sfx sfxType) {
        if (sfxSource == null || !TryGetClip(sfxClips, (int)sfxType, out var clip)) {
            Debug.LogWarning($"SFX clip not found for {sfxType}.", this);
            return;
        }

        sfxSource.PlayOneShot(clip);
    }

    private static bool TryGetClip(AudioClip[] clips, int index, out AudioClip clip) {
        if (clips != null && (uint)index < (uint)clips.Length) {
            clip = clips[index];
            return clip != null;
        }

        clip = null;
        return false;
    }
}
