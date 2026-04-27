using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BilliotGames
{
    public class JoystickValueTracker : MonoBehaviour
    {
        [SerializeField] TextMeshProUGUI vectorText;
        [SerializeField] Image fillUI;
        [SerializeField] JoystickBase targetJoystick;

        private void OnEnable() {
            if (targetJoystick == null) {
                targetJoystick = FindAnyObjectByType<JoystickBase>();
                if (targetJoystick == null) {
                    Debug.LogError("JoystickBase가 Scene에 존재하지 않음");
                }
            }
            if (targetJoystick != null) {
                targetJoystick.OnDirectionChanged -= LogVector;
                targetJoystick.OnDirectionChanged += LogVector;
                LogVector(Vector2.zero);
            }
        }
        private void OnDisable() {
            if (targetJoystick != null) {
                targetJoystick.OnDirectionChanged -= LogVector;
            }
        }

        private void LogVector(Vector2 vector) {
            var mag = vector.magnitude;
            vectorText.SetText("({0},{1}) mag? {2}", vector.x, vector.y, mag);
            fillUI.fillAmount = mag / targetJoystick.MaxSpeed;
        }
    }
}
