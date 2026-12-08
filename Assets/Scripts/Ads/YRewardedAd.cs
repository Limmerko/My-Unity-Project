/*
 * This file is a part of the Yandex Advertising Network
 *
 * Version for Android (C) 2023 YANDEX
 *
 * You may not use this file except in compliance with the License.
 * You may obtain a copy of the License at https://legal.yandex.com/partner_ch/
 */

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using YandexMobileAds;
using YandexMobileAds.Base;

public class YRewardedAd : MonoBehaviour
{
    private String message = "";

    private RewardedAdLoader rewardedAdLoader;

    private bool rewardEarned;
    // что выдать после просмотра
    private Action pendingReward;

    public void Awake()
    {
        this.rewardedAdLoader = new RewardedAdLoader();
    }

    public void RequestRewardedAd()
    {
        this.DisplayMessage("RewardedAd is not ready yet");
        //Sets COPPA restriction for user age under 13
        YandexAds.SetAgeRestricted(true);

        // Replace demo Unit ID 'demo-rewarded-yandex' with actual Ad Unit ID
        string adUnitId = "demo-rewarded-yandex"; // TODO поменять на реальное значение 

        this.rewardedAdLoader.LoadAd(
            this.CreateAdRequest(adUnitId),
            onLoaded: this.HandleAdLoaded,
            onFailed: this.HandleAdFailedToLoad);
        this.DisplayMessage("Rewarded Ad is requested");
    }

    public void ShowRewardedAd(Action onReward)
    {
        if (AddManager.rewardedAd == null)
        {
            this.DisplayMessage("RewardedAd is not ready yet");
            return;
        }

        pendingReward = onReward;
        rewardEarned = false;
        AddManager.rewardedAd.OnAdClicked += this.HandleAdClicked;
        AddManager.rewardedAd.OnAdShown += this.HandleAdShown;
        AddManager.rewardedAd.OnAdFailedToShow += this.HandleAdFailedToShow;
        AddManager.rewardedAd.OnAdImpression += this.HandleImpression;
        AddManager.rewardedAd.OnAdDismissed += this.HandleAdDismissed;
        AddManager.rewardedAd.OnRewarded += this.HandleRewarded;

        MainUtils.PauseGame();
        AddManager.rewardedAd.Show();
        Debug.Log("Реклама с наградой показана!");
    }

    private AdRequest CreateAdRequest(string adUnitId)
    {
        return new AdRequest(adUnitId);
    }

    private void DisplayMessage(String message)
    {
        this.message = message + (this.message.Length == 0 ? "" : "\n--------\n" + this.message);
        MonoBehaviour.print(message);
    }

    #region Rewarded Ad callback handlers

    public void HandleAdLoaded(YandexMobileAds.RewardedAd rewardedAd)
    {
        this.DisplayMessage("HandleAdLoaded event received");
        AddManager.rewardedAd = rewardedAd;
    }

    public void HandleAdFailedToLoad(AdFailedToLoadEventArgs args)
    {
        this.DisplayMessage(
            $"HandleAdFailedToLoad event received with message: {args.Message}");
    }

    public void HandleAdClicked(object sender, EventArgs args)
    {
        this.DisplayMessage("HandleAdClicked event received");
    }

    public void HandleAdShown(object sender, EventArgs args)
    {
        this.DisplayMessage("HandleAdShown event received");
    }

    public void HandleAdDismissed(object sender, EventArgs args)
    {
        this.DisplayMessage("HandleAdDismissed event received");

        MainUtils.ResumeGame();
        if (rewardEarned)
        {
            pendingReward?.Invoke();// Выдача награды
        }
        pendingReward = null;
        rewardEarned = false;
        AddManager.rewardedAd.Destroy();
        AddManager.rewardedAd = null;

        RequestRewardedAd(); // подгружаем следующую
    }

    public void HandleImpression(object sender, ImpressionData impressionData)
    {
        var data = impressionData == null ? "null" : impressionData.rawData;
        this.DisplayMessage($"HandleImpression event received with data: {data}");
    }

    public void HandleRewarded(object sender, Reward args)
    {
        this.DisplayMessage($"HandleRewarded event received: amout = {args.amount}, type = {args.type}");
        rewardEarned = true;
    }

    public void HandleAdFailedToShow(object sender, AdFailureEventArgs args)
    {
        this.DisplayMessage(
            $"HandleAdFailedToShow event received with message: {args.Message}");

        AddManager.rewardedAd.Destroy();
        AddManager.rewardedAd = null;
        pendingReward = null;

        MainUtils.ResumeGame();
        RequestRewardedAd(); // подгружаем следующую
    }

    #endregion
}
