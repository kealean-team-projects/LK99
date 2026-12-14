using UnityEngine;
using UnityEngine.Serialization;

namespace Akjange {
    public sealed class Player2Magnet : MagnetBase {
        [FormerlySerializedAs("pushStr")]
        [SerializeField] private float pushStrength = 5f;

        protected override float ForceStrength => pushStrength;
        protected override float DirectionSign => 1f;
    }
}
