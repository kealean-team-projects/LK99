using UnityEngine;
using UnityEngine.Serialization;

namespace Akjange {
    public sealed class Player1Magnet : MagnetBase {
        [FormerlySerializedAs("pullstr")]
        [SerializeField] private float pullStrength = 5f;

        protected override float ForceStrength => pullStrength;
        protected override float DirectionSign => -1f;
    }
}
