namespace Core {
    public enum Bgm {
        Bgm = 0
    }

    public enum Sfx {
        Jump = 0,
        Magnet = 1
    }

    public interface IAudioService {
        void PlayBgm(Bgm bgmType);
        void PlaySfx(Sfx sfxType);
    }

    public static class AudioServices {
        public static IAudioService Current { get; set; }
    }
}
