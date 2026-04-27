using BilliotGames;
using UnityEngine;

namespace BilliotGames
{
    public class AccelSpeedLerp : SpeedLerpBase
    {
        [SerializeField][Range(1f, 10f)] float curvature = 3f;

        public override float LerpSpeed(float maxSpeed, float moveDist) {
            float k = curvature;
            return maxSpeed * (Mathf.Exp(moveDist * k) - 1f) / (Mathf.Exp(k) - 1f);
        }
    }
}
