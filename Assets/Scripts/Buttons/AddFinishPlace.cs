using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Buttons
{
    public class AddFinishPlace : MonoBehaviour, IPointerClickHandler, IPointerDownHandler, IPointerExitHandler
    {
        [SerializeField] private AudioSource soundOnClick; // Звук нажатия на кнопку
        [SerializeField] private GameObject buttonAnimationObject; // Анимация исчезновения кнопки
        [SerializeField] private YRewardedAd addReqardedScript; // Скрипт рекламы c наградой

        private SpriteRenderer _spriteRenderer;

        private void Start()
        {
            _spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
            gameObject.SetActive(PlayerPrefs.GetInt("MaxFinishTiles") == Statics.MaxFinishTiles);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            MainUtils.Vibrate();
            _spriteRenderer.color = Statics.IsClickableColor;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            _spriteRenderer.color = Statics.IsNotClickableColor;
            MainUtils.PlaySound(soundOnClick);
            addReqardedScript.ShowRewardedAd(addFinishPlace);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _spriteRenderer.color = Statics.IsClickableColor;
        }

        private void addFinishPlace()
        {
            PlayerPrefs.SetInt("MaxFinishTiles", Statics.MaxFinishTiles + 1);
            PlayerPrefs.Save();
            _spriteRenderer.color = Statics.IsClickableColor;
            DisappearingAnimation();
        }

        private void DisappearingAnimation()
        {
            gameObject.SetActive(false);
            buttonAnimationObject.SetActive(true);
        }
    }
}