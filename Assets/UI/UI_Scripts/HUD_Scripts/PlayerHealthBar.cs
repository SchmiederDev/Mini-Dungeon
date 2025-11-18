using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthBar : MonoBehaviour
{
    [SerializeField]
    private CharacterValues playerValues;

    [SerializeField]
    private GameObject HeartIconPrefab;

    [SerializeField]
    private GameObject[] HeartIcons;

    [SerializeField]
    private RectTransform HeartsPanel;

    private Color HeartColorDefault;
    private Color HeartColorTransparent;

    void Awake()
    {        
        AssertPlayerValuesComponent();
        InitHeartIcons();
        InitHeartColors();
        LevelManager.OnLevelLoaded += UpdateHeartIcons;
        playerValues.OnHealthChanged += UpdateHeartIcons;
        playerValues.OnMaxHealthChanged += AddHeart;
    }

    private void AssertPlayerValuesComponent()
    {
        if (playerValues == null)
        {
            playerValues = GameObject.FindWithTag("Player").GetComponent<CharacterValues>();
        }
    }

    private void InitHeartIcons()
    {
        HeartIcons = new GameObject[playerValues.MaximumHealthPoints];
        for (int i = 0; i < HeartIcons.Length; i++)
        {
            GameObject HeartIcon = Instantiate(HeartIconPrefab, HeartsPanel);
            HeartIcons[i] = HeartIcon;
        }
    }

    private void InitHeartColors()
    {
        Image heartIcon = HeartIconPrefab.GetComponent<Image>();
        HeartColorDefault = heartIcon.color;
        HeartColorTransparent = new Color(heartIcon.color.r, heartIcon.color.g, heartIcon.color.b, 0);
    }
    
    private void UpdateHeartIcons()
    {
        for (int i = HeartIcons.Length - 1; i >= 0; i--)
        {
            Image heartIcon = HeartIcons[i].GetComponent<Image>();
            if (i > playerValues.CurrentHealthPoints - 1)
            {                
                heartIcon.color = HeartColorTransparent;
            }

            else
            {
                heartIcon.color = HeartColorDefault;
            }
        }
    }

    private void AddHeart()
    {
        ClearHearts();
        InitHeartIcons();
        InitHeartColors();
    }

    private void ClearHearts()
    {
        int length = HeartIcons.Length - 1;
        for (int i = length; i >= -1; i--)
        {
            int nextIndex = i + 1;
            if (nextIndex <= length)
            {
                Destroy(HeartIcons[nextIndex].gameObject);
            }
        }
    }

    private void OnDisable()
    {
        LevelManager.OnLevelLoaded -= UpdateHeartIcons;
        playerValues.OnHealthChanged -= UpdateHeartIcons;
    }
}
