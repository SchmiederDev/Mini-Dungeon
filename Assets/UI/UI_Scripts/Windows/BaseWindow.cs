using UnityEngine;

public class BaseWindow : MonoBehaviour, IWindow
{
    public void Hide()
    {
        gameObject.SetActive(false);
    }

    public void Show()
    {
        gameObject.SetActive(true);
    }    
}
