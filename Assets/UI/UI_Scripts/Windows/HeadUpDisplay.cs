using UnityEngine;
using TMPro;

public class HeadUpDisplay : BaseWindow
{
    [SerializeField]
    private PlayerHealthBar healthBar;
    [SerializeField]
    private PlayerSourceBar sourceBar;
    [SerializeField]
    private SelectedSpells selectedSpells;
    [SerializeField]
    private RectTransform keyDisplay;
    [SerializeField]
    private TMP_Text keyNumberDisplay;

    public override void Hide()
    {
        base.Hide();
        healthBar.gameObject.SetActive(false);
        sourceBar.gameObject.SetActive(false);
        selectedSpells.gameObject.SetActive(false);
        keyDisplay.gameObject.SetActive(false);
    }

    public override void Show()
    {
        base.Show();
        healthBar.gameObject.SetActive(true);
        sourceBar.gameObject.SetActive(true);
        selectedSpells.gameObject.SetActive(true);     
        keyDisplay.gameObject.SetActive(true);
    }

    public void UpdateKeyNumberText(int keyNumber)
    {
        keyNumberDisplay.text = keyNumber.ToString();
    }
}
