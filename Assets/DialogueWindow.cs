using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DialogueWindow : BaseWindow
{
    public bool DialoguePlaying { get; private set; } = false;

    private string[] dialogueTexts;
    private string currentDialogueText;
    private int currentTextIndex = 0;

    private char[] dialogueCharacters;
    private int currentCharacterIndex = 0;
    private bool textIsLoading = false;

    [SerializeField]
    private float textUpdateRate = 0.2f;
    private float timer = 0;

    [SerializeField]
    private TMP_Text dialogueDisplayed;

    [SerializeField]
    private UI_Input uiInput;

    [SerializeField]
    private Button ContinueButton;

    private void Awake()
    {
        ContinueButton.interactable = false;
    }

    public void InitializeDialogue(string[] dialogueTexts)
    {
        if (dialogueTexts != null && dialogueTexts.Length > 0) 
        {
            DialoguePlaying = true;
            this.dialogueTexts = dialogueTexts;
            currentDialogueText = dialogueTexts[0];
            dialogueCharacters = currentDialogueText.ToCharArray();
            textIsLoading = true;
        }

        else
        {
            Debug.LogWarning("WARNING: Trying to initialize new dialogue with empty text array");
        }
    }

    private void Update()
    {
        if (DialoguePlaying)
        {
            AddCharacters();
            if (uiInput.ContinueActionPressed)
            {
                if (textIsLoading)
                {
                    LoadTextImmediately();
                }

                else
                {
                    LoadNextDialogueText();
                }
            }
        }
    }

    private void LoadNextDialogueText()
    {
        currentTextIndex++;
        if (currentTextIndex < dialogueTexts.Length) 
        {
            currentDialogueText = dialogueTexts[currentTextIndex];
            dialogueCharacters = currentDialogueText.ToCharArray();
            dialogueDisplayed.text = string.Empty;
            textIsLoading = true;
            ContinueButton.interactable = false;
            currentCharacterIndex = 0;
        }

        else
        {
            StopDialogue();
        }
    }

    private void AddCharacters()
    {
        timer += Time.deltaTime;
        if (timer >= textUpdateRate)
        {            
            if (currentCharacterIndex < dialogueCharacters.Length)
            {
                AddCharacter();
            }

            else
            {
                textIsLoading = false;
                ContinueButton.interactable = true;
            }

            timer = 0;
        }        
    }

    private void AddCharacter()
    {
        dialogueDisplayed.text += dialogueCharacters[currentCharacterIndex];
        currentCharacterIndex++;
    }

    private void LoadTextImmediately()
    {
        textIsLoading = false;
        dialogueDisplayed.text = dialogueTexts[currentTextIndex];
        ContinueButton.interactable = true;
    }

    public void StopDialogue()
    {
        DialoguePlaying = false;
        dialogueDisplayed.text = string.Empty;
        currentTextIndex = 0;
        currentCharacterIndex = 0;
        ContinueButton.interactable = false;
        Hide();
    }

    public void OnContinueButtonClick()
    {
        LoadNextDialogueText();
    }
}
