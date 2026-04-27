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
            var joystick = GetComponent<JoystickBase>();
            if (joystick.SpeedLerp != null && joystick.SpeedLerp != this)
                DestroyImmediate(joystick.SpeedLerp);
            joystick.SpeedLerp = this;
        }

        private void Awake() {
            var joystick = GetComponent<JoystickBase>();
            if (joystick.SpeedLerp != null && joystick.SpeedLerp != this)
                Destroy(joystick.SpeedLerp);
            joystick.SpeedLerp = this;
        }
    }
}
