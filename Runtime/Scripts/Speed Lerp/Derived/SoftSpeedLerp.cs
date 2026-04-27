using BilliotGames;
using UnityEngine;

namespace BilliotGames
{
    public class SoftSpeedLerp : SpeedLerpBase
    {
        public override float LerpSpeed(float maxSpeed, float moveDist) {
            return maxSpeed * Mathf.Log(1f + moveDist * 9f) / Mathf.Log(10f);
        }
    }
}
