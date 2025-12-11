using System.Collections;
using UnityEngine;

public class SourceTypeTriggeredObject : SpellTarget
{
    [SerializeField]
    private SourceType sourceType;

    [SerializeField]
    private AudioSource triggeredSound;

    private bool soundCanPlay = true;

    [SerializeField]
    private float soundResetTime = 1.0f;

    protected override void OnSpellTrigger()
    {
        base.OnSpellTrigger();
        if (triggeringSpell.SourceType == sourceType) 
        {
            OnSourceTrigger();
        }
    }

    protected virtual void OnSourceTrigger()
    {
        if (triggeredSound != null && soundCanPlay)
        {
            soundCanPlay = false;
            triggeredSound.Play();
            StartCoroutine(WaitSoundReset());
        }
    }

    private IEnumerator WaitSoundReset()
    {
        yield return new WaitForSeconds(soundResetTime);
        soundCanPlay = true;
    }
}
