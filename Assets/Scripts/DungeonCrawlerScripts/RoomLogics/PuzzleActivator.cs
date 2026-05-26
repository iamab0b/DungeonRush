using UnityEngine;
using System;
// how each puzzle button gets activated but I only did fireball and arrow
public enum ActivationSource
{
    Sword,
    Arrow,
    Fireball,
    Player,
}
// a puzzle button
public class PuzzleActivator : MonoBehaviour
{
    // tells puzzle manager
    public event Action<PuzzleActivator> OnActivated;
    public GameObject enableOnActivate;
    public bool IsActivated { get; private set; }

    public ActivationSource sourceType;
    // tries to activate the button called from hitbox classes with the source type
    public bool Activate(ActivationSource source)
    {
        if (IsActivated || source != sourceType) 
            return false;

        IsActivated = true;
        // visual effect turns on like the light
        enableOnActivate.SetActive(true);
        OnActivated?.Invoke(this);
        return true;
    }
    // resets the button when not pressed
    public void ResetActivator()
    {
        IsActivated = false;
        enableOnActivate.SetActive(false);
    }
}
