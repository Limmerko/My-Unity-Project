using System.Collections;
using Enums;
using UnityEngine;

namespace Buttons.Hint
{
    /**
     * Получение одной выбранной подсказки за просмотр rewarded-рекламы.
     */
    public class BuyHintForAdButton : CommonButton
    {
        [SerializeField] private GameObject backgroundPanel;
        [SerializeField] private GameObject buyHintPanel;
        [SerializeField] private YRewardedAd rewardedAd;

        private Animation _backgroundPanelAnim;
        private Animation _buyHintPanelAnim;

        protected override void StartProcess()
        {
            _backgroundPanelAnim = backgroundPanel.GetComponent<Animation>();
            _buyHintPanelAnim = buyHintPanel.GetComponent<Animation>();
        }

        protected override void Process()
        {
            rewardedAd.ShowRewardedAd(GrantSelectedHint);
        }

        private void GrantSelectedHint()
        {
            string hintKey = PlayerPrefs.GetString("LastHint", string.Empty);
            if (hintKey != HintCountType.CountCancelLastMove.ToString() &&
                hintKey != HintCountType.CountRefresh.ToString() &&
                hintKey != HintCountType.CountHintMove.ToString())
            {
                Debug.LogError("Не удалось определить выбранную подсказку для награды за рекламу.");
                return;
            }

            PlayerPrefs.SetInt(hintKey, PlayerPrefs.GetInt(hintKey, 0) + 1);
            PlayerPrefs.Save();
            StartCoroutine(CloseBuyHintPanel());
        }

        private IEnumerator CloseBuyHintPanel()
        {
            _backgroundPanelAnim.Play("BackgroundPanelDying");
            _buyHintPanelAnim.Play("PanelDying");
            yield return new WaitForSeconds(_buyHintPanelAnim["PanelDying"].length);
            Statics.TimeScale = 1;
            backgroundPanel.SetActive(false);
            buyHintPanel.SetActive(false);
        }
    }
}
