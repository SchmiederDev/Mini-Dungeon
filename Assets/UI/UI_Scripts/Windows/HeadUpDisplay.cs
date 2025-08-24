using UnityEngine;

public class HeadUpDisplay : BaseWindow
{
    [SerializeField]
    private PlayerHealthBar healthBar;
    [SerializeField]
    private PlayerSourceBar sourceBar;
    [SerializeField]
    private SelectedSpells selectedSpells;

    public override void Hide()
    {
        base.Hide();
        healthBar.gameObject.SetActive(false);
        sourceBar.gameObject.SetActive(false);
        selectedSpells.gameObject.SetActive(false);
    }

    public override void Show()
    {
        base.Show();
        healthBar.gameObject.SetActive(true);
        sourceBar.gameObject.SetActive(true);
        selectedSpells.gameObject.SetActive(true);        
    }
}
