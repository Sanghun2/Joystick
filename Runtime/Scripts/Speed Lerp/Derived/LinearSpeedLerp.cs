using BilliotGames;
using UnityEngine;

namespace BilliotGames
{
    public class LinearSpeedLerp : SpeedLerpBase
    {
        public override float LerpSpeed(float maxSpeed, float moveDist) {
            return maxSpeed * moveDist;
        }
    }
}
