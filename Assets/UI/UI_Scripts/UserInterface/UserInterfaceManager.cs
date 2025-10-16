using UnityEngine;

public class UserInterfaceManager : MonoBehaviour
{

    public static UserInterfaceManager Instance;

    [SerializeField]
    private UI_Input uiInput;

    [SerializeField]
    private HeadUpDisplay hud;
    public HeadUpDisplay HUD => hud;

    [SerializeField]
    private SpellWindow spellWindow;

    [SerializeField]
    private DialogueWindow dialogueWindow;

    [SerializeField]
    private LevelLoadingScreen loadingScreen;

    [SerializeField]
    private PlayerMessageDisplay playerMessageDisplay;
    public PlayerMessageDisplay PlayerMessageDisplay => playerMessageDisplay;

    private void Awake()
    {
        AssertSingleInstance();
        AssertComponents();        
    }

    private void Start()
    {
        DisableWindowsOnStart();
        if (Inventory.Instance != null) 
        {
            hud.UpdateKeyNumberText(Inventory.Instance.KeyNumber);
        }  
        DisplayHUD();
        LevelManager.OnLevelLoading += DisplayLoadingScreen;        
        LevelManager.OnLevelLoaded += CloseAllWindows;
        LevelManager.OnLevelLoaded += DisplayHUD;        
    }

    private void AssertSingleInstance()
    {
        if (Instance != null)
        {
           Destroy(gameObject);            
        }

        else
        {
            Instance = this;
            DontDestroyOnLoad(Instance);
        }
    }

    private void AssertComponents()
    {
        if (uiInput == null)
        {
            uiInput = GetComponent<UI_Input>();
        }

        if (hud == null)
        {
            hud = GetComponentInChildren<HeadUpDisplay>();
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

        if (playerMessageDisplay == null)
        {
            playerMessageDisplay = GetComponentInChildren<PlayerMessageDisplay>();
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
        hud?.Hide();
    }

    public void DisplayHUD()
    {
        hud?.Show();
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

    private void OnDisable()
    {
        LevelManager.OnLevelLoading -= DisplayLoadingScreen;
        LevelManager.OnLevelLoaded -= CloseAllWindows;
        LevelManager.OnLevelLoaded -= DisplayHUD;
    }
}
