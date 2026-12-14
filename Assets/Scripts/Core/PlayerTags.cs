using UnityEngine;

namespace Core {
    public static class PlayerTags {
        public const string Player1 = "Player";
        public const string Player2 = "Player2";

        public static bool IsPlayer(Component other) {
            return other.CompareTag(Player1) || other.CompareTag(Player2);
        }
    }
}
