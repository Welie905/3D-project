using UnityEngine;

[CreateAssetMenu(menuName = "Survivor/Abilities/Orbit", fileName = "Ability_Orbit")]
public sealed class OrbitData : SpecialAbilityData
{
    [SerializeField, Min(0)]
    private int additionalSlots = 4;

    [SerializeField, Min(0.01f)]
    private float orbitRadius = 3f;

    [SerializeField, Min(0.01f)]
    private float angularSpeed = 180f;

    [SerializeField]
    private bool clockwise = true;

    public override string Description =>
        $"武器槽位 +{additionalSlots}（受上限限制），新發射的子彈改為環繞自身。";

    public override bool IsValid =>
        additionalSlots >= 0
        && orbitRadius > 0f && float.IsFinite(orbitRadius)
        && angularSpeed > 0f && float.IsFinite(angularSpeed);

    public override AbilityRuntime CreateRuntime() =>
        IsValid ? new OrbitRuntime(additionalSlots, orbitRadius, angularSpeed, clockwise) : null;
}
