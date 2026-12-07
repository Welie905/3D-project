using UnityEngine;

public abstract class SpecialAbilityData : ScriptableObject
{
    public abstract string Description { get; }
    public abstract bool IsValid { get; }
    public abstract AbilityRuntime CreateRuntime();
}
