using UnityEngine;

public class UserInterfaceManager : MonoBehaviour
{
    private static UserInterfaceManager instance;

    public static UserInterfaceManager Instance
    {
        get
        {
            if (instance == null)
            {
                instance = (new GameObject("UserInterfaceManager")).AddComponent<UserInterfaceManager>();
                DontDestroyOnLoad(instance);
            }

            return instance;
        }

    }

    [SerializeField]
    private UI_Input uiInput;

    [SerializeField]
    private SpellWindow spellWindow;

    private void Awake()
    {
        AssertSingleInstance();
        AssertComponents();        
    }

    private void Start()
    {
        DisableWindowsOnStart();
    }

    private void AssertSingleInstance()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(this);
        }
    }

    private void AssertComponents()
    {
        if (uiInput == null)
        {
            uiInput = GetComponent<UI_Input>();
        }

        if (spellWindow == null)
        {  
            spellWindow = GetComponentInChildren<SpellWindow>();             
        }
    }

    private void DisableWindowsOnStart()
    {
        spellWindow.Hide();
    }

    private void Update()
    {
        if (uiInput.SpellWindowButtonPressed)
        {
            if (!spellWindow.gameObject.activeSelf)
            {
                spellWindow.Show();
            }

            else
            {
                spellWindow.Hide();
            }
        }
    }
}
