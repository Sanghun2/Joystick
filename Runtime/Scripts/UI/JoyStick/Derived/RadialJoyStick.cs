using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BilliotGames
{
    public class RadialJoyStick : JoystickBase
    {
        [Header("[  Options  ]")]
        [SerializeField] float cursorMaxRadius = 80f;
        [SerializeField] float moveIgnoreThreshold = 15;

        [Space]
        [Header("[  References  ]")]
        [SerializeField] GameObject contentObj;
        [SerializeField] GameObject frame;
        [SerializeField] GameObject cursor;
        private Vector2 touchPos;

        public override event Action<Vector2> OnDirectionChanged;

        protected virtual void Start() {
            InitJoystick();
        }

        private void InitJoystick() {
            if (_isInit) return;
            contentObj.SetActive(false);
            _isInit = true;
        }

        public override void OnPointerDown(PointerEventData eventData) {
            InitJoystick();
            touchPos = eventData.position;
            frame.transform.position = touchPos;
            cursor.transform.position = touchPos;
            contentObj.SetActive(true);
        }
        public override void OnDrag(PointerEventData eventData) {
            Vector2 touchVec = eventData.position - touchPos;
            float rawDist = touchVec.magnitude;
            Vector2 moveUnitDir = touchVec.normalized;

            if (rawDist < moveIgnoreThreshold) {
                cursor.transform.position = touchPos + touchVec;
                OnDirectionChanged?.Invoke(Vector2.zero);
                return;
            }

            // 커서 위치: ignore 이후부터 cursorMaxRadius까지
            float cursorDist = Mathf.Clamp(rawDist, moveIgnoreThreshold, moveIgnoreThreshold + cursorMaxRadius);
            cursor.transform.position = touchPos + moveUnitDir * cursorDist;

            // 입력 세기: ignore 이후 0~1 정규화
            float moveDist = Mathf.Clamp01((rawDist - moveIgnoreThreshold) / cursorMaxRadius);
            OnDirectionChanged?.Invoke(moveUnitDir * SpeedLerp.LerpSpeed(maxSpeed, moveDist));
        }
        public override void OnPointerUp(PointerEventData eventData) {
            contentObj.SetActive(false);
            OnDirectionChanged?.Invoke(Vector2.zero);
        }

#if UNITY_EDITOR
        private void OnDrawGizmosSelected() {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(frame.transform.position, moveIgnoreThreshold);

            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(frame.transform.position, moveIgnoreThreshold + cursorMaxRadius);
        }
#endif
    }
}
