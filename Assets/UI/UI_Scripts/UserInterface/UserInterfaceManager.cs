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
    private HeadUpDisplay HUD;

    [SerializeField]
    private SpellWindow spellWindow;

    [SerializeField]
    private DialogueWindow dialogueWindow;

    [SerializeField]
    private LevelLoadingScreen loadingScreen;

    private void Awake()
    {
        AssertSingleInstance();
        AssertComponents();        
    }

    private void Start()
    {
        DisableWindowsOnStart();
        DisplayHUD();
        LevelManager.OnLevelLoading += DisplayLoadingScreen;        
        LevelManager.OnLevelLoaded += CloseAllWindows;
        LevelManager.OnLevelLoaded += DisplayHUD;        
    }

    private void AssertSingleInstance()
    {
        if (instance == null)
        {
            instance = this;            
        }

        DontDestroyOnLoad(this);
    }

    private void AssertComponents()
    {
        if (uiInput == null)
        {
            uiInput = GetComponent<UI_Input>();
        }

        if (HUD == null)
        {
            HUD = GetComponentInChildren<HeadUpDisplay>();
        }

        if (spellWindow == null)
        {  
            spellWindow = GetComponentInChildren<SpellWindow>();             
        }

        if (dialogueWindow == null)
        {
            dialogueWindow = GetComponentInChildren<DialogueWindow>();
        }

        if (loadingScreen == null)
        {
            loadingScreen = GetComponentInChildren<LevelLoadingScreen>();
        }
    }

    private void DisableWindowsOnStart()
    {
        spellWindow.Hide();
        dialogueWindow.Hide();
        loadingScreen.Hide();
    }

    private void Update()
    {
        if (uiInput.CancelActionPressed)
        {
            CloseAllWindows();
        }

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

    public void CloseSpellWindow()
    {
        spellWindow.Hide();
    }

    public void OpenDialogueWindow(string[] dialogueTexts)
    {
        dialogueWindow.Show();
        dialogueWindow.InitializeDialogue(dialogueTexts);
    }

    public void CloseDialogueWindow()
    {
        if (dialogueWindow.gameObject.activeSelf)
        {
            dialogueWindow.Hide();
        }
    }

    public void DisplayLoadingScreen()
    {
        loadingScreen?.Show();
    }

    public void CloseLoadingScreen()
    {
        loadingScreen?.Hide();
    }

    public void HideHUD()
    {
        HUD?.Hide();
    }

    public void DisplayHUD()
    {
        HUD?.Show();
    }

    public void CloseAllWindows()
    {
        if (spellWindow.gameObject.activeSelf) 
        {
            spellWindow.Hide();
        }

        if (dialogueWindow.gameObject.activeSelf)
        { 
            dialogueWindow.Hide(); 
        }

        if (loadingScreen.gameObject.activeSelf)
        {
            loadingScreen.Hide();
        }
    }
}
