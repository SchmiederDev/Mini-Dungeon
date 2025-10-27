using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Collections;

public class AchievementWindow : BaseWindow
{
    [SerializeField] private Image achievementWindowBackground;
    [SerializeField] private TMP_Text achievementText;
    [SerializeField] private TMP_Text achievementName;
    [SerializeField] private Image achievementIcon;

    [SerializeField] private float displayTime;

    public Action OnDisplayFinished;

    public override void Show()
    {
        achievementWindowBackground.enabled = true;
        achievementText.gameObject.SetActive(true);
        achievementName.gameObject.SetActive(true);
        achievementIcon.gameObject.SetActive(true);
    }

    public override void Hide()
    {
        achievementWindowBackground.enabled = false;
        achievementText.gameObject.SetActive(false);
        achievementName.gameObject.SetActive(false);
        achievementIcon.gameObject.SetActive(false);
    }

    public void InitializeAchievementWindow(string achievementMessage, string achievementName, Sprite icon)
    {
        achievementText.text = achievementMessage;
        this.achievementName.text = achievementName;
        achievementIcon.sprite = icon;
        StartCoroutine(WaitDisplayTime());
    }

    private IEnumerator WaitDisplayTime()
    {
        yield return new WaitForSeconds(displayTime);
        OnDisplayFinished?.Invoke();
    }
}
