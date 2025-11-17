using System;
using UnityEngine;

public class IceHit : MonoBehaviour 
{
    [SerializeField]
    private SpellDestructible destructible;

    [SerializeField]
    private ParticleSystem iceHitEffect;

    private void Awake()
    {
        if (destructible == null)
        {
            destructible = GetComponent<SpellDestructible>();
        }

        if (iceHitEffect == null)
        {
            iceHitEffect = GetComponentInChildren<ParticleSystem>();
        }

        iceHitEffect.Stop();

        destructible.OnDestroy += PlayParticleEffect;
    }

    private void PlayParticleEffect()
    {
        iceHitEffect.Play();
    }
}
