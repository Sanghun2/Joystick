using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BilliotGames
{
    [DisallowMultipleComponent]
    public abstract class JoystickBase : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        public SpeedLerpBase SpeedLerp
        {
            get
            {
                if (_speedLerp == null) {
                    _speedLerp = gameObject.GetComponent<LinearSpeedLerp>()
                         ?? gameObject.AddComponent<LinearSpeedLerp>();
                }
                return _speedLerp;
            }
            set
            {
                _speedLerp = value;
            }
        }


        [SerializeField] protected SpeedLerpBase _speedLerp;
        protected bool _isInit;

#pragma warning disable CS0067
        public virtual event Action<Vector2> OnDirectionChanged;
#pragma warning restore CS0067

        public abstract void OnDrag(PointerEventData eventData);
        public abstract void OnPointerDown(PointerEventData eventData);
        public abstract void OnPointerUp(PointerEventData eventData);
    }
}