using UnityEngine;

[CreateAssetMenu(menuName = "Survivor/Abilities/Auto Recovery")]
public sealed class AutoRecoveryData : SpecialAbilityData
{
    [SerializeField, Min(0.01f)]
    private float intervalSeconds = 5f;

    [SerializeField, Range(0f, 100f)]
    private float recoveryPercent = 5f;

    public override string Description =>
        $"每 {intervalSeconds:0.##} 秒恢復最大生命值的 {recoveryPercent:0.##}%";

    public override bool IsValid =>
        intervalSeconds > 0f && float.IsFinite(intervalSeconds)
        && recoveryPercent > 0f && float.IsFinite(recoveryPercent);

    public override AbilityRuntime CreateRuntime() =>
        IsValid ? new AutoRecoveryRuntime(intervalSeconds, recoveryPercent) : null;
}
