using System;
using BilliotGames;
using UnityEngine;

namespace BilliotGames
{
    [RequireComponent(typeof(JoystickBase))]
    public abstract class SpeedLerpBase : MonoBehaviour
    {
        public abstract float LerpSpeed(float maxSpeed, float moveDist);

        private void Reset() {
            var targetJoystick = GetComponent<JoystickBase>();
            if (targetJoystick.SpeedLerp != null) {                
                DestroyImmediate(targetJoystick.SpeedLerp);
            }
            targetJoystick.SpeedLerp = this;
        }
    }
}
