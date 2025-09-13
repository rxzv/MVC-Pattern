using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace AbilitySystem.View
{
    public class AbilityButton : MonoBehaviour
    {
        [SerializeField] private Image _radialImage;
        [SerializeField] private Image _abilityIcon;
        private int _index;
        private Key _key;
        
        public event Action<int> OnButtonPressed = delegate { };

        public void Initialize(int index, Key key)
        {
            this._index = index;
            this._key = key;
        }

        private void Start()
        {
            GetComponent<Button>().onClick.AddListener(() => OnButtonPressed(_index));
        }

        private void Update()
        {
            if (Keyboard.current[_key].wasPressedThisFrame)
                OnButtonPressed(_index);
        }

        public void RegisterListener(Action<int> listener)
        {
            OnButtonPressed += listener;
        }

        public void UpdateButtonSprite(Sprite newIcon)
        {
            _abilityIcon.sprite = newIcon;
        }

        public void UpdateRadialFill(float progress)
        {
            if (_radialImage)
                _radialImage.fillAmount = progress;
        }
    }
}