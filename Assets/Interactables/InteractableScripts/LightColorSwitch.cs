using System;
using UnityEngine;

public class LightColorSwitch : SpellTriggeredMechanism
{
    [SerializeField, Range(0, 10)]
    private int startingIndex;

    [SerializeField, Range(0, 10)]
    private int targetIndex;

    public bool hasReachedTargetIndex { get; private set; } = false;
    
    private int currentColorIndex;
    private int maxIndex;

    [SerializeField]
    private Color[] lightColors;

    [SerializeField]
    private Light coloredLight;

    [SerializeField]
    private SynchronousPuzzlePiece puzzlePiece;

    private void Awake()
    {
        if (lightColors == null || lightColors.Length < 1)
        {
            Debug.Log($"Warning no colors set on color puzzle piece: {gameObject.name}");
            Destroy(this);
        }

        coloredLight = GetComponentInChildren<Light>();

        if (coloredLight == null )
        {
            Destroy(this);
        }

        maxIndex = lightColors.Length;
        if (startingIndex < maxIndex)
        {
            currentColorIndex = startingIndex;
        }

        else
        {
            startingIndex = 0;
            currentColorIndex = 0;
        }

        CheckTargetIndex();
    }

    protected override void AdditionalAction()
    {
        base.AdditionalAction();
        SwitchColor();
    }

    private void SwitchColor()
    {
        IncrementIndex();   
        CheckTargetIndex();
        coloredLight.color = lightColors[currentColorIndex];
    }

    private void IncrementIndex()
    {
        currentColorIndex++;
        if (currentColorIndex >= maxIndex)
        {
            currentColorIndex = 0;
        }
    }

    private void CheckTargetIndex()
    {
        if (puzzlePiece != null) 
        {
            if (currentColorIndex == targetIndex && mechanism.IsActive)
            {
                puzzlePiece.IsPieceComplete = true;
            }
            else
            {
                puzzlePiece.IsPieceComplete = false;
            }
        }

        else
        {
            Debug.LogWarning($"WARNING! No puzzle piece set on: {gameObject.name}");
        }
    }
}
