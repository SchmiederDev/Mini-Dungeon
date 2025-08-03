using UnityEngine;
using UnityEngine.UI;

public class PlayerSourceBar : MonoBehaviour
{
    [SerializeField]
    private CharacterValues playerValues;

    [SerializeField]
    private Slider sourceSlider;

    private void Awake()
    {
        AssertPlayerValuesComponent();
        InitSoureceSlider();
    }

    private void AssertPlayerValuesComponent()
    {
        if (playerValues == null)
        {
            playerValues = GameObject.FindWithTag("Player").GetComponent<CharacterValues>();
        }
    }

    private void InitSoureceSlider()
    {
        if (sourceSlider == null)
        {
            sourceSlider = GetComponentInChildren<Slider>();
        }

        sourceSlider.minValue = 0;
        sourceSlider.maxValue = playerValues.MaximumSourcePoints;
        sourceSlider.value = playerValues.MaximumSourcePoints;

        playerValues.OnSourceChanged += UpdateSourceSlider;
    }

    private void UpdateSourceSlider()
    {
        sourceSlider.value = playerValues.CurrentSourcePoints;
    }
}
