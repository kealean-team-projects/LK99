using UnityEngine.SceneManagement;

namespace Core {
    public interface ISceneLoader {
        void LoadStage(int stageSceneIndex);
        void LoadScene(int sceneIndex);
    }

    public sealed class UnitySceneLoader : ISceneLoader {
        public const int CoreGameplaySceneIndex = 1;
        public const int FirstStageSceneIndex = 2;
        public const int EndingSceneIndex = 7;

        public static ISceneLoader Default { get; } = new UnitySceneLoader();

        public void LoadStage(int stageSceneIndex) {
            SceneManager.LoadSceneAsync(CoreGameplaySceneIndex);
            SceneManager.LoadSceneAsync(stageSceneIndex, LoadSceneMode.Additive);
        }

        public void LoadScene(int sceneIndex) {
            SceneManager.LoadSceneAsync(sceneIndex);
        }
    }
}
