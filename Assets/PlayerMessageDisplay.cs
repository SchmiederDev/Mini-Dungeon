using System;
using UnityEngine;
using TMPro;
using System.Collections;

public class PlayerMessageDisplay : MonoBehaviour
{
    [SerializeField]
    private Animator animator;
    
    [SerializeField]
    private string unanimatedAnimationName;

    [SerializeField]
    private string fadeInAnimationName;

    [SerializeField]
    private string fadeOutAnimationName;

    [SerializeField]
    private string textStayAnimationName;

    [SerializeField]
    private TMP_Text messageText;

    private bool canDisplayText = false;

    [SerializeField]
    private float textStayTimeframe = 3.0f;

    private void Awake()
    {
        if (messageText == null)
        {
            Debug.LogWarning("WARNING: player message text not assigned");
        }

        else
        {
            canDisplayText = true;
        }

        if (animator == null) 
        {
            animator = GetComponent<Animator>();
        }
    }

    public void DisplayPlayerMessage(string message)
    {
        if (canDisplayText)
        {
            messageText.text = message;
            animator.Play(fadeInAnimationName);
        }
    }

    public IEnumerator PlayTextStay()
    {
        animator.Play(textStayAnimationName);
        yield return new WaitForSeconds(textStayTimeframe);
        animator.Play(fadeOutAnimationName);
    }

    public void PlayUnanimated()
    {
        animator.Play(unanimatedAnimationName);
    }
}
